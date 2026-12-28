using UnityEngine;
namespace Liminal
{
    public partial class Game
    {
        static readonly string[] effects={
            "Water lasts longer. Thirst drains 40% more slowly.",
            "The coal stays warm even under water. No cold exposure.",
            "Food drains 40% more slowly.",
            "Recover 16 mana a second instead of 10.",
            "Shorten the grapple recovery by 0.38 seconds.",
            "Bow hits deal 25% more damage.",
            "Two entries on the roll grant 26 extra vitality.",
            "Books cost about a quarter less mana.",
            "Glide four metres per second faster.",
            "The captured season stores 44 more mana.",
            "Jump with two extra metres per second of lift.",
            "Lose 40% less stability in a storm.",
            "The inside of the medal carries a steel lining. Heavy armor.",
            "Shelter restores seven health per pulse instead of three.",
            "Gravity abilities recover 25% faster.",
            "Add 20% to weapon and gravity damage.",
            "The keeper's last heartbeat grants 15 vitality and 20 mana.",
            "Every promise pulls you forward. Sprint two metres per second faster.",
            "Fold four strips of ore around a timber core for heavy armor."
        };
        string RelicTitle(int i)=>i<16?ruins.sites[i].relic:i==16?"Keeper’s heart":i==17?"Covenant thread":"Riveted compass";
        void Socket(Body b,int n,int action){
            if(n<0||n>=effects.Length||Area(b.pos)==-2||Area(b.pos)==-4)return;
            var t=Stats(b);
            if(action==2){
                if(n!=18||(t.relics&(1<<n))!=0||t.wood<2||t.ore<4)return;
                t.Discover();t.wood-=2;t.ore-=4;t.relics|=1<<n;
                game.Note(b.owner+" crafted the Riveted compass");
            }else if(action<0||action>1||!t.Wear(n,action==1))return;
            Refresh();Tone(580);Save();
        }
        Vector2 kitScroll;
        void Kit(float x,float y,Traveller t){
            bool relic=page==4;
            int items=relic?effects.Length:designs.arms.Length+1;
            entry=Mathf.Clamp(entry,0,items-1);
            kitScroll=GUI.BeginScrollView(new Rect(x,y+156,345,414),kitScroll,new Rect(0,0,315,items*46));
            for(int i=0;i<items;i++){
                string name;
                if(relic)name=(t.Wears(i)?"◆  ":(t.relics&(1<<i))!=0?"•  ":"")+RelicTitle(i);
                else name=i==designs.arms.Length?"Temper gear":(t.weapon==i?"◆  ":t.Owns(i)?"•  ":"")+designs.arms[i].name;
                if(Button(0,i*46,313,name,entry==i,40))entry=i;
            }
            GUI.EndScrollView();
            Fill(x,y+156,314,1,Deep);Fill(x,y+582,314,6,Deep);
            float left=x+377;
            int n=entry;bool forge=!relic&&n==designs.arms.Length;
            string title,desc,origin,line,label;
            bool available;
            if(relic){
                int required=Traveller.required[n];
                title=RelicTitle(n);
                desc=effects[n]+(n<16?"\n"+ruins.sites[n].inscription:"");
                origin=n<16?ruins.sites[n].name+"   /   Defeat "+ruins.sites[n].warden+" and open the reliquary.":
                    n==16?"Defeat the guardian.":n==17?"Return records to five witnesses.":"Craft with 2 timber and 4 ore.";
                line="Level "+required+"     +"+Traveller.plating[n]+" armor     "+t.Count(t.attuned)+" / 3 sockets";
                bool have=(t.relics&(1<<n))!=0;
                available=have?t.Wears(n)||t.Level>=required&&t.Count(t.attuned)<3:n==18&&t.ore>=4&&t.wood>=2;
                label=t.Wears(n)?"Remove":!have?n==18?"Craft compass":"Not yet recovered":t.Level<required?"Stored until level "+required:
                    available?"Socket relic":"Remove a relic first";
            }else if(forge){
                title="Temper gear";desc="At a forge, improve your base armor, vitality and power. Each rank adds 10 experience.";
                origin="Visit the hearth or a sky forge.";
                line="Rank "+t.ranks+" / 10      "+t.Cost+" ore";
                available=near!=null&&near.action=="forge"&&t.ore>=t.Cost&&t.ranks<10;
                label=t.ranks==10?"Fully tempered":available?"Temper":"Stand by a forge with ore";
            }else{
                var a=designs.arms[n];
                bool have=t.Owns(n),craft=a.source=="craft";
                title=a.name;desc=a.skill;
                origin=craft?"Craft with "+a.wood+" timber"+(a.ore>0?" and "+a.ore+" ore":"")+
                    (a.relics>0?". Recover "+a.relics+" vault relics first.":"."):n==0?"Issued at the hearth.":a.source+".";
                int missing=Needed(a.wood,0,a.ore,0)&~t.Known;
                int damage=Mathf.RoundToInt(a.damage*(1+(a.tier-1)*.23f)*t.Power*(Bow(n)&&t.Wears(5)?1.25f:1));
                line="Tier "+a.tier+"     Level "+a.level+"     "+damage+" per hit"+(a.mana>0?"     "+t.Price(a.mana)+" mana":"");
                available=t.Level>=a.level&&t.weapon!=n&&(have||craft&&t.ore>=a.ore&&t.wood>=a.wood&&t.Vaults>=a.relics);
                label=t.weapon==n?"Equipped":t.Level<a.level?"Requires level "+a.level:have?"Equip":
                    !craft?"Awaiting reward":available?"Craft and equip":missing!=0?"Undiscovered materials":"Missing supplies or relics";
                if(!have&&missing!=0)origin+=" "+Clue(missing);
            }
            if(Court){available=false;label="Leave the court to change gear";}
            Text(left,y+154,625,52,title,26,Gold,true);
            Text(left,y+207,612,39,line,18,Mint,true);
            Text(left,y+250,618,110,desc,18);
            Fill(left,y+372,614,1,Blue);
            Text(left,y+386,614,82,origin,18,Dim);
            if(available){
                if(Button(left,y+489,339,label,true,48)){
                    if(forge){SendUse("forge",near.index);panel="";}
                    else if(relic){
                        int op=t.Wears(n)?0:(t.relics&(1<<n))==0?2:1;
                        if(guest)Send(new Order{action="socket",option=n,key=op});else Socket(me,n,op);
                    }else if(guest)Send(new Order{action="make",option=n});else Make(me,n);
                }
            }else Text(left,y+489,420,48,label,19,Gold,true);
            string xp=t.Level==12?"Mastery complete":t.XP%60+" / 60 XP";
            Text(left,y+547,630,35,"Level "+t.Level+"     "+xp+"      Armor "+t.ArmorLimit+"      Mana "+t.ManaLimit+"      Vaults "+t.Vaults,17,Mint,true);
            Text(x,y+598,1012,40,"Earn XP from anchors, hunts, records, relics, storms, tempering and combat. Match the boss tier for full damage.",16,Dim);
        }
    }
}
