using System;

namespace Liminal.Depths
{
    // Each station has three load-bearing surfaces. Rules are expressed as relations
    // so the solver can independently enumerate all six possible field journals.
    public sealed class DriftPlan
    {
        public readonly int east,north,sign,first,second,third,rule;
        public readonly int[] face={0,1,2};
        public static readonly string[] Names={"Copper","Ivory","Violet"};
        public readonly string clue;
        public DriftPlan(int seed,int site){
            uint n=unchecked((uint)seed*7351u+3266489917u*(uint)(site+1));
            int Roll(int m){n=unchecked(1664525u*n+1013904223u);return (int)((n>>11)%(uint)m);}
            sign=Roll(2)==1?1:-1;east=sign*(13+Roll(8));north=30+Roll(5);
            void Shuffle(int[] v){
                for(int last=2;last>0;last--){
                    int pick=Roll(last+1);int tmp=v[pick];v[pick]=v[last];v[last]=tmp;
                }
            }
            Shuffle(face);
            int[] order={0,1,2};Shuffle(order);
            first=order[0];second=order[1];third=order[2];rule=Roll(4);
            var a=Names[first];var b=Names[second];var c=Names[third];
            clue=rule switch{
                0=>b+" followed "+a+" immediately. "+c+" never rang first.",
                1=>a+" rang before "+c+". "+b+" rang between the two.",
                2=>c+" rang after "+b+". "+a+" and "+c+" never rang side by side.",
                _=>b+" rang just before "+c+". "+a+" never rang last."
            };
        }
        public bool Fits(int[] v){
            int a=Array.IndexOf(v,first),b=Array.IndexOf(v,second),c=Array.IndexOf(v,third);
            if(a<0||b<0||c<0||v.Length!=3)return false;
            return rule switch{
                0=>b-a==1&&c!=0,
                1=>a<c&&b==1,
                2=>c>b&&Math.Abs(a-c)!=1,
                _=>c-b==1&&a!=2
            };
        }
        public int Step(int progress,int tone){
            if(progress==3)return 3;
            return tone==(progress==0?first:progress==1?second:third)?progress+1:0;
        }
    }
}
