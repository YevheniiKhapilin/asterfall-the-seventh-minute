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

    public enum Harm { Cut, Crush, Pierce, Cold, Time, Hunger }
    public sealed class Mantle
    {
        public readonly string name;
        public readonly int armor,wood,ore,fruit,hunts,vaults,level;
        public readonly float cost;
        Mantle(string name,int armor,int wood,int ore,int fruit=0,int hunts=0,int vaults=0,int level=1,float cost=1){
            this.name=name;this.armor=armor;this.wood=wood;this.ore=ore;this.fruit=fruit;
            this.hunts=hunts;this.vaults=vaults;this.level=level;this.cost=cost;
        }
        public static readonly Mantle[] all={
            new Mantle("Travelling clothes",0,0,0),
            new Mantle("Windfall silk",6,3,0,fruit:2,cost:.85f),
            new Mantle("Ferryman’s brigandine",14,6,3,hunts:1),
            new Mantle("Keel of the drowned bell",24,5,8,vaults:2,level:4,cost:1.25f)
        };
        public int Charge(int amount)=>(int)Math.Round(amount*cost,MidpointRounding.AwayFromZero);
    }

    [Serializable] public class Traveller
    {
        public string id;
        public bool placed,hasVitals;
        public int vitality;
        public float stability,manaDelay,armorDelay;
        public float x,y,z,spinUntil;
        public int cargo;
        public int fruit,wood,relics,caches,weapons,weapon,windLoot;
        public int records,attuned,fieldXp;
        public float spent,broken;
        public static readonly int[] required={1,2,2,3,4,4,5,6,6,7,7,8,8,9,10,11,4,5,2};
        public static readonly int[] plating={6,8,7,5,8,6,10,7,9,8,9,10,18,8,11,12,12,10,14};
        public int Vaults=>Count(relics&65535);
        public int XP=>fieldXp+20*Count(records)+24*Count(blessings)+24*Count(hunts)+
            12*Count(windLoot)+60*Vaults+10*ranks+((relics&(1<<16))!=0?90:0);
        public int Level=>Math.Min(12,1+XP/60);
        public bool Wears(int i)=>(attuned&(1<<i))!=0;
        public bool Owns(int i)=>i==0||(weapons&(1<<i))!=0;
        public int ManaLimit=>80+Level*4+(Wears(9)?44:0)+(Wears(16)?20:0);
        public int coat,coats;
        public bool HasCoat(int i)=>i==0||(coats&(1<<i))!=0;
        public bool CanDress(int i){
            if(i<0||i>=Mantle.all.Length||i==coat)return false;
            var m=Mantle.all[i];
            return HasCoat(i)||Level>=m.level&&Count(hunts)>=m.hunts&&Vaults>=m.vaults&&
                wood>=m.wood&&ore>=m.ore&&fruit>=m.fruit;
        }
        public bool Dress(int i){
            if(!CanDress(i))return false;
            if(!HasCoat(i)){
                var m=Mantle.all[i];
                Discover();wood-=m.wood;ore-=m.ore;fruit-=m.fruit;
                coats|=1<<i;
            }
            coat=i;return true;
        }
        public int Charge(int amount)=>Mantle.all[coat].Charge(amount);
        public float Drag=>coat==3?.55f:1;
        public int Reduce(int amount,Harm type){
            float rate=1;
            if(coat==1&&type==Harm.Cold)rate=.5f;
            if(coat==2&&(type==Harm.Cut||type==Harm.Pierce))rate=.75f;
            if(coat==3&&(type==Harm.Crush||type==Harm.Time))rate=.8f;
            float effective=type==Harm.Hunger?0:Armor;
            return (int)Math.Ceiling(amount*(1-.18f*Bonus(5))*rate*100/(100+effective));
        }
        public int Fall(float speed,float gravity){
            float excess=Math.Max(0,speed-23);
            return (int)Math.Min(90,excess*2.5f*Math.Min(2,gravity/23)*(coat==3?1.6f:coat==1?.8f:1));
        }
        public int ArmorLimit{
            get{
                int protection=2*ranks+Mantle.all[coat].armor;
                for(int i=0;i<plating.Length;i++)if(Wears(i))protection+=plating[i];
                return protection;
            }
        }
        public float Mana=>Math.Max(0,ManaLimit-spent);
        public int Armor=>Math.Max(0,ArmorLimit-(int)Math.Ceiling(broken));
        public int Price(int mana)=>Wears(7)?(mana*3+3)/4:mana;
        public bool Wear(int i,bool on){
            if(i<0||i>=required.Length||Wears(i)==on||(relics&(1<<i))==0)return false;
            if(on&&(Count(attuned)>=3||Level<required[i]))return false;
            attuned^=1<<i;
            return true;
        }
        public bool SoundLoadout(){
            if(coat<0||coat>=Mantle.all.Length||(coats&~14)!=0||!HasCoat(coat))return false;
            if((attuned&~relics)!=0||attuned<0||relics<0||relics>524287||Count(attuned)>3||
               records<0||records>65535||fieldXp<0||fieldXp>720||weapons<0||weapons>16383||
               !(spent>=0&&spent<=192&&broken>=0&&broken<=96))return false;
            for(int i=0;i<required.Length;i++)if(Wears(i)&&Level<required[i])return false;
            return true;
        }
        public void Unlock(bool returned){
            if(Count(records)>=2)weapons|=1<<7;
            if(Count(blessings)>=3)weapons|=1<<8;
            if(Count(hunts)>=3)weapons|=1<<9;
            if(returned){weapons|=1<<10;relics|=1<<16;}
            if(Count(blessings)>=5)relics|=1<<17;
            if(Count(blessings)>=6&&(blessings&65280)!=0)weapons|=1<<12;
        }

        public const int Timber=1,Fruit=2,Ore=4,Soil=8,Caps=16,Bulbs=32,Cakes=64;
        public int discoveries,caps,bulbs,cakes;
        public float fed,empty;
        public int Known=>discoveries|(wood>0||(weapons&62)!=0||windLoot!=0?Timber:0)|(fruit>0?Fruit:0)
            |(ore>0||(weapons&62)!=0||ranks>0||caches!=0||windLoot!=0||hunts!=0||sold!=0||coffers!=0?Ore:0)|(soil>0?Soil:0)
            |(caps>0?Caps:0)|(bulbs>0?Bulbs:0)|(cakes>0?Cakes:0);
        public bool Knows(int resources)=>(Known&resources)==resources;
        public void Discover()=>discoveries=Known;
        public float water=100,food=100,heat=100,stamina=100;
        public const int Grace=90;
        public void Metabolize(float dt,bool running,bool storm,bool resting){
            float exertion=resting?.55f:running?1.38f:1;
            float ration=storm&&!resting?1.18f:1;
            float nourished=Math.Min(dt,fed);
            float foodRate=exertion*ration/21*(Wears(2)?.6f:1),waterRate=exertion/19*(Wears(0)?.6f:1);
            // Only the part of an interval after the first empty meter counts as deprivation.
            float reserve=food/foodRate;
            float untilEmpty=Math.Min(water/waterRate,reserve+Math.Min(nourished,reserve/.35f)*.65f);
            food=Math.Max(0,food-(dt-nourished*.65f)*foodRate);
            water=Math.Max(0,water-dt*waterRate);
            fed=Math.Max(0,fed-dt);
            empty=food<=0||water<=0?Math.Min(Grace,empty+Math.Max(0,dt-untilEmpty)):0;
        }
        public void RestCost(float seconds,out float hunger,out float thirst){
            hunger=(seconds-Math.Min(seconds,fed)*.65f)*.25f/21*(Wears(2)?.6f:1);
            thirst=seconds*.25f/19*(Wears(0)?.6f:1);
        }
        public bool CanRest(float seconds){
            RestCost(seconds,out var hunger,out var thirst);
            return seconds>0&&seconds<=Solar.Day&&food-hunger>=10&&water-thirst>=10;
        }
        public void Rest(float seconds){
            if(!CanRest(seconds))throw new InvalidOperationException("Insufficient provisions");
            RestCost(seconds,out var hunger,out var thirst);
            food-=hunger;water-=thirst;empty=0;fed=Math.Max(0,fed-seconds);
            stamina=Math.Min(100,stamina+seconds*14);heat=Math.Min(100,heat+seconds*4);
        }
        public void Eat(int energy,int drink,int warmth){
            food=Math.Min(100,food+energy);water=Math.Min(100,water+drink);heat=Math.Min(100,heat+warmth);
            if(food>0&&water>0)empty=0;
        }
        public int soil, ore, ranks, coffers, blessings, hunts, sold;
        public bool Has(int index) => (blessings & (1 << index)) != 0;
        public int Count(int bits)
        {
            int n=0;
            for(;bits>0;bits>>=1) n+=bits&1;
            return n;
        }
        public int Bonus(int kind) => (Has(kind)?1:0)+(Has(kind+8)?1:0);
        public int Life => 100 + Bonus(0)*25 + ranks*4+(Wears(6)?26:0)+(Wears(16)?15:0);
        public float Power => (1 + ranks*.08f + Count(coffers)*.035f)*(Wears(15)?1.2f:1);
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
        public string owner;
        public bool disabled;
    }

    public static class Solar
    {
        public const int Day=1200;
        // The Trail light curve crosses its midpoint at phases .92 and .42.
        public static long Next(double now,int choice){
            int offset=choice==1?1104:504;
            return ((long)Math.Floor((now-offset)/Day)+1)*Day+offset;
        }
    }

    // Spans cost more than vertical posts. Every support edge strictly decreases strength.
    public static class Timberwork
    {
        public static bool Ground(string id)=>id=="fire"||id=="shelter"||id=="garden"||id=="plinth";
        public static int Loss(Structure parent,Structure piece){
            if(parent==null||piece==null)return 101;
            bool vertical=parent.id=="partition"||parent.id=="arch";
            bool steps=parent.id=="steps",side=parent.id=="board"&&piece.id=="board";
            int loss;
            if(piece.id=="board"&&(vertical||steps||side))loss=steps?23:side?34:16;
            else if(piece.id=="gable"&&vertical)loss=18;
            else if(parent.id=="plinth"||parent.id=="board"){
                loss=piece.id switch {"bed"=>5,"ward"=>parent.id=="plinth"?8:101,"partition"=>12,"steps"=>20,"rail"=>6,"arch"=>15,_=>101};
            }else return 101;
            int angle=steps?parent.turn:piece.turn;
            int x=steps||side?angle==1?4:angle==3?-4:0:0;
            int z=steps||side?angle==0?4:angle==2?-4:0:0;
            int y=piece.id=="board"&&!side?3:0;
            // A joist can carry load from either end along its axis.
            if(side&&(piece.x-parent.x)*x+(piece.z-parent.z)*z<0){x=-x;z=-z;}
            return Math.Abs(piece.x-parent.x-x)<.002&&Math.Abs(piece.z-parent.z-z)<.002&&
                   Math.Abs(piece.y-parent.y-y)<.002?loss:101;
        }
        public static int Strength(List<Structure> list,Structure piece){
            int remaining=100,limit=list.Count;
            while(piece!=null&&piece.support>0&&piece.support<=limit){
                limit=piece.support-1;
                var parent=list[limit];
                remaining-=Loss(parent,piece);
                if(remaining<=0)return 0;
                piece=parent;
            }
            return piece!=null&&piece.support==0&&Ground(piece.id)?remaining:0;
        }
        // Re-seat every surviving joint on the strongest remaining path. Resolve
        // strongest first so every serialized parent precedes its children.
        public static List<Structure> Unseat(List<Structure> list,int slot,out List<Structure> falling){
            var active=new List<Structure>(list.Count);
            var strength=new int[list.Count];var parent=new int[list.Count];
            for(int i=0;i<list.Count;i++)strength[i]=i==slot?-1:Ground(list[i].id)?100:0;
            while(true){
                int best=0,index=-1;
                for(int i=0;i<list.Count;i++)if(strength[i]>best){best=strength[i];index=i;}
                if(index<0)break;
                var s=list[index];strength[index]=-1;
                active.Add(new Structure{id=s.id,x=s.x,y=s.y,z=s.z,turn=s.turn,ready=s.ready,support=parent[index],owner=s.owner,disabled=s.disabled});
                for(int i=0;i<list.Count;i++){
                    if(strength[i]<0||strength[i]>=best)continue;
                    int grant=best-Loss(s,list[i]);
                    if(grant>strength[i]){strength[i]=grant;parent[i]=active.Count;}
                }
            }
            falling=new List<Structure>();
            for(int i=0;i<list.Count;i++)if(strength[i]==0)falling.Add(list[i]);
            return active;
        }
    }


    [Serializable] public class EarthEdit
    {
        public float x, y, z, radius;
    }

    [Serializable] public class Campaign
    {
        public List<int> harvested=new List<int>();
        public List<Structure> structures=new List<Structure>();
        public float time,pulseUntil,nextHunter;
        public bool battle;
        public int lessons,practice,buildRevision;
        // Site 1, Meral's ferry. Old saves start with an untouched catch.
        public int ferry;
        public float ferryAt;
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
            battle=false;age=Forecast();location=-3;
            foreach(var p in players)p.Unlock(true);
            return true;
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
            if(c.anchor)p.records|=flag;
            p.Unlock(age>=0);p.Discover();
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
            && (!t.hasVitals||t.vitality>=1&&t.vitality<=512&&Meter(t.stability)&&t.manaDelay>=0&&t.manaDelay<=3&&t.armorDelay>=0&&t.armorDelay<=6)
            && t.weapon>=0&&t.weapon<14&&t.SoundLoadout()&&(t.weapon==0||(t.weapons&(1<<t.weapon))!=0)
            && t.discoveries>=0&&t.discoveries<=127&&Stock(t.caps)&&Stock(t.bulbs)&&Stock(t.cakes)
            && t.fed>=0&&t.fed<=180&&t.empty>=0&&t.empty<=Traveller.Grace && Stock(t.ore)&&Stock(t.wood)&&Stock(t.soil)&&Stock(t.fruit)&&t.ranks>=0&&t.ranks<=10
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
                if(s.id=="ward"&&(s.support==0||string.IsNullOrWhiteSpace(s.owner)||s.owner.Length>96))return false;
                if(Timberwork.Strength(structures,s)==0)return false;
            }
            return true;
        }
        public bool Valid() => version==3 && ferry>=0 && ferry<=4 && ferryAt>=0 && ferryAt<=time && nextHunter>=0&&!float.IsInfinity(nextHunter)&&pulseUntil>=0&&!float.IsInfinity(pulseUntil) && time>=0&&!float.IsInfinity(time)&&ValidBuilds() && harvested!=null && earth!=null && earth.All(e=>e!=null && Math.Abs(e.radius)<=4 && Math.Abs(e.x)<=3020 && Math.Abs(e.z)<=3020 && Math.Abs(e.y)<=20)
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
