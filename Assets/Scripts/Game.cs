using UnityEngine;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        readonly IWorldStore saves=new WorldStore();
        Chronicle book;
        internal Campaign game=new Campaign();
        Camera eye;
        AudioSource audioOut;
        Material sky;
        bool playing,guest,first,reducedMotion,announce,online,busy,needsSync;
        string panel="home",message="",code="",invite="",error="";
        int local,slot=1,selected,pending=99,choice,dialog;
        float expires,sens=2.2f,pitch=12,elapsed;
        double worldSeconds;
        // Keep the existing save and packet format. Never quantize each fixed step.
        float clock { get=>(float)worldSeconds; set=>worldSeconds=value; }
        void AdvanceClock(float seconds){worldSeconds+=seconds;}
        V heading=F,axis=U;
        Point near;
        string SaveFile=>Path.Combine(Application.persistentDataPath,"Skyward-"+slot+".json");
        bool Frozen=>!playing||(!online&&panel!="");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(FindFirstObjectByType<Game>()==null)new GameObject("Asterfall").AddComponent<Game>();
        }
        void Awake()
        {
            Application.targetFrameRate=90;
            QualitySettings.shadowDistance=66;QualitySettings.shadows=ShadowQuality.All;
            QualitySettings.antiAliasing=4;
            ecology=JsonUtility.FromJson<HabitatSettings>(Resources.Load<TextAsset>("Habitats").text);
            ecology.Validate();
            guide=JsonUtility.FromJson<Bestiary>(Resources.Load<TextAsset>("Bestiary").text);
            designs=JsonUtility.FromJson<Armory>(Resources.Load<TextAsset>("Armory").text);
            ruins=JsonUtility.FromJson<Ruins>(Resources.Load<TextAsset>("Ruins").text);
            recipes=JsonUtility.FromJson<Workshop>(Resources.Load<TextAsset>("Recipes").text);
            book=JsonUtility.FromJson<Chronicle>(Resources.Load<TextAsset>("Chronicle").text);
            eye=Camera.main;
            if(!eye){eye=new GameObject("Main Camera").AddComponent<Camera>();eye.tag="MainCamera";eye.gameObject.AddComponent<AudioListener>();}
            eye.nearClipPlane=.055f;eye.farClipPlane=310;
            // Keep terrain and architecture visible. Woodland beyond this distance is lost in fog.
            var distances=eye.layerCullDistances;
            distances[CopseLayer]=135;
            eye.layerCullDistances=distances;
            eye.fieldOfView=70;
            audioOut=eye.gameObject.AddComponent<AudioSource>();Air();
            AudioListener.volume=PlayerPrefs.GetFloat("volume",.55f);
            reducedMotion=PlayerPrefs.GetInt("reducedMotion",0)!=0;
            sens=PlayerPrefs.GetFloat("sens",2.2f);
            sky=new Material(Resources.Load<Shader>("Sky"));RenderSettings.skybox=sky;
            var sun=new GameObject("Evening").AddComponent<Light>();
            sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(22,-41,0);Shader.SetGlobalFloat("_SkyLight",1);
            sun.intensity=1.15f;RenderSettings.sun=sun;
            Scene(-1);
        }
        void Scene(int where,bool resume=false)
        {
            var members=party.Values.Select(p=>(id:p.id,name:p.owner)).ToList();
            if(!guest)ResetRest("");
            DropPreview();ClearWildlife();ClearReach();camps.Clear();indexWorld=null;fires.Clear();embers=null;EnableCampLight(false);
            if(stage){
                foreach(var f in stage.GetComponentsInChildren<MeshFilter>(true))
                    if(f.sharedMesh&&f.sharedMesh.name=="Copse")Destroy(f.sharedMesh);
                stage.gameObject.SetActive(false);Destroy(stage.gameObject);
            }
            stage=new GameObject("The Reach").transform;
            fieldArt.Clear();eddies.Clear();fields.fields.Clear();
            if(where==-2)game.battle=true;
            game.location=where;serial=100;pending=99;
            points.Clear();bodies.Clear();party.Clear();near=null;heading=F;axis=U;pitch=12;
            Terrain();
            if(playing)CampModels();
            if(playing&&!guest){
                if(members.Count==0)members.Add((0,"Keeper"));
                foreach(var m in members)AddPlayer(m.id,m.name,resume);
                StreamGround(true);Survey();
                if(Encounter!=99&&game.ending<0){context=Encounter;Populate();context=99;}
            }
            Refresh();
            if(playing){
                panel=announce?"tree":"";
                announce=false;Flash(Place);
                Save();
            }
        }
        void AddPlayer(int id,string player,bool resume=true)
        {
            ResetRest("The crew changed");
            var p=game.Player(player);
            for(int j=0;j<16;j++)game.Reward(p,j);
            var start=Centre(region)+U*1.35f+R*(party.Count*1.25f);
            if(resume&&p.placed)start=new V(p.x,p.y,p.z);
            var actor=Spawn(0,start,id,player);
            if(resume&&p.hasVitals){
                actor.hp=Math.Min(actor.limit,p.vitality);actor.stable=p.stability;
                actor.dry=p.manaDelay;actor.RestoreHit(Time.time,p.armorDelay);
            }
            Rescale();
            if(!chunks.ContainsKey(Tile(start)))LandTile(Tile(start));
        }
        void Refresh()
        {
            VaultDoors();
            for(int i=0;i<CountSites;i++)SyncHome(i);
            foreach(var m in points)m.model.SetActive(m.Active(this));
            foreach(var b in party.Values){
                b.limit=Stats(b).Life+(game.ending==9?45:0);
                b.hp=Math.Min(b.hp,b.limit);
            }
        }
        void Play()
        {
            if(!guest){
                try{
                    game=probe?new Campaign():saves.Load(SaveFile);
                }catch(Exception e){error=e.Message;return;}
            }
            if(!guest&&!probe){Roster();habitatRoll=GuidSeed()%360;}
            playing=true;panel="";clock=game.time;local=0;party.Clear();
            Scene(game.location,true);
            if(!guest && game.journal.Count==0 && game.Anchors(0)==0)panel="intro";
        }
        void Save()
        {
            if(guest||!playing)return;
            needsSync=true;
            foreach(var p in game.players)p.Discover();
            string path;
            if(probe){
#if ASTER_QA || UNITY_EDITOR
                if(probeDestination==null)return;
                path=probeDestination;
#else
                return;
#endif
            }else path=SaveFile;
            SnapshotWorld();
            try{
                saves.Commit(path,game);
#if ASTER_QA || UNITY_EDITOR
                if(probe)probeCommits++;
#endif
            }catch(Exception ex){Flash("Save error: "+ex.Message);Debug.LogError(ex);}
        }
        void SnapshotWorld(){
            game.time=clock;
            if(pending==99)foreach(var b in party.Values)Remember(b);
        }
        void Remember(Body b){
            var p=Stats(b);var a=b.grounded&&V.Dot(b.up,U)>.98f?b.pos:b.checkpoint;
            if(Mathf.Abs(a.x)>3000||Mathf.Abs(a.z)>3000||a.y< -17||a.y>230)return;
            p.placed=true;p.x=a.x;p.y=a.y;p.z=a.z;
            p.hasVitals=true;p.vitality=Math.Clamp(b.hp,1,b.limit);
            p.stability=Mathf.Clamp(b.stable,0,100);p.manaDelay=Mathf.Clamp(b.dry,0,3);
            p.armorDelay=b.ArmorDelay(Time.time);
        }
        void OnApplicationQuit(){Save();}
        void Home()
        {
            Save();StopNet();unfocused=false;playing=false;guest=online=false;game=new Campaign();
            invite="";panel="home";Scene(-1);Time.timeScale=1;AudioListener.pause=false;
        }
        void Flash(string line){message=line;expires=Time.unscaledTime+3.4f;}
        void Change(string what,Body actor,string line)
        {
            var pack=Stats(actor);
            int before=pack.weapons,oldRelics=pack.relics;
            if(!game.Change(region,what,actor.owner))return;
            for(int i=1;i<designs.arms.Length;i++)if(((before^pack.weapons)&(1<<i))!=0){
                string prize="Received "+designs.arms[i].name+"    •    B   Weapons";
                game.Note(prize);line+="    "+prize;
            }
            if(pack.relics!=oldRelics)line+="    New relic    •    B   Relics";
            game.Note(actor.owner+" • "+tale.npc+" / "+line);
            Refresh();Flash(line);Tone(670);Save();
        }
        Point Nearest(Body b){
            Point found=null;float best=3.15f*3.15f;
            foreach(var m in points){
                float d=(b.pos-m.pos-U).sqrMagnitude;
                if(d>=best||!m.Active(this))continue;
                if(m.action=="talk"&&Physics.Linecast(b.pos,m.pos+U,out var obstacle,~0,QueryTriggerInteraction.Ignore)
                    &&obstacle.collider.gameObject!=m.model&&obstacle.rigidbody!=b.rb)continue;
                best=d;found=m;
            }
            return found;
        }
        void Use(Body b,string verb,int index,int expectedStage=0)
        {
            var m=Nearest(b);
            if(m==null || index!=m.index || (verb!=m.action&&!(m.action=="talk"&&(verb=="give"||verb=="sell"||verb=="kill")))){
                if(verb=="ferry")Feedback(b,game.ferry==4?"Locker already claimed":"Step closer to the scale");
                return;
            }
            if(m.action=="plot"&&b!=me&&expectedStage!=m.area*4+game.chapters[m.area].house)return;
            int old=context;context=m.area;
            try{ApplyUse(b,m,verb,index);}finally{context=old;}
        }
        void ApplyUse(Body b,Point m,string verb,int index)
        {
            switch(verb){
                case "trace":case "cache":case "dial":case "balance":case "relic":case "stairs":
                    VaultAct(b,verb,index);break;
                case "ferry":FerryUse(b,index);break;
                case "ash":
                    if(!game.journal.Contains(AshNote)){game.Note(AshNote);Save();}
                    break;
                case "plaque":Flash(chimes[index].clue);break;
                case "bellchest":
                    if(quest.bells!=3){Flash("Solve the three bells first");break;}
                    if(quest.windCache)return;
                    quest.windCache=true;
                    foreach(var traveller in game.players)game.Reward(traveller,index);
                    game.Note(tale.place+" • The storm chest held six timber and four ore.");
                    Flash("Storm chest   /   +6 timber    +4 ore");Refresh();Save();break;
                case "plot":RaiseHome(b,m.area,index);break;
                case "gate":
                    if(index!=-2||game.battle||game.age>=0||game.Anchors(0)<4){Flash("Recover four anchors to face the guardian");return;}
                    game.battle=true;pending=-2;break;
                case "choice":
                    if(game.Begin(index)){pending=-4;Save();}else Flash("Recover four city anchors first");break;
                case "forge":
                    if(Stats(b).Forge()){Refresh();Save();Flash("Gear tempered");Tone(340);}else Flash("Need "+Stats(b).Cost+" ore or at maximum rank");
                    break;
                case "rune":
                    if(quest.anchor||(quest.tuned&(1<<index))!=0)return;
                    quest.tuned|=1<<index;PulseQuest(b,m);
                    int count=Stats(b).Count(quest.tuned);
                    Flash(count==3?"Seal broken":"Resonance "+count+" / 3");Tone(300+count*150);Save();
                    break;
                case "anchor":
                    if(quest.tuned!=7){Flash("Find the three shrines in any order");return;}
                    Change(verb,b,tale.proof);break;
                case "talk":Change(verb,b,tale.plea);break;
                case "read":PulseQuest(b,m);Learn(region);Change(verb,b,tale.history);Save();break;
                case "give":Change(verb,b,tale.thanks+"  "+tale.buff);break;
                case "sell":Change(verb,b,tale.betrayed+"  +6 ore");break;
                case "kill":Change(verb,b,"Killed in "+tale.place);Spark(m.pos+U,Red,20);break;
                case "open":PulseQuest(b,m);Change(verb,b,"Coffer • +2 ore and +3.5% power");break;
                case "seal":case "hub":Ritual(b,-1);break;
            }
        }
        void SendUse(string action,int id)
        {
            if(guest){
                int phase=action=="plot"&&near!=null?near.area*4+game.chapters[near.area].house:0;
                Send(new Order{action=action,option=id,key=phase,building=building});
            }else Use(me,action,id);
        }
        void Interact()
        {
            if(near==null&&BedReach(me,out int bed)){
                OpenRest(bed);return;
            }
            if(near==null&&WardReach(me,out int ward)){
                var command=new Order{action="ward",option=ward,revision=game.buildRevision};
                if(guest)Send(command);else ToggleWard(me,command);
                return;
            }
            int room=InsideBell(me);
            if(room>=0&&game.chapters[room].bells<3&&BellSurface(me,room)>=0){
                if(guest)Send(new Order{action="ring",option=room});else StrikeBell(me,room);
                return;
            }
            if(near==null){
                if(closeSupply){
                    if(guest)Send(new Order{action="gather",option=closeSupply.key});
                    else Gather(me,closeSupply.key);
                }
                return;
            }
            int id=near.index;
            if(near.action=="ash"){
                SendUse("ash",id);OpenBook(0,10);return;
            }
            if(near.action=="plot"){OpenBook(3,Math.Min(2,game.chapters[near.area].house));return;}
            if(near.action=="forge"){OpenBook(1,designs.arms.Length);return;}
            if(near.action=="talk"){dialog=id;panel="talk";SendUse("talk",id);}
            else if(near.action=="read"){panel="read";SendUse("read",id);}
            else if(near.action=="choice"||near.action=="gate"&&id==-2){
                if(game.Anchors(near.action=="choice"?1:0)<4){Flash("Four anchors required");return;}
                choice=id;panel="decision";
            } else SendUse(near.action,id);
        }
        bool unfocused;
        void OnApplicationFocus(bool focus){
#if ASTER_QA || UNITY_EDITOR
            // A window manager can move focus during scripted capture. Keep fixed updates alive.
            if(capturingFrames)return;
#endif
            if(!playing||me==null)return;
            unfocused=!focus;
            if(focus)return;
            if(panel=="rest")LeaveBed();
            me.input=new Order{aim=eye.transform.forward};
            if(guest)Send(me.input);
            if(panel=="")panel="pause";
        }
        // A probe supplies orders through the usual movement and action handlers.
        // Never mix a desktop mouse delta, wheel or held key into that replay.
        bool Pressed(KeyCode key)=>!probe&&Input.GetKeyDown(key);
        void Update()
        {
            bool free=probe||panel!=""||me==null;
            Cursor.lockState=free?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=free;
            Time.timeScale=playing&&Frozen?0:1;
            AudioListener.pause=playing&&Frozen;
            if(!playing)return;
            if(pending!=99){
                // Swapping the court architecture must never transport a party member.
                var old=party.Values.Select(p=>(id:p.id,pos:p.pos,velocity:p.rb.linearVelocity,hp:p.hp,stable:p.stable,up:p.up,anchor:p.anchored,foot:p.checkpoint)).ToArray();
                foreach(var b in party.Values)Remember(b);
                var dir=heading;var previousAxis=axis;float tilt=pitch;
                int destination=pending;
                Scene(destination,true);
                foreach(var a in old)if(party.TryGetValue(a.id,out var p)){
                    p.rb.position=a.pos;p.rb.linearVelocity=a.velocity;p.hp=a.hp;p.stable=a.stable;
                    p.up=a.up;p.anchored=a.anchor;p.checkpoint=a.foot;
                }
                heading=dir;axis=previousAxis;pitch=tilt;
                if(me!=null)game.location=Area(me.pos);
                StreamGround(true);Survey();Save();return;
            }
            NetworkTick();
            breeze.volume=Mathf.MoveTowards(breeze.volume,Tempest?.79f:.22f,Time.deltaTime);
            Track();FieldArt();WeatherArt();FerryArt();
            Shader.SetGlobalFloat("_SkyLight",daylight);
            sky.SetColor("_Zenith",Color.Lerp(Dye("211B32"),Dye("535059"),daylight));
            var mist=Color.Lerp(Dye("49415D"),Dye("CEBB90"),daylight);
            RenderSettings.fogColor=mist;sky.SetColor("_Mist",mist);
            if(me==null)return;
            near=Nearest(me);FindSupplies();
            if(unfocused&&!probe)return;
            if(panel=="rest"){
                if(Pressed(KeyCode.Escape))LeaveBed();
                else if(Pressed(KeyCode.Alpha1))RequestRest(1);
                else if(Pressed(KeyCode.Alpha2))RequestRest(2);
                return;
            }
            if(building&&(panel!=""||Court))DropPreview();
            if(panel==""&&!Court&&Pressed(KeyCode.N)){
                if(building)DropPreview();else OpenBook(2,part);
                return;
            }
            if(building&&Pressed(KeyCode.Escape)){DropPreview();return;}
            if(Pressed(KeyCode.Escape)){panel=panel==""?"pause":"";return;}
            if(panel=="pack"&&typingKit)return;
            if(!probe&&panel=="pack"&&page==0)CampKeys();
            if(Pressed(KeyCode.B)){if(panel=="pack")panel="";else OpenBook(0,CampSuggestion());return;}
            if(!Court&&Pressed(KeyCode.M)){panel=panel=="map"?"":"map";return;}
            if(Pressed(KeyCode.K)){panel=panel=="guide"?"":"guide";return;}
            if(Pressed(KeyCode.J)){panel=panel=="journal"?"":"journal";return;}
            if(panel!=""){
                if(!guest)me.input=new Order{aim=eye.transform.forward};
                return;
            }
            V nextUp=RotateView(axis,me.up,heading,(reducedMotion?3.2f:4.6f)*Time.deltaTime);
            heading=V.ProjectOnPlane(FloorTurn(axis,nextUp,heading)*heading,nextUp).normalized;
            axis=nextUp;
            if(!probe){
                heading=Quaternion.AngleAxis(Input.GetAxisRaw("Mouse X")*sens,axis)*heading;
                pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sens,-83,83);
            }
            if(!building&&Pressed(KeyCode.U))CycleLesson();
            if(Pressed(KeyCode.V))first=!first;
            if(Pressed(KeyCode.E)){Interact();return;}
            if(Pressed(KeyCode.Tab)){panel="help";return;}
            int number=-1;
            if(!building)for(int i=0;i<powers.Length;i++)
                if(Pressed((KeyCode)((int)KeyCode.Alpha1+i)))number=i;
            if(!probe)ChooseField(number,Input.mouseScrollDelta.y,FieldDetail);
            V aim=SightLine(eye.transform.position,eye.transform.forward,me,first);
            V move=probe?O:FloorMove(axis,heading,me.up,Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            var o=new Order{aim=aim,building=building,view=eye.transform.forward,move=move,bearing=FloorMove(axis,heading,me.up,0,1),
                glide=!probe&&Input.GetKey(KeyCode.Space),fast=!probe&&Input.GetKey(KeyCode.LeftShift),option=selected};
            o.key=Pressed(KeyCode.Y)?13:Pressed(KeyCode.Z)?10:Pressed(KeyCode.X)?11:Pressed(KeyCode.H)?12:Pressed(KeyCode.T)?9:Pressed(KeyCode.Space)?1:Pressed(KeyCode.F)?2:Pressed(KeyCode.G)?3:
                Pressed(KeyCode.R)?4:Pressed(KeyCode.LeftControl)||Pressed(KeyCode.C)?5:
                Pressed(KeyCode.Q)?8:!probe&&Input.GetMouseButton(0)?6:!probe&&Input.GetMouseButton(1)?7:0;
            if(building&&!probe){
                Blueprint(o);
                if(ToolConflict(o.key))o.key=0;
            }
            if(o.key==13)o.option=lesson;
#if ASTER_QA || UNITY_EDITOR
            if(probe&&guest&&crewWalk!=O)o.move=crewWalk;
#endif
            me.input=o;
            if(guest){elapsed+=Time.deltaTime;if(elapsed>.033f||o.key!=0){Send(o);elapsed=0;}}
            else if(o.key!=0)Act(me,o.key,o.option);
        }
        void FixedUpdate(){
#if ASTER_QA || UNITY_EDITOR
            if(probe&&me!=null&&scriptMove!=O)me.input=new Order{move=scriptMove,aim=scriptMove,fast=true};
#endif
            if(!Frozen&&!guest&&pending==99)Simulate(Time.fixedDeltaTime);
        }
        void LateUpdate()
        {
            if(!playing){
                float a=Time.unscaledTime*.055f;
                eye.transform.position=new V(13*Mathf.Sin(a),5+Mathf.Sin(a),-14+3*Mathf.Cos(a));
                eye.transform.LookAt(new V(-4,4,10));return;
            }
            if(me==null)return;
            LookAlive();
            if(!Conversation())Follow();
#if ASTER_QA || UNITY_EDITOR
            if(probe)ObserveEye();
#endif
#if ASTER_QA || UNITY_EDITOR
            if(timingCast)BeginRenderSample();
#endif
            foreach(var b in bodies.Values){
                if(b.removed)continue;
                if(b.human)b.weapon=Stats(b).weapon;
                if(b.human)b.render?.Animate(b,(first||closeView||panel=="talk")&&me==b);
                if(b.foe)Flutter(b);
                if(b.guard)ShowToll(b);
                if(b.kind==5)SpinDart(b);
            }
#if ASTER_QA || UNITY_EDITOR
            if(timingCast)EndRenderSample();
#endif
            Hands();ShowPin();DrawWildlife();CampLight();
#if ASTER_QA || UNITY_EDITOR
            Fly();
#endif
        }
        void Tone(float freq)
        {
            if(!audioOut||!playing)return;
            var clip=AudioClip.Create("Impact",3600,1,24000,false);
            var data=new float[3600];
            for(int i=0;i<data.Length;i++){float k=i/3600f;data[i]=.16f*Mathf.Sin(6.283f*freq*i/24000*(1-.45f*k))*(1-k);}
            clip.SetData(data,0);audioOut.PlayOneShot(clip);Destroy(clip,1);
        }
        void Beam(V a,V b,string color)
        {
            var t=Shape(stage,(a+b)*.5f,new V(.052f,.052f,(a-b).magnitude),color,PrimitiveType.Cube,false,true);
            if(a!=b)t.rotation=Quaternion.LookRotation(b-a);Destroy(t.gameObject,.11f);
        }
        void Spark(V p,string color,int count)
        {
            for(int i=0;i<count;i++){
                V dir=UnityEngine.Random.onUnitSphere;
                var t=Gem(stage,p+dir*UnityEngine.Random.value,.135f,color);
                t.gameObject.AddComponent<Fleck>().drift=dir*5;
                Destroy(t.gameObject,.42f);
            }
        }
    }
    class Fleck:MonoBehaviour
    {
        public V drift;
        void Update(){transform.position+=drift*Time.deltaTime;transform.localScale*=Mathf.Exp(-6*Time.deltaTime);}
    }
}
