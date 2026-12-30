using UnityEngine;

namespace Liminal
{
    public partial class Game
    {
        int page,entry;
        static readonly string[] pages={"Camp","Weapons","Construction","Cottages","Relics","Armor"};
        static readonly string[] joinNotes={
            "Aim at dry ground outside town. Blue bases give 100 support. Green is stable, amber is weak. Shift + right click drops unsupported pieces.",
            "Aim at a wall or doorway for the floor above it. Aim at stairs to add a landing, or another upper floor to extend it. Unsupported spans lose 34 points per tile.",
            "Aim at a floor, then turn the panel to the edge you want. Full walls can support another storey.",
            "Two framed jambs leave the walkway open. Turn the opening to face the approach.",
            "Face the high end toward a clear landing. Keep both ends free of walls and rails.",
            "Aim at a wall or doorway for a steep shingled roof. Turn the ridge with Q. Rest under it to recover warmth.",
            "A low rail guards the edge of a floor. Leave room at the head and foot of stairs.",
            "Set on a foundation away from encounters. The ward turns wandering enemies aside. It cannot stop a fight in progress. E toggles protection.",
            "Aim at a floor. Turn the bed toward a wall with Q. Enclose all four sides with three walls and one door, then add a gable. Stand by the quilt and press E."
        };
        static int Needed(int wood,int fruit,int ore,int soil)=>
            (wood>0?Traveller.Timber:0)|(fruit>0?Traveller.Fruit:0)|(ore>0?Traveller.Ore:0)|(soil>0?Traveller.Soil:0);
        static int Needs(Formula r)=>Needed(r.wood,r.fruit,r.ore,r.soil)|(r.id=="crop"?Traveller.Fruit|Traveller.Soil:0)
            |(r.caps>0?Traveller.Caps:0)|(r.bulbs>0?Traveller.Bulbs:0)|(r.cakes>0?Traveller.Cakes:0);
        static string Clue(int bits){
            if((bits&Traveller.Timber)!=0)return "Find timber in fallen branches or chop a pine with E.";
            if((bits&Traveller.Fruit)!=0)return "Collect fruit from a windfall beside the bushes.";
            if((bits&Traveller.Ore)!=0)return "Break an ore stone with E, open a vault cache or finish a hunt.";
            if((bits&Traveller.Soil)!=0)return "Aim at open land in the wilderness and dig with Z.";
            if((bits&Traveller.Caps)!=0)return "Follow wickhares to red embercaps in the uplands.";
            if((bits&Traveller.Bulbs)!=0)return "Look for blue tide bulbs by ink herons along the shore.";
            if((bits&Traveller.Cakes)!=0)return "Cook a pair of tide cakes beside a sheltered fire.";
            return "";
        }
        void OpenBook(int tab,int row=0){
            DropPreview();kitQuery="";typingKit=false;page=tab;entry=row;kitScroll=new Vector2(0,Mathf.Max(0,row-5)*46);panel="pack";
            me.input=new Order{aim=eye.transform.forward};
            if(guest)Send(me.input);
        }
        void ChoosePiece(int i){
            if(Court||i<0||i>=parts.Length||!Stats(me).Knows(Traveller.Timber))return;
            part=i;panel="";building=true;ghostPart=-1;
        }
        int CampSuggestion(){
            if(pinned>=0&&pinned<recipes.recipes.Length)return pinned;
            var t=Stats(me);
            if(t.water<30&&t.bulbs>0)return 8;
            if(t.water<30&&CampBlock(me,recipes.recipes[1],t)==null)return 1;
            if(t.food<30&&t.cakes>0)return 11;
            if(UnderRoof(me.pos)&&NearCamp(me.pos,"fire",6,out _))return 10;
            if(NearCamp(me.pos,"fire",4,out _))return t.caps>0?9:7;
            if(t.food<30&&t.fruit>0)return 2;
            if(t.water<30)return 1;
            return 0;
        }
        void CampKeys(){
            int n=recipes.recipes.Length;
            if(Input.GetKeyDown(KeyCode.UpArrow))entry=(entry+n-1)%n;
            if(Input.GetKeyDown(KeyCode.DownArrow))entry=(entry+1)%n;
            if(Input.GetKeyDown(KeyCode.P))pinned=pinned==entry?-1:entry;
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))UseRecipe();
        }
        void UseRecipe(){
            var t=Stats(me);var r=recipes.recipes[entry];
            int missing=Needs(r)&~t.Known;
            string reason=missing!=0?Clue(missing):CampBlock(me,r,t);
            if(reason!=null){Flash(reason);return;}
            if(!Stocked(t,r)){Flash("Missing supplies");return;}
            if(guest)Send(new Order{action="camp",option=entry,aim=eye.transform.forward});
            else TrailAction(me,entry);
        }
        void Pack(float x,float y){
            var t=Stats(me);
            float left=x+359;
            Text(x+490,y+(page==0?0:12),440,33,$"{t.wood} timber     {t.fruit} fruit     {t.ore} ore     {t.soil} soil",18,Gold,true);
            if(page==0)Text(x+490,y+31,440,29,$"{t.caps} embercaps      {t.bulbs} tide bulbs      {t.cakes} cakes",17,Pale,true);
            for(int i=0;i<pages.Length;i++)if(Button(x+171*i,y+93,159,pages[i],page==i,40)){
                page=i;entry=0;kitScroll=Vector2.zero;ClearSearch();
            }
            if(page==5){Wardrobe(x,y,t);return;}
            if(page==1||page==4){Kit(x,y,t);return;}
            bool camp=page==0,frame=page==2;
            int count=camp?recipes.recipes.Length:frame?parts.Length:3;
            entry=Mathf.Clamp(entry,0,count-1);
            bool plot=near!=null&&near.action=="plot";
            int phase=plot?Mathf.Min(2,game.chapters[near.area].house):0;
            for(int i=0;i<count;i++){
                string name=camp?recipes.recipes[i].name:
                    frame?captions[i]:i==0?"Raise frame":i==1?"Roof and walls":"Present the key";
                int need=camp?Needs(recipes.recipes[i]):Traveller.Timber;
                bool known=t.Knows(need);
                if(Button(x,y+156+i*(camp?36:frame?47:52),314,name+(known?"":"    ·    Locked"),entry==i,camp?32:frame?41:44))entry=i;
            }
            int wood=0,fruit=0,ore=0,soil=0,required=0;
            string title,desc,action,note="";
            bool ready=true;
            Formula meal=camp?recipes.recipes[entry]:null;
            if(camp){
                var r=meal;
                title=r.name;desc=r.description;action=r.name;
                wood=r.wood;fruit=r.fruit;ore=r.ore;soil=r.soil;required=Needs(r);
                note=$"Food {Mathf.CeilToInt(t.food)}     Water {Mathf.CeilToInt(t.water)}     Heat {Mathf.CeilToInt(t.heat)}     Stamina {Mathf.CeilToInt(t.stamina)}";
                string blocked=CampBlock(me,r,t);
                if(blocked!=null){note=blocked;ready=false;}
            }else if(frame){
                title=captions[entry];desc=joinNotes[entry];wood=price[entry];action="Start building";
                note=entry==7?$"Radius {ecology.wardRadius} m    /    Space wards {ecology.spacing} m apart    /    No upkeep":"Wheel   Change piece     Q   Rotate     Right click   Dismantle";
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
            bool stocked=wood<=t.wood&&fruit<=t.fruit&&ore<=t.ore&&soil<=t.soil&&(!camp||Ingredients(t,meal));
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
            if(camp){Cost(meal.caps,t.caps,"caps");Cost(meal.bulbs,t.bulbs,"bulbs");Cost(meal.cakes,t.cakes,"cakes");}
            Text(left,y+411,629,64,note,18,Dim);
            if(ready&&(stocked||frame)){
                if(Button(left,y+505,338,action,true,51)){
                    if(camp)UseRecipe();
                    else if(frame)ChoosePiece(entry);
                    else{SendUse(near.action,near.index);panel="";}
                }
            }else Text(left,y+505,345,51,missing!=0?"Undiscovered":!stocked?"Missing supplies":camp?"Unavailable":action,19,Dim,true);
            if(camp&&Button(left+353,y+505,194,pinned==entry?"Unpin":"Pin to HUD",pinned==entry,51))pinned=pinned==entry?-1:entry;
            Text(x,y+593,1000,41,camp?"Up / Down    Select        Enter    Use recipe        P    Pin        E    Gather in the field        Alt    Check supplies":"Recipes stay unlocked after you spend materials.    •    E   Gather nearby resources      Z   Dig soil",16,Dim);
        }
    }
}
