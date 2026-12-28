using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Archipelago
{
    // One dual vertex per sign-changing cell. Overlap the last row of cells so adjacent
    // chunks agree on seam vertices. Only the chunk owning a grid edge emits its quad.
    [BurstCompile]
    public struct Surface : IJob
    {
        public const int Span=48, N=24, H=19, D=N+2, Cells=D*D*H;
        public float2 origin;
        public int seed;
        [ReadOnly] public NativeArray<float3> places;
        [ReadOnly] public NativeArray<float4> edits;
        public NativeArray<float> field;
        public NativeArray<int> map;
        public NativeList<float3> vertices;
        public NativeList<int> indices;
        static int At(int x,int y,int z)=>x+D*(z+D*y);
        static float3 Local(int x,int y,int z)=>new float3(2*x-1,2*y-23,2*z-1);
        public static float Height(float2 p,NativeArray<float3> sites,int seed){
            float d=100000;
            float radius=0;
            for(int j=0;j<sites.Length;j++){
                float2 delta=p-sites[j].xz;
                float r=math.lengthsq(delta);
                if(r<d){d=r;radius=sites[j].y;}
            }
            d=math.sqrt(d);
            float2 q=p+new float2(seed%6123,seed%2189);
            float rolling=noise.snoise(q*.011f)*7+noise.snoise(q*.033f)*2.1f+noise.snoise(q*.15f)*.41f;
            float shape=math.smoothstep(radius,radius+42,d);
            float h=math.lerp(-.04f,math.max(-12,rolling-3.1f),shape);
            // The old post road bends around a tidal channel between the two quays.
            if(p.y>23 && p.y<335 && d>radius){
                float x=math.max(0,p.y-168)*37/164;
                float shore=math.smoothstep(radius,radius+14,d);
                float river=1-math.smoothstep(7,15,math.abs(p.x-x-12));
                float road=1-math.smoothstep(3,14,math.abs(p.x-x+9));
                h=math.lerp(h,-8,river*shore);
                h=math.lerp(h,-.04f,road*shore);
            }
            if(p.y<0&&p.y> -138)
                h=math.lerp(math.min(h,-.04f),h,math.smoothstep(7,15,math.abs(p.x)));
            return h;
        }
        void Edge(int at,int step,float3 along,ref float3 sum,ref int count){
            float a=field[at],b=field[at+step];
            if((a<0)==(b<0))return;
            sum+=Local(at%D,at/(D*D),(at/D)%D)+along*(a/(a-b));count++;
        }
        void Quad(int k,int a,int b,bool flip){
            int v=map[k],x=map[k-a],y=map[k-b],z=map[k-a-b];
            if(v<0||x<0||y<0||z<0)return;
            if(flip){int tmp=x;x=y;y=tmp;}
            indices.Add(v);indices.Add(x);indices.Add(z);
            indices.Add(v);indices.Add(z);indices.Add(y);
        }
        public void Execute(){
            const int X=1,Y=D*D,Z=D;
            for(int z=0;z<D;z++)for(int x=0;x<D;x++){
                float2 p=Local(x,0,z).xz+origin;
                float surface=Height(p,places,seed);
                for(int y=0;y<H;y++){
                    int k=At(x,y,z);
                    float3 v=new float3(p.x,2*y-23,p.y);
                    float f=v.y-surface;
                    for(int j=0;j<edits.Length;j++){
                        float4 op=edits[j];
                        float sphere=math.distance(v,op.xyz)-math.abs(op.w);
                        f=op.w>0?math.max(f,-sphere):math.min(f,sphere);
                    }
                    field[k]=v.y<=-20?-1:f;map[k]=-1;
                }
            }
            for(int z=0;z<D-1;z++)for(int x=0;x<D-1;x++)for(int y=0;y<H-1;y++){
                int k=At(x,y,z);bool solid=field[k]<0;
                if((field[k+X]<0)==solid&&(field[k+Y]<0)==solid&&(field[k+Z]<0)==solid&&
                   (field[k+X+Y]<0)==solid&&(field[k+X+Z]<0)==solid&&(field[k+Y+Z]<0)==solid&&(field[k+X+Y+Z]<0)==solid)continue;
                int count=0;float3 sum=0;
                for(int i=0;i<4;i++){
                    int a=i&1,b=i>>1;
                    Edge(k+a*Z+b*Y,X,new float3(2,0,0),ref sum,ref count);
                    Edge(k+a*X+b*Z,Y,new float3(0,2,0),ref sum,ref count);
                    Edge(k+a*Y+b*X,Z,new float3(0,0,2),ref sum,ref count);
                }
                if(count==0)continue;
                map[k]=vertices.Length;vertices.Add(sum/count);
                if(x==0||z==0||y==0)continue;
                if((field[k+X]<0)!=solid)Quad(k,Y,Z,!solid);
                if((field[k+Y]<0)!=solid)Quad(k,Z,X,!solid);
                if((field[k+Z]<0)!=solid)Quad(k,X,Y,!solid);
            }
        }
    }
}
