using Liminal.Depths;
using System;
using System.Collections.Generic;

public static class VaultCheck
{
    static bool Solve(VaultPlan map)
    {
        int matches=0;
        for(int i=1;i<=3;i++)for(int j=1;j<=3;j++)for(int k=1;k<=3;k++){
            if(i==j||j==k||k==i||!map.Fits(new[]{i,j,k}))continue;
            int code=0;
            for(int d=0;d<3;d++)for(int n=1;n<new[]{i,j,k}[d];n++)code=VaultPlan.Turn(code,d);
            if(!map.Accepts(code))return false;
            matches++;
        }
        if(matches!=1)return false;
        var seen=new HashSet<(Room,int)>();
        var paths=new Queue<(Room,int)>();
        paths.Enqueue((Room.Lift,0));
        bool secret=false,reward=false;
        while(paths.Count>0){
            var (room,flags)=paths.Dequeue();
            if(!seen.Add((room,flags)))continue;
            if(room==Room.Witness)flags|=1;
            if(room==Room.Ledger)flags|=2;
            if(room==Room.Scales&&(flags&3)==3)flags|=4;
            if(room==Room.Warden)flags|=8;
            if(room==Room.Cache)secret=true;
            if(room==Room.Reliquary){
                if(flags!=15)return false;
                reward=true;
            }
            foreach(var e in map.edges){
                int dx=Math.Abs(map.x[(int)e.a]-map.x[(int)e.b]);
                int dz=Math.Abs(map.z[(int)e.a]-map.z[(int)e.b]);
                if(dx+dz!=1)return false;
                if((flags&e.keys)!=e.keys)continue;
                if(e.a==room)paths.Enqueue((e.b,flags));
                if(e.b==room)paths.Enqueue((e.a,flags));
            }
        }
        return secret&&reward;
    }
    public static void Run(){
        var spots=new HashSet<(int,int)>();
        for(int seed=1;seed<=10000;seed++){
            var puzzle=new DriftPlan(seed,seed%16);
            var replay=new DriftPlan(seed,seed%16);
            if(puzzle.east!=replay.east||puzzle.north!=replay.north||puzzle.clue!=replay.clue)throw new Exception("Seed replay");
            spots.Add((puzzle.east,puzzle.north));
            int solutions=0;
            for(int i=0;i<3;i++)for(int j=0;j<3;j++)for(int k=0;k<3;k++){
                bool fits=puzzle.Fits(new[]{i,j,k});
                int step=puzzle.Step(puzzle.Step(puzzle.Step(0,i),j),k);
                if(fits!=(step==3))throw new Exception("Clues disagree with gameplay");
                if(fits)solutions++;
            }
            if(solutions!=1)throw new Exception("Ambiguous bell sequence");
        }
        if(spots.Count<60)throw new Exception("Insufficient location variation");
        Console.WriteLine("10000 belfry seeds, one solution each, "+spots.Count+" local sites");
        string[] names={"A","B","C"};
        for(int j=0;j<10000;j++)if(!Solve(new VaultPlan(j,j%16,names)))throw new Exception("Unsolvable "+j);
        Console.WriteLine("10000 dungeon seeds solved (graph and unique deduction)");
    }
}
