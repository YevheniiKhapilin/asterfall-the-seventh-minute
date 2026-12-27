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
        readonly Dictionary<string,List<CombineInstance>> strokes=new Dictionary<string,List<CombineInstance>>();
        void Copse(MeshFilter tile,Vector2Int key,NativeArray<float3> places)
        {
            var rng=new System.Random(unchecked(game.seed^key.x*73856093^key.y*19349663));
            V basePoint=tile.transform.position;
            void Part(V a,V b,float width,string pigment,int model){
                if(!strokes.TryGetValue(pigment,out var brush))strokes[pigment]=brush=new List<CombineInstance>();
                V line=b-a;
                brush.Add(new CombineInstance{mesh=Cut(model),transform=Matrix4x4.TRS((a+b)*.5f,Quaternion.FromToRotation(U,line),new V(width,line.magnitude,width))});
            }
            float sample()=> (float)rng.NextDouble();
            for(int j=0;j<48;j++){
                V a=new V(sample()*48,0,sample()*48),p=basePoint+a;
                float y=Surface.Height(new float2(p.x,p.z),places,game.seed);
                if(y< -5.05f||p.sqrMagnitude<23*23)continue;
                int site=Area(p);
                if(site>=0&&(Centre(site)-p).sqrMagnitude<37*37)continue;
                a.y=y-.31f;
                bool cut=false;
                foreach(var e in game.earth){
                    if((basePoint+a-new V(e.x,e.y,e.z)).sqrMagnitude<25){cut=true;break;}
                }
                if(cut)continue;
                if(j<7&&y> -3.4f){
                    float size=.53f+sample()*1.23f;
                    V lean=R*(sample()-.5f)*size;
                    V tip=a+lean+U*4*size;
                    var trunk=Group("Pine",a+U*2*size,tile.transform);
                    var col=trunk.gameObject.AddComponent<CapsuleCollider>();col.radius=.235f*size;col.height=4*size;
                    Part(a,tip,.55f*size,Bark,2);
                    for(int i=0;i<4;i++){
                        V dir=Quaternion.AngleAxis(j*33+i*145,U)*F;
                        V start=V.Lerp(a,tip,.22f+i*.17f);
                        V fork=start+(dir*(1.4f-.13f*i)+U*.52f)*size;
                        Part(start,fork,.16f*size,Bark,2);
                        Part(fork,fork+(.74f*U+dir*.1f)*size,.08f*size,Bark,2);
                    }
                    if(j%3!=0)for(int i=0;i<3;i++){
                        V pt=tip-U*(2-i*.93f)*size;
                        Part(pt,pt+(U*2.35f+lean*.42f)*size,(2.3f-.44f*i)*size,i==1?Moss:Thatch,3);
                    }
                }else if(j%5==0){
                    Part(a-U*.41f,a+U*(sample()*1.6f+.35f)+R*.32f,1.1f+sample(),Rock,4);
                }else for(int i=-1;i<=1;i++)
                    Part(a,a+U*(.56f+sample()*.66f)+R*(i*.34f),.14f,i==0?Bark:Moss,0);
            }
            foreach(var pair in strokes){
                if(pair.Value.Count==0)continue;
                var tr=Group("Ink woodland",O,tile.transform);
                var mesh=new Mesh{name="Copse"};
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
                var mf=child.GetComponent<MeshFilter>();
                if(mf&&mf.sharedMesh&&mf.sharedMesh.name=="Copse")Destroy(mf.sharedMesh);
                Destroy(child.gameObject);
            }
        }
    }
}
