using Liminal;
using System;
using System.IO;
using System.Text.Json;
class Check
{
    static int checks;
    static void Expect(bool condition){ checks++; if(!condition) throw new Exception("Campaign assertion "+checks); }
    static void Main(){
        // Same route at different update rates, plus extremes of a full first expedition.
        Traveller Hike(int hz,int minutes,bool sprint,bool storm,bool resting=false){
            var t=new Traveller();
            for(int i=0;i<hz*minutes*60;i++)t.Metabolize(1f/hz,sprint,storm,resting);
            return t;
        }
        var slow=Hike(30,20,false,false);
        Expect(slow.food>42&&slow.food<44&&slow.water>35&&slow.water<38);
        foreach(int hz in new[]{50,60,90,120,144}){
            var fast=Hike(hz,20,false,false);
            Expect(Math.Abs(fast.food-slow.food)<.7f&&Math.Abs(fast.water-slow.water)<.7f);
        }
        var gale=Hike(50,20,true,true);
        Expect(gale.food>5&&gale.food<9&&gale.water>10&&gale.empty==0);
        Expect(Hike(50,30,false,true,true).food>50);
        Expect(Hike(50,30,true,true).empty==Traveller.Grace);
        var meal=new Traveller{fed=180};
        meal.Metabolize(210,false,false,false);
        Expect(meal.fed==0&&Math.Abs(meal.food-(100-93f/21))<.001f);
        meal.food=meal.water=0;meal.empty=90;meal.Eat(44,0,0);
        Expect(meal.empty==90&&meal.water==0);
        meal.Eat(80,16,20);Expect(meal.food==100&&meal.empty==0&&meal.water==16);
        foreach(double start in new[]{0,503.99,504,1103.99,1104,1199.99,1200.01,1234567.89}){
            for(int choice=1;choice<=2;choice++){
                var target=Solar.Next(start,choice);
                Expect(target>start&&target-start<=1200&&target%1200==(choice==1?1104:504));
                Expect(Solar.Next(target,choice)==target+1200);
            }
        }
        foreach(int duration in new[]{1,17,180,330,600,1200}){
            var nap=new Traveller{fed=125};
            var step=new Traveller{fed=125};
            nap.RestCost(duration,out var food,out var drink);
            nap.Rest(duration);
            for(int i=0;i<duration;i++)step.Rest(1);
            Expect(nap.food==100-food&&nap.water==100-drink&&nap.empty==0);
            Expect(Math.Abs(nap.water-step.water)<.01&&Math.Abs(nap.food-step.food)<.01&&nap.fed==step.fed);
        }
        var thin=new Traveller{food=10,water=10};
        Expect(!thin.CanRest(1)&&!thin.CanRest(0)&&!thin.CanRest(1201));
        foreach(var feed in new[]{0,20,60}){
            var late=new Traveller{food=2,water=100,fed=feed};
            var small=new Traveller{food=2,water=100,fed=feed};
            late.Metabolize(90,false,false,false);
            for(int i=0;i<90;i++)small.Metabolize(1,false,false,false);
            Expect(Math.Abs(late.empty-small.empty)<.01&&late.empty<49);
        }
        var cabin=new Campaign();
        cabin.structures.Add(new Structure{id="plinth"});
        cabin.structures.Add(new Structure{id="bed",support=1});
        cabin.structures.Add(new Structure{id="ward",support=1,disabled=true,owner="Guest"});
        Expect(cabin.Valid()&&Timberwork.Strength(cabin.structures,cabin.structures[2])==92);
        var left=Timberwork.Unseat(cabin.structures,1,out var lost);
        Expect(left.Count==2&&left[1].owner=="Guest"&&left[1].disabled&&lost.Count==0);
        left=Timberwork.Unseat(cabin.structures,0,out lost);
        Expect(left.Count==0&&lost.Count==2&&lost.Exists(c=>c.id=="ward"&&c.owner=="Guest"));
        cabin.structures[2].owner=null;Expect(!cabin.Valid());
        cabin.structures[2].owner="Guest";cabin.structures[2].support=2;Expect(!cabin.Valid());
        var bad=new Campaign();var stock=bad.Player("Walker");
        stock.caps=-1;Expect(!bad.Valid());stock.caps=0;
        stock.fed=float.NaN;Expect(!bad.Valid());stock.fed=0;
        stock.empty=91;Expect(!bad.Valid());stock.empty=0;
        Expect(bad.Valid());
        var span=new Campaign();
        void Add(string id,int x,int y,int support)=>span.structures.Add(new Structure{id=id,x=x,y=y,support=support,turn=1});
        Add("plinth",0,0,0);Add("partition",0,0,1);Add("board",0,3,2);
        Add("board",4,3,3);Add("board",8,3,4);
        Expect(span.Valid()&&Timberwork.Strength(span.structures,span.structures[4])==4);
        Add("board",12,3,5);Expect(!span.Valid());
        span.structures.RemoveAt(5);
        var separate=Timberwork.Unseat(span.structures,1,out var falls);
        Expect(span.Valid()&&separate.Count==1&&falls.Count==3);
        Add("plinth",8,0,0);Add("arch",8,0,6);
        span.structures=Timberwork.Unseat(span.structures,1,out falls);
        Expect(span.Valid()&&span.structures.Count==6&&falls.Count==0);
        int combinations=0;
        for(int a=0;a<19;a++)for(int b=a+1;b<19;b++)for(int d=b+1;d<19;d++){
            var items=new Traveller{relics=524287,fieldXp=720};
            Expect(items.Wear(a,true)&&items.Wear(b,true)&&items.Wear(d,true));
            Expect(items.SoundLoadout()&&items.ArmorLimit==Traveller.plating[a]+Traveller.plating[b]+Traveller.plating[d]);
            Expect(!items.Wear(a,true)&&items.Count(items.attuned)==3);
            Expect(items.Wear(a,false)&&items.Wear(a,true)&&items.SoundLoadout());
            int baseArmor=items.ArmorLimit;
            items.wood=14;items.ore=11;items.fruit=2;items.hunts=1;
            for(int i=1;i<=3;i++){
                Expect(items.Dress(i)&&items.ArmorLimit==baseArmor+Mantle.all[i].armor&&items.SoundLoadout());
                Expect(!items.Dress(i));
            }
            Expect(items.wood==0&&items.ore==0&&items.fruit==0&&items.coats==14);
            Expect(items.Dress(0)&&items.Dress(2)&&items.Dress(3)&&items.Dress(1)&&items.Dress(0)&&items.ArmorLimit==baseArmor);
            combinations++;
        }
        Console.WriteLine(combinations+" three-relic loadouts");
        var weight=new Traveller{coats=14};
        Expect(!weight.CanDress(-1)&&!weight.CanDress(int.MaxValue)&&weight.Fall(21,46)==0);
        int fall=weight.Fall(36,23);
        Expect(fall>0&&weight.Fall(36,12)<fall&&weight.Fall(36,34)>fall);
        Expect(weight.Dress(3)&&weight.Fall(36,23)>fall&&weight.Charge(13)==16&&weight.Charge(45)==56);
        Expect(weight.Dress(1)&&weight.Fall(36,23)<fall&&weight.Reduce(20,Harm.Cold)<weight.Reduce(20,Harm.Cut));
        weight.coats=-1;Expect(!weight.SoundLoadout());
        var fresh=new Traveller();
        Expect(fresh.SoundLoadout()&&fresh.Level==1&&fresh.Mana==84&&fresh.Armor==0);
        Expect(!fresh.Wear(18,true));
        fresh.relics=1<<18;Expect(!fresh.Wear(18,true));
        fresh.fieldXp=60;Expect(fresh.Wear(18,true));
        var witness=new Campaign();
        for(int j=0;j<5;j++){
            witness.Change(j,"anchor","Friend");witness.Change(j,"talk","Friend");witness.Change(j,"give","Friend");
        }
        var recruit=witness.Player("Late guest");
        for(int j=0;j<8;j++)witness.Reward(recruit,j);
        Expect(recruit.Owns(8)&&!recruit.Owns(12)&&recruit.relics==1<<17);
        Expect(witness.Wake()&&recruit.Owns(10));
        witness.Change(8,"anchor","Friend");witness.Change(8,"talk","Friend");witness.Change(8,"give","Friend");
        Expect(recruit.Owns(12)&&recruit.XP>300);
        var opts=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var book=JsonSerializer.Deserialize<Chronicle>(File.ReadAllText("Assets/Resources/Chronicle.json"),opts);
        for(int i=0;i<5;i++) for(int e=0;e<2;e++){
            var c=new Campaign();
            for(int j=0;j<4;j++) c.Player(j.ToString());
            Expect(!c.Wake() && !c.Change(8,"anchor","0"));
            for(int j=0;j<8;j++){
                Expect(c.Change(j,"anchor","0"));
                Expect(!c.Change(j,"open","1"));
                if(i==0){Expect(c.Change(j,"kill","2"));Expect(!c.Change(j,"talk","3"));}
                if(i==1||i==2){
                    c.Change(j,"talk","1"); Expect(c.Change(j,i==1?"sell":"give","1"));
                    Expect(!c.Change(j,"sell","0"));
                    Expect(c.Change(j,"open","1")== (i==2));
                    Expect(!c.Change(j,"open","2"));
                }
                if(i==3) Expect(c.Change(j,"hunt","2"));
            }
            Expect(c.Wake() && c.age==i && !c.Wake() && !c.Begin(1));
            var loaded=JsonSerializer.Deserialize<Campaign>(JsonSerializer.Serialize(c,opts),opts);
            Expect(loaded.Valid());
            Expect(loaded.firstAct.Length==8);
            bool died=loaded.firstAct[1].dead;
            loaded.Change(1,"kill","Latecomer");
            Expect(loaded.firstAct[1].dead==died);
            Expect(loaded.age==i);
            Expect(!string.IsNullOrEmpty(book.ages[i].fates[e].price));
            foreach(var p in loaded.players){
                int before=p.ore; for(int j=0;j<8;j++)loaded.Reward(p,j);
                Expect(before==p.ore && before==new[]{0,48,16,24,0}[i]);
            }
            for(int j=8;j<16;j++){loaded.Change(j,"kill","0");loaded.Change(j,"anchor","3");}
            Expect(loaded.Begin(e)&&!loaded.Begin(1-e));
            for(int j=0;j<3;j++){Expect(loaded.Seal(j));Expect(!loaded.Seal(j));}
            Expect(loaded.ending==i*2+e&&loaded.Valid());
            Console.WriteLine(book.ages[i].fates[e].name);
        }
        var rng=new Random(987);
        for(int pass=0;pass<1500;pass++){
            var c=new Campaign();
            int deaths=0,helps=0,sales=0,hunts=0;
            for(int j=0;j<8;j++){
                c.Change(j,"anchor","A");
                c.Change(j,"talk","A");
                switch(rng.Next(4)){
                    case 0:c.Change(j,"give","A");helps++;break;
                    case 1:c.Change(j,"sell","B");sales++;break;
                    case 2:c.Change(j,"kill","C");deaths++;break;
                }
                if(rng.Next(2)==0){c.Change(j,"hunt","A");hunts++;}
            }
            int expected=deaths>=3?0:sales>=2?1:helps>=3?2:hunts>=2?3:4;
            Expect(c.Forecast()==expected && c.Wake() && c.age==expected);
            var p=c.Player("D");
            for(int j=0;j<8;j++)c.Reward(p,j);
            Expect(p.ore==sales*6+hunts*3 && p.Count(p.blessings)==helps);
        }
        Console.WriteLine(checks+" assertions passed");
        VaultCheck.Run();
    }
}
