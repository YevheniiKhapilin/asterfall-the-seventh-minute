#if ASTER_QA || UNITY_EDITOR
using System;
using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        IEnumerator FrameRoute(){
            QualitySettings.vSyncCount=0;
            playing=true;game=new Campaign{seed=71407};Scene(-1);panel="";
            yield return new WaitForSecondsRealtime(1.45f);
            float reference=0;
            foreach(int cap in new[]{30,60,120}){
                Application.targetFrameRate=cap;
                yield return new WaitForSecondsRealtime(.55f);
                me.rb.position=U*70;me.rb.linearVelocity=O;
                me.up=U;me.anchored=true;me.takeoff=me.coyote=me.buffer=0;
                if(cap==30)Box(U*68.8f,new V(20,.4f,60),Rock,true);
                Physics.SyncTransforms();
                var tick=new WaitForFixedUpdate();
                for(int j=0;j<12;j++)yield return tick;
                int frames=Time.frameCount;
                float high=0;
                double start=Time.realtimeSinceStartupAsDouble;
                scriptMove=F;
                for(int j=0;j<110;j++){
                    if(j==18)Act(me,1,0);
                    if(j==50){scriptMove=O;me.input=new Order{aim=F};}
                    yield return tick;high=Mathf.Max(high,me.pos.y-70);
                }
                double fps=(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start);
                float travelled=me.pos.z;
                Debug.Log(FormattableString.Invariant($"FRAME cap {cap} actual {fps:F2} Hz / distance {travelled:F3} / height {high:F3} / speed {me.rb.linearVelocity.magnitude:F3}"));
                if(cap==30)reference=travelled;
                Check(me.grounded&&high>2&&travelled>7&&Mathf.Abs(reference-travelled)<.08f&&me.rb.linearVelocity.magnitude<.2f,"fixed-step run, jump and stop at cap "+cap);
            }
            Application.targetFrameRate=90;
            game=new Campaign();clock=3;Scene(0);
            var watch=TestScales();
            me.rb.position=Centre(0)+FloorAt(0,Depths.Room.Warden)-F*4+U;
            me.rb.linearVelocity=O;pitch=34;heading=F;zoomGoal=zoom=7;
            expires=0;BeginToll(watch,me);
            yield return Capture("toll");
            if(watch.toll!=null)watch.toll.end=clock+.94f;
            yield return Capture("return");
            Debug.Log("FRAME CHECK COMPLETE "+Screen.width+"x"+Screen.height);
        }
        void TestFeel(){
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                playing=true;game=new Campaign{seed=71407};Scene(-1);panel="";
                int missed=0;
                void Verify(bool pass,string name){
                    if(!pass){missed++;Debug.Log("MISSED "+name);}
                    else Check(true,name);
                }
                // Drive the real controller through PhysX. The first step sees ground .1 m before contact.
                V at=U*70;
                var floor=Box(at,new V(30,.4f,30),Rock,true);
                void Position(V up,float height,float velocity){
                    me.rb.position=at+up*height;
                    me.rb.linearVelocity=up*velocity;
                    me.up=up;me.rb.rotation=Quaternion.LookRotation(F,up);
                    me.gravity=-up*23;me.anchored=true;
                    me.coyote=me.takeoff=me.stun=me.buffer=me.drift=me.protect=0;
                    me.grounded=false;me.allyLift=false;me.hp=100;
                    me.input=new Order{aim=F};
                    Physics.SyncTransforms();
                }
                void Steps(int count){
                    for(int i=0;i<count;i++){Walk(me,.02f);Physics.Simulate(.02f);}
                }
                foreach(var up in new[]{U,R,-U}){
                    floor.rotation=Quaternion.FromToRotation(U,up);
                    Position(up,1.28f,-14);
                    Act(me,1,0);Steps(3);
                    float launch=V.Dot(me.rb.linearVelocity,up);
                    Debug.Log("FEEL buffer "+up+" speed "+launch);
                    Verify(launch>8&&me.buffer<=0,"buffered landing jump "+up);
                    Position(up,1.28f,-34);Act(me,1,0);Steps(3);
                    Verify(me.hp<100&&V.Dot(me.rb.linearVelocity,up)>8,"hard landing still costs vitality before jump "+up);
                    Position(up,1.2f,0);Steps(3);
                    me.input.move=F;Steps(14);
                    Verify(V.Dot(me.rb.linearVelocity,F)>4.8f&&me.grounded,"accelerate on local ground "+up);
                    me.input.move=O;Steps(10);
                    Verify(Mathf.Abs(V.Dot(me.rb.linearVelocity,F))<.2f,"stop without skid "+up);
                    floor.gameObject.SetActive(false);Steps(3);Act(me,1,0);Steps(1);
                    Verify(V.Dot(me.rb.linearVelocity,up)>8&&me.coyote<=0,"jump just beyond ledge "+up);
                    floor.gameObject.SetActive(true);
                }
                floor.rotation=Quaternion.identity;
                Position(U,1.2f,0);Steps(3);
                var leaf=Group("Harvest trigger",me.pos+U*.52f+F*1.1f);
                leaf.gameObject.AddComponent<SphereCollider>().isTrigger=true;
                var wall=Box(me.pos+F*3,new V(4,4,.1f),Bark,true);
                Physics.SyncTransforms();
                Verify(Aim(me,6,out var hit)&&hit.transform==wall,"aim through forage trigger");
                me.input.move=F;Steps(30);
                Verify(me.pos.z<2.6f&&me.grounded,"capsule stops at a thin wall");
                wall.gameObject.SetActive(false);
                var stair=Group("Test stairs",at+U*.2f);
                Joinery(stair,4,true);
                Joinery(Group("Landing",at+F*4+U*3.2f),1,true);
                Position(U,1.2f,0);me.rb.position-=F*3.5f;
                Steps(4);me.input.move=F;
                int airTicks=0;
                for(int i=0;i<115&&me.pos.z<3;i++){Steps(1);if(!me.grounded)airTicks++;}
                Debug.Log("FEEL stairs up "+(me.pos-at)+" air ticks "+airTicks);
                Verify(me.pos.z>2.7f&&me.pos.y>at.y+4&&airTicks<6,"climb built staircase onto deck");
                Position(U,4.2f,0);me.rb.position+=F*3.5f;
                Steps(4);me.input.move=-F;airTicks=0;
                for(int i=0;i<105&&me.pos.z> -3;i++){Steps(1);if(!me.grounded)airTicks++;}
                Debug.Log("FEEL stairs down "+(me.pos-at)+" air ticks "+airTicks);
                Verify(me.pos.z< -2.7f&&airTicks<6&&me.hp==100,"descend staircase without dropping into airborne state");
                foreach(float rate in new[]{3.2f,4.6f})
                for(int fps=30;fps<=120;fps*=2){
                    V up=U;float maxTurn=0;
                    for(int i=0;i<fps;i++){
                        V next=RotateView(up,-U,F,rate/fps);
                        maxTurn=Mathf.Max(maxTurn,V.Angle(up,next));up=next;
                    }
                    Verify(V.Dot(up,-U)>.999f&&maxTurn<=(rate*Mathf.Rad2Deg+1)/fps,"bounded camera half-turn at "+fps+" Hz, "+rate+" rad/s");
                }
                var p=Stats(me);p.food=p.water=15;p.fruit=2;p.bulbs=1;
                OpenBook(0,2);me.wait=0;TrailAction(me,2);
                // Offline pack pauses the fixed clock between selections.
                TrailAction(me,8);
                Verify(Frozen&&p.fruit==1&&p.bulbs==0&&p.food==45&&p.water==43,"chain two different provisions in the paused field guide");
                Check(missed==0,"all feel probes");
                Debug.Log("FEEL CHECK COMPLETE");
            }finally{Physics.simulationMode=prior;}
        }
    }
}
#endif
