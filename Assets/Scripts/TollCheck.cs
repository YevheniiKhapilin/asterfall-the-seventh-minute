#if ASTER_QA || UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        Body TestScales(){
            Visit("trace",0);Visit("trace",1);
            for(int d=0;d<3;d++)for(int k=1;k<plans[0].weight[d];k++)Visit("dial",d);
            Visit("balance",0);
            Physics.SyncTransforms();
            return bodies.Values.First(b=>b.live&&b.guard);
        }
        void TestTolls(){
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            string root=Path.Combine(Application.temporaryCachePath,"Toll-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try{
                playing=true;game=new Campaign{seed=74};clock=0;Scene(0);panel="";
                var guard=TestScales();
                V room=Centre(0)+FloorAt(0,Depths.Room.Warden);
                Check(!BeginToll(guard,me),"scale room is safe");
                void Position(V where){
                    me.rb.position=where;me.rb.linearVelocity=O;me.protect=0;
                    me.input=new Order{aim=-U};Physics.SyncTransforms();
                }
                V stand=room-F*4+U;
                Position(stand);
                for(int n=0;n<3;n++){
                    guard.nextToll=0;
                    Check(BeginToll(guard,me)&&guard.toll.weight==plans[0].weight[n],"solved weight controls attack "+n);
                    var t=guard.toll;int hp=me.hp;
                    V along=t.weight==2?F:R;
                    V clear=t.weight==3?F:R;
                    Check(t.Covers(stand)&&!t.Covers(stand+clear*4)&&t.Covers(stand+along*4)==(t.weight!=1),"floor boundary "+n);
                    Check(!t.Covers(stand-U*58)&&!t.Covers(stand+U*7),"no cross-floor damage "+n);
                    ShowToll(guard);
                    Check(guard.dial.dial.GetComponentsInChildren<Collider>().Length==0,"telegraph has no colliders "+n);
                    Position(stand+clear*4);clock=t.end+.02f;TickToll(guard);
                    Check(me.hp==hp&&guard.toll==null&&!guard.dial.dial.gameObject.activeSelf,"dodge before impact "+n);
                    Position(stand);
                }
                guard.nextToll=0;BeginToll(guard,me);
                var packet=JsonUtility.FromJson<Sync>(JsonUtility.ToJson(new Sync{tolls=new[]{guard.toll}}));
                Check(packet.tolls[0].caster==guard.id&&packet.tolls[0].Covers(stand)&&packet.tolls[0].end==guard.toll.end,"warning survives network serialization");
                int life=me.hp,health=guard.hp;
                Act(me,3,0);
                Check(me.anchored&&guard.toll!=null&&guard.hp==health,"early pin changes gravity without returning toll");
                clock=guard.toll.end;TickToll(guard);
                Check(me.hp==life-12&&guard.hp==health,"uncountered lift costs twelve vitality");
                Position(stand);
                guard.nextToll=0;BeginToll(guard,me);
                var other=Spawn(0,stand+R*.9f,71,"Second");
                other.protect=0;other.input=new Order{aim=-U};
                clock=guard.toll.end-.45f;
                Position(stand+R*4+F*4);Act(me,3,0);
                Check(guard.toll!=null,"wrong surface cannot parry");
                Position(stand);Act(me,3,0);Act(other,3,0);
                Check(guard.toll==null&&guard.stun>1&&guard.hp==health-56,"two travellers share one return and stagger");
                guard.nextToll=0;BeginToll(guard,me);
                string file=Path.Combine(root,"save.json");
                Remember(me);saves.Commit(file,game);
                game=saves.Load(file);party.Clear();Scene(0,true);
                guard=bodies.Values.Single(b=>b.guard&&b.live);
                Check(game.Valid()&&quest.balanced&&!quest.warden&&guard.toll==null&&me.hp==life-12,"reloading preserves scales and wounds without a pending strike");

                // Start on the scales, cross the real bridge, then use movement, G and the starter rifle only.
                game=new Campaign{seed=74};clock=0;party.Clear();Scene(0);panel="";
                guard=TestScales();
                me.rb.linearVelocity=O;
                int returns=0,shots=0;bool entered=false;
                for(int frame=0;frame<1800&&guard.live;frame++){
                    V offset=room-me.pos;offset.y=0;
                    var aim=(guard.pos-me.pos-U*.52f).normalized;
                    me.input=new Order{aim=aim,move=offset.magnitude>4.5f?offset.normalized:O};
                    if(guard.toll!=null){
                        entered=true;
                        if(guard.toll.end-clock<=.8f){
                            me.input.aim=(guard.toll.mark-me.pos-U*.49f).normalized;
                            Act(me,3,0);
                            if(guard.toll==null)returns++;
                        }
                    }else if(entered&&me.wait<=0&&V.Distance(guard.pos,me.pos)<11){
                        Act(me,7,0);shots++;
                    }
                    Simulate(.02f);Physics.Simulate(.02f);
                }
                Debug.Log("TOLL SMOKE "+clock+" s / "+returns+" returns / "+shots+" rifle shots / "+me.hp+" health / "+guard.hp+" guard / "+me.pos);
                Check(entered&&returns>=1&&shots>=1,"walk through the open gate and return a real attack");
                Check(!guard.live&&quest.warden&&!bars[0,2].gameObject.activeSelf,"starter equipment and counter defeat the warden");
                Visit("relic",0);Visit("relic",0);
                Check(quest.relic&&Stats(me).relics==1,"first vault yields its relic once");
                saves.Commit(file,game);game=saves.Load(file);Scene(0,true);
                Check(quest.warden&&quest.relic&&!bodies.Values.Any(b=>b.live&&b.guard),"cleared vault remains clear on reload");
                Debug.Log("TOLL CHECK COMPLETE");
            }finally{Physics.simulationMode=prior;Directory.Delete(root,true);}
        }
    }
}
#endif
