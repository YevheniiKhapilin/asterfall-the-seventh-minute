using System;
using System.Collections.Generic;

namespace Liminal.Depths
{
    public enum Room { Lift, Scales, Witness, Ledger, Warden, Reliquary, Cache }
    public readonly struct Passage
    {
        public readonly Room a,b;
        public readonly int keys;
        public Passage(Room from,Room to,int required=0){a=from;b=to;keys=required;}
    }

    // Digits 1..3 represent the counterweights carried by three ships.
    // The puzzle and layout share the same private seed, independent of render order.
    public sealed class VaultPlan
    {
        public readonly Passage[] edges;
        public readonly int[] weight={1,2,3};
        public readonly int[] x={0,0,-1,1,0,0,-1},z={-1,0,0,0,1,2,1};
        public readonly int low,mid,high,style;
        public readonly string left,right;
        public readonly string[] marks;
        public VaultPlan(int seed,int site,string[] labels)
        {
            marks=labels;
            uint n=unchecked((uint)seed+0x9e3779b9u*(uint)(site+1));
            int Next(int limit){n=unchecked(n*1664525u+1013904223u);return (int)((n>>8)%(uint)limit);}
            for(int j=2;j>0;j--){
                int k=Next(j+1);
                int t=weight[j];weight[j]=weight[k];weight[k]=t;
            }
            low=Array.IndexOf(weight,1);mid=Array.IndexOf(weight,2);high=Array.IndexOf(weight,3);
            style=Next(3);
            if(style==0){
                left=marks[low]+" weighed less than "+marks[mid]+".";
                right=marks[high]+" outweighed "+marks[mid]+".";
            }else if(style==1){
                left=marks[low]+" and "+marks[mid]+" together weighed three.";
                right=marks[low]+" carried one less than "+marks[mid]+".";
            }else{
                left=marks[low]+" was two units lighter than "+marks[high]+".";
                right=marks[mid]+" carried the mean of the other cargoes.";
            }
            x[6]=Next(2)==0?-1:1;
            if(Next(2)==1){x[2]=1;x[3]=-1;}
            Room flank=x[2]==x[6]?Room.Witness:Room.Ledger;
            edges=new[]{new Passage(Room.Lift,Room.Scales),new Passage(Room.Scales,Room.Witness),
                new Passage(Room.Scales,Room.Ledger),new Passage(flank,Room.Cache,3),
                new Passage(Room.Scales,Room.Warden,7),new Passage(Room.Warden,Room.Reliquary,15)};
        }
        public static int Dial(int code,int i)=>1+((code>>(i*2))&3);
        public static int Turn(int code,int i)=>(code&~(3<<(2*i)))|((Dial(code,i)%3)<<(2*i));
        public bool Accepts(int code){
            for(int i=0;i<3;i++)if(Dial(code,i)!=weight[i])return false;
            return true;
        }
        public bool Fits(int[] v){
            if(style==0)return v[low]<v[mid]&&v[high]>v[mid];
            if(style==1)return v[low]+v[mid]==3&&v[low]+1==v[mid];
            return v[low]+2==v[high]&&2*v[mid]==v[low]+v[high];
        }
    }
}
