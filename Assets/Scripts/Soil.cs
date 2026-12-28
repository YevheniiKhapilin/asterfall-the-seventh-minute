using UnityEngine;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Jobs;
using System.Collections.Generic;
using Archipelago;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        readonly Dictionary<Vector2Int,MeshFilter> chunks=new Dictionary<Vector2Int,MeshFilter>();
        readonly List<Vector2Int> stale=new List<Vector2Int>();
        readonly List<Vector2Int> requested=new List<Vector2Int>();
        static readonly V[] sitesByChapter={
            new V(0,0,168),new V(142,0,105),new V(195,0,-31),new V(112,0,-155),
            new V(-24,0,-185),new V(-165,0,-132),new V(-176,0,15),new V(-124,0,146),
            new V(37,0,332),new V(245,0,253),new V(362,0,27),new V(302,0,-226),
            new V(48,0,-348),new V(-234,0,-290),new V(-358,0,-62),new V(-297,0,212)
        };
        static readonly V Dais=new V(0,10,-112);
        static V Centre(int id)=>id==-2||id==-4?Dais:id<0?V.zero:sitesByChapter[id];
        Transform sea;
        Material water;
        float tide=>-4.9f+Mathf.Sin(clock*.021f)*.61f;
        Vector2Int Tile(V v)=>new Vector2Int(Mathf.FloorToInt(v.x/Surface.Span),Mathf.FloorToInt(v.z/Surface.Span));
        void ClearGround(){
            foreach(var m in chunks.Values)if(m&&m.sharedMesh){ClearCopse(m);Destroy(m.sharedMesh);}
            chunks.Clear();requested.Clear();sea=null;
        }
        void Water(){
            if(!water)water=new Material(Resources.Load<Shader>("Sea"));
            sea=Shape(stage,U*tide,new V(6800,.02f,6800),Bark);
            sea.GetComponent<MeshRenderer>().sharedMaterial=water;
        }
        void LandTile(Vector2Int key)
        {
            V p=new V(key.x*Surface.Span,0,key.y*Surface.Span);
            if(!chunks.TryGetValue(key,out var filter)){
                var tr=Group("Landscape",p);
                filter=tr.gameObject.AddComponent<MeshFilter>();
                tr.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint("AC9D67");
                tr.gameObject.AddComponent<MeshCollider>();
                filter.sharedMesh=new Mesh{name="Earth"};
                chunks[key]=filter;
            }
            using var siteBuffer=new NativeArray<float3>(game.age>=0?17:9,Allocator.TempJob);
            var sites=siteBuffer;
            sites[0]=new float3(0,22,0);
            for(int i=1;i<sites.Length;i++){
                V a=Centre(i-1);sites[i]=new float3(a.x,39+i%3*3,a.z);
            }
            using var ops=new NativeList<float4>(Allocator.TempJob);
            game.earth ??=new List<EarthEdit>();
            foreach(var op in game.earth){
                if(op.x<p.x-9||op.x>p.x+57||op.z<p.z-9||op.z>p.z+57)continue;
                ops.Add(new float4(op.x,op.y,op.z,op.radius));
            }
            using var values=new NativeArray<float>(Surface.Cells,Allocator.TempJob);
            using var cells=new NativeArray<int>(Surface.Cells,Allocator.TempJob);
            using var verts=new NativeList<float3>(1024,Allocator.TempJob);
            using var ids=new NativeList<int>(5000,Allocator.TempJob);
            new Surface{origin=new float2(p.x,p.z),seed=game.seed,places=sites,edits=ops.AsArray(),field=values,map=cells,vertices=verts,indices=ids}.Schedule().Complete();
            var mesh=filter.sharedMesh;var col=filter.GetComponent<MeshCollider>();
            col.sharedMesh=null;
            mesh.Clear();
            mesh.SetVertices(verts.AsArray());
            mesh.SetIndices(ids.AsArray(),MeshTopology.Triangles,0,true);
            mesh.RecalculateNormals();
            col.sharedMesh=mesh;
            ClearCopse(filter);
            Copse(filter,key,sites);
        }
        void StreamGround(bool instant=false)
        {
            if(sea)sea.position=U*tide;
            requested.Clear();
            void Ring(V pos,int n){
                Vector2Int key=Tile(pos);
                for(int x=-n;x<=n;x++)for(int z=-n;z<=n;z++){
                    if(Mathf.Max(Mathf.Abs(x),Mathf.Abs(z))!=n)continue;
                    var xy=key+new Vector2Int(x,z);
                    if(!chunks.ContainsKey(xy))requested.Add(xy);
                    if(instant&&n<=1&&!chunks.ContainsKey(xy))LandTile(xy);
                }
            }
            for(int n=0;n<=3;n++){
                if(me==null)Ring(Centre(region),n);
                else if(guest)Ring(me.pos,n);
                else foreach(var b in party.Values)Ring(b.pos,n);
            }
            if(!instant&&requested.Count>0)LandTile(requested[0]);
            stale.Clear();
            foreach(var item in chunks){
                bool keep=false;
                foreach(var b in party.Values){
                    if(guest&&b!=me)continue;
                    var delta=Tile(b.pos)-item.Key;
                    if(Mathf.Abs(delta.x)<=4&&Mathf.Abs(delta.y)<=4){keep=true;break;}
                }
                if(!keep&&party.Count>0)stale.Add(item.Key);
            }
            foreach(var k in stale){var m=chunks[k];ClearCopse(m);Destroy(m.sharedMesh);Destroy(m.gameObject);chunks.Remove(k);}
        }
        void Recut(EarthEdit edit)
        {
            var c=Tile(new V(edit.x,edit.y,edit.z));
            for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++){
                var k=c+new Vector2Int(x,y);
                if(chunks.ContainsKey(k)&&Mathf.Abs(edit.x-(k.x+.5f)*48)<33&&Mathf.Abs(edit.z-(k.y+.5f)*48)<33)LandTile(k);
            }
        }
        void Dig(Body b,bool add)
        {
            if(b.wait>0||!Aim(b,13,out var hit,.09f)||hit.collider.name!="Landscape")return;
            var p=hit.point+hit.normal*(add?1.1f:-1.1f);
            if(Mathf.Abs(p.x)<22&&p.z<0&&p.z> -129 || Area(p)>=0&&(Centre(Area(p))-p).sqrMagnitude<39*39 || p.sqrMagnitude<22*22 || p.y< -16||p.y>8||points.Exists(m=>(m.pos-p).sqrMagnitude<35)||add&&System.Linq.Enumerable.Any(party.Values,t=>(t.pos-p).sqrMagnitude<20)){
                Flash("Keep anchors, structures and travellers clear");return;
            }
            foreach(var c in game.structures)if((p-new V(c.x,c.y,c.z)).sqrMagnitude<36){Flash("Keep the ground under camp intact");return;}
            var who=Stats(b);who.Discover();
            if(add&&who.soil<1){Flash("Dig soil first");return;}
            var edit=new EarthEdit{x=p.x,y=p.y,z=p.z,radius=add?-3.2f:3.2f};
            game.earth.Add(edit);Recut(edit);who.soil+=add?-1:1;
            if(!add&&p.y< -9)who.ore++;
            b.wait=.38f;Spark(hit.point,Gold,9);Flash(add?"Embankment raised":p.y< -9?"Ore seam":"Soil recovered");Save();
        }
    }
}
