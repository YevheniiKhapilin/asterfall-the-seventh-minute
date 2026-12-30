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
        void CheckGear(System.Action<bool,string> test){
            game=new Campaign();Scene(-1);var t=Stats(me);
            t.ore=t.wood=30;
            Make(me,7);Make(me,8);Make(me,9);Make(me,10);Make(me,12);
            test(t.weapon==0&&t.weapons==0,"materials cannot purchase reward weapons");
            game.Change(1,"anchor","A");game.Change(0,"anchor","A");
            test(t.Owns(7)&&!t.Owns(8),"two anchors award first grimoire");
            for(int j=0;j<3;j++){
                game.Change(j,"anchor","A");game.Change(j,"talk","A");game.Change(j,"give","A");game.Change(j,"hunt","A");
            }
            test(t.Owns(8)&&t.Owns(9)&&!t.Owns(12),"witness wheel and hunt bow have separate routes");
            var distant=new Traveller{relics=1<<15};
            test(!distant.Wear(15,true)&&(distant.relics&(1<<15))!=0,"early high relic stored but cannot be worn");
            distant.fieldXp=600;
            test(distant.Wear(15,true),"level unlocks an already earned relic");
            var forged=Stats(me);int oldOre=forged.ore;
            Socket(me,18,2);Socket(me,18,2);
            test(forged.ore==oldOre-4&&(forged.relics&(1<<18))!=0,"one charge for crafted compass");
            t.relics=524287;t.fieldXp=720;t.weapons=16382;
            test(t.Wear(18,true)&&t.Wear(9,true)&&t.Wear(7,true)&&!t.Wear(6,true),"mix three relics and refuse fourth");
            test(t.ManaLimit==172&&t.ArmorLimit==29&&t.Price(22)==17,"mixed mana, armor and cost modifiers");
            int hp=me.hp;me.protect=0;Damage(me,21);
            test(me.hp==hp&&t.Armor==12,"29 plates mitigate 21 damage to 17 and absorb the hit");
            Damage(me,16);test(me.hp==hp-3&&t.Armor==0,"only excess damage reaches vitality");
            t.Wear(18,false);t.Wear(18,true);
            test(t.Armor==0,"swapping relics cannot repair broken armor");
            var backup=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
            test(backup.Valid()&&backup.players[0].attuned==t.attuned&&backup.players[0].Armor==0,"loadout and depletion survive save");
            backup.players[0].attuned|=1;
            test(!backup.Valid(),"reject an overfilled relic loadout");
            me.rb.position=U*37;me.input=new Order{aim=F};
            var enemy=Spawn(1,me.pos+F*5+U*.42f,species:41,morph:1);
            enemy.hp=enemy.limit=5000;
            Shoot(enemy,me.pos-enemy.pos,0);
            var shot=bodies.Values.Last(z=>z.kind==5);
            test(shot.enemyShot,"second monster morph fires hostile missiles");
            Vanish(shot);
            var gateKeeper=Spawn(3,me.pos+R*15);
            test(WeaponHit(gateKeeper,0,1)>0&&WeaponHit(gateKeeper,0,1)*2<WeaponHit(gateKeeper,4,1),"under-tier hits still damage guardian at reduced strength");
            var prior=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
            try{
                for(int n=6;n<14;n++){
                    enemy.rb.position=me.pos+F*5+U*.42f;enemy.rb.linearVelocity=O;
                    me.wait=0;Make(me,n);t.spent=0;
                    me.render.Animate(me,false);Physics.SyncTransforms();
                    int before=enemy.hp;float mana=t.Mana;
                    Act(me,6,0);
                    me.attack-=contact[n]+.005f;Contact(me);Contact(me);
                    test(t.Mana==mana-t.Price(designs.arms[n].mana)&&bodies.Values.Count(z=>z.kind==5)==(n==9?3:1),"cast cost and projectile count "+n);
                    for(int i=0;i<15;i++)Physics.Simulate(.02f);
                    test(enemy.hp<before,"physical missile contact "+n);
                    foreach(var q in bodies.Values.Where(z=>z.kind==5).ToArray())Vanish(q);
                }
                var stone=Box(me.pos+F*2,new V(4,4,.09f),Bark,true);Physics.SyncTransforms();
                int priorHp=enemy.hp;Launch(me,6,F,1);
                for(int j=0;j<12;j++)Physics.Simulate(.02f);
                test(enemy.hp==priorHp&&!bodies.Values.Any(z=>z.kind==5),"arrow stopped by thin wall");
                stone.gameObject.SetActive(false);
            }finally{Physics.simulationMode=prior;}
            me.wait=0;t.spent=t.ManaLimit;Make(me,7);
            Act(me,6,0);test(!me.pendingHit&&me.wait==0&&t.Mana==0,"empty mana blocks spell");
            me.dry=1.2f;Recharge(me,.8f);test(t.Mana==0,"regeneration delay");
            Recharge(me,.5f);test(t.Mana>0,"mana returns after casting delay");
            me.hitAt=Time.time-7;Recharge(me,1);test(t.Armor>0,"armor recovers after leaving combat");
        }


        void CheckCarry(Action<bool,string> test){
            game=new Campaign();clock=1;Scene(-1);var t=Stats(me);
            me.hp=37;me.stable=42;me.dry=1;me.hitAt=Time.time;
            t.spent=18;t.broken=6;t.ranks=4;Refresh();
            Remember(me);
            string path=Path.Combine(Application.temporaryCachePath,"Pack-"+Guid.NewGuid().ToString("N"));
            try{
                saves.Commit(path,game);
                game=saves.Load(path);
                Scene(-1,true);
            }finally{if(File.Exists(path))File.Delete(path);}
            t=Stats(me);
            test(me.hp==37&&me.stable==42,"resume preserves vitality and stability");
            test(me.dry>.9f&&Time.time-me.hitAt<.2f,"resume preserves armor and mana recovery delays");
            test(t.spent==18&&t.broken==6,"resume preserves spent mana and broken plates");
            t.weapons|=1<<7;t.weapon=7;
            me.input=new Order{aim=F};float available=t.Mana;
            Act(me,6,0);Make(me,0);Contact(me);
            test(!me.pendingHit&&t.Mana==available,"cancelled windup consumes no mana");
            me.wait=0;Make(me,7);Act(me,6,0);me.attack=.2f;Contact(me);Contact(me);
            test(t.Mana==available-14,"completed windup spends once");
            foreach(var q in bodies.Values.Where(z=>z.kind==5).ToArray())Vanish(q);
            me.hp=26;me.stable=0;me.protect=0;me.boost=0;me.input=new Order{aim=F};
            me.rb.position=Centre(0)+U*4;clock=39;context=0;
            me.rb.position+=R*14;Walk(me,.02f);context=99;
            test(me.hp==26,"losing stability cannot heal wounds");
        }

        void CheckMantles(Action<bool,string> test){
            game=new Campaign();Scene(-1);var t=Stats(me);
            t.wood=t.ore=30;t.fruit=2;
            Outfit(me,-1);Outfit(me,4);Outfit(me,2);Outfit(me,3);
            test(t.coat==0&&t.wood==30&&t.ore==30,"locked or invalid coats never spend supplies");
            Outfit(me,1);Outfit(me,1);
            test(t.coat==1&&t.wood==27&&t.fruit==0&&t.Knows(Traveller.Fruit),"silk craft debits once and remembers fruit");
            me.stable=100;me.input=new Order{aim=F};Act(me,8,0);
            test(me.stable==89&&t.Charge(24)==20,"light coat reduces field costs");
            t.hunts=1;Outfit(me,2);
            test(t.coat==2&&t.ore==27&&t.Reduce(20,Harm.Cut)<t.Reduce(20,Harm.Time),"hunt coat resists blades");
            t.relics=3;Outfit(me,3);
            test(t.coat==2,"early vaults still require mastery for heavy armor");
            t.fieldXp=60;Outfit(me,3);
            test(t.coat==3&&t.Armor==24&&t.Drag<1&&t.Charge(24)==30,"heavy coat charges more and resists pulls");
            me.protect=0;Damage(me,20,null,Harm.Time);
            test(t.Armor==11&&me.hp==me.limit,"time resistance and plate protection combine");
            Outfit(me,0);Outfit(me,1);Outfit(me,3);
            test(t.ore==19&&t.wood==16&&t.Armor==11,"swapping coats cannot duplicate materials or mend plates");
            var copy=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
            test(copy.Valid()&&copy.players[0].coat==3&&copy.players[0].coats==14,"coat collection survives save");
            copy.players[0].coats=2;
            test(!copy.Valid(),"reject an unowned coat on load");
            me.render.Animate(me,false);
            test(me.art.GetComponentsInChildren<Collider>().Length==0,"mantle art does not obstruct movement");
            test(MatchesKit(true,7,"Mana")&&MatchesKit(false,10,"SPELLBOOK")&&!MatchesKit(false,2,"bow"),"gear filter matches effects and weapon classes");
            test(Shortage(t,17,20,1,3)=="Need 1 timber, 1 ore, 1 fruit, 1 vault relic","guide reports exact shortfall");
            var prior=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
            try{
                var floor=Box(U*35,new V(20,.4f,20),Bark,true);
                int Drop(float speed,bool lifted){
                    me.rb.position=U*39;me.rb.rotation=Quaternion.identity;me.up=U;
                    me.rb.linearVelocity=-U*speed;me.gravity=-U*23;
                    t.broken=0;me.protect=0;me.hp=me.limit;me.allyLift=lifted;
                    Physics.SyncTransforms();
                    for(int i=0;i<13;i++)Physics.Simulate(.02f);
                    return me.limit-me.hp+(int)t.broken;
                }
                test(Drop(18,false)==0,"ordinary landing spares health and armor");
                int heavy=Drop(38,false);
                Outfit(me,1);int light=Drop(38,false);
                test(heavy>light&&light>0,"hard landing depends on coat and impact speed");
                test(Drop(38,true)==0,"ally launch protects against landing damage");
                // The ground probe reaches 12 cm farther than the actual capsule.
                me.rb.position=U*36.24f;me.rb.linearVelocity=-U*38;
                me.stun=0;me.takeoff=0;me.allyLift=true;me.protect=0;me.stable=100;
                Physics.SyncTransforms();Walk(me,.02f);
                test(me.grounded&&me.allyLift,"early floor probe retains teammate landing protection");
                Physics.Simulate(.02f);
                test(me.hp==me.limit&&t.broken==0,"protected descent with movement controller takes no damage");
                Walk(me,.02f);
                test(!me.allyLift,"landing protection ends when safely at rest");
                floor.gameObject.SetActive(false);
                var vertical=Box(U*35,new V(.4f,20,20),Bark,true);
                int Side(V up){
                    me.rb.position=U*35+R*4;me.rb.rotation=Quaternion.FromToRotation(U,up);
                    me.up=up;me.rb.linearVelocity=-R*38;me.gravity=-up*23;
                    t.broken=0;me.protect=0;me.hp=me.limit;me.allyLift=false;
                    Physics.SyncTransforms();
                    for(int i=0;i<13;i++)Physics.Simulate(.02f);
                    return me.limit-me.hp+(int)t.broken;
                }
                test(Side(U)==0,"a wall brush with normal gravity is not a fall");
                test(Side(R)==light,"rotating gravity makes the same wall a landing surface");
                vertical.gameObject.SetActive(false);
                me.rb.rotation=Quaternion.identity;me.up=U;me.gravity=-U*23;
            }finally{Physics.simulationMode=prior;}
            me.rb.position=U*39;me.rb.linearVelocity=O;
            first=true;panel="";building=false;
            eye.transform.SetPositionAndRotation(U*40,Quaternion.identity);
            Physics.SyncTransforms();
            for(int i=0;i<=Rifle;i++){
                me.swing=i;me.attack=recovery[i]-contact[i];Hands();
                if(Bow(i)){
                    me.attack=recovery[i];Hands();float start=drawn.arrow.localPosition.z;
                    me.attack-=contact[i]-.01f;Hands();
                    test(drawn.arrow.gameObject.activeSelf&&drawn.arrow.localPosition.z<start-.2f,"bow draws before shot "+i);
                    me.attack-=.02f;Hands();
                    test(!drawn.arrow.gameObject.activeSelf,"bow releases at contact "+i);
                    me.attack=.1f;Hands();
                    test(drawn.arrow.gameObject.activeSelf,"bow reloads after launch "+i);
                }
                test(hand&&hand.gameObject.activeSelf&&hand.GetComponentsInChildren<Collider>().Length==0&&
                     (i==Rifle?rifle:grip).gameObject.activeSelf&&V.Distance(hand.position,eye.transform.position)<.4f,
                     "first-person stroke without gameplay colliders "+i);
            }
            var wall=Box(U*40+F*.32f,new V(3,3,.04f),Soot,true);
            Physics.SyncTransforms();Hands();
            test(!hand.gameObject.activeSelf,"lower first-person weapon at thin wall");
            wall.gameObject.SetActive(false);first=false;Hands();
            test(!hand.gameObject.activeSelf,"hide gauntlet in third person");
        }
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
            self.wait=0;Act(self,6,0);self.attack-=.13f;Contact(self);
            Test(foe.hp==hp,"blade respects wall");
            hp=foe.hp;self.wait=0;Act(self,5,0);
            Test(foe.hp==hp,"slam respects wall");
            hp=foe.hp;self.cast=0;Act(self,8,0);
            Test(foe.hp==hp,"field respects wall");
            self.protect=0;hp=self.hp;foe.wait=0;Think(foe,.02f);
            Test(self.hp==hp&&foe.wait<=0,"enemy cannot strike through wall");
            foe.stun=0;wall.gameObject.SetActive(false);Physics.SyncTransforms();
            self.wait=0;hp=foe.hp;Act(self,6,0);
            Test(foe.hp==hp&&self.pendingHit,"blade waits for the contact frame");
            self.attack-=.13f;Contact(self);
            Test(foe.hp<hp,"unblocked blade still hits");
            var moves=new System.Collections.Generic.HashSet<V>();
            for(int w=0;w<6;w++){
                Stats(self).weapon=w;foe.hp=500;self.wait=0;Act(self,6,0);
                self.attack-=contact[w]+.01f;Contact(self);int once=foe.hp;Contact(self);
                self.render.Animate(self,false);
                moves.Add(Arc(w,self.attack,out _,out _));
                Test(once<500&&foe.hp==once,"one contact per stroke "+w);
            }
            Test(moves.Count==6,"six distinct contact poses");
            Stats(self).weapon=0;self.wait=0;Act(self,6,0);
            Restore(self);int savedHealth=foe.hp;Contact(self);
            Test(foe.hp==savedHealth&&!self.pendingHit,"respawn cancels pending attack");
            self.protect=0;Damage(self,1,self.pos+R);
            Test(self.recoil.x<-.9f,"right impact recoils left");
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
            Typography();
            Test(regular&&strong&&display,"font assets");
            foreach(string role in new[]{"Body","Label","Heading"}){
                var familyFace=Resources.Load<TMPro.TMP_FontAsset>("Type/"+role);
                Test(familyFace&&familyFace.material.shader&&familyFace.HasCharacters("Ward 0123456789 / • · ° — ’ + 10% Ж Ї Є Ґ",out uint[] gaps,true,true),"dynamic font and glyph coverage "+role);
            }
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
            V viewOrigin=me.rb.transform.position;
            zoom=zoomGoal=7.4f;pitch=0;heading=F;
            foreach(var normal in new[]{U,R,-U,-R}){
                axis=normal;
                var screen=Box(viewOrigin-F*1.1f,new V(6,6,.06f),Rock,true);
                Physics.SyncTransforms();Follow();
                float back=V.Dot(viewOrigin-eye.transform.position,F);
                Test(back>=0&&back<.96f,"camera respects thin wall with up "+normal);
                Test(!screen.GetComponent<Renderer>().HasPropertyBlock(),"wall stays opaque "+normal);
                screen.gameObject.SetActive(false);
            }
            axis=U;
            var outcrop=Box(viewOrigin-F*2.15f,new V(6,6,.06f),Rock,true);
            armLength=24;closeView=false;Physics.SyncTransforms();Follow();
            Test(closeView&&V.Dot(viewOrigin-eye.transform.position,F)<2,"compressed view keeps the reticle clear");
            outcrop.gameObject.SetActive(false);armLength=24;Physics.SyncTransforms();Follow();
            Test(!closeView,"third-person rig returns after the obstruction");
            var lintel=Box(viewOrigin+U*.9f,new V(8,.1f,14),Rock,true);
            Physics.SyncTransforms();pitch=58;Follow();
            Test((eye.transform.position-viewOrigin).y<.71f,"camera protects near plane at a low ceiling");
            lintel.gameObject.SetActive(false);
            var corner=Box(viewOrigin-R*.9f,new V(.12f,7,9),Rock,true);
            Physics.SyncTransforms();axis=-R;pitch=65;Follow();
            Test(V.Dot(viewOrigin-eye.transform.position,R)<.72f,"sideways shoulder sweep starts inside capsule");
            corner.gameObject.SetActive(false);
            axis=U;pitch=12;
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
                Physics.SyncTransforms();
                bool safe=true;
                for(int seat=0;seat<seats.Length;seat++){
                    V position=Centre(j)+seats[seat];
                    var overlaps=Physics.OverlapCapsule(position+U*.52f,position+U*1.6f,.46f);
                    if(overlaps.Any(h=>!h.attachedRigidbody&&h.gameObject!=witnesses[j].model)){
                        Debug.Log("OBSTRUCTED "+j+" / "+seat);safe=false;
                    }
                }
                Test(safe,"five witness locations clear in district "+j);
                Test(points.Count(m=>m.area==j&&m.action=="rune")==3&&points.Count(m=>m.area==j&&m.action=="relic")==1,"intact district "+j);
                bool floors=true;
                for(int r=0;r<7;r++){
                    V tile=Centre(j)+FloorAt(j,(Depths.Room)r)+R*1.41f;
                    if(!Physics.Raycast(tile+U*.5f,-U,out var floor,.71f)||floor.normal.y<.85f)floors=false;
                }
                Test(floors,"seven vault room floors "+j);
                Visit("balance",j);bool locked=!quest.balanced;
                Visit("trace",j%2);Visit("trace",1-j%2);
                for(int d=0;d<3;d++)for(int k=1;k<plans[j].weight[d];k++)Visit("dial",d);
                Visit("balance",j);
                var warden=bodies.Values.FirstOrDefault(b=>b.live&&b.guard&&b.home==j);
                Visit("relic",j);locked&=!quest.relic;
                if(warden!=null)Damage(warden,99999);
                Visit("cache",j);Visit("relic",j);
                Test(locked&&quest.balanced&&quest.warden&&quest.cache&&quest.relic&&
                    (Stats(me).relics&(1<<j))!=0,"evidence, locks, warden defeat and relic "+j);
            }
            game=new Campaign();Scene(0);
            Visit("talk",0);var timber=Stats(me);timber.wood=8;
            Visit("plot",2);Visit("plot",2);
            Test(quest.house==1&&timber.wood==5&&quest.lot==2,"frame reserves one plot and enforces timber cost");
            timber.wood=6;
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
            me.rb.position=Centre(0)+Plot(2)+R*1.52f+F*3.48f+U;
            Physics.SyncTransforms();
            Test(Nearest(me)!=resident,"no conversation through cottage walls");
            Test(quest.seat>=3&&V.Distance(resident.pos,Centre(0)+AtHome(quest))<.01f,"night moves witness indoors");
            Physics.SyncTransforms();
            V door=Centre(0)+Plot(2)+U+F*3.6f;
            Test(!Physics.SphereCast(door,.39f,-F,out _,4.4f),"cottage doorway stays walkable");
            Visit("talk",0,"kill");Visit("plot",2);
            Test(quest.dead&&!resident.model.activeSelf&&quest.lit&&game.Valid(),"memorial preserves death");
            quest.lot=7;Test(!game.Valid(),"invalid plot refused");quest.lot=2;
            game=new Campaign();Scene(0);
            var guestBuilder=party[34];
            Stats(guestBuilder).wood=12;
            guestBuilder.rb.position=Centre(0)+Plot(1)-R*3.4f+F*3.6f+U;
            Use(guestBuilder,"plot",1);
            Use(guestBuilder,"plot",1);
            Test(quest.house==1&&Stats(guestBuilder).wood==9,"duplicate frame order never buys a roof");
            Scene(-1);
            var variants=new System.Collections.Generic.HashSet<string>();
            var shapes=new System.Collections.Generic.HashSet<string>();
            var combos=new System.Collections.Generic.HashSet<int>();
            for(int i=0;i<60;i++){
                for(int m=0;m<3;m++){
                    var foeTest=Spawn(1,U*3+F*6,species:i,morph:m);
                    Flutter(foeTest);variants.Add(guide.species[i].attacks);
                    string geometry=string.Join("|",foeTest.art.GetComponentsInChildren<MeshFilter>().Select(f=>
                        f.sharedMesh.vertexCount+" "+f.transform.localPosition.ToString("F3")+" "+f.transform.localScale.ToString("F3")));
                    foreach(var skin in foeTest.art.GetComponentsInChildren<SkinnedMeshRenderer>())
                        geometry+="|"+skin.sharedMesh.vertexCount+" "+skin.sharedMesh.GetIndexCount(0);
                    shapes.Add(geometry);
                    if(m==0){
                        int a1=Volley(foeTest,me,me.pos-foeTest.pos);
                        int a2=Volley(foeTest,me,me.pos-foeTest.pos);
                        if(a1==guide.species[i].family&&a2==10+guide.species[i].pattern)combos.Add(a1*100+a2);
                    }
                    Vanish(foeTest);bodies.Remove(foeTest.id);Destroy(foeTest.rb.gameObject);
                }
            }
            Test(shapes.Count==180,"180 unique mesh and transform layouts, excluding colour");
            Test(combos.Count==60,"60 runtime attack pairs match the bestiary");
            Test(variants.Count==60,"60 distinct attack pairings and 180 rig instantiations");
            for(int route=0;route<10;route++){
                game=new Campaign();clock=10;
                for(int n=0;n<4;n++)game.Change(n,"anchor","A");
                game.Wake();game.age=route/2;
                for(int n=8;n<12;n++)game.Change(n,"anchor","A");
                game.Begin(route%2);Scene(-4);
                foreach(var foeActor in bodies.Values.Where(v=>v.foe).ToArray())Vanish(foeActor);
                void At(string action,int id,int key=-1){
                    var point=points.First(v=>v.action==action&&v.index==id);
                    me.rb.position=point.pos+U;me.input.aim=F;
                    if(key==-1)Use(me,action,id);
                    else{
                        me.stable=100;me.hook=me.cast=0;Act(me,key==8?9:8,key);
                    }
                }
                if(route==7)clock=7;
                if(route==1)At("hub",0);
                else At("seal",0);
                Test(game.seals==0,"no bypass for "+fate.name);
                for(int step=0;step<3;step++){
                    int id=route==2?signalOrder[step]:route==9?2-step:step;
                    switch(route){
                        case 0:At("hub",0,5);At("seal",id);break;
                        case 1:At("seal",id);At("hub",0);break;
                        case 2:At("seal",id);break;
                        case 3:At("seal",id,3);break;
                        case 4:if(step==0)At("hub",0);At("seal",id);break;
                        case 5:At("seal",id,anchors[id]);break;
                        case 6:At("hub",0,4);At("seal",id);break;
                        case 7:clock=18+step*6;At("seal",id);break;
                        case 8:At("seal",id,6);At("seal",id,8);break;
                        case 9:At("seal",id,8);break;
                    }
                    if(step==0){
                        game.time=clock;game=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
                        Test(game.Valid()&&game.seals==(1<<id),"partial save "+fate.name);
                    }
                }
                Test(game.Valid()&&game.ending==route&&panel=="ending","complete "+fate.name);
            }
            game=new Campaign();Scene(-1);Physics.SyncTransforms();
            var actor=me;
            actor.grounded=true;actor.render.Animate(actor,false);
            var legs=actor.art.GetComponentsInChildren<Transform>().Where(t=>t.name=="Ankle").ToArray();
            Test(legs.Length==2&&legs.All(t=>float.IsFinite(t.position.y)&&t.up.y>.95f),"two gravity-aligned boots");
            var statue=Spawn(3,U*5+F*10);
            var face=statue.art.localRotation;
            statue.attack=.32f;Flutter(statue);
            Test(Quaternion.Angle(face,statue.art.localRotation)>6,"guardian release pose");
            float size=statue.halo.localScale.x;
            statue.hp=statue.limit/5;Flutter(statue);
            Test(statue.halo.localScale.x>size,"guardian phase expands the halo");
            var before=actor.hp;actor.protect=0;Damage(actor,2);
            Test(actor.hp<before&&actor.reaction>0,"hurt response follows damage");
            Restore(actor);Test(actor.reaction==0&&actor.reachTime==0,"respawn clears gestures");
            Scene(0);Visit("rune",0);
            Test(me.reachTime>0&&(quest.tuned&1)==1,"attunement gesture follows quest progress");
            game=new Campaign();Scene(-1);clock=0;
            var pilot=me;pilot.rb.position=U*34;pilot.up=R;pilot.anchored=true;
            pilot.input=new Order{aim=R};
            pilot.rb.rotation=Quaternion.identity;Walk(pilot,.02f);
            yield return new WaitForFixedUpdate();
            Test(V.Dot(pilot.rb.rotation*U,R)>.98f,"capsule realigns when looking parallel to local up");
            pilot.up=R;pilot.anchored=true;pilot.rb.position=U*34;
            pilot.mode=4;pilot.boost=1;
            var cargo=Spawn(4,pilot.pos+U);
            Walk(pilot,.02f);
            var toward=cargo.pos+cargo.rb.linearVelocity*.1f-pilot.pos;
            Test(Mathf.Abs(toward.x)<.001f&&Mathf.Abs(toward.magnitude-3)<.03f,"orbit stays in local tangent plane");
            pilot.boost=0;pilot.up=U;pilot.anchored=false;pilot.input=new Order{aim=F};
            pilot.rb.position=U*34;pilot.rb.linearVelocity=R*9;pilot.drift=0;
            pilot.gravity=O;pilot.grounded=false;pilot.stun=0;
            var priorMode=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
            try{
                Physics.Simulate(.02f);
                pilot.rb.linearVelocity=R*9;
                Walk(pilot,.02f);Physics.Simulate(.02f);
                Test(Mathf.Abs(pilot.rb.linearVelocity.x-9)<.01f,"unsteered zero gravity conserves momentum");
                pilot.rb.position=U*34;pilot.input=new Order{aim=F};pilot.rb.linearVelocity=O;
                pilot.gravity=R*23;pilot.up=U;
                Walk(pilot,.02f);Physics.Simulate(.02f);
                Test(pilot.rb.linearVelocity.x>.44f&&Mathf.Abs(pilot.rb.linearVelocity.y)<.01f,"gravity acceleration follows field while view turns");
                pilot.up=U;pilot.gravity=-U*23;pilot.rb.position=U*(tide-4.1f)+R*81;
                pilot.rb.linearVelocity=-U*7;
                Walk(pilot,.02f);Physics.Simulate(.02f);
                Test(pilot.rb.linearVelocity.y> -7,"deep water still provides buoyancy");
            }finally{Physics.simulationMode=priorMode;}
            game=new Campaign();clock=0;Scene(0);
            Physics.SyncTransforms();
            var marker=stations[0]+U*5;
            var planTest=chimes[0];
            float crossTime=(V.Dot(stormWays[0].position,normalOfFront)+game.seed%131)/speedOfFront;
            clock=crossTime;WeatherArt();
            Test(stormWays[0].gameObject.activeSelf&&Gust(stormWays[0].position).magnitude>5,"storm opens a shortcut and pushes bodies");
            var orb=Spawn(5,stormWays[0].position+U*2);
            orb.rb.linearVelocity=O;
            var sim=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
            try{
                WeatherForce(orb);Physics.Simulate(.02f);
                Test(V.Dot(orb.rb.linearVelocity,across)>.07f,"projectile arcs inside a walking storm");
                clock=crossTime+12;WeatherArt();
                Test(!stormWays[0].gameObject.activeSelf,"storm road expires");
                Visit("bellchest",0);Test(!quest.windCache,"cannot collect unresolved bell treasure");
                foreach(var tone in new[]{planTest.second,planTest.first,planTest.second,planTest.third}){
                    int side=Array.IndexOf(planTest.face,tone);
                    me.rb.position=marker;me.rb.rotation=Quaternion.identity;me.rb.linearVelocity=O;
                    me.input=new Order{aim=-normals[side]};me.anchored=false;me.up=U;
                    Physics.SyncTransforms();Act(me,3,0);
                    Test(me.anchored&&V.Dot(me.up,normals[side])>.999f,"aimed surface "+side);
                    for(int t=0;t<51;t++){fields.Apply(me);Walk(me,.02f);Physics.Simulate(.02f);}
                    Test(BellSurface(me,0)==side,"physical landing "+side);
                    StrikeBell(me,0);
                }
                Test(quest.bells==3,"three correct landings after a false start");
                Act(me,4,0);Test(!me.anchored&&me.up==U,"release to normal gravity");
                int oldWood=Stats(me).wood;
                Visit("bellchest",0);Visit("bellchest",0);
                var snapshot=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
                Test(snapshot.Valid()&&snapshot.chapters[0].windCache&&Stats(me).wood==oldWood+6,"one saved reward for storm chest");
            }finally{Physics.simulationMode=sim;}
            clock=0;
            for(int step=0;step<360000;step++)AdvanceClock(.02f);
            Test(Mathf.Abs(clock-7200)<.01f,"clock after two simulated hours");
            for(int step=360000;step<12600000;step++)AdvanceClock(.02f);
            Test(Mathf.Abs(clock-252000)<.05f,"clock after seventy simulated hours");
            CheckGear(Test);CheckCarry(Test);CheckMantles(Test);
            Debug.Log("AUDIT COMPLETE "+checks+" checks "+failures+" failed");
            Application.Quit(failures==0?0:3);
        }
    }
}
#endif
