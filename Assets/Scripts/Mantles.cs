using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        partial class Rig
        {
            int wearing=-1;
            void DressMantle(int style){
                if(wearing==style)return;
                wearing=style;
                CutCoat(style);
            }
        }
        void Outfit(Body b,int n){
            if(Area(b.pos)==-2||Area(b.pos)==-4)return;
            var t=Stats(b);
            if(!t.CanDress(n))return;
            bool craft=!t.HasCoat(n);
            if(!t.Dress(n))return;
            if(craft)game.Note(b.owner+" stitched "+Mantle.all[n].name);
            Tone(455);Save();
        }
        static readonly string[] mantleNotes={
            "Your old travelling clothes. Keep all your relics and the protection you earned at the forge.",
            "Seal the weave with fruit wax. Glide 2 m/s faster and take half the cold damage. A lighter landing softens hard falls.",
            "After a hunt, learn to overlap small plates like the ferrymen. Take 25% less damage from cuts and piercing shots.",
            "Vault metal resists pulls and storm gusts by 45%. Airborne slams hit 50% harder. Take 20% less crush and time damage. Heavy landings hurt more."
        };
        static string Shortage(Traveller t,int wood,int ore,int fruit=0,int relics=0,int hunts=0){
            string missing="";
            void Need(int count,string name){
                if(count>0)missing+=(missing.Length==0?"Need ":", ")+count+" "+name;
            }
            Need(wood-t.wood,"timber");Need(ore-t.ore,"ore");Need(fruit-t.fruit,"fruit");
            Need(relics-t.Vaults,relics-t.Vaults==1?"vault relic":"vault relics");Need(hunts-t.Count(t.hunts),"hunt");
            return missing;
        }
        void Wardrobe(float x,float y,Traveller t){
            var list=Mantle.all;
            entry=Mathf.Clamp(entry,0,list.Length-1);
            for(int i=0;i<list.Length;i++){
                string name=(t.coat==i?"◆  ":t.HasCoat(i)?"•  ":"")+list[i].name;
                if(Button(x,y+156+i*53,314,name,entry==i,45))entry=i;
            }
            Text(x,y+390,314,35,"Worn now",17,Dim,true);
            Text(x,y+423,320,49,list[t.coat].name,21,Gold,true);
            Text(x,y+478,318,64,"Armor   "+t.Armor+" / "+t.ArmorLimit+"\nRelic sockets   "+t.Count(t.attuned)+" / 3",17,Mint);
            float left=x+377;
            int n=entry;var m=list[n];
            bool have=t.HasCoat(n);
            int after=t.ArmorLimit-list[t.coat].armor+m.armor;
            Text(left,y+154,625,52,m.name,26,Gold,true);
            Text(left,y+207,612,39,"Armor limit   "+t.ArmorLimit+" → "+after+"       Level "+m.level,18,Mint,true);
            Text(left,y+245,610,108,mantleNotes[n],18);
            Text(left,y+353,615,43,"Stability per cast       Q   "+m.Charge(13)+"       Horizon   "+m.Charge(45)+"       Y   "+m.Charge(24)+"       Echo   "+m.Charge(18),17,Gold,true);
            Fill(left,y+403,614,1,Blue);
            string cost=have?"Already in your wardrobe.":m.wood+" timber"+(m.ore>0?"      "+m.ore+" ore":"")+
                (m.fruit>0?"      "+m.fruit+" fruit":"")+(m.hunts>0?"      Complete one hunt":"")+(m.vaults>0?"      Recover two vault relics":"");
            Text(left,y+417,624,38,cost,18,Pale,true);
            int unknown=Needed(m.wood,m.fruit,m.ore,0)&~t.Known;
            string missing=unknown!=0?Clue(unknown):Shortage(t,m.wood,m.ore,m.fruit,m.vaults,m.hunts);
            if(!have)Text(left,y+456,616,55,missing,17,Dim);
            if(!Court&&t.CanDress(n)){
                if(Button(left,y+521,336,have?"Wear":"Craft and wear",true,48)){
                    if(guest)Send(new Order{action="coat",option=n});else Outfit(me,n);
                }
            }else Text(left,y+521,580,49,Court?"Leave the court to change gear":t.coat==n?"Equipped":t.Level<m.level?"Requires level "+m.level:"Recipe locked",18,Gold,true);
            Text(x,y+598,1012,40,"Coats work with all three sockets. Broken plates stay broken when you change clothes. Avoid damage for six seconds to start repairs.",16,Dim);
        }
    }
}
