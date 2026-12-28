using UnityEngine;

namespace Liminal
{
    public partial class Game
    {
        int page,entry;
        Vector2 relicScroll;
        static readonly string[] pages={"Camp","Weapons","Construction","Cottages","Relics"};
        static readonly string[] joinNotes={
            "Aim at dry ground outside town. Blue bases give 100 support. Green is stable, amber is weak. Shift + right click drops unsupported pieces.",
            "Aim at a wall or doorway for the floor above it. Aim at stairs to add a landing, or another upper floor to extend it. Unsupported spans lose 34 points per tile.",
            "Aim at a floor, then turn the panel to the edge you want. Full walls can support another storey.",
            "Two framed jambs leave the walkway open. Turn the opening to face the approach.",
            "Face the high end toward a clear landing. Keep both ends free of walls and rails.",
            "Aim at a wall or doorway for a steep shingled roof. Turn the ridge with Q. Rest under it to recover warmth.",
            "A low rail guards the edge of a floor. Leave room at the head and foot of stairs."
        };
        static int Needed(int wood,int fruit,int ore,int soil)=>
            (wood>0?Traveller.Timber:0)|(fruit>0?Traveller.Fruit:0)|(ore>0?Traveller.Ore:0)|(soil>0?Traveller.Soil:0);
        static int Needs(Formula r)=>Needed(r.wood,r.fruit,r.ore,r.soil)|(r.id=="crop"?Traveller.Fruit|Traveller.Soil:0);
        static string Clue(int bits){
            if((bits&Traveller.Timber)!=0)return "Find timber in fallen branches or chop a pine with E.";
            if((bits&Traveller.Fruit)!=0)return "Collect fruit from a windfall beside the bushes.";
            if((bits&Traveller.Ore)!=0)return "Break an ore stone with E, open a vault cache or finish a hunt.";
            if((bits&Traveller.Soil)!=0)return "Aim at open land in the wilderness and dig with Z.";
            return "";
        }
        void OpenBook(int tab,int row=0){
            DropPreview();page=tab;entry=row;panel="pack";
            me.input=new Order{aim=eye.transform.forward};
            if(guest)Send(me.input);
        }
        void ChoosePiece(int i){
            if(Court||i<0||i>=parts.Length||!Stats(me).Knows(Traveller.Timber))return;
            part=i;panel="";building=true;ghostPart=-1;
        }
        void Pack(float x,float y){
            var t=Stats(me);
            float left=x+359;
            Text(x+490,y+12,440,40,$"{t.wood} timber     {t.fruit} fruit     {t.ore} ore     {t.soil} soil",18,Gold,true);
            for(int i=0;i<pages.Length;i++)if(Button(x+205*i,y+93,193,pages[i],page==i,40)){
                page=i;entry=0;
            }
            if(page==4){
                int relics=t.Count(t.relics);
                Text(x,y+156,970,46,relics+" of 16 relics    /    Relics unlock designs and stay with you.",19,Mint,true);
                relicScroll=GUI.BeginScrollView(new Rect(x,y+222,1011,373),relicScroll,new Rect(0,0,970,Mathf.Max(369,relics*82)));
                int j=0;
                if(t.relics==0)Text(0,0,794,100,"Take the lantern stair southwest of a district archive. Read both side tablets, balance the cargo and defeat the warden to open the reliquary.",21,Dim);
                for(int i=0;i<16;i++)if((t.relics&(1<<i))!=0){
                    var site=ruins.sites[i];
                    Text(0,j*82,960,34,site.relic+"    /    "+site.name,19,Gold,true);
                    Text(0,j*82+34,960,44,site.inscription,18);j++;
                }
                GUI.EndScrollView();return;
            }
            bool camp=page==0,arms=page==1,frame=page==2;
            int count=camp?recipes.recipes.Length:arms?designs.arms.Length+1:frame?parts.Length:3;
            entry=Mathf.Clamp(entry,0,count-1);
            bool plot=near!=null&&near.action=="plot";
            int phase=plot?Mathf.Min(2,game.chapters[near.area].house):0;
            for(int i=0;i<count;i++){
                string name=camp?recipes.recipes[i].name:arms?i<6?designs.arms[i].name:"Temper gear":
                    frame?captions[i]:i==0?"Raise frame":i==1?"Roof and walls":"Present the key";
                int need=camp?Needs(recipes.recipes[i]):arms?i==0?0:i==6?Traveller.Ore:Traveller.Ore|Traveller.Timber:Traveller.Timber;
                bool known=t.Knows(need)&&(!arms||i>=6||t.Count(t.relics)>=designs.arms[i].relics);
                if(Button(x,y+157+i*52,314,name+(known?"":"    ·    Locked"),entry==i,44))entry=i;
            }
            int wood=0,fruit=0,ore=0,soil=0,required=0;
            string title,desc,action,note="";
            bool ready=true;
            if(camp){
                var r=recipes.recipes[entry];
                title=r.name;desc=r.description;action=r.name;
                wood=r.wood;fruit=r.fruit;ore=r.ore;soil=r.soil;required=Needs(r);
                note=$"Food {(int)t.food}     Water {(int)t.water}     Warmth {(int)t.heat}     Stamina {(int)t.stamina}";
            }else if(arms&&entry<6){
                var a=designs.arms[entry];
                bool owned=entry==0||(t.weapons&(1<<entry))!=0;
                title=a.name;desc=a.skill;action=t.weapon==entry?"Equipped":owned?"Equip":"Craft and equip";
                ready=t.weapon!=entry;
                if(!owned){
                    wood=a.wood;ore=a.ore;
                    if(t.Count(t.relics)<a.relics){ready=false;note="Recover "+a.relics+" vault relics to unlock this design.";}
                }
            }else if(arms){
                title="Temper gear";desc="Use the forge at the hearth to increase vitality and striking power.";
                ore=t.Cost;ready=near!=null&&near.action=="forge"&&t.ranks<10;
                action="Temper";note=t.ranks>=10?"Fully tempered":ready?"Rank "+t.ranks:"Stand by the forge.";
            }else if(frame){
                title=captions[entry];desc=joinNotes[entry];wood=price[entry];action="Start building";
                note="Wheel   Change piece     Q   Rotate     Right click   Dismantle";
            }else{
                title=plot?book.tales[near.area].npc+"’s cottage":"Lamplighter cottage";
                desc=entry==0?"Find a survey post south of a district archive. Choose the east or west plot. A timber frame reserves it for the local witness.":
                    entry==1?"Complete the steep roof, brass gable, stove and bed. The shutters and lantern carry the district colours.":
                    "Speak to the witness before offering a key. A resident returns at night. If they died, you can leave a memorial lantern.";
                action=entry==0?"Raise frame":entry==1?"Finish cottage":plot?BuildingLabel(near.area,near.index):"Invite resident";
                wood=entry==0?3:entry==1?6:0;
                ready=plot&&phase==entry;
                note=plot?lots[near.index-1]+" plot   /   "+BuildingLabel(near.area,near.index):"Stand beside a survey post to build here.";
            }
            int missing=(required|Needed(wood,fruit,ore,soil))&~t.Known;
            if(missing!=0){ready=false;note=Clue(missing);}
            if(Court){ready=false;note="Leave the court to use this design.";}
            bool stocked=wood<=t.wood&&fruit<=t.fruit&&ore<=t.ore&&soil<=t.soil;
            Text(left,y+156,650,55,title,29,Gold,true);
            Text(left,y+216,634,105,desc,20,Pale);
            Fill(left,y+344,620,1,Blue);
            float px=left;
            void Cost(int n,int have,string name){
                if(n==0)return;
                Text(px,y+356,146,42,have+" / "+n+" "+name,18,n<=have?Mint:Gold,true);
                px+=151;
            }
            Cost(wood,t.wood,"timber");Cost(ore,t.ore,"ore");Cost(fruit,t.fruit,"fruit");Cost(soil,t.soil,"soil");
            Text(left,y+411,629,64,note,18,Dim);
            if(ready&&(stocked||frame)){
                if(Button(left,y+505,338,action,true,51)){
                    if(camp){
                        if(guest)Send(new Order{action="camp",option=entry,aim=eye.transform.forward});else TrailAction(me,entry);
                    }else if(arms&&entry<6){
                        if(guest)Send(new Order{action="make",option=entry});else Make(me,entry);
                    }else if(frame)ChoosePiece(entry);
                    else{SendUse(near.action,near.index);panel="";}
                }
            }else Text(left,y+505,345,51,missing!=0?"Undiscovered":!stocked?"Missing supplies":action,19,Dim,true);
            if(camp&&Button(left+353,y+505,194,pinned==entry?"Unpin":"Pin to HUD",pinned==entry,51))pinned=pinned==entry?-1:entry;
            Text(x,y+593,1000,41,"Recipes stay unlocked after you spend materials.    •    E   Gather nearby resources      Z   Dig soil",16,Dim);
        }
    }
}
