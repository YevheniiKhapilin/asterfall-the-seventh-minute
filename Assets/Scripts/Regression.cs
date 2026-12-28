#if ASTER_QA || UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        IEnumerator AuditRun(){
            int failures=0,checks=0;
            void Test(bool ok,string label){
                checks++;if(!ok)failures++;
                Debug.Log("AUDIT "+(ok?"OK ":"BUG ")+label);
            }
            var directory=Path.Combine(Application.temporaryCachePath,"Audit-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try{
                var f=Path.Combine(directory,"slot");
                var data=new Campaign();
                data.Change(1,"anchor","A");
                saves.Commit(f,data);
                var backup=File.ReadAllText(f);
                File.WriteAllText(f+".bak",backup);
                var next=backup.Replace("\"version\":3","\"version\":987");
                File.WriteAllText(f,next);
                try{saves.Load(f);}catch(Exception){}
                Test(File.ReadAllText(f)==next,"newer saves never rolled back");
                File.WriteAllText(f,backup);
                File.WriteAllText(f+".bak",backup);
                data.chapters[0].seat=300;
                try{saves.Commit(f,data);}catch(Exception){}
                Test(File.ReadAllText(f)==backup&&File.ReadAllText(f+".bak")==backup,"invalid state cannot overwrite good save");
                File.WriteAllText(f,JsonUtility.ToJson(data));
                try{Test(saves.Load(f).chapters[0].seat<5,"bad NPC seat recovers from backup");}catch(Exception){Test(false,"bad NPC seat recovers from backup");}
                File.Delete(f);File.Delete(f+".bak");
                File.WriteAllText(f+".new",backup);
                Test(saves.Load(f).chapters[1].anchor,"interrupted initial save recovered");
                if(File.Exists(f))File.Delete(f);
                if(File.Exists(f+".new"))File.Delete(f+".new");
                File.WriteAllText(f,backup);
                Directory.CreateDirectory(f+".new");
                bool blocked=false;
                try{saves.Commit(f,new Campaign());}catch(Exception){blocked=true;}
                Test(blocked&&File.ReadAllText(f)==backup,"write failure preserves primary");
            }finally{Directory.Delete(directory,true);}
            var bad=new Campaign();bad.structures.Add(null);
            Test(!bad.Valid(),"null structures refused");
            bad=new Campaign();bad.Player("A").ore=-2;
            Test(!bad.Valid(),"negative stock refused");
            bad=new Campaign{age=-1,mission=0,seals=7};
            Test(!bad.Valid(),"impossible act refused");
            bad=new Campaign();bad.chapters[0].dials=63;
            Test(!bad.Valid(),"impossible dials refused");
            bad=new Campaign();bad.Player("A").weapon=5;
            Test(!bad.Valid(),"unowned weapon refused");
            bad=new Campaign{time=float.NaN};
            Test(!bad.Valid(),"invalid clock refused");
            playing=true;game=new Campaign();Scene(-1);panel="";
            for(int i=0;i<30;i++)yield return new WaitForFixedUpdate();
            Test(me.grounded,"resting capsule on seam");
            var self=me;
            self.input=new Order{aim=F};
            Act(self,1,0);Walk(self,.02f);
            Test(!self.grounded&&self.coyote<=0,"jump cannot refresh coyote time on takeoff");
            self.stun=8;self.buffer=.09f;self.boost=4;self.coyote=.09f;self.input.move=F;
            Restore(self);
            Test(self.stun<=0&&self.buffer<=0&&self.coyote<=0&&self.boost<=0&&self.input.move==O,"respawn clears stun and buffered inputs");
            self.stun=0;self.boost=0;self.protect=0;self.buffer=0;
            self.rb.position=new V(2,80,2);self.grounded=false;self.rb.linearVelocity=-40*U;
            self.checkpoint=U*1.35f;
            Remember(self);var saved=Stats(self);
            Test(!saved.placed||saved.y<3,"midfall save uses safe ground");
            self.rb.position=U*1.35f;self.rb.linearVelocity=O;
            self.hp=18;self.stable=21;self.protect=0;
            Act(self,12,0);
            Test(self.hp==18&&self.stable<=21&&self.protect<=0,"hearth recall cannot heal or grant immunity");
            self.checkpoint=U*1.35f;
            Restore(self);self.protect=0;
            self.input=new Order{aim=F};
            var wall=Box(U*1.5f+F*1.5f,new V(8,3,.18f),Rock,true);
            var foe=Spawn(1,U*1.35f+F*3);
            Physics.SyncTransforms();
            foe.hp=foe.limit=500;
            int hp=foe.hp;
            self.wait=0;Act(self,6,0);
            Test(foe.hp==hp,"blade respects wall");
            hp=foe.hp;self.wait=0;Act(self,5,0);
            Test(foe.hp==hp,"slam respects wall");
            hp=foe.hp;self.cast=0;Act(self,8,0);
            Test(foe.hp==hp,"field respects wall");
            self.protect=0;hp=self.hp;foe.wait=0;Think(foe,.02f);
            Test(self.hp==hp&&foe.wait<=0,"enemy cannot strike through wall");
            foe.stun=0;wall.gameObject.SetActive(false);Physics.SyncTransforms();
            self.wait=0;hp=foe.hp;Act(self,6,0);
            Test(foe.hp<hp,"unblocked blade still hits");
            var item=Stats(self);item.wood=2;item.ore=1;
            Make(self,1);Test(item.weapon==0&&item.wood==2&&item.ore==1,"insufficient ingredients retain stock");
            item.wood=3;Make(self,1);Make(self,1);
            Test(item.wood==0&&item.ore==0&&item.weapon==1,"one charge per weapon");
            var prev=stage;Scene(0);
            Test(stage!=prev&&points.Count(m=>m.action=="talk"&&m.index==0)==1,"one witness after reload");
            var npc=points.First(m=>m.action=="talk"&&m.index==0);
            game.Change(0,"kill","Keeper");Refresh();
            Test(!npc.model.activeSelf&&!game.Change(0,"talk","A"),"dead witness stays inactive");
            me.rb.position=Centre(0)+U*1.2f;
            me.input.aim=F;Act(me,9,0);
            Test(echoBridge.gameObject.activeSelf,"echo span materializes");
            var span=echoBridge;
            clock+=13;Track();
            Test(!span.gameObject.activeSelf,"echo expires after timer");
            Scene(-1);
            var a=Tile(new V(-.001f,0,0));var b=Tile(new V(.001f,0,0));
            Test(a.x==-1&&b.x==0&&chunks.ContainsKey(a)&&chunks.ContainsKey(b),"signed tile boundary");
            me.rb.position=R*7+U*1.35f;
            Physics.SyncTransforms();
            bool continuous=true;
            for(int j=-20;j<=20;j++){
                if(!Physics.Raycast(new V(j*.1f,4,0),-U,out var hit,6)||hit.normal.y<.94f||hit.collider.name!="Landscape")continuous=false;
            }
            Test(continuous,"41 floor samples across seam");
            me.rb.position=U*9;me.rb.linearVelocity=-U*85;
            for(int i=0;i<22;i++)yield return new WaitForFixedUpdate();
            Test(me.pos.y>.8f&&me.grounded,"85 m/s landing on seam");
            Test(Resources.Load<Font>("Type/alegreyasans-AlegreyaSans-Medium")&&Resources.Load<Font>("Type/alegreyasans-AlegreyaSans-Bold")&&Resources.Load<Font>("Type/spectral-Spectral-SemiBold"),"font assets");
            Test(Resources.Load<Shader>("Stone")&&Resources.Load<Shader>("Sky")&&Resources.Load<Shader>("Sea"),"material resources present");
            panel="pause";yield return null;yield return null;
            Test(AudioListener.pause||!breeze.isPlaying,"offline pause suspends sound");
            panel="";yield return null;yield return null;
            Test(!AudioListener.pause,"sound resumes on unpause");
            me.input=new Order{move=F,fast=true,aim=F};
            SendMessage("OnApplicationFocus",false,SendMessageOptions.DontRequireReceiver);
            Test(me.input.move==O&&!me.input.fast,"focus loss clears movement");
            SendMessage("OnApplicationFocus",true,SendMessageOptions.DontRequireReceiver);
            panel="";
            game=new Campaign();Scene(0);
            me.rb.position=Centre(0)+U*1.5f;
            me.up=R;me.anchored=true;me.rb.linearVelocity=O;

            me.rb.position=Centre(0)+U*1.35f;
            me.anchored=true;me.up=R;me.rb.linearVelocity=O;
            me.input=new Order{aim=F,move=F};
            axis=U;heading=F;
            yield return null;
            Test(!float.IsNaN(eye.transform.forward.x)&&Mathf.Abs(eye.transform.forward.magnitude-1)<.01f,"sideways camera finite");
            me.up=-U;me.anchored=true;
            yield return null;
            Test(!float.IsNaN(eye.transform.forward.x)&&Mathf.Abs(eye.transform.forward.magnitude-1)<.01f,"inverted camera finite");
            me.anchored=false;me.up=U;
            foreach(var body in bodies.Values.Where(t=>t.foe).ToArray())Vanish(body);
            var shot=Spawn(5,me.pos+F*3);shot.rb.linearVelocity=F*10;
            me.boost=1;me.mode=6;
            Walk(me,.02f);
            var velocity=shot.rb.linearVelocity;
            Walk(me,.02f);
            Test(!shot.enemyShot&&velocity.z<0&&shot.rb.linearVelocity==velocity,"Lens reflects once");
            int otherId=1;
            AddPlayer(otherId,"Other");
            var companion=party[otherId];companion.rb.position=me.pos+F*2;me.input.aim=F;
            int life=companion.hp;me.cast=0;me.stable=100;Act(me,8,0);
            Test(companion.hp==life&&companion.rb.linearVelocity.z>2,"teammate launch preserves health");
            game.Change(0,"anchor","A");game.Change(0,"talk","A");
            Test(game.Change(0,"give","Other")&&!game.Change(0,"sell","Keeper"),"competing decisions resolve only once");
            int old=Stats(companion).ore;
            game.Change(0,"open","Other");game.Change(0,"open","Keeper");
            Test(Stats(companion).ore==old+2,"party cannot duplicate coffer");
            var removed=points.First(t=>t.action=="open"&&t.area==0);
            me.rb.position=removed.pos+U;me.boost=0;me.stable=65;clock=35;Refresh();
            Walk(me,.02f);
            Test(me.stable<65,"removed chest cannot shelter from storm");
            me.rb.position=Centre(0)+U*1.2f;
            var survivor=Stats(me);
            survivor.wood=12;me.grounded=true;me.wait=0;TrailAction(me,4);
            Test(survivor.wood==12&&game.structures.Count==0,"reject camp inside protected district");
            var player=game.Player("Overflow");player.wood=int.MaxValue;
            Test(!game.Valid(),"inventory arithmetic has overflow headroom");
            player.wood=0;
            for(int j=0;j<16;j++){
                if(j==8){for(int k=0;k<8;k++)game.Change(k,"anchor","A");game.Wake();}
                Scene(j);
                Test(points.Count(m=>m.area==j&&m.action=="rune")==3&&points.Count(m=>m.area==j&&m.action=="relic")==1,"intact district "+j);
            }
            game=new Campaign();Scene(0);
            Visit("talk",0);var timber=Stats(me);timber.wood=8;
            Visit("plot",2);Visit("plot",2);
            Test(quest.house==1&&timber.wood==5&&quest.lot==2,"frame reserves one plot and enforces timber cost");
            timber.wood=6;var builder=me;
            AddPlayer(34,"Builder");party[34].rb.position=Centre(0)+Plot(2)+U;
            Visit("plot",2);
            Test(quest.house==1&&timber.wood==6,"construction cannot entomb a party member");
            party[34].rb.position=Centre(0)+U;
            Visit("plot",2);Visit("plot",2);Visit("plot",2);
            Test(quest.house==3&&timber.wood==0&&game.Valid(),"invitation and rest never charge twice");
            game=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));Scene(0);
            var resident=witnesses[0];
            Test(quest.house==3&&V.Distance(resident.pos,Centre(0)+AtHome(quest))<.01f&&points.Count(m=>m.action=="talk"&&m.area==0)==1,"one housed witness after reload");
            clock=800;HouseholdHours();
            Test(quest.seat>=3&&V.Distance(resident.pos,Centre(0)+AtHome(quest))<.01f,"night moves witness indoors");
            Physics.SyncTransforms();
            V door=Centre(0)+Plot(2)+U+F*3.6f;
            Test(!Physics.SphereCast(door,.39f,-F,out _,4.4f),"cottage doorway stays walkable");
            Visit("talk",0,"kill");Visit("plot",2);
            Test(quest.dead&&!resident.model.activeSelf&&quest.lit&&game.Valid(),"memorial preserves death");
            quest.lot=7;Test(!game.Valid(),"invalid plot refused");quest.lot=2;
            Scene(-1);
            var variants=new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<60;i++){
                for(int m=0;m<3;m++){
                    var foeTest=Spawn(1,U*3+F*6,species:i,morph:m);
                    Flutter(foeTest);variants.Add(guide.species[i].attacks);
                    if(m==0){
                        Volley(foeTest,me,me.pos-foeTest.pos);
                        Volley(foeTest,me,me.pos-foeTest.pos);
                    }
                    Vanish(foeTest);bodies.Remove(foeTest.id);Destroy(foeTest.rb.gameObject);
                }
            }
            Test(variants.Count==60,"60 distinct attack pairings and 180 rig instantiations");
            Debug.Log("AUDIT COMPLETE "+checks+" checks "+failures+" failed");
            Application.Quit(failures==0?0:3);
        }
    }
}
#endif
