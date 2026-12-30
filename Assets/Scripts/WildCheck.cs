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
        void ForageWorld(){
            playing=true;game=new Campaign{seed=71407};clock=0;party.Clear();
            Scene(-1);panel="";Physics.SyncTransforms();
            eye.transform.SetPositionAndRotation(me.pos,Quaternion.LookRotation(F));
            for(int i=0;i<30;i++){AdvanceClock(.1f);WildStep(.1f);}
        }
        void TestWild(){
            string root=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                ForageWorld();
                int[] before=wild.Keys.OrderBy(id=>id).ToArray();
                Debug.Log("WILD SEED "+string.Join(",",before)+" / "+meadows.Count+" patches");
                Check(wild.Count<=6&&wild.Values.Any(a=>a.bird)&&wild.Values.Any(a=>!a.bird),"both habitats seeded near the hearth");
                ForageWorld();
                Check(before.SequenceEqual(wild.Keys.OrderBy(id=>id)),"repeatable family identities");
                var hare=wild.Values.First(a=>!a.bird);
                Check(!wild.Keys.Any(id=>bodies.ContainsKey(id)),"wildlife does not occupy enemy slots");
                var start=hare.p;
                me.rb.position=start+U+R*2;
                WildMove(hare);
                Check(hare.state==Habit.Bolt&&hare.speed>0&&hare.p.x<start.x,"startled hare moves away from traveller");
                me.rb.position=U;
                CastWell(hare.p,true);WildMove(hare);
                Check(hare.state==Habit.Lift&&hare.height>0,"suspension lifts a forager");
                foreach(var e in eddies)fields.fields.Remove(e.field);
                eddies.Clear();
                hare.alarm=0;clock=810;WildMove(hare);
                Check(hare.state==Habit.Roost,"wickhare beds down at night");
                clock=0;bool grazes=false;
                for(int i=0;i<320;i++){
                    AdvanceClock(.1f);WildStep(.1f);
                    if(wild.Values.Any(a=>a.state==Habit.Graze))grazes=true;
                }
                Check(grazes&&wild.Count<=6,"foraging cycle and bounded population");
                var packet=JsonUtility.FromJson<Sync>(JsonUtility.ToJson(new Sync{wildlife=wild.Values.ToArray()}));
                Check(packet.wildlife.Any(a=>a.id==hare.id&&a.p==hare.p&&a.state==hare.state),"wildlife snapshot round trip");
                var pack=Stats(me);
                void PlaceAt(V p){
                    me.rb.position=p;me.rb.linearVelocity=O;me.wait=0;me.up=U;
                    me.input=new Order{aim=F};Physics.SyncTransforms();
                }
                int Pick(int kind,bool walk=false){
                    foreach(var plant in stage.GetComponentsInChildren<Supply>().Where(n=>n.kind==kind).OrderBy(n=>n.foot.sqrMagnitude)){
                        PlaceAt(plant.foot+U*1.1f-F*(walk?3.5f:1.1f));
                        V from=me.pos;
                        if(walk){
                            me.input.move=F;
                            for(int i=0;i<18;i++){Simulate(.02f);Physics.Simulate(.02f);}
                        }
                        near=Nearest(me);FindSupplies();
                        if(closeSupply!=plant||walk&&me.pos.z-from.z<1)continue;
                        int id=plant.key;
                        Interact();Physics.SyncTransforms();
                        if(game.harvested.Contains(id)){
                            if(walk)Debug.Log("WILD SMOKE walked "+(me.pos-from).magnitude+" m to "+plant.name);
                            return id;
                        }
                    }
                    throw new Exception("No reachable supply "+kind);
                }
                int cap=Pick(3,true);
                Check(pack.caps==2&&pack.Knows(Traveller.Caps)&&!meadows.ContainsKey(cap),"walk to caps and harvest with normal interact");
                var peer=Spawn(0,me.pos+R*.6f,71,"Second");
                Gather(peer,cap);me.wait=0;Gather(me,cap);
                Check(Stats(peer).caps==0&&pack.caps==2&&game.harvested.Count==1,"shared patch cannot pay twice");
                Pick(4);Pick(2);
                Check(pack.bulbs==2&&pack.fruit==2&&pack.wood==3&&pack.Knows(Needs(recipes.recipes[10])),"shore and windfall unlock packing");
                void Cook(int id){me.wait=0;TrailAction(me,id);}
                pack.food=10;pack.heat=25;pack.water=10;
                Cook(9);Cook(10);
                Check(pack.caps==2&&pack.cakes==0,"no cold cooking");
                Cook(8);
                Check(pack.bulbs==1&&pack.food==22&&pack.water==38,"blue bulb restores food and water");
                Pick(2);Pick(2);Pick(2);
                bool Site(int id){
                    for(int x=-11;x<=-5;x+=3)for(int z=26;z<80;z+=2){
                        PlaceAt(R*x+F*(z-4.5f)+U);me.grounded=true;
                        Cook(id);
                        if(game.structures.Count==id-2)return true;
                    }
                    return false;
                }
                Check(Site(3),"construct a fire on the old post road");
                var fire=game.structures[0];V pos=new V(fire.x,fire.y,fire.z);
                PlaceAt(pos+U);Cook(10);
                Check(pack.cakes==0&&pack.caps==2,"fire alone cannot pack meals");
                Cook(9);
                Check(pack.caps==1&&pack.food==54&&pack.heat==70,"campfire roasting");
                Check(Site(4),"pitch a tent");
                var tent=game.structures[1];V tentPos=new V(tent.x,tent.y,tent.z);
                Check(!UnderRoof(tentPos+U*4)&&!UnderRoof(tentPos+R*2.1f+U),"tent excludes the roof and the open air");
                PlaceAt(V.MoveTowards(tentPos,pos,1.1f)+U);
                Check(CampSuggestion()==10,"guide selects packing at a sheltered fire");
                Cook(10);
                Check(pack.cakes==2&&pack.caps==0&&pack.bulbs==0&&pack.wood==2&&pack.fruit==7,"sheltered packing exact costs");
                Cook(10);
                Check(pack.cakes==2,"cannot reuse spent ingredients");
                Cook(11);
                Check(pack.cakes==1&&pack.food==98&&pack.heat==90&&pack.water==54&&pack.fed==180,"packed meal recovers on the road");
                string file=Path.Combine(root,"save.json");
                Remember(me);saves.Commit(file,game);
                var saved=saves.Load(file);
                Check(saved.Valid()&&saved.harvested.Contains(cap)&&saved.Player(me.owner).cakes==1&&saved.Player(me.owner).fed==180,"save reload carries cooked food and depleted patch");
                var json=System.Text.RegularExpressions.Regex.Replace(JsonUtility.ToJson(game),"\\\"(caps|bulbs|cakes|fed|empty)\\\":[0-9.]+,","");
                var legacy=Path.Combine(root,"old.json");File.WriteAllText(legacy,json);
                var old=saves.Load(legacy).Player(me.owner);
                Check(old.cakes==0&&old.fed==0&&old.empty==0&&old.food==98&&old.wood==2,"pre-food v3 fields default safely");
                pack.food=0;pack.water=80;me.hp=28;me.protect=0;me.combat=0;
                void Wait(int seconds){for(int i=0;i<seconds;i++)Climate(me,1,false);}
                PlaceAt(pos+U);Wait(89);
                Check(me.hp==28&&pack.empty==89,"warning grace");
                me.combat=15;Wait(14);
                Check(me.hp==28&&pack.empty==90,"combat suppresses hunger harm");
                PlaceAt(tentPos+U);Wait(30);
                Check(me.hp==28,"shelter suppresses hunger harm");
                PlaceAt(pos+U);Wait(48);
                Check(me.hp==20,"hunger cannot deliver the last blow");
                Cook(11);Wait(10);
                Check(pack.empty==0&&pack.cakes==0&&pack.Knows(Traveller.Cakes)&&me.hp==20,"eat and retain recipe");
                PlaceAt(R*800+U);peer.rb.position=me.pos+F;
                clock+=2;WildStep(.1f);
                Check(wild.Count==0,"unloaded families leave without drops");
                Check(TrialHouse(false),"build a modular shelter");
                var roof=game.structures.Single(c=>c.id=="gable");
                V inside=Position(roof)+U;
                Check(UnderRoof(inside)&&!UnderRoof(inside+R*2.4f)&&!UnderRoof(inside-U*3),"gable only shelters its own storey");
                var anchor=me.pos;me.rb.position=inside;
                clock=Mathf.Repeat(V.Dot(inside,normalOfFront)+game.seed%131,spacing)/speedOfFront;
                me.rb.linearVelocity=O;me.anchored=false;me.gravity=-U*23;me.stun=0;
                WeatherForce(me);Physics.Simulate(.02f);
                Check(Pressure(inside)>.99f&&me.rb.linearVelocity.magnitude<.01f,"constructed roof blocks an overhead storm");
                me.rb.position=anchor;
                Debug.Log("WILD CHECK COMPLETE");
            }finally{Physics.simulationMode=prior;Directory.Delete(root,true);}
        }
        IEnumerator WildArt(){
            ForageWorld();first=true;
            yield return new WaitForSecondsRealtime(1.4f);
            var t=Stats(me);t.water=23;t.food=18;
            foreach(bool bird in new[]{false,true}){
                Wild a=wild.Values.First(v=>v.bird==bird);
                var side=V.Cross(a.forward,U).normalized;
                me.rb.position=a.p+side*(bird?4.6f:3.1f)+U+a.forward*1.7f;
                me.rb.linearVelocity=O;me.rb.isKinematic=true;
                heading=V.ProjectOnPlane(a.p-me.pos,U).normalized;pitch=bird?-5:11;
                me.combat=0;
                yield return new WaitForSecondsRealtime(.08f);
                yield return Capture(bird?"heron":"hare");
                me.rb.isKinematic=false;
            }
            t.wood=8;t.fruit=2;t.caps=3;t.bulbs=2;OpenBook(0,10);
            yield return Capture("camp-guide");
            game=new Campaign{seed=71407};clock=810;Scene(-1);panel="";first=false;
            game.structures.Add(new Structure{id="fire",x=-9,z=29});
            game.structures.Add(new Structure{id="shelter",x=-9,z=34});
            CampModels();me.rb.position=R*(-11.6f)+F*26.9f+U*1.1f;
            heading=(F+R*.46f).normalized;pitch=18;zoomGoal=zoom=5.6f;expires=0;
            yield return new WaitForSecondsRealtime(.8f);
            yield return Capture("campfire");
            me.rb.position=R*(-9)+F*33+U;first=true;heading=-F;pitch=8;
            var bag=Stats(me);bag.caps=3;bag.bulbs=2;bag.wood=8;bag.fruit=2;bag.food=23;
            yield return Capture("sheltered");
            OpenBook(0,CampSuggestion());
            yield return Capture("kitchen");
            Debug.Log("WILD ART COMPLETE "+Screen.width+"x"+Screen.height);
        }
    }
}
#endif
