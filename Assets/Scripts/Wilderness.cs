using UnityEngine;
using Unity.Collections;
using Unity.Mathematics;
using Archipelago;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    // One static mesh per tile and pigment. Local coordinates keep the hatch pattern stable.
    public partial class Game
    {
        const int CopseLayer=30;
        readonly Dictionary<string,List<CombineInstance>> strokes=new Dictionary<string,List<CombineInstance>>();
        void Copse(MeshFilter tile,Vector2Int key,NativeArray<float3> places)
        {
            var rng=new System.Random(unchecked(game.seed^key.x*73856093^key.y*19349663));
            V basePoint=tile.transform.position;
            bool absent=false;
            void Part(V a,V b,float width,string pigment,int model){
                if(absent)return;
                if(!strokes.TryGetValue(pigment,out var brush))strokes[pigment]=brush=new List<CombineInstance>();
                V line=b-a;
                brush.Add(new CombineInstance{mesh=Cut(model),transform=Matrix4x4.TRS((a+b)*.5f,Quaternion.FromToRotation(U,line),new V(width,line.magnitude,width))});
            }
            float sample()=> (float)rng.NextDouble();
            for(int j=0;j<82;j++){
                V a=new V(sample()*48,0,sample()*48),p=basePoint+a;
                float y=Surface.Height(new float2(p.x,p.z),places,game.seed);
                if(y< -5.05f||p.sqrMagnitude<23*23||Mathf.Abs(p.x)<4&&p.z<0&&p.z> -132)continue;
                int site=Area(p);
                if(site>=0&&(Centre(site)-p).sqrMagnitude<37*37)continue;
                a.y=y-.31f;
                bool cut=false;
                foreach(var e in game.earth){
                    if((basePoint+a-new V(e.x,e.y,e.z)).sqrMagnitude<25){cut=true;break;}
                }
                // Keep consuming the same random draws after a harvest or terrain cut.
                // Otherwise every later tree in the tile would move.
                absent=cut||game.harvested.Contains(SourceId(key,j));
                if(j<11&&y> -3.4f){
                    float warmth=Mathf.PerlinNoise(p.x*.008f+13,p.z*.008f+21);
                    float size=.53f+sample()*1.23f;
                    V lean=R*(sample()-.5f)*size;
                    V tip=a+lean+U*4*size;
                    if(!absent){
                        var trunk=Group("Pine",a+U*2*size+lean*.5f,tile.transform);
                        trunk.localRotation=Quaternion.FromToRotation(U,(tip-a).normalized);
                        var col=trunk.gameObject.AddComponent<CapsuleCollider>();col.radius=.235f*size;col.height=4*size;
                        Source(col,key,j,basePoint+a,0);
                    }
                    Part(a,tip,.55f*size,Bark,2);
                    for(int i=0;i<4;i++){
                        V dir=Quaternion.AngleAxis(j*33+i*145,U)*F;
                        V start=V.Lerp(a,tip,.22f+i*.17f);
                        V fork=start+(dir*(1.4f-.13f*i)+U*.52f)*size;
                        Part(start,fork,.16f*size,Bark,2);
                        Part(fork,fork+(.74f*U+dir*.1f)*size,.08f*size,Bark,2);
                        if(i==0)Part(a+U*.81f*size,a+dir*.93f*size,.37f*size,Bark,2);
                        if(warmth>.58f&&i>=1)Part(fork-U*.39f*size,fork+U*1.56f*size,2.1f*size,i==1?"99483A":"D48A40",3);
                        else if(i>0&&j%4!=0)Part(fork-U*.61f*size,fork+U*.97f*size,1.53f*size,"395145",7);
                    }
                    if(j%4!=0||warmth>.58f)for(int i=0;i<3;i++){
                        V pt=tip-U*(2-i*.93f)*size;
                        string colour=warmth>.58f?(i==2?"D48A40":"99483A"):(i==0?"304236":i==1?"395145":Moss);
                        Part(pt-U*.5f*size,pt+(U*2.44f+lean*.32f)*size,(3.41f-.75f*i)*size,colour,warmth>.58f?3:7);
                    }
                }else if(j%5==0){
                    float height=.64f+sample()*1.48f;
                    float width=.63f+height*.69f;
                    Part(a-U*.18f,a+U*height+R*.18f,width,Rock,1);
                    Part(a+U*height*.61f,a+U*height+R*.18f,width*.76f,Moss,3);
                    for(int i=0;i<3;i++){
                        V q=a+Quaternion.AngleAxis(i*120+j,U)*F*width*.53f;
                        Part(q,q+U*height*(.45f+.31f*sample()),width*.63f,"8C786B",1);
                    }
                    if(!absent&&height>1.05f){
                        var stone=Group("Glacial erratic",a+U*height*.49f+R*.09f,tile.transform);
                        var hull=stone.gameObject.AddComponent<SphereCollider>();
                        hull.radius=height*.41f;
                        Source(hull,key,j,basePoint+a,1);
                    }
                }else{
                    for(int i=-2;i<=2;i++){
                        V dir=Quaternion.AngleAxis(j*56+i*137,U)*F;
                        Part(a,a+U*(.52f+sample()*.67f)+dir*(.21f+sample()*.48f),.15f,i<0?"395145":Moss,8);
                    }
                    if(j%3==0)Bush(a,Part,j);
                    // Reserve unused grass slots. Keep every original resource and random draw stable.
                    if(!absent&&j>=11&&j%7!=0&&j%3!=0&&j%4==1&&y> -3.85f){
                        bool shore=y< -1.12f;
                        V root=a+U*.32f;
                        for(int i=0;i<3;i++){
                            V dir=Quaternion.AngleAxis(j*56+i*120,U)*F;
                            V foot=root+dir*.24f,top=foot+U*(.56f-.11f*i)+dir*.09f;
                            Part(foot-U*.17f,top,.122f,Bone,9);
                            if(shore){
                                Part(foot,top+U*.35f+dir*.24f,.22f,Moss,8);
                                Part(top-U*.25f,top+U*.21f,.31f,"69CBC4",3);
                                Part(top+U*.1f,top+U*.29f,.139f,Bone,3);
                            }else{
                                Part(top-U*.07f,top+U*.04f,.46f,Bone,9);
                                Part(top,top+U*.25f,.53f,Red,3);
                                Part(top+U*.126f+dir*.1f,top+U*.2f+dir*.1f,.087f,Gold,8);
                            }
                        }
                        var plant=Group(shore?"Tide bulb":"Embercap",root+U*.35f,tile.transform);
                        var reach=plant.gameObject.AddComponent<SphereCollider>();reach.radius=.52f;reach.isTrigger=true;
                        Source(reach,key,j,basePoint+root,shore?4:3);
                    }
                    if(!absent&&j%7==0&&y> -3.2f){
                        V nest=a+U*.49f;
                        Part(nest-R*.6f,nest+R*.55f+F*.3f,.21f,Bark,6);
                        Part(nest+R*.37f,nest-R*.42f+F*.49f,.16f,"A67D48",6);
                        for(int i=0;i<3;i++)Part(nest+R*(i-1)*.22f,nest+R*(i-1)*.22f+U*.24f,.27f,i==0?Gold:Red,1);
                        var pile=Group("Windfall",nest,tile.transform);
                        var reach=pile.gameObject.AddComponent<SphereCollider>();reach.radius=.49f;reach.isTrigger=true;
                        Source(reach,key,j,basePoint+a,2);
                    }
                }
            }
            BindBrush(tile.transform);
        }
        delegate void Brush(V a,V b,float width,string pigment,int model);
        void Bush(V a,Brush part,int seed){
            for(int i=0;i<5;i++){
                V d=Quaternion.AngleAxis(i*144+seed*37,U)*F;
                V q=a+d*(i*.16f)+U*(.64f+.12f*(i%3));
                part(a+d*.27f,q,.72f,i%2==0?"395145":Moss,3);
                V stem=q-U*.35f;
                part(stem,q+U*.24f,.053f,Bark,8);
                part(q+U*.13f,q+U*.38f,.2f,seed%2==0?"D48A40":Bone,3);
            }
        }
        void Garden(Transform parent,int districtId){
            var rng=new System.Random(8926+districtId*171);
            bool besideScale=false;
            float roll()=>(float)rng.NextDouble();
            void Dot(V p,V scale,Quaternion rot,string pigment,int model){
                if(!strokes.TryGetValue(pigment,out var brush))strokes[pigment]=brush=new List<CombineInstance>();
                brush.Add(new CombineInstance{mesh=Cut(model),transform=Matrix4x4.TRS(p,rot,scale)});
            }
            void Part(V a,V b,float width,string pigment,int model){
                // Keep drawing the same random sequence outside the timber apron.
                // A wall walk puts the shoulder camera down among the sedges.
                if(besideScale)return;
                V line=b-a;
                Dot((a+b)*.5f,new V(width,line.magnitude,width),Quaternion.FromToRotation(U,line),pigment,model);
            }
            // A worn spine, low sedges and bramble islands leave both doors and the meridian free.
            for(int j=0;j<34;j++){
                float z=4+j*.79f;
                if(districtId<0&&z>13)break;
                for(int s=-1;s<2;s++){
                    V p=new V(.84f*s+.24f*roll()+Mathf.Sin(z*.42f)*.41f,-.062f,z+roll()*.24f);
                    Dot(p,new V(.73f+.29f*roll(),.125f,.64f+.23f*roll()),Quaternion.Euler(0,roll()*58,0),s==0?"A78C5F":"8C786B",1);
                }
            }
            for(int j=0;j<145;j++){
                float a=roll()*360;
                V centre=Quaternion.AngleAxis(a,U)*F*(6+roll()*(districtId<0?12:29));
                if(Mathf.Abs(centre.x)<3||districtId>=0&&(Mathf.Abs(Mathf.Abs(centre.x)-17)<5&&centre.z< -22))continue;
                if((centre-new V(8,0,8)).sqrMagnitude<17)continue;
                besideScale=districtId<0&&centre.z>11.5f&&centre.x> -9&&centre.x< -1;
                if(j%4==0)Bush(centre-U*.18f,Part,j+districtId);
                for(int i=0;i<7;i++){
                    var d=Quaternion.AngleAxis(roll()*360,U)*R;
                    V root=centre+d*roll()*1.6f-U*.12f;
                    Part(root,root+d*.28f+U*(.34f+roll()*.56f),.13f+roll()*.1f,i%3==0?"395145":Moss,8);
                    if(i==1||i==4){
                        var bud=root+U*(.48f+roll()*.44f)+d*.11f;
                        Part(root,bud,.042f,Bark,6);
                        Part(bud-U*.061f,bud+U*.111f,.18f,j%2==0?Bone:"D48A40",3);
                    }
                }
            }
            BindBrush(parent);
        }
        void BindBrush(Transform parent){
            foreach(var pair in strokes){
                if(pair.Value.Count==0)continue;
                var tr=Group("Ink woodland",O,parent);tr.gameObject.layer=CopseLayer;
                var mesh=new Mesh{name="Copse"};
                if(pair.Value.Count>320)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.CombineMeshes(pair.Value.ToArray());
                tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var ink=Paint(pair.Key);
                var renderer=tr.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=ink;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                pair.Value.Clear();
            }
        }
        void ClearCopse(MeshFilter tile){
            foreach(Transform child in tile.transform){
                if(child.TryGetComponent<Supply>(out var herb)&&herb.kind>=3)meadows.Remove(herb.key);
                child.gameObject.SetActive(false);
                var mf=child.GetComponent<MeshFilter>();
                if(mf&&mf.sharedMesh&&mf.sharedMesh.name=="Copse")Destroy(mf.sharedMesh);
                Destroy(child.gameObject);
            }
        }
    }
}
