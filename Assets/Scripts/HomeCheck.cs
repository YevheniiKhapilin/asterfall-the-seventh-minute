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
        string probeDestination;
        int probeCommits;
        V Cabin(bool extend=false){
            int offset=extend?game.structures.Count:0;
            int timber=extend?Stats(me).wood:30;
            Check(TrialHouse(false,extend),"build a foundation, three walls, doorway and roof through construction orders");
            V floor=Position(game.structures[offset]);
            void Furnish(int option){
                Physics.SyncTransforms();
                var aim=(floor-me.pos-U*.49f).normalized;
                var reason=PlanPiece(me,aim,option,0,out _,out _);
                Check(reason==null,"place "+parts[option]+" on the foundation through the doorway "+reason);
                BuildCommand(me,new Order{aim=aim,action="build",option=option,revision=game.buildRevision});
            }
            Furnish(8);Furnish(7);Physics.SyncTransforms();
            Check(game.structures.Count==offset+8&&Stats(me).wood==timber-24&&game.Valid(),"bed and ward cost ten timber with valid supports");
            return floor;
        }
        void ByQuilt(Body b,V floor){
            b.rb.position=floor+R*1.12f+U*1.01f+F*.82f;
            b.rb.linearVelocity=O;b.grounded=true;b.input=new Order{aim=F};
            Physics.SyncTransforms();
        }
        void HomeSmoke(){
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                playing=true;
                var floor=Cabin();
                ByQuilt(me,floor);
                Check(BedReach(me,out int bed)&&Shelter(me,bed)==null,"rest under a supported roof");
                near=Nearest(me);Interact();
                Check(panel=="rest","E opens rest choices");
                SnapshotWorld();
                foreach(float remaining in new[]{1f,3f,0f}){
                    me.RestoreHit(1,remaining);
                    Check(me.hitAt==1-(6-remaining)&&me.ArmorDelay(1)==remaining&&me.ArmorDelay(1+remaining)==0,
                        "startup t=1 expiry after "+remaining+" s");
                    Stats(me).armorDelay=remaining;
                    Scene(game.location,true);Physics.SyncTransforms();me.grounded=true;
                    string decision=RestBlock(me,bed,1103);
                    Debug.Log($"HOME DAMAGE now {Time.time} hit {me.hitAt} remaining {remaining} block {decision}");
                    Check(remaining>0?decision=="Wait until the danger has passed":decision==null,
                        "rest after restoring "+remaining+" s armor delay");
                }
                near=Nearest(me);Interact();
                var issue=RestBlock(me,bed,1103);
                Check(issue==null,"bed safe "+issue);
                RequestRest(1);
                Check(clock==1104&&panel=="","wake at dawn");
                Check((me.pos-(floor+R*1.12f+U*1.01f+F*.82f)).sqrMagnitude<.0001f&&me.up==U,"same bed and gravity");
                WardChecks(floor);
            }finally{Physics.simulationMode=prior;}
        }
        void WardChecks(V p){
            bool Inside(float r,float margin=0)=>WardAt(p+R*r,out _,margin);
            int i=game.structures.FindIndex(c=>c.id=="ward");
            Check(Inside(14.99f)&&Inside(15)&&!Inside(15.01f)&&WardAt(p+U*14.99f,out _)&&!WardAt(p+U*15.01f,out _)&&
                !WardAt(p+U*12+R*10,out _),"spherical 14.99 / 15 / 15.01 and elevation");
            Check(Inside(16,BirthMargin)&&!Inside(16.01f,BirthMargin)&&Inside(16.69f,SteerMargin)&&!Inside(17,SteerMargin),"16 m birth and 16.7 m steering margins");
            Check(!WardAllowed(Dais)&&!WardAllowed(Centre(0)+U*5)&&!WardAllowed(Centre(8)+F*72)&&!WardAllowed(O),"no protection in hunts, vaults, district edges or court");
            var ward=game.structures[i];
            ward.support=0;Check(!Inside(0)&&WardState(i)=="Unsupported","support lost without render refresh");ward.support=1;
            var old=game;game=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(old));
            Check(Inside(1),"load protection before rebuilding render objects");game=old;
            var peer=Spawn(0,p-F*5+U*2,71,"Guest-Craft");peer.grounded=true;
            void Remove(Body b,V target){
                Physics.SyncTransforms();
                var aim=(target-b.pos-U*.49f).normalized;
                BuildCommand(b,new Order{aim=aim,action="remove",revision=game.buildRevision,fast=true,option=0});
            }
            int v=game.buildRevision;
            me.rb.position=p-F*6+U*2+R*2;
            Remove(peer,p+U);Remove(peer,p-F*1.1f);
            Check(v==game.buildRevision&&Inside(1)&&Stats(peer).wood==0,"guest cannot dismantle another keeper’s ward or its foundation");
            peer.rb.position=p-F+U;building=true;Physics.SyncTransforms();
            Check(WardReach(peer,out int index)&&index==i,"host preview does not suppress remote use");
            building=false;peer.input.building=true;
            Check(!WardReach(peer,out _),"remote preview suppresses that actor only");peer.input.building=false;
            void Toggle(Body b)=>ToggleWard(b,new Order{option=i,revision=game.buildRevision});
            Toggle(peer);Check(Inside(1),"keeper-only switch");
            peer.rb.position=p-F*7+U+R*2;me.rb.position=p-F+U;Physics.SyncTransforms();
            Toggle(me);Check(ward.disabled&&!Inside(1),"switch off");
            me.combat=1;Toggle(me);Check(ward.disabled,"cannot activate in combat");me.combat=0;
            var foe=Spawn(1,p+R*6+U);Toggle(me);Check(ward.disabled,"cannot activate near hostile");
            Vanish(foe);
            string Spacing(float delta){
                V q=p+F*delta;
                var a=new Structure{id="plinth",x=q.x,y=q.y,z=q.z};
                game.structures.Add(a);
                var w=new Structure{id="ward",support=game.structures.Count,owner=me.owner,x=q.x,y=q.y,z=q.z};
                var why=WardPlan(me,w);
                game.structures.Remove(a);return why;
            }
            Check(Spacing(29.99f)?.StartsWith("Overlap")==true&&Spacing(30)==null&&Spacing(30.01f)==null,"disabled wards still reserve 30 m");
            int cap=ecology.maxWards;ecology.maxWards=1;
            Check(Spacing(31)=="Ward limit reached","disabled wards count toward cap");ecology.maxWards=cap;
            Toggle(me);Physics.SyncTransforms();Check(Inside(1),"keeper reactivation");
            game.structures.Add(new Structure{id="ward",support=1,owner=peer.owner,x=p.x,y=p.y,z=p.z});
            Check(WardState(i+1)=="Overlap"&&Inside(1),"corrupt duplicate cannot stack");
            game.structures.RemoveAt(i+1);
            peer.rb.position=p+R*80+U;
            me.rb.position=p+R*4+U*4;
            var beast=Spawn(1,p+R*8+U*4);beast.ordinary=true;
            Physics.SyncTransforms();Think(beast,.02f);
            Check(beast.rb.linearVelocity.x>0&&beast.windup==0&&me.combat==0,"ordinary intruder retreats");
            beast.combat=2;Think(beast,.02f);
            Check(beast.windup>0&&me.combat>0,"active fight retained across boundary");
            beast.ordinary=false;beast.combat=beast.windup=0;me.combat=0;Think(beast,.02f);
            Check(beast.windup>0&&me.combat>0,"scripted kind one exempt");Vanish(beast);
            foreach(int kind in new[]{2,3}){
                var boss=Spawn(kind,p+R*10+U*4);me.combat=0;Physics.SyncTransforms();Think(boss,.02f);
                Check(me.combat>0,"hunt or guardian exempt "+kind);Vanish(boss);
            }
            ByQuilt(me,p);me.combat=0;peer.rb.position=p-U*2+F*5;
            var walker=Spawn(1,p+R*20+U);walker.ordinary=true;walker.checkpoint=p+U;
            float closest=100;
            for(int step=0;step<180000;step++){
                AdvanceClock(.02f);
                Think(walker,.02f);walker.rb.position+=walker.rb.linearVelocity*.02f;
                closest=Mathf.Min(closest,(walker.pos-p).magnitude);
            }
            Check(closest>15&&closest<17&&walker.windup==0&&me.combat==0,"three solar cycles of ward steering at 50 Hz, closest "+closest);
            me.rb.position=p-F*5+U*2;Remove(me,p-F*1.1f);
            Check(game.structures.Count==0&&!Inside(1)&&game.Valid(),"owner dismantle cascades exactly once");
        }
        void SpawnChecks(){
            var cfg=JsonUtility.FromJson<HabitatSettings>(Resources.Load<TextAsset>("Habitats").text);
            Array.Reverse(cfg.profiles);cfg.Validate();
            Check(cfg.hare.id=="wickhare"&&cfg.heron.id=="inkHeron"&&cfg.hunter.id=="quayHunter","profile IDs survive reorder");
            cfg.profiles[0].id="wickhare";bool rejected=false;
            try{cfg.Validate();}catch(FormatException){rejected=true;}
            Check(rejected,"duplicate profile rejected");
            foreach(int seed in new[]{71407,93167}){
                string baseline=null;
                for(int reverse=0;reverse<2;reverse++){
                    party.Clear();game=new Campaign{seed=seed};clock=0;Scene(-1);panel="";
                    for(int j=1;j<=3;j++)Spawn(0,R*j*2+U,j,"Guest-"+j);
                    if(reverse!=0){
                        var players=party.Values.Reverse().ToArray();party.Clear();
                        foreach(var b in players)party.Add(b.id,b);
                    }
                    V origin=U;
                    foreach(var b in party.Values){b.rb.position=origin;b.input.aim=F;}
                    eye.transform.position=origin;eye.transform.rotation=Quaternion.LookRotation(F);
                    Check(!Unseen(origin-F*24.99f)&&Unseen(origin-F*25)&&Unseen(origin-F*25.01f),"25 m inclusive minimum "+seed);
                    bool hidden=true;
                    foreach(var b in party.Values){
                        b.input.aim=-F;hidden&=!Unseen(origin-F*30);b.input.aim=F;
                        b.rb.position=origin-F*8;hidden&=!Unseen(origin-F*30);b.rb.position=origin;
                    }
                    Check(hidden,"each player independently vetoes birth "+seed);
                    V q=R*32+F*32;
                    game.structures.Add(new Structure{id="plinth",x=q.x,z=q.z});
                    game.structures.Add(new Structure{id="ward",owner=me.owner,x=q.x,z=q.z,support=1});
                    Physics.SyncTransforms();
                    int count=0,invalid=0,inside=0;
                    var rng=new System.Random(seed);
                    for(int j=0;j<800;j++){
                        clock=(j*31)%3600;
                        V a=R*rng.Next(-54,55)+F*rng.Next(21,62);
                        foreach(var b in party.Values)b.input.aim=-F;
                        eye.transform.rotation=Quaternion.LookRotation(-F);
                        bool hostile=j%2==0;
                        if(!Birth(a,hostile,out var actual))continue;
                        count++;
                        if(!hostile&&WardAt(actual,out _))inside++;
                        if(hostile&&(actual-q).sqrMagnitude<=256)invalid++;
                        foreach(var b in party.Values)if((b.pos-actual).sqrMagnitude<625||V.Dot(actual-b.pos,b.input.aim)>=0)invalid++;
                        if(!Physics.Raycast(actual+U*2,-U,out var ground,4,~0,QueryTriggerInteraction.Ignore)||
                           ground.collider.name!="Landscape"||ground.normal.y<.67f||Mathf.Abs(actual.y-ground.point.y-(hostile?1.32f:0))>.01f)invalid++;
                    }
                    Check(count>=100&&invalid==0&&inside>0,$"seed {seed} reverse {reverse} attempts 800 / valid {count} / invalid {invalid} / friendly inside {inside}");
                    string actualActors=ObserveBirths(seed);
                    if(reverse==0)baseline=actualActors;
                    else Check(actualActors==baseline,"friendly and hunter identities and positions independent of insertion order "+seed);
                }
            }
            party.Clear();ForageWorld();
            Wild animal=wild.Values.First(a=>!a.bird);
            bool contact=true;
            for(int j=0;j<10;j++){
                CastWell(animal.p,true);WildMove(animal);
                contact&=animal.height>0&&animal.state==Habit.Lift;
                foreach(var e in eddies)fields.fields.Remove(e.field);eddies.Clear();
                for(int k=0;k<8;k++)WildMove(animal);
                contact&=animal.height==0&&Footing(animal.p,out var soil)&&V.Dot(animal.up,soil.normal)>.99f;
            }
            Check(contact,"ten suspension and landing cycles on terrain normals");
        }
        // Separate beds for the network/race tests. Construction itself is exercised by Cabin.
        void CrewBeds(){
            int index=0;
            foreach(var b in party.Values.OrderBy(x=>x.id)){
                var p=R*(-36+8*index)+F*36+U*2;
                int root=game.structures.Count+1;
                void Piece(string id,int turn,int support)=>game.structures.Add(new Structure{id=id,turn=turn,support=support,x=p.x,y=p.y,z=p.z});
                Piece("plinth",0,0);
                for(int side=0;side<4;side++)Piece(side==2?"arch":"partition",side,root);
                Piece("gable",0,root+1);Piece("bed",0,root);
                ByQuilt(b,p);b.rb.position=p+R*.96f+F*.29f+U;Stats(b).food=87-index;Stats(b).water=94;
                index++;
            }
            game.buildRevision++;CampModels();Physics.SyncTransforms();Save();
        }
        void SleepChecks(string root){
            var path=Path.Combine(root,"night.json");
            string fixture=Path.Combine(Application.isEditor?Application.dataPath+"/..":Environment.CurrentDirectory+"/../..","Tools/Migration/60a5acb.json");
            File.Copy(Path.GetFullPath(fixture),path);
            var prior=saves.Load(path);
            Check(prior.Valid()&&prior.ferry==0&&prior.ferryAt==0&&prior.time==1199.5f&&prior.chapters[2].hunted&&prior.Player("Keeper").cakes==1&&
                prior.Player("Guest-OldCrew").food==48&&prior.structures[1].support==1&&prior.nextHunter==0,"load frozen pre-ward v3 slot");
            ExtendLegacy(prior,path);
            path=Path.Combine(root,"roundtrip.json");
            party.Clear();var p=Cabin();ByQuilt(me,p);
            int bed=6;
            var bag=Stats(me);
            bag.food=10;Check(RestBlock(me,bed,100)!=null,"unsafe hunger projection denied");bag.food=100;
            bag.water=11;Check(RestBlock(me,bed,100)!=null,"unsafe thirst projection denied");bag.water=100;
            game.structures[4].support=0;Check(Shelter(me,bed)!=null,"unsupported roof blocks sleep");game.structures[4].support=2;
            game.structures[1].support=0;Check(Shelter(me,bed)!=null,"broken wall blocks sleep");game.structures[1].support=1;
            me.up=R;Check(Shelter(me,bed)!=null,"gravity mismatch");me.up=U;
            game.battle=true;Check(RestBlock(me,bed,100)!=null,"guardian cannot be skipped");game.battle=false;
            game.pulseUntil=clock+1;Check(RestBlock(me,bed,100)!=null,"active pulse cannot be skipped");game.pulseUntil=0;
            var invader=Spawn(1,me.pos+R*7);Check(RestBlock(me,bed,100)!=null,"threat inside home still blocks sleep");Vanish(invader);
            worldSeconds=1199.99;AdvanceClock(.02f);
            Check(Math.Abs(worldSeconds-1200.01)<.00001&&sunTime<.0001f,"1199.99 to 1200.01 phase wrap");
            var expected=Solar.Next(worldSeconds,2);double from=worldSeconds;
            for(int j=0;j<25199;j++)AdvanceClock(.02f);
            AdvanceClock((float)(expected-worldSeconds));
            float seaLevel=tide,light=daylight,front=Front(p);worldSeconds=from;
            var plot=new Structure{id="garden",x=p.x+6,y=p.y,z=p.z,ready=clock+120};
            game.structures.Add(plot);game.buildRevision++;CampModels();Physics.SyncTransforms();
            game.chapters[2].hunted=true;game.chapters[1].anchor=true;game.chapters[1].tuned=7;
            game.nextHunter=clock+210;
            game.Player("Guest-OldCrew").food=48;
            int fruit=bag.fruit;
            for(int j=0;j<10;j++){
                int choice=j%2==0?2:1;
                var order=Consent(choice,bed,game.buildRevision);
                float elapsed=(float)(order.boundary-worldSeconds);
                bag.RestCost(elapsed,out float hunger,out float thirst);
                float food=bag.food-hunger,water=bag.water-thirst;
                var pos=me.pos;
                CommitVote(order,path);
                if(j==0)Check(clock==expected&&Mathf.Abs(tide-seaLevel)<.001f&&Mathf.Abs(daylight-light)<.001f&&Mathf.Abs(Front(p)-front)<.002f&&
                    clock>=plot.ready&&bag.fruit==fruit&&clock>=game.nextHunter,"elapsed baseline matches tide, weather, daylight and maturity without auto-harvest");
                float recovery=game.nextHunter;
                game=saves.Load(path);clock=game.time;Scene(game.location,true);
                Physics.SyncTransforms();bag=Stats(me);
                Check(game.Valid()&&game.time==order.boundary&&Mathf.Abs(bag.food-food)<.001f&&Mathf.Abs(bag.water-water)<.001f&&
                    me.owner=="Keeper"&&(me.pos-pos).sqrMagnitude<.0001f&&game.nextHunter==recovery&&game.Player("Guest-OldCrew").food==48&&
                    game.chapters[2].hunted&&game.chapters[1].anchor&&WardAt(p,out _)&&game.structures[7].owner=="Keeper"&&
                    game.structures[8].ready==plot.ready&&bag.fruit==fruit,"sleep, replay rejection and slot round trip "+j);
                me.grounded=true;
            }
            for(int n=2;n<=4;n++){
                party.Clear();game=new Campaign();clock=50;Scene(-1);panel="";
                for(int j=1;j<n;j++)AddPlayer(j,"Guest-"+j);
                CrewBeds();
                Order Ballot(int j,int choice=2)=>Consent(choice,j*7+6,game.buildRevision);
                var stale=Ballot(1);Vote(me,Ballot(0));Vote(me,Ballot(0));
                Check(ready==1&&clock==50,"repeat vote does not count twice "+n);
                Vote(me,Ballot(0,0));Vote(party[1],stale);
                Check(ready==0&&clock==50,"cancel and stale consent "+n);
                Vote(me,Ballot(0));Vote(party[1],Ballot(1,1));
                Check(ready==0&&clock==50,"conflicting schedules "+n);
                Vote(me,Ballot(0));party[1].RestoreHit(Time.time,3);CheckConsent();
                Check(ready==0&&clock==50,"recent peer damage interrupts consent "+n);
                party[1].RestoreHit(Time.time,0);
                Vote(me,Ballot(0));party[1].combat=10;CheckConsent();party[1].combat=0;
                Check(ready==0&&clock==50,"combat interrupts readiness "+n);
                Vote(me,Ballot(0));var quilt=game.structures[6];quilt.support=0;CheckConsent();quilt.support=1;
                Check(ready==0&&clock==50,"bed support lost mid vote "+n);
                Vote(me,Ballot(0));me.rb.position+=R*3;CheckConsent();ByQuilt(me,Position(quilt));
                Check(ready==0&&clock==50,"leaving bed cancels "+n);
                Vote(me,Ballot(0));LeftForTest(n-1);
                Check(ready==0&&clock==50,"disconnect cannot lower quorum "+n);
                if(n>2)Vote(me,Ballot(0));
                AddPlayer(n-1,"Guest-"+(n-1));ByQuilt(party[n-1],Position(game.structures[n*7-1]));
                Check(ready==0&&clock==50,"roster reset on join "+n);
                for(int j=0;j<n;j++)Vote(party[j],Ballot(j));
                Check(ready==0&&clock==504&&party.Values.All(b=>Stats(b).water<94), "shared dusk once "+n);
            }
        }
        void LeftForTest(int id){
            online=true;try{Left((ulong)id);}finally{online=false;}
        }
        IEnumerator HomeArt(){
            ForageWorld();heading=F;pitch=-9;expires=0;
            yield return Capture("lantern-ash");
            party.Clear();var floor=Cabin();
            panel="";first=false;expires=0;
            me.rb.position=floor-F*5-R*2+U*1.1f;
            me.rb.linearVelocity=O;me.input=new Order{aim=F,view=F,bearing=F};
            axis=U;heading=F;pitch=2;zoomGoal=zoom=4;
            Physics.SyncTransforms();
            yield return Capture("ward-house");
            Check(heading==F&&axis==U&&pitch==2&&zoom==4&&me.input.move==O,"scripted view and movement remain neutral");
            ReplayOffsetView();
            Check(TraceView("outcrop"),"inner rail actually hits glacial erratic under 2.08 m");
            Check(closeView,"outcrop hides the rig in a compressed camera view");
            me.rb.position=floor-F*5+U*1.1f;me.rb.linearVelocity=O;
            zoomGoal=zoom=2.4f;pitch=-23; // Legal zoom and 2.18 m forward depth.
            yield return new WaitForSecondsRealtime(.42f);
            Check(Mathf.Abs(ForwardDepth-2.18f)<.015f,"outward depth "+ForwardDepth);
            Check(closeView,"rig stays hidden inside the camera release band");
            zoomGoal=zoom=4;pitch=2;
            yield return Capture("ward-return");
            TraceView("release");
            Check(!closeView,"rig visible when camera clears the stone");
            zoomGoal=zoom=2.4f;pitch=-23; // Legal zoom and 2.18 m forward depth.
            yield return new WaitForSecondsRealtime(.42f);
            Check(Mathf.Abs(ForwardDepth-2.18f)<.015f,"inward depth "+ForwardDepth);
            Check(!closeView,"rig stays visible approaching the same distance");
            OpenBook(2,8);yield return Capture("bed-guide");
            panel="";ByQuilt(me,floor);heading=(F-R*.84f).normalized;pitch=34;first=true;expires=0;
            yield return Capture("ward-quilt");
            Debug.Log("HOME CONTACT "+(me.pos-floor)+" ground "+me.grounded+" up "+me.up+" velocity "+me.rb.linearVelocity+" / "+RestBlock(me,6,95));
            near=Nearest(me);Interact();
            Check(panel=="rest","rest menu via E");
            yield return Capture("rest");
            RequestRest(2);
            Check(panel==""&&clock>=504,"wake after menu confirmation");
            Debug.Log("HOME ART COMPLETE "+Screen.width+"x"+Screen.height);
        }
        IEnumerator TestCrewRest(bool client,int size){
            Connect(client,true);
            float limit=Time.realtimeSinceStartup+25;
            while((party.Count!=size||me==null)&&Time.realtimeSinceStartup<limit)yield return null;
            Check(party.Count==size&&me!=null,"all peers present "+size);
            if(!client){clock=100;CrewBeds();}
            limit=Time.realtimeSinceStartup+12;
            int bed=-1;
            while((!BedReach(me,out bed)||Shelter(me,bed)!=null)&&Time.realtimeSinceStartup<limit)yield return null;
            Check(bed>=0&&Shelter(me,bed)==null,"distinct sheltered bed "+local);
            int epoch=sleepEpoch;
            // Host alone consents first. Each guest must see readiness and withdrawal.
            if(!client){OpenRest(bed);RequestRest(2);}
            limit=Time.realtimeSinceStartup+8;
            while(ready!=1&&Time.realtimeSinceStartup<limit)yield return null;
            Check(ready==1&&destination==2&&clock<504,"one vote visible");
            if(!client){yield return new WaitForSecondsRealtime(1.2f);LeaveBed();}
            limit=Time.realtimeSinceStartup+8;
            while(epoch==sleepEpoch&&Time.realtimeSinceStartup<limit)yield return null;
            Check(ready==0&&clock<504&&sleepEpoch==epoch+1,"cancel replicated");
            yield return new WaitForSecondsRealtime(.42f);
            Check(game.buildRevision==1&&game.structures.Count==size*7,"pose packets preserve authoritative construction");
            OpenRest(bed);
            float water=Stats(me).water;
            V start=me.pos;
            epoch=sleepEpoch;
            var order=Consent(2,bed,game.buildRevision);
            RequestRest(2);
            if(client)Send(order);else Vote(me,order);
            limit=Time.realtimeSinceStartup+9;
            while(sleepEpoch==epoch&&Time.realtimeSinceStartup<limit)yield return null;
            yield return new WaitForSecondsRealtime(.35f);
            Debug.Log($"PROBE bed {size} / local {local} / epoch {epoch} to {sleepEpoch} / clock {clock} / water {water} to {Stats(me).water} / {message}");
            Check(sleepEpoch==epoch+1&&clock>=504&&clock<515&&ready==0&&panel!="rest"&&
                (me.pos-start).magnitude<.15f&&Stats(me).water<water-4&&Stats(me).water>water-7,"one dusk with duplicate requests");
            Debug.Log("CREW REST COMPLETE "+size);
            yield return new WaitForSecondsRealtime(client?1.5f:2.5f);
        }
        // Continuous, fixed-seed control route. No inventory grants, repositioning or command bypass.
        void Trek(string root){
            playing=true;game=new Campaign{seed=71407};clock=0;party.Clear();Scene(-1);panel="";Physics.SyncTransforms();
            int frames=0;float walked=0;
            void Step(V input,bool jump=false){
                V before=me.pos;
                me.input=new Order{move=input,aim=input==O?F:input};
                if(jump)Act(me,1,0);
                Simulate(.02f);Physics.Simulate(.02f);
                if(++frames%10==0)Track();
                walked+=V.Distance(before,me.pos);
            }
            void Wait(int ticks){for(int i=0;i<ticks;i++)Step(O);}
            float Distance(V q)=>V.ProjectOnPlane(q-me.pos,U).magnitude;
            bool WalkTo(V q,float stop=1.5f){
                int limit=120+(int)(Distance(q)*10);
                float best=Distance(q);
                int progress=0;
                for(int j=0;j<limit&&Distance(q)>stop;j++){
                    var forward=V.ProjectOnPlane(q-me.pos,U).normalized;
                    if(Distance(q)<best-.15f){best=Distance(q);progress=j;}
                    int stuck=j-progress;
                    Step(stuck>25&&stuck%45<20?V.Cross(U,forward):forward,stuck==15);
                }
                Wait(34);return Distance(q)<=stop+.7f;
            }
            void UseAction(){near=Nearest(me);FindSupplies();Interact();}
            Wait(45);
            var ash=points.Single(m=>m.action=="ash");
            WalkTo(ash.pos,2);UseAction();
            Check(panel=="pack"&&page==0&&entry==10&&game.journal.Contains(AshNote),"walk from hearth to forager sign and open recipe");
            panel="";
            var t=Stats(me);
            bool Collect(int kind){
                foreach(var n in stage.GetComponentsInChildren<Supply>().Where(n=>n.kind==kind&&Distance(n.foot)<60)
                    .OrderBy(n=>Distance(n.foot)).Take(6)){
                    if(!n||!WalkTo(n.foot))continue;
                    int id=n.key;
                    for(int i=0;i<blows[kind]&&InReach(me)==n;i++){UseAction();Wait(45);}
                    if(game.harvested.Contains(id))return true;
                }
                return false;
            }
            Check(Collect(2)&&Collect(3)&&Collect(4),"walk to windfall, caps and bulbs and harvest with E");
            for(int i=0;i<8&&t.wood<28;i++)if(!Collect(0))break;
            Check(t.wood>=28&&t.caps>=1&&t.bulbs>=1&&t.fruit>=1,"chop timber and stock the kitchen");
            Debug.Log($"TREK gathered at {me.pos} / {walked} m / {t.wood} timber / {clock}");
            V site=O;
            for(int z=32;z<76&&site==O;z+=4)for(int x=-40;x<=40;x+=4){
                var q=new V(x,0,z);
                if(!Physics.Raycast(q+U*11,-U,out var ground,16)||ground.collider.name!="Landscape")continue;
                q=ground.point+U*.49f;
                if(!WardAllowed(q)||Physics.CheckBox(q+U*2.35f,new V(2.1f,2.34f,2.1f)))continue;
                if(SiteCheck(me,new Structure{id="plinth",x=x,y=q.y,z=z},0)!=null)continue;
                if(!WalkTo(q-F*4.5f,.5f)||!me.grounded)continue;
                var aim=(ground.point-me.pos-U*.49f).normalized;
                if(PlanPiece(me,aim,0,0,out _,out _)!=null)continue;
                site=q;break;
            }
            Check(site!=O,"walk to dry building site");
            void Place(int kind,int face,V point){
                OpenBook(2,kind);ChoosePiece(kind);turn=face;
                var aim=(point-me.pos-U*.49f).normalized;
                int prior=game.structures.Count;
                BuildCommand(me,new Order{action="build",aim=aim,option=part,angle=turn,revision=game.buildRevision});
                DropPreview();Physics.SyncTransforms();
                Check(game.structures.Count==prior+1,"guide construction "+parts[kind]+" "+face+(game.structures.Count==prior?" / "+message:""));
            }
            Place(0,0,site-U*.49f);
            Place(2,0,site);Place(2,1,site);Place(2,3,site);
            Place(5,0,site+F*1.89f+U*1.62f);Place(3,2,site);Place(8,0,site);Place(7,0,site);
            Debug.Log($"TREK entrance {site} / {me.pos}");
            Wait(4);
            for(int i=0;i<55&&me.pos.z<site.z-1.6f;i++)Step(F);
            Wait(42);
            Check(UnderRoof(me.pos)&&me.grounded,"walk up sill and through doorway "+(me.pos-site));
            void Recipe(int i,V aim){
                OpenBook(0,i);me.input.aim=aim;UseRecipe();panel="";
            }
            for(int j=0;j<16&&!NearCamp(me.pos,"fire",6,out _);j++)Recipe(3,Quaternion.AngleAxis(j*22.5f,U)*-F);
            Check(NearCamp(me.pos,"fire",6,out _),"place fire near gable");
            Recipe(10,F);Recipe(11,F);
            Check(t.cakes==1&&t.fed>0,"pack two cakes and eat one");
            WalkTo(site+R*.94f-F*.75f,.36f);
            WalkTo(site+R*.98f+F*.47f,.31f);
            UseAction();
            Check(panel=="rest","reach quilt on foot "+(me.pos-site));
            RequestRest(2);
            Check(clock==504&&panel=="","confirm dusk from cabin "+message);
            SnapshotWorld();
            string path=Path.Combine(root,"trek.json");
            var departure=me.pos;
            saves.Commit(path,game);game=saves.Load(path);clock=game.time;Scene(game.location,true);
            Physics.SyncTransforms();
            Check(WardAt(me.pos,out _)&&Stats(me).cakes==1&&V.Distance(me.pos,departure)<.01f,"reload at bed with food and ward");
            Wait(25);WalkTo(site+R*.9f-F*1.1f,.25f);WalkTo(site-F*1.23f,.22f);
            WalkTo(site-F*8,.6f);
            Check(!UnderRoof(me.pos)&&me.pos.z<site.z-4,"return through door to wilderness "+(me.pos-site));
            Debug.Log($"TREK COMPLETE {walked:0.0} m / {frames} ticks / {game.harvested.Count} harvests / {Stats(me).wood} timber left / position {me.pos}");
        }
        IEnumerator WardSoak(){
            playing=true;party.Clear();
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                var floor=Cabin();
                panel="help";me.rb.position=floor+R*.96f+F*.29f+U;
                me.input=new Order{aim=-F};me.rb.linearVelocity=O;
                Physics.SyncTransforms();
                var hunter=Spawn(1,floor+R*20+U*6);
                hunter.ordinary=true;hunter.checkpoint=floor+U*4;
                float closest=100;
                int breaches=0,unsafeTicks=0;
                for(int batch=0;batch<180;batch++){
                    for(int tick=0;tick<1000;tick++){
                        Simulate(.02f);Physics.Simulate(.02f);
                        if(!me.live||me.combat>0||me.hp!=me.limit||!UnderRoof(me.pos))unsafeTicks++;
                        foreach(var b in bodies.Values)if(b.live&&b.ordinary){
                            float d=V.Distance(b.pos,floor);
                            closest=Mathf.Min(closest,d);
                            if(d<=15)breaches++;
                        }
                    }
                    if(batch%60==59){
                        Check(hunter.live&&closest>15&&closest<17.5f&&unsafeTicks==0&&breaches==0&&WardAt(me.pos,out _)
                            &&Mathf.Abs(clock-1-(batch+1)*20)<.01f,"occupied ward physics cycle "+((batch+1)/60)+
                            " / nearest "+closest+" / dangerous ticks "+unsafeTicks+" / breaches "+breaches);
                    }
                    yield return null;
                }
                Debug.Log("WARD CHECK COMPLETE");
            }finally{Physics.simulationMode=prior;}
        }
        void PatrolChecks(){
            party.Clear();ForageWorld();
            clock=810;
            me.input.aim=-F;eye.transform.rotation=Quaternion.LookRotation(-F);
            for(int z=24;z<76&&patrol.Count==0;z+=4)for(int x=-40;x<=40&&patrol.Count==0;x+=8){
                me.rb.position=R*x+F*z+U;eye.transform.position=me.pos;
                SaltwindPatrol();
            }
            Check(patrol.Count==1&&patrol[0].ordinary&&patrol[0].roaming&&Unseen(patrol[0].pos),"night hunter at an unseen upland patch");
            var hunter=patrol[0];me.rb.position=hunter.pos-R*7;
            int xp=Stats(me).fieldXp;
            Damage(hunter,10000);Damage(hunter,10000);
            clock+=299;SaltwindPatrol();
            Check(patrol.Count==0&&Stats(me).fieldXp==xp+4&&game.nextHunter>clock,"one hunter reward and 300 s recovery");
            clock=1201;SaltwindPatrol();
            Check(patrol.Count==0,"no fresh patrol in daylight");
        }
        void InputClockCheck(){
            var remote=new Body{mark=17,input=new Order{move=R,aim=F,view=-R,fast=true,glide=true,key=8}};
            double prior=worldSeconds;
            worldSeconds=Solar.Next(worldSeconds,1);
            ExpireInput(remote,17.21f);
            Check(remote.input.move==R&&remote.input.fast&&remote.input.glide&&remote.input.key==8,
                "solar jump preserves fresh remote movement");
            ExpireInput(remote,17.23f);
            Check(remote.input.move==O&&!remote.input.fast&&!remote.input.glide&&remote.input.key==0&&
                remote.input.view==-R&&remote.input.aim==F,"monotonic 220 ms expiry keeps camera and aim");
            worldSeconds=prior;
        }
        void CommitVote(Order order,string path){
            int before=probeCommits;
            probeDestination=path;
            try{
                Vote(me,order);
                Check(probeCommits==before+1&&File.Exists(path)&&!File.Exists(path+".new"),"one durable sleep commit at "+order.boundary);
                Vote(me,order);
                Check(probeCommits==before+1,"replay produces zero commits at "+order.boundary);
            }finally{probeDestination=null;}
        }
        void ExtendLegacy(Campaign prior,string path){
            party.Clear();game=prior;clock=game.time;Scene(game.location,true);
            var ids=game.players.Select(t=>t.id).ToArray();
            var chapters=game.chapters.Select(c=>JsonUtility.ToJson(c)).ToArray();
            var oldPieces=game.structures.Select(c=>JsonUtility.ToJson(c)).ToArray();
            var keeper=Stats(me);
            Check(keeper.ore==3&&keeper.hunts==4&&keeper.wood==8&&keeper.cakes==1,"old hunt catch-up exactly once");
            foreach(var n in stage.GetComponentsInChildren<Supply>().Where(n=>n.kind==2).OrderBy(n=>n.foot.sqrMagnitude)){
                if(!n)continue;
                me.rb.position=n.foot+U*1.1f-F;me.wait=0;Physics.SyncTransforms();
                Gather(me,n.key);
                if(keeper.wood>=24)break;
            }
            Check(keeper.wood==26&&keeper.fruit==12&&game.harvested.Count==6,"collect construction supplies on loaded v3");
            var floor=Cabin(true);ByQuilt(me,floor);
            int bed=game.structures.FindIndex(c=>c.id=="bed");
            string guestState=JsonUtility.ToJson(game.Player("Guest-OldCrew"));
            var oldInventory=game.harvested.ToArray();
            var disk=File.ReadAllBytes(path);
            int before=probeCommits;
            probeDestination=path;
            try{
                me.RestoreHit(Time.time,3);
                Vote(me,Consent(2,bed,game.buildRevision));
                Check(clock==1199.5f&&probeCommits==before&&File.ReadAllBytes(path).SequenceEqual(disk)&&!File.Exists(path+".bak"),
                    "denied rest leaves legacy bytes unchanged without a commit");
            }finally{probeDestination=null;}
            me.RestoreHit(Time.time,0);
            keeper.RestCost(504.5f,out float food,out float water);
            CommitVote(Consent(2,bed,game.buildRevision),path);
            Check(disk.SequenceEqual(File.ReadAllBytes(path+".bak")),"only backup is the frozen v3 input");
            game=saves.Load(path);clock=game.time;Scene(game.location,true);Physics.SyncTransforms();
            keeper=Stats(me);
            Check(game.Valid()&&clock==1704&&game.players.Select(t=>t.id).SequenceEqual(ids)&&me.owner=="Keeper"&&
                chapters.SequenceEqual(game.chapters.Select(c=>JsonUtility.ToJson(c)))&&JsonUtility.ToJson(game.Player("Guest-OldCrew"))==guestState,
                "legacy characters, absent crew inventory and chapter progress survive");
            Check(keeper.ore==3&&keeper.hunts==4&&keeper.wood==2&&keeper.fruit==12&&keeper.cakes==1&&
                Mathf.Abs(keeper.food-(78-food))<.001f&&Mathf.Abs(keeper.water-(100-water))<.001f&&oldInventory.SequenceEqual(game.harvested),
                "legacy pack debits and sleep costs persist without duplicate hunt rewards");
            Check(oldPieces.SequenceEqual(game.structures.Take(2).Select(c=>JsonUtility.ToJson(c)))&&
                game.structures.Count==10&&game.structures[bed].support==3&&game.structures[9].owner==me.owner&&
                WardAt(me.pos,out _)&&BedReach(me,out int found)&&found==bed,
                "legacy support graph and newly built bed and ward survive together");
        }
        string ObserveBirths(int seed){
            var recorded=new System.Text.StringBuilder();
            int friendly=0,hostile=0,invalid=0;
            void Observe(V at,int id,bool hunter){
                if(hunter)hostile++;else friendly++;
                recorded.Append(hunter?'H':'F').Append(id).Append(at.ToString("R")).Append('|');
                if(hunter&&WardAt(at,out _,BirthMargin)||UnderRoof(at))invalid++;
                foreach(var hero in party.Values){
                    V delta=at-hero.pos;
                    if(delta.sqrMagnitude<625||V.Dot(hero.input.view,delta.normalized)>-.12f)invalid++;
                    if(!hunter&&V.Dot(hero.input.view,(delta+U*.48f).normalized)>-.12f)invalid++;
                }
                V origin=at+(hunter?O:U*.45f);
                if(!Physics.Raycast(origin,-U,out var soil,2,~0,QueryTriggerInteraction.Ignore)||
                    soil.collider.name!="Landscape"||soil.normal.y<.67f||Mathf.Abs(at.y-soil.point.y-(hunter?1.32f:0))>.01f)invalid++;
            }
            // Disjoint travellers look south at different angles, with off-axis tools aimed north.
            for(int j=0;j<8;j++){
                clock=700+j*34;game.nextHunter=0;
                foreach(var b in patrol)Vanish(b);
                wild.Clear();
                foreach(var hero in party.Values){
                    hero.rb.position=new V(-14+hero.id*9+(j%3-1)*18,1,20+j*4+hero.id%2*4);
                    hero.input=new Order{view=(-F+R*(hero.id-1.5f)*.13f).normalized,aim=F};
                }
                eye.transform.SetPositionAndRotation(me.pos,Quaternion.LookRotation(me.input.view));
                Physics.SyncTransforms();
                if(j==0){
                    var visitor=party[2];
                    var seen=visitor.pos+F*40;
                    visitor.input.view=F;visitor.input.aim=-F;
                    Check(!Unseen(seen),"separated remote camera veto overrides contrary tool aim "+seed);
                    visitor.input.view=-F;visitor.input.aim=F;
                    Check(Unseen(seen),"rear point uses camera independently of tool aim "+seed);
                }
                WildCensus();
                Physics.SyncTransforms();
                recorded.Append(j).Append('/');
                foreach(var animal in wild.Values.OrderBy(x=>x.id))Observe(animal.p,animal.id,false);
                foreach(var b in bodies.Values.Where(x=>x.live&&x.ordinary).OrderBy(x=>x.id))
                    Observe(b.rb.position,b.species,true);
            }
            Check(friendly>0&&hostile>0&&invalid==0,$"seed {seed} live placements {friendly} friendly / {hostile} hunters / {invalid} invalid");
            return recorded.ToString();
        }
        void TestHome(){
            string root=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string Slots()=>string.Join("|",Directory.GetFiles(Application.persistentDataPath,"Skyward-*").OrderBy(s=>s)
                .Select(s=>s+" "+File.GetLastWriteTimeUtc(s).Ticks+" "+new FileInfo(s).Length));
            var before=Slots();var crew=PlayerPrefs.GetString("crew");
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                Trek(root);
                HomeSmoke();InputClockCheck();
                SpawnChecks();PatrolChecks();
                SleepChecks(root);
                Check(before==Slots()&&crew==PlayerPrefs.GetString("crew"),"campaign slots, backups and crew preference untouched");
                Debug.Log("HOME CHECK COMPLETE");
            }catch(Exception){Application.Quit(2);throw;}
            finally{Physics.simulationMode=prior;Directory.Delete(root,true);}
        }
    }
}
#endif
