using UnityEngine;
using System;
using System.IO;
using System.Linq;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        const string Deep="1F191B",Pale="FFF0CD",Dim="DDD0B5",Blue="3F3330";
        float w,h,cx,cy,uiScale;
        Vector2 scroll,diary;
        int journalTab;
        GUIStyle style;
        Font display,regular,strong;
        void Typography(){
            regular=Resources.Load<Font>("Type/SourceSans3-Regular");
            strong=Resources.Load<Font>("Type/SourceSans3-Semibold");
            display=Resources.Load<Font>("Type/Alegreya-Bold");
        }
        void Fill(float x,float y,float width,float height,string hex,float alpha=1)
        {
            Color c=Dye(hex); c.a=alpha;GUI.color=c;
            GUI.DrawTexture(new Rect(x,y,width,height),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Text(float x,float y,float width,float height,string value,int size=18,string color=Pale,bool bold=false,bool center=false)
        {
            style.font=bold&&size>=24?display:bold?strong:regular;style.fontSize=size<17?size+1:size;style.normal.textColor=Dye(color);
            style.fontStyle=FontStyle.Normal;
            style.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,width,height),value,style);
        }
        bool Button(float x,float y,float width,string label,bool primary=false,float height=45)
        {
            Rect r=new Rect(x,y,width,height);
            bool hover=!probe&&r.Contains(Event.current.mousePosition);
            Fill(x,y,width,height,hover?Light:primary?Gold:Blue,.98f);
            Text(x+8,y,width-16,height,label,17,hover||primary?Deep:Pale,true,true);
            return !probe&&GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void Bar(float x,float y,float width,float ratio,string color)
        {
            Fill(x,y,width,6,Ink);Fill(x,y,width*Mathf.Clamp01(ratio),6,color);
        }
        void OnGUI()
        {
            uiScale=Mathf.Min(Screen.width/1250f,Screen.height/770f);
            w=Screen.width/uiScale;h=Screen.height/uiScale;cx=w*.5f;cy=h*.5f;
            GUI.matrix=Matrix4x4.Scale(new V(uiScale,uiScale,1));
            if(regular==null)Typography();
            if(style==null)style=new GUIStyle(GUI.skin.label){wordWrap=true,richText=false,padding=new RectOffset()};
            if(!playing){Title();return;}
            if(panel==""&&me!=null)Hud();
            else Window();
            if(expires>Time.unscaledTime&&panel!=""&&panel!="tree"&&panel!="intro"&&message!=Place){
                Text(20,h-36,w-40,32,message,16,Gold,true,true);
            }
        }
        void Title()
        {
            float x=82,y=cy-304;
            Fill(0,0,510,h,Deep,.92f);Fill(510,0,2,h,Gold,.64f);
            Text(x,y,410,27,"T H E    S E V E N T H    M I N U T E",15,Gold,true);
            Text(x-4,y+29,428,88,"ASTERFALL",63,Pale,true);
            Fill(x,y+128,52,3,Mint);
            Text(x,y+146,362,69,"A city has been falling for seven hundred years. You have seven minutes of its time left.",20,Dim);
            if(!busy){
                Text(x,y+236,355,25,"CAMPAIGN    /    "+slot+"   •   "+(File.Exists(SaveFile)?"Saved":"New world"),15,Mint,true);
                for(int j=1;j<=3;j++)if(Button(x+(j-1)*119,y+271,110,"0"+j,slot==j,36)){slot=j;error="";}
                if(Button(x,y+325,348,File.Exists(SaveFile)?"Continue offline":"Begin offline",true)){Play();return;}
                if(Button(x,y+380,348,string.IsNullOrEmpty(Application.cloudProjectId)?"Host private LAN party":"Host private campaign"))Connect(false);
                var field=new GUIStyle(GUI.skin.textField){font=regular,fontSize=19,alignment=TextAnchor.MiddleCenter};
                code=GUI.TextField(new Rect(x,y+437,170,44),code,40,field);
                if(code==""&&GUI.GetNameOfFocusedControl()=="")Text(x+3,y+437,164,44,"Invite code",16,Dim,false,true);
                if(Button(x+180,y+437,168,"Join party")&&code.Trim().Length>0)Connect(true);
                if(Button(x,y+495,348,"Quit"))Application.Quit();
            }
            Text(x,y+548,370,76,busy?"Opening connection…":error,15,Light);
            Text(w-384,h-57,352,28,"01    /    THE WINDWARD ISLES",15,Pale,true,true);
        }
        string Chord=>"Any order";
        void Chart(float x,float y){
            Text(x,y+81,586,40,"N   /   THE WINDWARD REACH       •       100 m per ring",15,Gold,true);
            float mx=x+272,my=y+374;
            const float scale=.65f;
            for(int i=1;i<=4;i++)for(int j=0;j<90;j++){
                float angle=j*Mathf.PI/45;
                Fill(mx+Mathf.Sin(angle)*i*65,my+Mathf.Cos(angle)*i*65,2,2,Rock);
            }
            Fill(mx-260,my,520,1,Blue);Fill(mx,my-260,1,520,Blue);
            for(int i=-1;i<CountSites;i++){
                V a=Centre(i);
                float left=mx+a.x*scale,top=my-a.z*scale;
                string label=i<0?"H":(i+1).ToString();
                if(Button(left-16,top-15,32,label,waypoint==i,30))waypoint=i;
            }
            foreach(var b in party.Values){
                V a=b.pos*scale;
                Fill(mx+Mathf.Clamp(a.x,-260,260)-5,my-Mathf.Clamp(a.z,-260,260)-5,10,10,b==me?Red:Mint);
            }
            Text(x+573,y+80,420,39,"SELECT A BEARING",15,Mint,true);
            for(int i=0;i<CountSites;i++){
                V d=Centre(i)-me.pos;
                if(Button(x+573,y+122+30*i,423,(i+1)+"    "+book.tales[i].place+"    /    "+(int)d.magnitude+" m"+(game.chapters[i].anchor?"   •":" "),i==waypoint,27))waypoint=i;
            }
            Text(x+573,y+610,438,37,"H   Hearth at Lantern Ash      M   Close chart",15,Dim);
        }
        void Bearing(){
            if(Court)return;
            if(waypoint>=CountSites)waypoint=0;
            V d=Centre(waypoint)-me.pos;
            if(d.magnitude<11)return;
            float a=V.SignedAngle(V.ProjectOnPlane(heading,U),V.ProjectOnPlane(d,U),U);
            string name=waypoint<0?"Lantern Ash":book.tales[waypoint].place;
            Fill(cx-148,23,296,36,Deep,.82f);
            Text(cx-144,23,288,36,(a< -12?"<   ":"")+name+"   "+(int)d.magnitude+" m"+(a>12?"   >":""),16,Gold,true,true);
            Fill(cx-3+Mathf.Clamp(a,-90,90)*1.5f,56,6,6,Mint);
        }
        string Objective()
        {
            if(Aloft)return quest.relic?"Relic secured   /   B   Workshop":quest.warden?"Recover "+ruins.sites[region].relic:quest.balanced?"Defeat "+ruins.sites[region].warden:"Read the side tablets and balance the three scales";
            if(region==-2)return "Break the guardian • reflect its fire with Lens";
            if(region==-4)return game.ending<0?Guidance(me)+"  •  "+Stats(me).Count(game.seals)+" / 3":fate.name+"  •  Walk north to the hearth";
            if(district){
                if(!quest.anchor)return progress<3?"Tune the shrines in any order   ("+progress+"/3)":"Claim the record between the north flags";
                if(!quest.dead&&quest.resolution==0)return "Bring the record back to "+tale.npc;
                if(quest.resolution==1&&!quest.chest)return tale.secret;
                return quest.hunted?"M   Chart another destination":"Optional hunt  /  "+tale.hunt;
            }
            if(game.ending>=0)return fate.name+"   /   Free exploration";
            int n=game.Anchors(city?1:0);
            if(!city&&age!=null)return "Enter the returned city";
            return n<4?"Recover "+(city?"city":"island")+" anchors     "+n+" / 4":city?"Take the southern road to the court":"Follow the lantern road south to the guardian";
        }
        void Hud()
        {
            var p=Stats(me);
            bool bell=district&&InsideBell(me)==region;
            bool detail=FieldDetail;
            if(me.reaction>0){
                float a=.65f*me.reaction/.22f;
                float right=V.Dot(me.recoil,eye.transform.right);
                if(Mathf.Abs(right)>.45f)Fill(right<0?w-8:0,0,8,h,Red,a);
                else Fill(0,V.Dot(me.recoil,eye.transform.forward)>0?h-8:0,w,8,Red,a);
            }
            Fill(cx-5,cy,11,1,Pale);Fill(cx,cy-5,1,11,Pale);
            Dial(p);
            bool supplies=!Court&&(detail||p.fed>0||Mathf.Min(p.food,p.water,p.heat)<30);
            if(supplies)ProvisionHud(p);
            if(pinned>=0&&!building){
                float y=h-(supplies?322:234);
                Fill(24,y,376,80,Deep,.91f);
                Text(36,y+2,352,76,recipes.recipes[pinned].description,16,Gold,true);
            }
            if(building){WorkshopHud();return;}
            if(bell)BellStatus();
            else{
                if(Aloft)Evidence();else Bearing();
                Fill(24,22,416,71,Deep,.82f);
                Text(39,26,394,26,Aloft?ruins.sites[region].name:Place,19,Gold,true);
                Text(39,51,385,38,Objective(),16);
                if(district&&!Aloft&&detail)BellStatus();
            }
            if(Tempest||Storm&&Pulse>24||echoUntil>clock){
                Fill(w-237,22,211,38,Deep,.86f);
                Text(w-234,22,205,38,Tempest?"Storm   •   Seek shelter":echoUntil>clock?"Echo bridge   "+Mathf.CeilToInt(echoUntil-clock)+" s":"Storm in "+Mathf.CeilToInt(31-Pulse)+" s",16,Gold,true,true);
            }
            WeatherHud();
            foreach(var b in bodies.Values){
                if(!b.live||b==me||(!b.foe&&!b.human)||b.guard&&b.home==region&&Aloft)continue;
                V q=eye.WorldToScreenPoint(b.pos+b.up*(b.kind==3?4:b.kind==2?2.45f:1.55f));
                if(q.z<.3f||q.z>35||Blocked(me,b))continue;
                float x=q.x/uiScale,y=h-q.y/uiScale;
                if(x<104||x>w-104||y<115||y>h-105)continue;
                bool focused=Mathf.Abs(x-cx)<115&&Mathf.Abs(y-cy)<192;
                if(b.kind==1&&!focused&&b.windup<=0&&b.hp==b.limit)continue;
                if(b.kind==1&&focused)Text(x-110,y-27,220,24,guide.species[b.species].name,15,b.windup>0?Gold:Pale,true,true);
                if(b.kind==2||b.kind==3||b.human){
                    string name=b.human?Who(b.owner):b.kind==3?"THE KEEPER OF SEVEN":b.guard?ruins.sites[b.home].warden:book.tales[b.home].hunt;
                    if(!b.human)name+="    /    Tier "+Threat(b);
                    Text(x-183,y-28,366,26,name,16,!b.human&&Threat(b)>designs.arms[p.weapon].tier?Gold:Pale,true,true);
                }
                if(b.windup>0)Bar(x-46,y+8,92,b.windup/.62f,Gold);
                Bar(x-46,y,92,b.hp/(float)b.limit,b.human?Mint:Red);
            }
            FieldCard(p,detail);
            if(game.lessons!=0){
                if((game.lessons&(1<<lesson))==0)lesson=FirstSchool();
                if(detail)Text(w-282,h-170,256,33,"Y   "+schools[lesson]+"     U   Switch",16,Mint,true,true);
            }
            if(detail){
                Fill(cx-273,h-80,546,51,Deep,.87f);
                Text(cx-270,h-79,540,49,"M   Map     J   Journal     K   Creatures     T   Echo     N   Build",16,Pale,true,true);
                foreach(var m in points){
                    if(!m.model.activeSelf||m==near||V.Distance(me.pos,m.pos)>17||m.action=="open")continue;
                    V q=eye.WorldToScreenPoint(m.pos+U*2.35f);
                    if(q.z<.3f)continue;
                    float x=q.x/uiScale,y=h-q.y/uiScale;
                    if(x<30||x>w-30||y<126||y>h-125)continue;
                    Fill(x-3,y-3,6,6,Gold);
                }
            }
            string prompt=near!=null?Prompt(near):closeSupply?"E    "+harvestNames[closeSupply.kind]+
                (closeSupply.kind>=2?"":"     "+closeSupply.blows+" / "+blows[closeSupply.kind]):null;
            if(near==null&&BedReach(me,out int bed))prompt="E    Wayfarer bed    /    "+(Shelter(me,bed)??"Sheltered");
            else if(near==null&&WardReach(me,out int ward))prompt=WardPrompt(ward);
            bool hint=prompt==null;
            bool ferryCue=near?.action=="ferry";
            if(hint&&!detail&&!Court&&me.combat<=0){
                prompt=FerryHint();
                ferryCue=prompt!=null;
            }
            if(prompt!=null&&hint&&me.anchored)hint=false;
            if(hint&&prompt==null&&!detail&&!me.anchored&&!Aloft&&!Court&&me.combat<=0){
                bool covered=UnderRoof(me.pos);
                if(covered&&NearCamp(me.pos,"fire",6,out _))prompt="Sheltered fire    /    B    Camp kitchen";
                else if(covered)prompt="Sheltered    /    Rest to conserve food";
                else if(NearCamp(me.pos,"fire",4,out var stove)){
                    bool home=NearCamp(Position(stove),"shelter",8,out _)||NearCamp(Position(stove),"gable",8,out _);
                    prompt=home?"B    Cook   /   Step inside to pack meals":"B    Cook   /   Pitch a tent nearby to pack meals";
                }
                else prompt=FieldHint(p);
            }
            if(prompt!=null&&(!bell||BellSurface(me,region)<0||quest.bells==3)){
                float top=hint&&!(turnLine!=null&&turnLine.visible)?h-79:cy+81;
                // Keep the salt trail, traveller and projected landing in one clear view.
                if(ferryCue&&!first&&!closeView)top=108;
                float half=prompt.Length>43?300:194;
#if ASTER_QA || UNITY_EDITOR
                if(probe&&ferryCue&&Event.current.type==EventType.Repaint){
                    ferryCueFrame=Time.frameCount;
                    ferryCueRect=new Rect(cx-half,top,half*2,37);
                }
#endif
                Fill(cx-half,top,half*2,37,Deep,.9f);
                Text(cx-half+3,top,half*2-6,37,prompt,17,Gold,true,true);
            }
            if(Time.unscaledTime<expires&&message!=Place){
                Fill(cx-287,h-165,574,56,Deep,.88f);
                Text(cx-280,h-165,560,56,message,16,Pale,true,true);
            }
        }

        void ProvisionHud(Traveller t){
            float y=h-234;
            Fill(24,y,376,79,Deep,.94f);
            void Gauge(int i,string name,float value,string pigment){
                float x=38+119*i;
                if(value<30)pigment="FF987F";
                Text(x,y+3,111,25,name+"   "+Mathf.CeilToInt(value),16,pigment,true);
                Bar(x,y+30,103,value*.01f,pigment);
            }
            Gauge(0,"Food",t.food,"EFC075");Gauge(1,"Water",t.water,"81CFCB");Gauge(2,"Heat",t.heat,"E89168");
            string tip=t.empty>0?(me.combat>0?"Hunger paused during combat":UnderRoof(me.pos)?"Sheltered   •   Safe from hunger":
                t.empty<Traveller.Grace?"Eat or drink in "+Mathf.CeilToInt(Traveller.Grace-t.empty)+" s   •   B   Camp":"Find shelter   •   B   Eat or refill"):
                t.heat<25?"Seek fire or shelter to warm up":t.water<30?"B   Refill at a tent, the tide or the hearth":
                t.food<30?"B   Camp   /   Eat fruit or a cooked meal":t.fed>0?"Well fed    •    "+Mathf.CeilToInt(t.fed)+" s    /    Faster recovery":"B   Camp    /    Food and water";
            Text(38,y+40,355,35,tip,16,Pale,true);
        }
        string FieldHint(Traveller t){
            float best=15*15;
            string hint=null;
            foreach(var a in wild.Values){
                if(t.Knows(a.bird?Traveller.Bulbs:Traveller.Caps)||!meadows.ContainsKey((a.id&~1)/2))continue;
                V q=a.p+U*(a.bird?1:.5f);
                float d=(me.pos-q).sqrMagnitude;
                if(d>best||V.Dot((q-eye.transform.position).normalized,eye.transform.forward)<.88f||
                    Physics.Linecast(me.pos,q,~0,QueryTriggerInteraction.Ignore))continue;
                hint=a.bird?"Ink herons feed near blue tide bulbs":"Wickhares lead you to red embercaps";
                best=d;
            }
            return hint;
        }
        string Prompt(Point m){
            if(m.action=="ferry")return FerryPrompt(m.index);
            if(m.action=="plot")return "E    /    "+BuildingLabel(m.area,m.index);
            if(m.action!="seal"&&m.action!="hub")return "E    /    "+m.label;
            if(game.ending>=0)return fate.name;
            if(m.action=="hub")return Settlement==0?"6 + Q   /   Draw a cable":Settlement==6?"5 + Q   /   Spin flywheel":"E   /   "+m.label;
            string name=Inscription(m.index);
            return Settlement switch {
                3=>"4 + Q   /   Crush gun",
                5=>(anchors[m.index]+1)+" + Q   /   "+name,
                8=>"7 + Q then T   /   Close echo",
                9=>"T   /   "+name,
                _=>"E   /   "+name
            };
        }
        int FirstSchool(){for(int i=0;i<4;i++)if((game.lessons&(1<<i))!=0)return i;return 0;}
        string Who(string name)
        {
            if(name==null)return "";
            if(me!=null&&me.owner==name)return "You";
            return name.Length>12?"Crew "+name.Substring(name.Length-4):name;
        }
        void Window()
        {
            if(panel=="rest"){RestWindow();return;}
            if(panel=="talk"&&district&&!quest.dead){Interview();return;}
            Fill(0,0,w,h,Deep,.55f);
            float x=cx-510,y=cy-322;
            Fill(x-38,y-24,1096,692,Deep,.975f);
            Fill(x,y+74,1018,1,Rock);
            string title=panel=="guide"?"The field guide":panel=="pack"?"Crafting & building":panel=="map"?"The tide chart":panel=="talk"&&district?tale.npc:panel=="tree"?"The weight of your choices":panel=="intro"?"A bell beneath the sky":panel=="read"?"A witness in stone":panel=="ending"?fate.name:panel=="decision"?"Beyond this point":panel=="kill"?"A life, once":panel=="help"?"Field manual":panel=="waiting"?"Joining the expedition":panel=="journal"?"Field journal":"Campaign";
            Text(x,y,940,57,title,37,Pale,true);
            if(Button(x+947,y+6,72,"ESC",false,39)){if(panel=="waiting")Home();else panel="";return;}
            if(panel=="guide"){Catalogue(x,y);return;}
            if(panel=="pack"){Pack(x,y);return;}
            if(panel=="map"){Chart(x,y);return;}
            if(panel=="tree"){TreeView(x,y);return;}
            if(panel=="journal"){Journal(x,y);return;}
            if(panel=="waiting"){Text(x,y+100,930,90,"Receiving the host's world…");return;}
            if(panel=="pause"){
                Text(x,y+87,850,55,(online?"Shared session • simulation continues   "+invite:"Offline • paused")+"     /     "+Place,20,Mint);
                if(invite!=""&&Button(x,y+405,427,"Copy invitation")){GUIUtility.systemCopyBuffer=invite;Flash("Invitation copied");}
                if(Button(x,y+168,427,"Resume",true))panel="";
                if(Button(x,y+224,427,"Journal"))panel="journal";
                if(Button(x,y+280,427,"Controls"))panel="help";
                if(Button(x,y+336,427,guest?"Leave party":"Save and return to title")){Home();return;}
                Text(x+550,y+168,360,40,"Mouse sensitivity",19);
                sens=GUI.HorizontalSlider(new Rect(x+550,y+220,416,30),sens,.45f,5);
                Text(x+550,y+275,360,40,"Sound",19);
                AudioListener.volume=GUI.HorizontalSlider(new Rect(x+550,y+326,416,30),AudioListener.volume,0,1);
                if(Button(x+550,y+384,416,"Reduced motion     /     "+(reducedMotion?"On":"Off"),reducedMotion)){
                    reducedMotion=!reducedMotion;
                    PlayerPrefs.SetInt("reducedMotion",reducedMotion?1:0);
                }
                Text(x+552,y+439,416,64,"Slower gravity turns, steady aiming marks and less hand movement.",17,Dim);
                PlayerPrefs.SetFloat("volume",AudioListener.volume);PlayerPrefs.SetFloat("sens",sens);
                return;
            }
            if(panel=="intro"||panel=="help"){
                Text(x,y+91,1005,105,panel=="intro"?"On the morning the capital fell, every clock above it began to run fast. Seven centuries later, the same bell is still ringing below. A surveyor on Saltwind Quay says her daughter is ringing it. Read the sign on the amber tree. The north road runs past it. Press M to chart a different course.":"B opens crafting. N opens construction. E gathers up close. Hold Alt for bearings. K lists creatures. M opens the chart. H recalls you. Z digs soil and X raises earth. T restores a bridge. G turns gravity toward a surface. R releases.",21,Light);
                string[] lines={"WASD    Move       Shift    Sprint","Space    Jump / hold to glide","F    Grapple dash      C    Slide / slam","G    Aim for a new floor      R    World down","V    View      Wheel    Zoom","E    Interact      J    Journal      Esc    Menu","Left click    Primary       Right click    Rifle","1–8 / Alt + wheel    Select field      Q    Cast","Repel, pull, suspend or crush your target.","Orbit debris or tether a teammate toward you.","Lens reflects shots. Horizon collapses a field.","Storms drain stability. Stand beside beacons."};
                for(int j=0;j<lines.Length;j++)Text(x+515*(j/6),y+232+j%6*49,506,46,lines[j],18,j%2==0?Mint:Pale);
                if(Button(x,y+573,390,panel=="intro"?"Step onto the islands":"Continue",true))panel="";
                if(panel=="help"&&Button(x+416,y+573,278,"Weapons and relics"))OpenBook(1,Stats(me).weapon);
                if(panel=="help"&&Button(x+714,y+573,264,"Compare armor"))OpenBook(5,Stats(me).coat);
                return;
            }
            if(panel=="decision"){
                Text(x,y+100,1000,165,choice==-2?"For seven centuries the guardian has carried our weight. Breaking it will return the capital. The moorings we leave behind decide where it lands.\n\nCurrent forecast    /    "+book.ages[game.Forecast()].name:age.fates[choice].order+"\n\n"+age.fates[choice].price,24);
                if(choice!=-2)Text(x,y+284,980,93,remedy[2*game.age+choice],20,Mint);
                Text(x,y+390,980,110,"This choice binds everyone in the campaign. Each traveller stays where they are.",19,Gold);
                if(Button(x,y+565,400,choice==-2?"Enter the guardian's court":"Commit to "+age.fates[choice].name,true)){SendUse(choice==-2?"gate":"choice",choice);panel="";}
                return;
            }
            if(panel=="ending"){
                Text(x,y+96,990,100,age.intro,21,Mint);
                Text(x,y+205,985,211,fate.story,23);
                Text(x,y+446,980,73,"Lasting effect   /   "+fate.effect,20,Gold,true);
                if(Button(x,y+563,440,"Keep exploring",true))panel="";
                return;
            }
            if(!district){panel="";return;}
            if(panel=="read"){Archive(x,y);return;}
            if(quest.dead){panel="";return;}
            if(panel=="sell"){
                Text(x,y+130,987,146,"Hand the evidence to the fleet? "+tale.npc+" will lose the record. Your party will forfeit the blessing and the coffer.",24);
                if(Button(x,y+515,380,"Sell for six ore")){SendUse("sell",dialog);panel="";}
                if(Button(x+400,y+515,380,"Keep the record",true))panel="talk";
                return;
            }
            if(panel=="kill"){
                Text(x,y+130,987,146,"Kill "+tale.npc+"? Their voice and unfinished personal quest will be lost to every player. The anchors will still work.",24);
                if(Button(x,y+515,380,"Kill "+tale.npc)){SendUse("kill",dialog);panel="";}
                if(Button(x+400,y+515,380,"Stay your hand",true))panel="talk";
                return;
            }
            panel="";
        }
        void Interview(){
            float x=w-650,y=cy-309;
            Fill(x-33,y-25,647,665,Deep,.95f);
            Fill(x-33,y-25,3,665,Gold);
            Text(x,y,575,34,tale.place.ToUpperInvariant(),16,Gold,true);
            Text(x,y+38,576,54,tale.npc,40,Pale,true);
            Text(x,y+96,575,34,tale.title,21,Mint);
            Fill(x,y+145,573,1,Rock);
            string voice=quest.resolution==1?tale.thanks:quest.resolution==2?tale.betrayed:tale.plea;
            Text(x,y+154,569,118,voice,21);
            string lead=quest.resolution==1?tale.secret+"  "+tale.buff:quest.resolution==2?"The fleet paid six ore for your silence.":quest.anchor?tale.proof:"Find the "+tale.record+". Tune the three shrines in any order.";
            Text(x,y+277,569,97,lead,18,Gold);
            Text(x,y+374,569,86,Reaction(region),17,Mint);
            if(quest.anchor&&quest.resolution==0){
                if(Button(x,y+464,570,"Return the record • "+tale.buff,true))SendUse("give",dialog);
                if(Button(x,y+515,570,"Sell to the fleet • 6 ore"))panel="sell";
            }
            if(!quest.anchor||quest.resolution!=0)
                Text(x,y+468,563,89,quest.house==3?"Home   /   "+lots[quest.lot-1]+" cottage. Find me by the stove after dark.":"Look for the two survey posts south of the archive. Nine timber will make a home here.",17,Gold);
            if(Button(x,y+572,275,"Leave",true))panel="";
            if(Button(x+290,y+572,280,"Draw your blade"))panel="kill";
        }
        void Journal(float x,float y)
        {
            string[] tabs={"Quests","History","Equipment","Choices"};
            for(int j=0;j<4;j++)if(Button(x+253*j,y+93,241,tabs[j],journalTab==j,40)){
                journalTab=j;diary=Vector2.zero;
            }
            if(journalTab==3){
                if(age!=null){panel="tree";journalTab=0;}
                else{
                    Text(x,y+152,1000,75,"If the guardian fell now    /    "+book.ages[game.Forecast()].name,23,Gold,true);
                    for(int i=0;i<5;i++)Text(x,y+237+i*55,950,45,(i+1)+"     "+book.ages[i].condition+"      /      "+book.ages[i].name,19,i==game.Forecast()?Mint:Pale);
                    Text(x,y+538,951,59,"The first matching line decides the landing. The tree freezes when the guardian falls.",18,Dim);
                }
                return;
            }
            var p=Stats(me);
            if(journalTab==2){
                Text(x,y+175,960,56,"Rank "+p.ranks+"   /   "+p.ore+" ore   /   "+Mathf.RoundToInt(p.Power*100)+"% power",24,Gold,true);
                Text(x,y+246,990,56,"Temper at the anvil in either hub for "+p.Cost+" ore. Optional hunts grant 3 ore. A coffer grants 2 ore and lasting power.",18);
                for(int j=0;j<8;j++)Text(x,y+317+j*36,990,34,p.Bonus(j)+"    "+book.tales[j].buff,18,p.Bonus(j)>0?Mint:Dim);
                if(game.ending>=0&&Button(x+630,y+497,350,"Revisit the ending"))panel="ending";
                return;
            }
            if(journalTab==1){
                diary=GUI.BeginScrollView(new Rect(x,y+154,1010,457),diary,new Rect(0,0,972,game.journal.Count*78+55));
                for(int j=0;j<game.journal.Count;j++)Text(4,j*78,950,75,game.journal[game.journal.Count-j-1],17,j%2==0?Light:Dim);
                GUI.EndScrollView();return;
            }
            int n=age==null?8:16;
            diary=GUI.BeginScrollView(new Rect(x,y+156,1010,457),diary,new Rect(0,0,972,n*115+6));
            for(int i=0;i<n;i++){
                var t=book.tales[i];var c=game.chapters[i];float top=i*115;
                string status=c.dead?"Deceased":c.resolution==2?"Betrayed":c.resolution==1?"Trusted":c.anchor?"Record held":"Seeking "+t.record;
                string info=c.chest?"Coffer claimed":c.resolution==1?t.secret:c.dead?"The anchor still responds to the shrines.":c.spoken?t.plea:"Speak to "+t.npc+".";
                Text(5,top,960,36,(i+1)+"    "+t.place+"   /   "+t.npc+"   •   "+status,19,district&&i==region?Gold:Mint,true);
                Text(5,top+33,960,46,info,16);
                Text(5,top+78,950,30,(c.anchor?"Anchor secured":"Shrines    "+p.Count(c.tuned)+" / 3")+"      /      "+(c.hunted?"Vanquished  ":"Optional  ")+t.hunt,15,Dim);
                Fill(0,top+110,962,1,Blue);
            }
            GUI.EndScrollView();
        }
        void TreeView(float x,float y)
        {
            var past=game.firstAct;
            if(past==null||past.Length!=8){panel="";return;}
            Text(x,y+82,990,43,"ACT I    /    THE MOMENT THE GUARDIAN FELL",15,Gold,true);
            for(int j=0;j<8;j++){
                var t=book.tales[j];var c=past[j];
                float row=y+134+j*50;
                Fill(x,row,428,45,Blue);
                string status=c.resolution==1?Who(c.decisionBy)+" helped":c.resolution==2?Who(c.decisionBy)+" betrayed":c.anchor?"Record kept":c.spoken?"Promise open":"Unmet";
                if(c.dead)status=c.resolution==0?"Killed by "+Who(c.killer):status+", then slain by "+Who(c.killer);
                Text(x+10,row,98,45,t.npc,17,Light,true);
                Text(x+105,row,239,45,status,15,c.dead?Red:c.resolution==1?Mint:Pale);
                Text(x+345,row,80,45,c.hunted?"Hunt won":"—",14,Dim);
                Fill(x+428,row+22,26,2,Rock);
            }
            Fill(x+453,y+156,2,352,Rock);
            Fill(x+454,y+332,46,2,Gold);
            Fill(x+499,y+166,2,333,Rock);
            Fill(x+499,y+166+Math.Min(2,game.age)*83,3,Math.Abs(2-game.age)*83+3,Gold);
            for(int j=0;j<5;j++){
                var a=book.ages[j];float row=y+137+j*83;
                bool selected=j==game.age;
                Fill(x+499,row+29,25,selected?4:2,selected?Gold:Rock);
                Fill(x+524,row,486,65,selected?Gold:Blue,selected?1:.64f);
                Text(x+535,row,230,65,a.name,20,selected?Deep:Dim,true);
                Text(x+764,row,239,65,a.condition,16,selected?Deep:Dim);
            }
            Text(x,y+540,696,30,ForecastReason()+"   /   "+age.name,17,Gold,true);
            Text(x,y+571,696,67,age.intro,17);
            if(Button(x+738,y+567,270,"Continue",true))panel="";
        }
    }
}
