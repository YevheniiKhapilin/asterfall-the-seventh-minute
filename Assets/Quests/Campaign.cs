using System;
using System.Collections.Generic;
using System.Linq;

namespace Liminal
{
    [Serializable] public class Chronicle
    {
        public Tale[] tales;
        public Age[] ages;
    }
    [Serializable] public class Tale
    {
        public string place, npc, title, hunt, record, plea, proof, thanks, betrayed, secret, buff, history, wind, color;
        public int[] sequence; public string[] echo;
    }
    [Serializable] public class Age
    {
        public string name, condition, intro, color;
        public Fate[] fates;
    }
    [Serializable] public class Fate
    {
        public string name, order, story, effect, price;
    }

    [Serializable] public class Chapter
    {
        public bool spoken, dead, anchor, hunted, chest, read;
        public int bells; public bool windCache;
        public int tuned,evidence,dials,seat,house,lot;
        public bool lit;
        public bool balanced,warden,relic,cache;
        public int resolution; // 0 unresolved, 1 delivered, 2 sold
        public string killer, decisionBy;
    }

    [Serializable] public class Traveller
    {
        public string id;
        public bool placed;
        public float x,y,z,spinUntil;
        public int cargo;
        public int fruit,wood,relics,caches,weapons,weapon,windLoot;
        public const int Timber=1,Fruit=2,Ore=4,Soil=8;
        public int discoveries;
        public int Known=>discoveries|(wood>0||weapons!=0||windLoot!=0?Timber:0)|(fruit>0?Fruit:0)
            |(ore>0||weapons!=0||ranks>0||caches!=0||windLoot!=0||hunts!=0||sold!=0||coffers!=0?Ore:0)|(soil>0?Soil:0);
        public bool Knows(int resources)=>(Known&resources)==resources;
        public void Discover()=>discoveries=Known;
        public float water=100,food=100,heat=100,stamina=100;
        public int soil, ore, ranks, coffers, blessings, hunts, sold;
        public bool Has(int index) => (blessings & (1 << index)) != 0;
        public int Count(int bits)
        {
            int n=0;
            for(;bits>0;bits>>=1) n+=bits&1;
            return n;
        }
        public int Bonus(int kind) => (Has(kind)?1:0)+(Has(kind+8)?1:0);
        public int Life => 100 + Bonus(0)*25 + ranks*4;
        public float Power => 1 + ranks*.08f + Count(coffers)*.035f;
        public int Cost => 3+ranks;
        public bool Forge()
        {
            if(ore < Cost || ranks>=10) return false;
            Discover();ore-=Cost; ranks++; return true;
        }
    }

    [Serializable] public class Structure
    {
        public string id;
        public float x,y,z,ready;
        public int turn,support;
    }

    [Serializable] public class EarthEdit
    {
        public float x, y, z, radius;
    }

    [Serializable] public class Campaign
    {
        public List<int> harvested=new List<int>();
        public List<Structure> structures=new List<Structure>();
        public float time,pulseUntil;
        public bool battle;
        public int lessons,practice,buildRevision;
        public int seed=71407;
        public List<EarthEdit> earth=new List<EarthEdit>();
        public int version=3, age=-1, ending=-1, mission=-1, seals;
        public int location=-1; // -1 archipelago, -2 guardian, -3 returned city, -4 final mission
        public Chapter[] chapters = Enumerable.Range(0,16).Select(_=>new Chapter()).ToArray();
        public Chapter[] firstAct;
        public List<Traveller> players = new List<Traveller>();
        public List<string> journal = new List<string>();
        public Traveller Player(string id)
        {
            var p=players.Find(t=>t.id==id);
            if(p==null){p=new Traveller{id=id};players.Add(p);}
            return p;
        }
        public void Note(string line)
        {
            journal.Add(line);
            if(journal.Count>36) journal.RemoveAt(0);
        }
        public int Anchors(int act) => chapters.Skip(8*act).Take(8).Count(c=>c.anchor);
        public int Forecast()
        {
            var first=chapters.Take(8);
            if(first.Count(c=>c.dead)>=3) return 0;
            if(first.Count(c=>c.resolution==2)>=2) return 1;
            if(first.Count(c=>c.resolution==1)>=3) return 2;
            if(first.Count(c=>c.hunted)>=2) return 3;
            return 4;
        }
        public bool CanEnter(int i) => i>=0 && i<16 && (i<8 || age>=0);
        public bool Wake()
        {
            if(age>=0 || Anchors(0)<4) return false;
            firstAct=chapters.Take(8).Select(c=>new Chapter{spoken=c.spoken,dead=c.dead,anchor=c.anchor,hunted=c.hunted,chest=c.chest,read=c.read,resolution=c.resolution,killer=c.killer,decisionBy=c.decisionBy}).ToArray();
            battle=false;age=Forecast(); location=-3; return true;
        }
        public bool Begin(int i)
        {
            if(age<0 || Anchors(1)<4 || mission!=-1 || ending!=-1 || i<0 || i>1) return false;
            mission=i; location=-4; return true;
        }
        public bool Seal(int i)
        {
            if(mission<0 || ending>=0 || location!=-4 || i<0 || i>2 || (seals&(1<<i))!=0) return false;
            seals|=1<<i;
            if(seals==7) ending=2*age+mission;
            return true;
        }
        public bool Change(int i,string action,string who)
        {
            if(!CanEnter(i)) return false;
            Chapter c=chapters[i];
            switch(action)
            {
                case "talk": if(c.dead||c.spoken) return false; c.spoken=true; break;
                case "anchor": if(c.anchor) return false; c.anchor=true; break;
                case "hunt": if(c.hunted) return false; c.hunted=true; break;
                case "read": if(c.read) return false; c.read=true; break;
                case "kill": if(c.dead) return false; c.dead=true; c.killer=who; break;
                case "give":
                case "sell":
                    if(!c.anchor || !c.spoken || c.dead || c.resolution!=0) return false;
                    c.resolution=action=="give"?1:2; c.decisionBy=who; break;
                case "open":
                    if(c.chest||c.resolution!=1) return false;
                    c.chest=true; break;
                default: return false;
            }
            foreach(var p in players) Reward(p,i);
            return true;
        }
        // A returning party member catches up on the same unique grants after a disconnect.
        public void Reward(Traveller p,int i)
        {
            Chapter c=chapters[i]; int flag=1<<i;
            if(c.windCache&&(p.windLoot&flag)==0){p.windLoot|=flag;p.ore+=4;p.wood+=6;}
            if(c.relic)p.relics|=flag;
            if(c.cache&&(p.caches&flag)==0){p.caches|=flag;p.ore+=4;}
            if(c.hunted && (p.hunts&flag)==0){p.hunts|=flag;p.ore+=3;}
            if(c.resolution==1) p.blessings|=flag;
            if(c.resolution==2 && (p.sold&flag)==0){p.sold|=flag;p.ore+=6;}
            if(c.chest && (p.coffers&flag)==0){p.coffers|=flag;p.ore+=2;}
            p.Discover();
        }
        public void Upgrade()
        {
            harvested ??=new List<int>();
            structures ??=new List<Structure>();
            if(version!=1&&version!=2)return;
            if(players!=null)foreach(var t in players)if(t!=null)t.water=t.food=t.heat=t.stamina=100;
            if(version==2){version=3;return;}
            if(seed==0)seed=71407;
            earth ??=new List<EarthEdit>();
            if(chapters!=null)foreach(var c in chapters)if(c!=null&&c.anchor)c.tuned=7;
            version=2;Upgrade();
        }
        static bool Stock(int n)=>n>=0&&n<=int.MaxValue-1024;
        static bool Meter(float x)=>x>=0&&x<=100;
        static bool ValidPack(Traveller t)=>t!=null&&!string.IsNullOrEmpty(t.id)
            && t.cargo>=0&&t.cargo<=3&&t.spinUntil>=0&&!float.IsInfinity(t.spinUntil)
            && t.weapon>=0&&t.weapon<6&&(t.weapon==0||(t.weapons&(1<<t.weapon))!=0)
            && t.discoveries>=0&&t.discoveries<=15 && Stock(t.ore)&&Stock(t.wood)&&Stock(t.soil)&&Stock(t.fruit)&&t.ranks>=0&&t.ranks<=10
            && Meter(t.food)&&Meter(t.water)&&Meter(t.stamina)&&Meter(t.heat);
        static bool ValidChapter(Chapter c)=>c!=null&&c.seat>=0&&c.seat<5&&c.resolution>=0&&c.resolution<=2
            && c.bells>=0&&c.bells<=3&&(!c.windCache||c.bells==3)
            && c.house>=0&&c.house<=3&&(c.house==0?c.lot==0:c.lot==1||c.lot==2)
            && (!c.lit||c.dead&&c.house>=2) && (c.house!=3||c.spoken)
            && c.tuned>=0&&c.tuned<=7&&c.evidence>=0&&c.evidence<=3&&c.dials>=0&&c.dials<64
            && Enumerable.Range(0,3).All(i=>((c.dials>>(i*2))&3)<3)
            && (!c.chest||c.resolution==1)&&(!c.balanced||c.evidence==3)&&(!c.warden||c.balanced)&&(!c.relic||c.warden);
        bool ValidBuilds(){
            if(structures==null||buildRevision<0)return false;
            for(int i=0;i<structures.Count;i++){
                var s=structures[i];
                if(s==null||!(Math.Abs(s.x)<=3010&&Math.Abs(s.z)<=3010&&Math.Abs(s.y)<=24&&s.ready>=0&&!float.IsInfinity(s.ready)))return false;
                if(s.turn<0||s.turn>3||s.support<0||s.support>i)return false;
                if(s.id=="fire"||s.id=="shelter"||s.id=="garden"||s.id=="plinth"){
                    if(s.support!=0)return false;
                    continue;
                }
                if(s.support==0)return false;
                var parent=structures[s.support-1];
                bool upper=s.id=="board"||s.id=="gable";
                if(upper){
                    if(parent.id!="partition"&&parent.id!="arch"&&!(s.id=="board"&&parent.id=="steps"))return false;
                }else if((s.id!="steps"&&s.id!="arch"&&s.id!="rail"&&s.id!="partition")||
                    (parent.id!="plinth"&&parent.id!="board"))return false;
                int turn=parent.turn;
                int dx=parent.id!="steps"?0:turn==1?4:turn==3?-4:0;
                int dz=parent.id!="steps"?0:turn==0?4:turn==2?-4:0;
                if(Math.Abs(s.x-parent.x-dx)>.002||Math.Abs(s.z-parent.z-dz)>.002||
                    Math.Abs(s.y-parent.y-(s.id=="board"?3:0))>.002)return false;
            }
            return true;
        }
        public bool Valid() => version==3 && pulseUntil>=0&&!float.IsInfinity(pulseUntil) && time>=0&&!float.IsInfinity(time)&&ValidBuilds() && harvested!=null && earth!=null && earth.All(e=>e!=null && Math.Abs(e.radius)<=4 && Math.Abs(e.x)<=3020 && Math.Abs(e.z)<=3020 && Math.Abs(e.y)<=20)
            && (age<0 || firstAct?.Length==8&&firstAct.All(ValidChapter))
            && (location!=-3||age>=0) && (location!=-4||age>=0&&mission>=0)
            && seals>=0&&seals<=7&&(mission>=0?age>=0:seals==0)&&(seals!=7||ending>=0)
            && mission>=-1&&mission<=1 && (location!=-2||age<0)
            && chapters?.Length==16 && chapters.All(ValidChapter)
            && players!=null && players.All(t=>ValidPack(t)&&(!t.placed||Math.Abs(t.x)<=3010&&Math.Abs(t.z)<=3010&&Math.Abs(t.y)<=256)) && journal!=null && age>=-1 && age<5 && ending>=-1 && ending<10
            && (ending<0 || (age>=0 && ending==2*age+mission && seals==7))
            && location>=-4 && location<16 && (location<0 || CanEnter(location));
    }
}
