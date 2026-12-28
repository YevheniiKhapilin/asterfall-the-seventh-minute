using Liminal;
using System;
using System.IO;
using System.Text.Json;
class Check
{
    static int checks;
    static void Expect(bool condition){ checks++; if(!condition) throw new Exception("Campaign assertion "+checks); }
    static void Main(){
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
