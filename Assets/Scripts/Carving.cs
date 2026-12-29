using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        // Flat-shaded lathed profiles. Sharp normals preserve the chisel marks in silhouettes.
        readonly Dictionary<int,Mesh> profiles=new Dictionary<int,Mesh>();
        Mesh Cut(int model)
        {
            if(profiles.TryGetValue(model,out Mesh cached))return cached;
            int n=model==3||model==9?5:model==6||model==7?12:model==8?4:8;
            float[] rings;
            switch(model){
                case 0:rings=new[]{0f,-.5f,.5f,-.05f,.28f,.22f,0f,.5f};break;
                case 1:rings=new[]{0f,-.5f,.47f,-.46f,.5f,-.35f,.48f,.25f,.31f,.43f,0f,.52f};break;
                case 2:rings=new[]{0f,-.5f,.5f,-.39f,.26f,.4f,0f,.5f};break;
                case 3:rings=new[]{0f,-.5f,.44f,-.12f,.53f,.12f,.31f,.39f,0f,.5f};break;
                case 4:rings=new[]{0f,-.5f,.19f,-.34f,.45f,.25f,.5f,.48f,0f,.5f};break;
                case 5:rings=new[]{0f,-.5f,.5f,-.5f,.4f,-.37f,.32f,.3f,.5f,.46f,.5f,.5f,0f,.5f};break;
                case 7:rings=new[]{0f,-.2f,.5f,-.18f,.39f,.01f,.23f,.27f,0f,.5f};break;
                case 8:rings=new[]{0f,-.5f,.5f,-.06f,0f,.5f};break;
                default:rings=new[]{0f,-.5f,.5f,-.5f,.5f,.5f,0f,.5f};break;
            }
            List<V> verts=new List<V>();List<int> tris=new List<int>();
            V P(int j,int k){
                float a=j*Mathf.PI*2/n;
                float r=rings[k]*((model==3||model==4)?1+.17f*Mathf.Cos(a*3+model):1);
                float y=rings[k+1];
                if(model==7&&k==2){y-=j%2==0?.23f:0;r*=j%2==0?1.05f:.69f;}
                return new V(Mathf.Sin(a)*r,y,Mathf.Cos(a)*r);
            }
            void Tri(V a,V b,V c){
                int v=verts.Count;verts.Add(a);verts.Add(b);verts.Add(c);
                tris.Add(v);tris.Add(v+1);tris.Add(v+2);
            }
            for(int j=0;j<n;j++)for(int k=0;k<rings.Length-2;k+=2){
                V a=P(j,k),b=P(j+1,k),c=P(j+1,k+2),d=P(j,k+2);
                if(rings[k]>0)Tri(a,b,c);
                if(rings[k+2]>0)Tri(a,c,d);
            }
            var m=new Mesh{name="Carving "+model};m.SetVertices(verts);m.SetTriangles(tris,0);
            m.RecalculateNormals();m.RecalculateBounds();profiles[model]=m;return m;
        }
        Transform Carve(Transform t,V p,V s,string color,int model,bool glow=false){
            var v=Shape(t,p,s,color,PrimitiveType.Cube,false,glow);
            v.GetComponent<MeshFilter>().sharedMesh=Cut(model);return v;
        }
        void Crown(V p,float size)
        {
            var a=Group("Belfry",p);
            a.localScale=V.one*size;
            Carve(a,U*.55f,new V(2.15f,1.1f,2.15f),Ink,5);
            Carve(a,U*1.04f,new V(2.3f,.17f,2.3f),Gold,6);
            Carve(a,U*2.35f,new V(2.65f,2.68f,2.65f),"315067",0);
            Carve(a,U*3.59f,new V(.36f,1.83f,.36f),Gold,0);
            for(int i=0;i<6;i++){
                var dir=Quaternion.Euler(0,60*i,0);
                Carve(a,dir*F*.85f+U*.52f,new V(.27f,.76f,.27f),hue,2,true);
            }
        }
        void Decorate(V p,int wing)
        {
            int theme=region%8;
            var t=Group("Relics",p);float s=wing<0?-1:1;
            t.localScale=V.one*1.2f;
            switch(theme){
                case 0:
                    Carve(t,U*3,new V(.24f,6,.24f),"704544",6);
                    for(int i=0;i<9;i++)Shape(t,U*(5-i*.36f)+R*(1-i*.09f)+F*Mathf.Sin(i*.38f)*.38f,new V(2-i*.18f,.39f,.12f),i==3?Gold:"C56237");
                    break;
                case 1:case 5:
                    for(int i=0;i<6;i++)Carve(t,U*1.3f+F*(i*.5f-1.5f),new V(.8f,3.8f+Mathf.Sin(i),.83f),i%2==0?hue:Rock,0).Rotate(i*9,0,20-i*6);
                    break;
                case 2:case 6:
                    for(int i=0;i<5;i++){
                        var q=Carve(t,U*(1+.25f*i)+F*i*.5f,new V(.34f,2+i*.5f,.34f),i%2==1?Gold:hue,5);q.Rotate(0,0,s*7);
                    }
                    break;
                default:
                    Hoop(t,U*3,2.45f,hue);Hoop(t,U*3,2.1f,Gold);Gem(t,U*3,1.1f,Light);
                    break;
            }
        }
        void Compass(V p,float r)
        {
            Transform a=Group("Meridian",p+U*.026f);a.Rotate(90,0,0);
            Hoop(a,O,r,"A78C5F",36);
            for(int j=0;j<12;j++){
                var d=Quaternion.Euler(0,0,j*30);
                Carve(a,d*U*(r*.79f),new V(.24f,j%3==0?r*.43f:.47f,.055f),j%3==0?Gold:Light,0).localRotation=d;
            }
        }
    }
}
