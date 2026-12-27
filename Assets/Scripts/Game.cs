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
        Chronicle book;
        internal Campaign game=new Campaign();
        Camera eye;
        AudioSource audioOut;
        Material sky;
        bool playing,guest,first,announce,online,busy,needsSync;
        string panel="home",message="",code="",invite="",error="";
        int local,slot=1,selected,pending=99,progress,choice,dialog;
        float expires,clock,sens=2.2f,pitch=12,elapsed;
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
            book=JsonUtility.FromJson<Chronicle>(Resources.Load<TextAsset>("Chronicle").text);
            eye=Camera.main;
            if(!eye){eye=new GameObject("Main Camera").AddComponent<Camera>();eye.tag="MainCamera";eye.gameObject.AddComponent<AudioListener>();}
            eye.nearClipPlane=.055f;eye.farClipPlane=310;
            eye.fieldOfView=70;
            audioOut=eye.gameObject.AddComponent<AudioSource>();Air();
            AudioListener.volume=PlayerPrefs.GetFloat("volume",.55f);
            sens=PlayerPrefs.GetFloat("sens",2.2f);
            sky=new Material(Resources.Load<Shader>("Sky"));RenderSettings.skybox=sky;
            var sun=new GameObject("Evening").AddComponent<Light>();
            sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(43,-31,0);
            sun.intensity=1.15f;RenderSettings.sun=sun;
            Scene(-1);
        }
        void Scene(int where)
        {
            var members=party.Values.Select(p=>(id:p.id,name:p.owner)).ToList();
            if(stage){stage.gameObject.SetActive(false);Destroy(stage.gameObject);}
            stage=new GameObject("The Reach").transform;
            echoUntil=-1;echoBridge=null;game.location=where;serial=100;progress=0;pending=99;
            points.Clear();bodies.Clear();party.Clear();near=null;heading=F;axis=U;pitch=12;
            Terrain();
            if(playing&&!guest){
                if(members.Count==0)members.Add((0,"Keeper"));
                foreach(var m in members)AddPlayer(m.id,m.name);
                Populate();
            }
            Refresh();
            if(playing){
                panel=announce?"tree":"";
                announce=false;Flash(Place);
                Save();
            }
        }
        void AddPlayer(int id,string player)
        {
            var p=game.Player(player);
            for(int j=0;j<16;j++)game.Reward(p,j);
            Spawn(0,U*1.35f+R*(party.Count*1.25f),id,player);Rescale();
        }
        void Refresh()
        {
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
                    game=!probe&&File.Exists(SaveFile)?JsonUtility.FromJson<Campaign>(File.ReadAllText(SaveFile)):new Campaign();
                    if(game==null||!game.Valid())throw new InvalidDataException("This save needs recovery.");
                }catch(Exception e){error=e.Message;return;}
            }
            playing=true;panel="";clock=0;local=0;party.Clear();
            Scene(game.location);
            if(!guest && game.journal.Count==0 && game.Anchors(0)==0)panel="intro";
        }
        void Save()
        {
            if(probe||guest||!playing)return;
            needsSync=true;
            try{
                string f=SaveFile;
                File.WriteAllText(f+".new",JsonUtility.ToJson(game));
                if(File.Exists(f))File.Replace(f+".new",f,f+".bak");else File.Move(f+".new",f);
            }catch(Exception ex){Flash("Save error: "+ex.Message);Debug.LogError(ex);}
        }
        void OnApplicationQuit(){Save();}
        void Home()
        {
            Save();StopNet();playing=false;guest=online=false;game=new Campaign();
            invite="";panel="home";Scene(-1);Time.timeScale=1;
        }
        void Flash(string line){message=line;expires=Time.unscaledTime+3.4f;}
        void Change(string what,Body actor,string line)
        {
            if(!game.Change(region,what,actor.owner))return;
            game.Note(actor.owner+" • "+tale.npc+" / "+line);
            Refresh();Flash(line);Tone(670);Save();
        }
        Point Nearest(Body b)=>points.Where(m=>m.Active(this)&&V.Distance(b.pos,m.pos+U)<3.15f)
            .OrderBy(m=>V.Distance(b.pos,m.pos+U)).FirstOrDefault();
        void Use(Body b,string verb,int index)
        {
            var m=Nearest(b);
            if(m==null || index!=m.index || (verb!=m.action&&!(m.action=="talk"&&(verb=="give"||verb=="sell"||verb=="kill"))))return;
            switch(verb){
                case "gate":case "return":
                    if(index==-2 && game.Anchors(0)<4){Flash("Recover four anchors to face the guardian");return;}
                    if(index>=8&&game.age<0)return;
                    pending=index;break;
                case "choice":
                    if(game.Begin(index)){pending=-4;Save();}else Flash("Recover four city anchors first");break;
                case "forge":
                    if(Stats(b).Forge()){Refresh();Save();Flash("Gear tempered");Tone(340);}else Flash("Need "+Stats(b).Cost+" ore or at maximum rank");
                    break;
                case "rune":
                    if(progress==3||quest.anchor)return;
                    if(index==tale.sequence[progress]){progress++;Flash(progress==3?"Seal broken":"Resonance "+progress+" / 3");Tone(300+progress*150);}
                    else {progress=0;Flash("Sequence lost • check your journal");Tone(95);}
                    break;
                case "anchor":
                    if(progress!=3){Flash("Tune the three shrines in the recorded order");return;}
                    Change(verb,b,tale.proof);break;
                case "talk":Change(verb,b,tale.plea);break;
                case "read":Change(verb,b,tale.history);break;
                case "give":Change(verb,b,tale.thanks+"  "+tale.buff);break;
                case "sell":Change(verb,b,tale.betrayed+"  +6 ore");break;
                case "kill":Change(verb,b,"Killed in "+tale.place);Spark(m.pos+U,Red,20);break;
                case "open":Change(verb,b,"Coffer • +2 ore and +3.5% power");break;
                case "seal":
                    if(bodies.Values.Any(t=>t.live&&t.foe&&V.Distance(t.pos,m.pos)<8)){Flash("Clear the sentinels first");break;}
                    if(game.Seal(index)){
                        game.Note(b.owner+" • "+fate.order+" / "+(index+1));Save();
                        if(game.ending>=0){Refresh();panel="ending";}
                    }
                    break;
            }
        }
        void SendUse(string action,int id)
        {
            if(guest)Send(new Order{action=action,option=id});else Use(me,action,id);
        }
        void Interact()
        {
            if(near==null)return;
            int id=near.index;
            if(near.action=="talk"){dialog=id;panel="talk";SendUse("talk",id);}
            else if(near.action=="read"){panel="read";SendUse("read",id);}
            else if(near.action=="choice"||near.action=="gate"&&id==-2){
                if(game.Anchors(near.action=="choice"?1:0)<4){Flash("Four anchors required");return;}
                choice=id;panel="decision";
            } else SendUse(near.action,id);
        }
        void Update()
        {
            bool free=panel!=""||me==null;
            Cursor.lockState=free?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=free;
            Time.timeScale=playing&&Frozen?0:1;
            if(!playing)return;
            if(pending!=99){Scene(pending);return;}
            NetworkTick();
            breeze.volume=Mathf.MoveTowards(breeze.volume,Tempest?.79f:.22f,Time.deltaTime);
            if(echoBridge)echoBridge.gameObject.SetActive(clock<echoUntil);
            if(me==null)return;
            near=Nearest(me);
            if(Input.GetKeyDown(KeyCode.Escape)){panel=panel==""?"pause":"";return;}
            if(Input.GetKeyDown(KeyCode.J)){panel=panel=="journal"?"":"journal";return;}
            if(panel!=""){
                if(!guest)me.input=new Order{aim=eye.transform.forward};
                return;
            }
            axis=V.Slerp(axis,me.up,1-Mathf.Exp(-9*Time.deltaTime));
            if(axis.sqrMagnitude<.1f)axis=me.up;
            axis.Normalize();
            heading=V.ProjectOnPlane(heading,axis).normalized;
            if(heading.sqrMagnitude<.1f)heading=V.Cross(axis,Mathf.Abs(V.Dot(axis,R))>.9f?F:R);
            heading=Quaternion.AngleAxis(Input.GetAxisRaw("Mouse X")*sens,axis)*heading;
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sens,-83,83);
            if(Input.GetKeyDown(KeyCode.V))first=!first;
            if(Input.GetKeyDown(KeyCode.E)){Interact();return;}
            if(Input.GetKeyDown(KeyCode.Tab))panel="help";
            for(int i=0;i<8;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))selected=i;
            int wheel=Math.Sign(Input.mouseScrollDelta.y);
            selected=(selected+wheel+8)%8;
            var o=new Order{aim=eye.transform.forward,move=heading*Input.GetAxisRaw("Vertical")+V.Cross(axis,heading)*Input.GetAxisRaw("Horizontal"),
                glide=Input.GetKey(KeyCode.Space),fast=Input.GetKey(KeyCode.LeftShift),option=selected};
            o.key=Input.GetKeyDown(KeyCode.T)?9:Input.GetKeyDown(KeyCode.Space)?1:Input.GetKeyDown(KeyCode.F)?2:Input.GetKeyDown(KeyCode.G)?3:
                Input.GetKeyDown(KeyCode.R)?4:Input.GetKeyDown(KeyCode.LeftControl)||Input.GetKeyDown(KeyCode.C)?5:
                Input.GetKeyDown(KeyCode.Q)?8:Input.GetMouseButton(0)?6:Input.GetMouseButton(1)?7:0;
            me.input=o;
            if(guest){elapsed+=Time.deltaTime;if(elapsed>.033f||o.key!=0){Send(o);elapsed=0;}}
            else if(o.key!=0)Act(me,o.key,o.option);
        }
        void FixedUpdate(){if(!Frozen&&!guest&&pending==99)Simulate(Time.fixedDeltaTime);}
        void LateUpdate()
        {
            if(!playing){
                float a=Time.unscaledTime*.055f;
                eye.transform.position=new V(13*Mathf.Sin(a),5+Mathf.Sin(a),-14+3*Mathf.Cos(a));
                eye.transform.LookAt(new V(-4,4,10));return;
            }
            if(me==null)return;
            foreach(var b in bodies.Values){
                if(b.removed)continue;
                b.render?.Animate(b,first&&me==b);
                if(b.foe){b.art.localRotation=Quaternion.Euler(0,0,Time.time*(b.kind==3?24:67));}
            }
            var facing=Quaternion.LookRotation(heading,axis)*Quaternion.Euler(pitch,0,0);
            V anchor=me.rb.transform.position+axis*.52f;
            V back=facing*new V(.61f,.52f,-4.7f);
            var view=anchor;
            if(!first){
                var hits=Physics.SphereCastAll(anchor,.18f,back.normalized,back.magnitude);
                float size=back.magnitude;
                foreach(var h in hits)if(h.rigidbody!=me.rb)size=Mathf.Min(size,Mathf.Max(.08f,h.distance-.13f));
                view+=back.normalized*size;
            }
            eye.transform.SetPositionAndRotation(view,facing);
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
