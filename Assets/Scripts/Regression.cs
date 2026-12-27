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
            Debug.Log("AUDIT COMPLETE "+checks+" checks "+failures+" failed");
            Application.Quit(failures==0?0:3);
        }
    }
}
#endif
