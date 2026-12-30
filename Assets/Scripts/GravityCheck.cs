#if ASTER_QA || UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        bool traceCamera;
        Collider cameraBlock;
        float ForwardDepth=>V.Dot(me.rb.transform.position-eye.transform.position,eye.transform.forward);
        bool TraceView(string label){
            bool innerRock=false;
            var body=me.rb.transform.position;
            var rotation=eye.transform.rotation;
            var anchor=CameraStop(body,body+axis*.56f);
            var view=eye.transform.position;
            float depth=V.Dot(body-view,rotation*F);
            traceCamera=true;
            foreach(float side in new[]{.4f,1.05f}){
                cameraBlock=null;
                V requested=anchor+rotation*new V(side,.55f,-zoom);
                var stop=CameraStop(body,CameraStop(anchor,requested));
                if(side==ArmRail&&cameraBlock&&cameraBlock.name=="Glacial erratic"&&V.Dot(body-stop,rotation*F)<2.08f)innerRock=true;
                string name=cameraBlock?cameraBlock.name+" "+cameraBlock.bounds.center:"none";
                Debug.Log($"CAMERA {label} width {side:F2} desired {requested} stop {stop} obstacle {name} depth {V.Dot(body-stop,rotation*F):F3} actual {view} depth {depth:F3} hidden {closeView}");
            }
            traceCamera=false;
            return innerRock;
        }
        void ReplayOffsetView(){
            // The old failed capture's shoulder vector implied about 12.5 degrees
            // of yaw. Recompute just that path without disturbing live arm history.
            V body=me.rb.transform.position;
            var anchor=CameraStop(body,body+U*.56f);
            var view=Quaternion.Euler(-2.87f,-12.5f,0);
            foreach(float width in new[]{ArmRail,ArmRail+ExtraRoom}){
                var desired=anchor+view*new V(width,.55f,-4);
                var actual=CameraStop(body,CameraStop(anchor,desired));
                float depth=V.Dot(body-actual,view*F);
                Check((desired-actual).sqrMagnitude<.0001f&&Mathf.Abs(depth-3.972f)<.01f,
                    $"offset view misses rock at {width:F2} m desired {desired} depth {depth:F3}");
            }
        }
        // Use the display projection, independent of the boom implementation, to
        // reject geometry between the body and every corner of the near plane.
        readonly V[] corners=new V[4];
        bool watchingCamera;
        int eyeFrames,blockedFrames,coveredFrames;
        void ObserveEye(){
            if(!watchingCamera)return;
            var pivot=me.rb.transform.position;
            eye.CalculateFrustumCorners(new Rect(0,0,1,1),eye.nearClipPlane,Camera.MonoOrStereoscopicEye.Mono,corners);
            eyeFrames++;
            if(closeView)coveredFrames++;
            for(int i=0;i<4;i++){
                V point=eye.transform.TransformPoint(corners[i]);
                if(Physics.Linecast(pivot,point,out var block,~0,QueryTriggerInteraction.Ignore)&&block.rigidbody!=me.rb){
                    if(blockedFrames++==0)Debug.Log("CAMERA OBSTRUCTION "+block.collider.name+" "+pivot+" to "+point);
                    break;
                }
            }
        }
        void CameraProof(){
            first=false;zoomGoal=zoom=4;
            me.rb.interpolation=RigidbodyInterpolation.None;
            me.rb.transform.position=U*70;Physics.SyncTransforms();
            V p=me.rb.transform.position;
            var panelWall=Box(p-F*2.15f,new V(9,9,.06f),Rock,true);
            Physics.SyncTransforms();
            watchingCamera=true;eyeFrames=blockedFrames=coveredFrames=0;
            foreach(var up in new[]{U,R,-U,-R}){
                axis=up;heading=F;pitch=0;armLength=24;closeView=false;
                Follow();ObserveEye();TraceView("slab "+up);
                Check(closeView&&V.Dot(p-eye.transform.position,F)<2,"both shoulders stop at slab "+up);
                foreach(var side in new[]{.4f,1.05f}){
                    var a=p+up*.56f;
                    var stop=CameraStop(a,a+eye.transform.rotation*new V(side,.55f,-zoom));
                    Check(V.Dot(p-stop,F)<2,"slab obstructs "+side+" m on "+up);
                }
            }
            panelWall.gameObject.SetActive(false);
            var sideWall=Box(p+R*.92f,new V(.08f,12,16),Rock,true);
            axis=U;heading=F;pitch=0;armLength=24;shoulderRoom=.65f;
            Physics.SyncTransforms();Follow();ObserveEye();
            Check(V.Dot(eye.transform.position-p,R)<.72f&&!closeView,"side clearance preserves rear clearance");
            sideWall.gameObject.SetActive(false);
            foreach(var up in new[]{U,R,-U,-R})foreach(float look in new[]{-83f,83f}){
                axis=up;heading=F;pitch=look;armLength=24;
                Follow();ObserveEye();
                Check(V.Dot(eye.transform.forward,up)*Mathf.Sign(look)<-.98f,"vertical aim "+up+" at "+look);
            }
            watchingCamera=false;
            Check(eyeFrames==13&&blockedFrames==0,"four frustum corners clear over floor, walls and ceiling");
            foreach(bool light in new[]{false,true})foreach(var face in new[]{F,-F,R,-R}){
                V up=U,bearing=face;
                bool steady=true;
                for(int pass=0;pass<2;pass++){
                    V goal=pass==0?-U:U;
                    for(int i=0;i<150;i++){
                        V before=FloorMove(up,bearing,goal,0,1);
                        var next=RotateView(up,goal,bearing,(light?3.2f:4.6f)/120);
                        bearing=V.ProjectOnPlane(FloorTurn(up,next,bearing)*bearing,next).normalized;
                        up=next;
                        var after=FloorMove(up,bearing,goal,0,1);
                        steady&=V.Dot(before,after)>.99f&&V.Dot(after,face)>.99f;
                    }
                    steady&=V.Dot(up,goal)>.999f;
                }
                Check(steady,"unreversed ceiling and return "+face+" reduced "+light);
            }
            var visitor=Spawn(0,p+F*5,3,"Opposite");
            me.up=visitor.up=U;
            me.rb.rotation=Quaternion.LookRotation(R,U);visitor.rb.rotation=Quaternion.LookRotation(-R,U);
            me.input=new Order{move=F,bearing=F};visitor.input=new Order{move=-F,bearing=-F};
            TurnFloor(me,-U,true);TurnFloor(visitor,-U,true);
            Check(me.input.move==F&&visitor.input.move==-F,"overhead turn uses each sender's heading");
            Act(visitor,4,0);
            Check(me.up==-U&&visitor.up==U&&visitor.input.move==-F,"peer return leaves other gravity intact");
            Act(me,4,0);
            Check(me.up==U&&me.input.move==F,"rapid ceiling reversal preserves forward");
        }
        void AimFor(V point,int key){
            me.input=new Order{aim=(point-me.pos-me.up*.52f).normalized,option=selected};
            Act(me,key,selected);
        }
        void TestGravity(){
            string folder=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                playing=true;game=new Campaign{seed=71407};clock=5;party.Clear();Scene(-1);panel="";
                Physics.SyncTransforms();
                int ticks=0;
                void Step(V move){
                    me.input=new Order{aim=move==O?F:move,move=move};
                    Simulate(.02f);Physics.Simulate(.02f);FerryArt();
                    if(++ticks%10==0)Track();
                }
                void Wait(int n=32){for(int i=0;i<n;i++)Step(O);}
                void Walk(V target){
                    for(int i=0;i<230;i++){
                        V direction=V.ProjectOnPlane(target-me.pos,me.up);
                        if(direction.magnitude<.34f)break;
                        Step(direction.normalized);
                    }
                    Wait(22);
                    Debug.Log("SCALE WALK "+me.pos+" up "+me.up+" velocity "+me.rb.linearVelocity+" ground "+me.grounded);
                }
                void UseScale(){near=Nearest(me);Interact();}
                Wait();var t=Stats(me);
                Check(FloorMove(U,F,R,1,0)==-U&&FloorMove(U,F,-U,0,1)==F,"side and ceiling input stay on support during roll");
                float zoomBefore=zoomGoal;
                ChooseField(0,1,true);
                Check(selected==1&&zoomGoal==zoomBefore,"Alt wheel consumes zoom");
                building=true;int old=part;
                ChooseField(6,1,false);AimFor(Latch,8);
                Check(part!=old&&selected==1&&me.stable==100&&me.cast<=0&&eddies.Count==0,"construction suppresses numbers and Q casts");
                building=false;panel="pack";ChooseField(2,1,true);AimFor(Latch,8);
                Check(selected==1&&me.stable==100&&eddies.Count==0,"menu consumes selection and Q");
                panel="";
                Walk(new V(-1,0,17.1f));Walk(new V(-3,0,17.1f));
                Check(me.grounded&&Mathf.Abs(me.pos.z-Latch.z)<.45f,"walk from hearth to brass grooves");
                me.input=new Order{aim=O};Act(me,3,0);
                Check(!me.anchored&&message.Contains("34 m"),"empty aim denies G with range");
                me.input.aim=(Latch-me.pos-U*.52f).normalized;
                Check(SurfaceHit(me,out var hit)&&hit.collider==ferryWall,"static scale wall under sight");
                FallPreview(true,hit);
                Check(turnLine.clear&&Mathf.Abs(turnLine.landing.y-me.pos.y)<.22f&&V.Distance(turnLine.landing,Latch)>1.5f,
                    "forecast uses fall rather than crosshair "+turnLine.landing);
                var contact=turnLine.landing;
                var blocker=Box((me.pos+contact)*.5f,new V(.25f,2,2),Rock,true);
                Physics.SyncTransforms();FallPreview(true,hit);
                Check(turnLine.landed&&turnLine.landing.x>Latch.x+1,"preview stops on earlier obstacle");
                blocker.gameObject.SetActive(false);Physics.SyncTransforms();
                Check(!RoomForBoots(me,Latch+R*.4f,R),"headroom rejects wall overlap");
                V camera=me.pos+R*4+U*.6f+F*.55f;
                var ray=(Latch-camera).normalized;
                var screen=Box(camera+ray*1.2f,new V(.12f,2,2),Rock,true);
                Physics.SyncTransforms();me.input.aim=SightLine(camera,ray,me,false);
                Check(me.input.aim==O&&!SurfaceHit(me,out _),"near occluder behind the hand cannot select the wall");
                screen.gameObject.SetActive(false);
                var edge=Box((AimOrigin(me)+Latch)*.5f+F*.125f,new V(.08f,.5f,.07f),Rock,true);
                Physics.SyncTransforms();me.input.aim=(Latch-AimOrigin(me)).normalized;
                Check(Physics.Raycast(AimOrigin(me),me.input.aim,out var centre,9)&&centre.collider==ferryWall&&
                    Aim(me,9,out var wide)&&wide.transform==edge&&!SurfaceHit(me,out _),"corner clipping cast cannot advertise a clear pin");
                Act(me,3,0);Check(!me.anchored,"authority denies a corner-obscured turn");
                edge.gameObject.SetActive(false);Physics.SyncTransforms();
                me.input.aim=SightLine(camera,ray,me,false);
                Check(SurfaceHit(me,out var sight)&&V.Distance(sight.point,Latch)<.08f,"third-person offset aims through hero to pin");
                V v=me.rb.linearVelocity;
                Act(me,3,0);
                Check(me.anchored&&me.up==R&&v==me.rb.linearVelocity,"G preserves velocity");
                Wait(54);
                Check(OnScale(me)&&(me.pos-contact-R*.98f).magnitude<.26f,"wall contact at prediction "+me.pos);
                Walk(Latch);
                Check(AtCatch(me),"walk up to scale catch");
                UseScale();UseScale();
                Check(game.ferry==1&&t.bulbs==1&&t.Knows(Traveller.Bulbs),"E discovers a single bulb");
                me.stable=13;AimFor(RailSocket,8);
                Check(game.ferry==1&&eddies.Count==0&&me.stable==13,"reserve last stability");
                me.stable=100;
                AimFor(Latch,8);
                Check(game.ferry==2&&me.stable==87&&Mathf.Abs(me.cast-.85f)<.001f&&eddies.Count==1,"backward pull jams once with normal cost and cooldown");
                UseScale();AimFor(RailSocket,8);
                Check(game.ferry==1&&me.stable==87&&eddies.Count==1&&t.bulbs==1,"E resets without loot and repeat Q respects cooldown");
                Wait(95);
                var block=Box((me.pos+R*.52f+RailSocket)*.5f,new V(.62f,2,.25f),Rock,true);
                Physics.SyncTransforms();AimFor(RailSocket,8);
                Check(game.ferry==1,"intervening solid prevents socket hit");
                block.gameObject.SetActive(false);Wait(95);
                AimFor(RailSocket,8);
                Check(game.ferry==3&&!walkway.enabled&&eddies.Count==1&&me.stable==87,"Singularity seats brass before lowering gangway");
                float stamp=game.ferryAt;
                FallPreview(false,default);
                Check(returnLine.clear&&Mathf.Abs(returnLine.landing.y-.04f)<.04f,"return forecast over catch deck "+returnLine.landing);
                me.input=new Order{aim=O};Act(me,4,0);Wait(45);
                Check(eddies.Count==1&&fields.Sample(me.pos)!=-U*23&&me.up==U&&!me.anchored&&me.grounded&&me.pos.y<1.15f,"early R during the pull lands on deck "+me.pos+" up "+me.up);
                Wait(65);
                Check(walkway.enabled&&(railWeight.position-RailSocket-R*.24f).magnitude<.04f,"weight on socket and deck solid");
                Wait(10);
                Check(!me.anchored&&me.up==U&&me.grounded&&me.pos.y<1.15f,"R returns with invalid aim");
                Walk(new V(-3.55f,0,16.55f));Walk(Pier);UseScale();UseScale();
                Check(game.ferry==4&&t.wood==3&&t.fruit==1&&t.bulbs==1&&game.journal.Count(x=>x==FerryLeaf)==1,
                    "walk the ramp and collect one receipt and supplies "+me.pos+" "+message);
                Walk(new V(-1,0,21));Walk(new V(0,0,26));
                Check(me.pos.z>25&&!me.anchored,"leave on foot for Saltwind");
                string path=Path.Combine(folder,"ferry.json");
                SnapshotWorld();saves.Commit(path,game);game=saves.Load(path);
                clock=game.time;Scene(game.location,true);Physics.SyncTransforms();Wait();
                Check(game.ferry==4&&game.ferryAt==stamp&&walkway.enabled&&Stats(me).wood==3&&
                    !points.Any(m=>m.action=="ferry"&&m.Active(this)),"reloaded shortcut and spent locker");
                me.input=new Order{aim=U};
                var ceiling=Box(me.pos+U*4,new V(3,.2f,3),Rock,true);
                Physics.SyncTransforms();Act(me,3,0);
                Check(me.up==-U&&me.anchored,"ceiling targeted");
                axis=RotateView(axis,me.up,F,.25f);me.input.aim=O;Act(me,4,0);
                Check(me.up==U&&!me.anchored&&axis!=U,"return independent of unfinished camera turn");
                ceiling.gameObject.SetActive(false);Physics.SyncTransforms();
                CameraProof();
                Debug.Log("GRAVITY CHECK COMPLETE");
            }catch(Exception){Application.Quit(2);throw;}
            finally{Physics.simulationMode=prior;Directory.Delete(folder,true);}
        }
        string probePeer,cutAt;
        bool severed;
        V crewWalk;
        bool CutFerry(Body b,string phase){
            if(!probe||severed||cutAt!=phase||!online||guest||b==me)return false;
            severed=true;
            var disk=saves.Load(probeDestination);
            Check(disk.ferry==game.ferry&&disk.ferryAt==game.ferryAt&&disk.Player(b.owner).wood==(phase=="accepted"?3:0),
                "durable state at disconnect "+phase);
            Debug.Log("FERRY CUT "+phase+" clock "+clock+" seated "+game.ferryAt+" stage "+game.ferry);
            ClosePeer((ulong)b.id);
            return true;
        }
        IEnumerator FerryCrew(bool client,bool rejoin,string phase){
            string workspace=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(workspace);
            try{
                if(!client){
                    probeDestination=Path.Combine(workspace,"crew.json");
                    cutAt=phase;
                }
                yield return CrossFerry(client,rejoin,phase);
            }finally{
                probeDestination=null;cutAt=null;crewWalk=O;
                Directory.Delete(workspace,true);
            }
            Debug.Log("FERRY CREW COMPLETE "+phase);
        }
        IEnumerator CrossFerry(bool client,bool rejoin,string phase){
            probePeer="ScaleTester";
            Connect(client,true);
            IEnumerator Until(Func<bool> done,string name,float seconds=12){
                float limit=Time.realtimeSinceStartup+seconds;
                while(!done()&&Time.realtimeSinceStartup<limit)yield return null;
                if(!done())Debug.Log("SCALE TIMEOUT "+name+" guest "+guest+" online "+online+" members "+string.Join(",",party.Keys)+" / "+error);
                Check(done(),name+" / "+local+" / "+message);
            }
            IEnumerator WalkTo(V goal,V up){
                // Exercise ordinary client movement packets. Brake before the next pose arrives.
                for(int pass=0;pass<3;pass++){
                    float limit=Time.realtimeSinceStartup+5;
                    V start=V.ProjectOnPlane(goal-me.pos,up);
                    if(start.magnitude<.49f)break;
                    crewWalk=start.normalized;
                    while(V.Dot(goal-me.nextPos,crewWalk)>.79f&&Time.realtimeSinceStartup<limit)yield return null;
                    crewWalk=O;
                    yield return new WaitForSecondsRealtime(.41f);
                }
                Check(V.ProjectOnPlane(goal-me.pos,up).magnitude<.75f,"walk to "+goal+" reached "+me.pos);
            }
            IEnumerator Dropped(){
                yield return Until(()=>!online,"transport interrupted");
                Check(!message.Contains("child’s return stub")&&!message.Contains("child’s fare")&&!message.Contains("Locker already claimed"),
                    "no guest reward acknowledgement before disconnect");
                yield return Until(()=>!net,"shutdown drained");
            }
            bool Paid(Campaign c){
                var p=c.Player("Guest-ScaleTester");
                return c.Valid()&&c.ferry==4&&c.players.Count==2&&p.wood==3&&p.fruit==1&&p.bulbs==1&&
                    c.players.Sum(t=>t.wood)==3&&c.players.Sum(t=>t.fruit)==1&&c.journal.Count(n=>n==FerryLeaf)==1;
            }
            yield return Until(()=>party.Count==2&&me!=null,"joined ferry",22);
            if(!client){
                var visitor=party.Values.First(p=>p!=me);
                yield return Until(()=>visitor.anchored&&OnScale(visitor),"guest attached");
                Check(!me.anchored&&me.up==U&&visitor.up==R,"distinct local gravity frames");
                yield return Until(()=>game.ferry==3,"guest seated weight");
                if(phase=="normal")yield return Until(()=>game.ferry==4,"guest claimed locker");
                yield return Until(()=>party.Count==1,"disconnect",22);
                if(phase!="normal")Check(severed,"forced cut at "+phase);
                var paid=phase=="normal"||phase=="accepted";
                game=saves.Load(probeDestination);clock=game.time;Scene(game.location,true);
                Check(game.Valid()&&(paid?Paid(game):game.ferry==3&&game.players.Sum(t=>t.wood)==0),"reopen campaign at "+phase);
                yield return Until(()=>walkway.enabled,"host lowered gangway after reload");
                yield return Until(()=>party.Count==2,"new transport",25);
                visitor=party.Values.First(p=>p!=me);
                Check(visitor.owner=="Guest-ScaleTester"&&game.players.Count==2,"same campaign character");
                yield return Until(()=>game.ferry==4,"one shared locker");
                Use(me,"ferry",1);
                Check(Stats(me).wood==0&&Paid(game)&&Paid(saves.Load(probeDestination)),"host replay blocked and exact durable reward");
                yield return new WaitForSecondsRealtime(2.2f);
            }else{
                if(!rejoin){
                    yield return Until(()=>me.grounded,"at hearth");
                    yield return WalkTo(new V(-1,0,17.1f),U);
                    yield return WalkTo(new V(-3,0,17.1f),U);
                    Send(new Order{key=3,aim=(Latch-AimOrigin(me)).normalized,bearing=-R,view=-R});
                    yield return Until(()=>OnScale(me),"guest reached wall");
                    yield return WalkTo(Latch,R);
                    yield return Until(()=>AtCatch(me),"guest at catch");
                    Check(party[0].up==U&&me.up==R,"guest sees separate orientations");
                    Send(new Order{key=8,option=1,aim=F,building=true});
                    yield return Until(()=>message.Contains("Leave construction"),"targeted failure received");
                    Check(me.stable==100&&game.ferry==0,"build mode denied");
                    Send(new Order{action="ferry",option=0,building=true});
                    yield return Until(()=>message.Contains("use the scale"),"construction blocks E");
                    Send(new Order{action="ferry",option=0});Send(new Order{action="ferry",option=0});
                    yield return Until(()=>game.ferry==1,"catch clear");
                    Check(Stats(me).bulbs==1,"one bulb on duplicate E");
                    var order=new Order{key=8,option=1,aim=(RailSocket-AimOrigin(me)).normalized,view=F};
                    Send(order);Send(order);
                    if(phase=="pull"){yield return Dropped();yield break;}
                    yield return Until(()=>game.ferry==3,"shared latch");
                    Check(me.cast>0&&me.stable>=87,"repeat cast debited once");
                    Send(new Order{key=4});
                    yield return Until(()=>!me.anchored&&me.grounded,"guest on deck");
                }
                if(game.ferry==3){
                    if((me.pos-Pier-U).sqrMagnitude>1.3f){
                        yield return WalkTo(new V(-3.55f,0,16.45f),U);
                        yield return Until(()=>walkway.enabled,"ramp ready");
                        yield return WalkTo(Pier,U);
                    }
                    yield return Until(()=>walkway.enabled&&me.grounded&&(me.pos-Pier-U).sqrMagnitude<1,"locker ready");
                    Send(new Order{action="ferry",option=1});Send(new Order{action="ferry",option=1});
                    if(!rejoin&&phase!="normal"){yield return Dropped();yield break;}
                }
                yield return Until(()=>game.ferry==4&&walkway.enabled&&Stats(me).wood==3,"one shared reward");
                if(rejoin)Send(new Order{action="ferry",option=1});
                yield return new WaitForSecondsRealtime(.55f);
                Check(Paid(game),"no rejoin reward");
                if(!rejoin){
                    Home();
                    yield return Until(()=>!net,"shutdown drained");
                    yield return new WaitForSecondsRealtime(.6f);
                }
            }
        }
        Rect ferryCueRect;
        int ferryCueFrame=-1;
        void CheckCue(string view,bool visibleBody){
            var box=ferryCueRect;
            Check(ferryCueFrame==Time.frameCount&&box.xMin>=0&&box.xMax<=w&&box.yMin>93&&box.yMax<h-79&&
                !box.Overlaps(new Rect(cx-16,cy-16,32,32)),view+" cue visible outside HUD and reticle");
            if(visibleBody){
                var head=eye.WorldToScreenPoint(me.rb.transform.position+me.up*1.04f);
                var boots=eye.WorldToScreenPoint(me.rb.transform.position-me.up);
                float above=h-Mathf.Max(head.y,boots.y)/uiScale-box.yMax;
                Check(!first&&!closeView&&above>16,view+" cue above traveller by "+above);
            }else Check((first||closeView)&&box.yMin>cy,view+" unobstructed near-view prompt");
        }
        IEnumerator OccludedTurn(){
            party.Clear();game=new Campaign{seed=71407};clock=6;Scene(-1);panel="";
            first=false;axis=U;heading=-R;pitch=-16;zoom=zoomGoal=4;expires=0;
            me.rb.position=new V(-2.95f,1.02f,Latch.z);
            me.rb.linearVelocity=O;
            var screen=Box(new V(-1.39f,2,Latch.z),new V(.11f,5,4),Bark,true);
            Physics.SyncTransforms();
            watchingCamera=true;eyeFrames=blockedFrames=coveredFrames=0;
            yield return Capture("scale-close");
            CheckCue("compressed",false);
            // PNG encoding runs at end of frame. Let Update consume its cost
            // while standing still, before timing the G to R reversal.
            yield return null;
            Debug.Log($"CAMERA post-capture frame {Time.unscaledDeltaTime:F3} s");
            TraceView("scale occluded");
            Check(closeView&&turnLine!=null&&turnLine.visible&&turnLine.clear&&
                SurfaceHit(me,out var hit)&&hit.collider==ferryWall,"occluded floor previews wall from actual sight");
            Act(me,3,0);
            yield return new WaitForSecondsRealtime(.095f);
            Debug.Log($"CAMERA reversal anchored {me.anchored} up {axis}");
            Check(me.anchored&&V.Dot(axis,U)<.999f&&V.Dot(axis,R)<.99f,"camera turning");
            Act(me,4,0);
            yield return new WaitForSecondsRealtime(.52f);
            Check(me.grounded&&!me.anchored&&V.Dot(axis,U)>.999f,"rapid release at scale");
            screen.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(.38f);
            Check(!closeView&&SurfaceHit(me,out hit)&&hit.collider==ferryWall,"shoulder reopens and pin stays on scale");
            Act(me,3,0);
            yield return new WaitForSecondsRealtime(.82f);
            Check(OnScale(me)&&V.Dot(axis,R)>.999f&&returnLine.visible&&returnLine.clear,"open shot reaches wall with a return preview");
            pitch=83;
            yield return new WaitForSecondsRealtime(.12f);
            Check(V.Dot(eye.transform.forward,-R)>.98f,"near vertical wall look");
            pitch=-83;
            yield return new WaitForSecondsRealtime(.12f);
            Check(V.Dot(eye.transform.forward,R)>.98f,"near vertical reverse look");
            pitch=20;heading=F;
            yield return Capture("scale-side");
            CheckCue("wall",true);
            TraceView("scale-side");
            Act(me,4,0);
            yield return new WaitForSecondsRealtime(.77f);
            Check(me.grounded&&!me.anchored&&V.Dot(axis,U)>.999f,"return to physical deck");
            watchingCamera=false;
            Debug.Log($"CAMERA ROUTE frames {eyeFrames} compressed {coveredFrames} clipped {blockedFrames}");
            Check(coveredFrames>0&&eyeFrames>coveredFrames&&blockedFrames==0,"occluded scale route keeps every near-plane corner clear");
        }
        IEnumerator TurnTiming(){
            QualitySettings.vSyncCount=0;
            bool original=reducedMotion;
            V check=O;
            var tick=new WaitForFixedUpdate();
            foreach(bool comfort in new[]{false,true})foreach(int cap in new[]{30,60,120}){
                Application.targetFrameRate=cap;
                reducedMotion=comfort;
                yield return new WaitForSecondsRealtime(.55f);
                me.rb.position=new V(-2.95f,1.02f,Latch.z);me.rb.linearVelocity=O;
                me.up=U;me.anchored=false;me.takeoff=me.coyote=me.buffer=0;
                axis=U;heading=-R;pitch=-18;me.cast=0;me.stable=100;
                Physics.SyncTransforms();
                for(int i=0;i<10;i++)yield return tick;
                watchingCamera=true;eyeFrames=blockedFrames=coveredFrames=0;
                int start=Time.frameCount;
                double time=Time.realtimeSinceStartupAsDouble;
                AimFor(Latch,3);
                int landed=0;
                V intermediate=O;
                for(int i=1;i<=53;i++){
                    yield return tick;
                    if(landed==0&&me.grounded)landed=i;
                    if(i==15){
                        intermediate=me.pos;
                        if(cap==30&&!comfort)check=me.pos;
                        Check(V.Distance(check,me.pos)<.008f,"matching airborne position "+cap);
                    }
                }
                Check(OnScale(me)&&V.Dot(axis,R)>.99f,"camera and wall contact "+cap);
                selected=0;AimFor(Latch,8);
                float charged=100-me.stable,delay=me.cast;
                Check(charged==13&&Mathf.Abs(delay-.85f)<.001f,"one cast at cap "+cap);
                Act(me,4,0);
                for(int i=0;i<51;i++)yield return tick;
                Check(!me.anchored&&me.grounded&&V.Dot(axis,U)>.99f,"camera recovers "+cap);
                watchingCamera=false;
                Check(eyeFrames>0&&blockedFrames==0,"unclipped rendered turn and return "+cap+" reduced "+comfort);
                double fps=(Time.frameCount-start)/(Time.realtimeSinceStartupAsDouble-time);
                Debug.Log(FormattableString.Invariant($"TURN cap {cap} reduced {comfort} actual {fps:F2} Hz / tick 15 {intermediate} / contact {landed} / cost {charged} / delay {delay} / release {me.pos}"));
            }
            Application.targetFrameRate=90;reducedMotion=original;
        }
        IEnumerator GravityArt(){
            playing=true;game=new Campaign{seed=71407};clock=6;party.Clear();Scene(-1);
            yield return TurnTiming();
            yield return OccludedTurn();
            party.Clear();game=new Campaign{seed=71407};clock=6;Scene(-1);
            first=false;axis=U;heading=(-R+F*.35f).normalized;pitch=-6;zoom=zoomGoal=5.7f;expires=0;
            me.rb.position=new V(-1.35f,1.08f,16.75f);
            Physics.SyncTransforms();yield return Capture("scale-road");
            CheckCue("approach",true);
            first=true;axis=U;heading=-R;pitch=-16;expires=0;
            me.rb.position=new V(-1.35f,1.08f,17.1f);
            Physics.SyncTransforms();yield return Capture("scale");
            AimFor(Latch,3);
            yield return new WaitForSecondsRealtime(.72f);
            scriptMove=U;
            var tick=new WaitForFixedUpdate();
            for(int i=0;i<32&&me.pos.y<3.04f;i++)yield return tick;
            scriptMove=O;
            yield return new WaitForSecondsRealtime(.36f);
            Check(AtCatch(me),"reach wall catch in window "+me.pos);
            near=Nearest(me);Interact();ChooseField(1,0,false);
            axis=R;heading=F;pitch=22;expires=0;
            yield return Capture("rail");
            CheckCue("socket",false);
            Check(SurfaceHit(me,out var hit)&&(hit.point-RailSocket).magnitude<.84f,"window sight on socket "+hit.point);
            Act(me,8,1);
            Check(game.ferry==3,"window seats weight");
            yield return new WaitForSecondsRealtime(2.2f);
            Act(me,4,0);yield return new WaitForSecondsRealtime(.75f);
            Check(me.grounded&&!me.anchored&&walkway.enabled,"window returns to deck");
            heading=(F+R*.66f).normalized;pitch=-4;expires=0;
            yield return Capture("gangway");
            Debug.Log("GRAVITY ART COMPLETE "+Screen.width+"x"+Screen.height);
        }
    }
}
#endif
