using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        // Ring centres and pivots use the actor's neutral frame, even when a coat
        // changes halfway through a swing. Each vertex follows at most two joints.
        readonly struct Ring
        {
            public readonly V centre;
            public readonly float width,depth,blend;
            public Ring(V p,float w,float d,float mix=0){centre=p;width=w;depth=d;blend=mix;}
        }
        internal enum Wash { Linen, Leather, Brass, Skin, Hair, Wax, Fur, Light }
        sealed class CastMesh
        {
            public readonly SkinnedMeshRenderer skin;
            static readonly Dictionary<int,Mesh> costumes=new Dictionary<int,Mesh>();
            static Material ink;
            readonly List<Transform> joints=new List<Transform>();
            readonly List<Matrix4x4> rest=new List<Matrix4x4>();
            readonly List<V> points=new List<V>();
            readonly List<int> indices=new List<int>();
            readonly List<Vector2> uv=new List<Vector2>();
            readonly List<Color32> colors=new List<Color32>();
            readonly List<BoneWeight> weights=new List<BoneWeight>();
            readonly List<(int a,int b)> seam=new List<(int,int)>();
            int key;
            public CastMesh(Transform root){
                skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
                if(!ink)ink=new Material(Resources.Load<Shader>("Pigment")){name="Wayfarer inks"};
                skin.sharedMaterial=ink;skin.rootBone=root;skin.quality=SkinQuality.Bone2;
                Joint(root,O);
            }
            public int Joint(Transform t,V pivot){
                joints.Add(t);rest.Add(Matrix4x4.Translate(-pivot));return joints.Count-1;
            }
            public bool Begin(int style){
                key=style;
                if(!costumes.TryGetValue(key,out var mesh)||!mesh)return true;
                Apply(mesh);return false;
            }
            void Apply(Mesh mesh){
                skin.sharedMesh=mesh;
                skin.bones=joints.ToArray();
                skin.localBounds=new Bounds(O,new V(4.5f,3.8f,4.7f));
            }
            public void Finish(){
                var mesh=new Mesh{name="CastMesh "+key};
                mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);
                mesh.boneWeights=weights.ToArray();mesh.bindposes=rest.ToArray();
                mesh.RecalculateNormals();
                var normals=mesh.normals;
                foreach(var (a,b) in seam)normals[a]=normals[b]=(normals[a]+normals[b]).normalized;
                mesh.normals=normals;
                costumes[key]=mesh;Apply(mesh);
                points.Clear();colors.Clear();uv.Clear();indices.Clear();weights.Clear();seam.Clear();
            }
            void Vertex(int bone,int next,float mix,V p,int rgb,Wash wash,float x,float y){
                points.Add(p);
                colors.Add(new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,(byte)wash));
                uv.Add(new Vector2(x,y));
                weights.Add(new BoneWeight{boneIndex0=bone,weight0=1-mix,boneIndex1=next,weight1=mix});
            }
            void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
            public void Form(int bone,int rgb,Wash wash,int count,params Ring[] rings){
                Loft(bone,bone,rgb,wash,count,R,F,rings);
            }
            public void Loft(int bone,int next,int rgb,Wash wash,int count,V right,V front,params Ring[] rings){
                int first=points.Count;
                for(int i=0;i<rings.Length;i++){
                    var row=rings[i];
                    int start=points.Count;
                    for(int j=0;j<=count;j++){
                        float f=(float)j/count,a=(f-.5f)*Mathf.PI*2;
                        var p=row.centre+right*(row.width*Mathf.Sin(a))+front*(row.depth*Mathf.Cos(a));
                        Vertex(bone,next,row.blend,p,rgb,wash,f,(float)i/(rings.Length-1));
                        if(i==0||j==0)continue;
                        int k=start+j-1;
                        Tri(k-count-1,k-count,k);Tri(k,k-count,k+1);
                    }
                    seam.Add((start,start+count));
                }
                int last=points.Count-count-1;
                for(int j=1;j<count-1;j++){
                    Tri(first,first+j+1,first+j);
                    Tri(last,last+j,last+j+1);
                }
            }
            public void Stroke(int bone,int rgb,Wash wash,V a,V b,float w,float end,int n=7){
                var axis=(b-a).normalized;
                var side=V.Cross(axis,Mathf.Abs(axis.z)>.94f?U:F).normalized;
                Loft(bone,bone,rgb,wash,n,side,V.Cross(side,axis),
                    new Ring(a,w,w),new Ring(b,end,end));
            }
            public void Oval(int bone,int rgb,Wash wash,V p,float x,float y,float z,int n=10){
                Form(bone,rgb,wash,n,new Ring(p-U*y,x*.2f,z*.2f),
                    new Ring(p-U*(y*.69f),x*.77f,z*.77f),new Ring(p,x,z),
                    new Ring(p+U*(y*.69f),x*.77f,z*.77f),new Ring(p+U*y,x*.2f,z*.2f));
            }
            // A sheet with an opaque painted face on each side.
            public void Sheet(int bone,int rgb,Wash wash,V[] inner,V[] outer){
                for(int face=0;face<2;face++){
                    int k=points.Count;
                    for(int i=0;i<inner.Length;i++){
                        float t=(float)i/(inner.Length-1);
                        Vertex(bone,bone,0,face==0?inner[i]:outer[i],rgb,wash,t,face);
                        Vertex(bone,bone,0,face==0?outer[i]:inner[i],rgb,wash,t,1-face);
                        if(i>0){Tri(k-2,k-1,k);Tri(k,k-1,k+1);}
                        k+=2;
                    }
                }
            }
        }
    }
}
