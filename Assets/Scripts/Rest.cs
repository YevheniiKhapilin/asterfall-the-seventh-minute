using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        static V Pillow(Structure bed)=>Position(bed)+Edge(bed.turn)*1.21f+U*.32f;
        void BedModel(Transform frame,bool solid){
            var quilt=Group("Tide quilt",F*1.21f,frame);
            void Board(V pos,V size,string ink)=>Shape(quilt,pos,size,ink);
            if(solid){
                var box=quilt.gameObject.AddComponent<BoxCollider>();
                box.center=U*.24f;box.size=new V(2.1f,.48f,.86f);
            }
            foreach(int s in new[]{-1,1}){
                foreach(int d in new[]{-1,1})Board(R*(s*.94f)+F*(d*.35f)+U*.17f,new V(.12f,.34f,.12f),Bark);
                Board(R*(s*1.02f)+U*.34f,new V(.08f,.48f,.9f),Bark);
            }
            Board(U*.24f,new V(2,.14f,.86f),Soot);
            Board(U*.38f,new V(1.95f,.16f,.8f),Thatch);
            Carve(quilt,-R*.72f+U*.48f,new V(.46f,.19f,.72f),Pale,3);
            Board(R*.23f+U*.42f,new V(1.45f,.13f,.87f),"35656B");
            for(int j=0;j<6;j++){
                V a=R*(-.44f+j*.24f)+U*.49f;
                Stroke(quilt,a-F*.38f,a+F*.38f,.024f,j==0?Gold:Mint);
                Board(a-F*.44f-U*.1f,new V(.04f,.21f,.028f),Gold);
            }
        }
        bool BedReach(Body b,out int slot){
            slot=-1;
            if(b==me?building:b.input.building)return false;
            IndexHome();
            float best=1.64f*1.64f;
            foreach(int i in beds){
                var c=game.structures[i];
                V d=b.pos-Position(c),q=Pillow(c);
                if(Mathf.Abs(d.x)>1.85f||Mathf.Abs(d.z)>1.85f||d.y<.55f||d.y>1.8f||
                    V.Dot(d,Edge(c.turn))<.15f||(q-b.pos).sqrMagnitude>best)continue;
                if(Physics.Linecast(b.pos,q,out var hit,~0,QueryTriggerInteraction.Ignore)&&
                   hit.collider.GetComponentInParent<SitePiece>()?.slot!=i)continue;
                slot=i;best=(q-b.pos).sqrMagnitude;
            }
            return slot>=0;
        }
        string Shelter(Body b,int slot){
            if(slot<0||slot>=game.structures.Count)return "Bed removed";
            var bed=game.structures[slot];
            if(bed.id!="bed"||Timberwork.Strength(game.structures,bed)==0)return "Unsupported bed";
            V up=-fields.Sample(Pillow(bed)).normalized;
            if(V.Dot(up,U)<.98f||V.Dot(up,b.up)<.98f||V.Dot(-b.gravity.normalized,up)<.98f)
                return "Release gravity and stand upright";
            if(!b.grounded||!Physics.Raycast(b.pos,-up,out var footing,1.1f,~0,QueryTriggerInteraction.Ignore)||
                footing.collider.GetComponentInParent<SitePiece>()?.slot!=bed.support-1)
                return "Stand on the floor beside the bed";
            int sides=0,doors=0,roof=-1;
            for(int i=0;i<game.structures.Count;i++){
                var c=game.structures[i];
                if((Position(c)-Position(bed)).sqrMagnitude>.001f||Timberwork.Strength(game.structures,c)==0)continue;
                if(c.id=="gable")roof=i;
                if(c.id=="partition"||c.id=="arch")sides|=1<<c.turn;
                if(c.id=="arch")doors|=1<<c.turn;
            }
            if(sides!=15||doors==0||(doors&(doors-1))!=0||(doors&(1<<bed.turn))!=0)
                return "Enclose the bed with three walls and a doorway";
            if(roof<0)return "Add a gabled roof";
            // Cast away from the seam between the two slopes. Check the actual roof above this floor.
            V shoulder=V.Cross(Edge(game.structures[roof].turn),U)*.32f;
            if(!Physics.Raycast(Pillow(bed)+shoulder+up*1.55f,up,out var ceiling,3.2f,~0,QueryTriggerInteraction.Ignore)
               ||ceiling.collider.GetComponentInParent<SitePiece>()?.slot!=roof)return "Check the roof above the bed";
            return null;
        }

        // Votes are ephemeral. An epoch binds every request to the current crew and attempt.
        readonly Dictionary<int,int> sleepers=new Dictionary<int,int>();
        int sleepEpoch,ready,destination,sleepRevision,openBed,openRevision,localVote;
        long wakeAt;
        string sleepNotice="";
        void ResetRest(string notice){
            sleepers.Clear();ready=destination=localVote=0;wakeAt=0;sleepEpoch++;
            sleepNotice=notice;
            if(panel=="rest"){panel="";if(notice!="")Flash(notice);}
        }
        string RestBlock(Body b,int bed,float seconds){
            if(!b.live||b.hp<=0||!BedReach(b,out int actual)||actual!=bed)return "Stand beside the quilt";
            string shelter=Shelter(b,bed);
            if(shelter!=null)return shelter;
            if(pending!=99||game.battle||game.mission>=0&&game.ending<0)return "Resolve the court encounter first";
            if(eddies.Count!=0||game.pulseUntil>clock||Stats(b).spinUntil>clock)return "Wait for the field to settle";
            if(b.combat>0||b.stun>0||b.ArmorDelay(Time.time)>0||b.pendingHit||b.attack>0||b.takeoff>0)
                return "Wait until the danger has passed";
            foreach(var other in bodies.Values){
                if(!other.live)continue;
                if(other.toll!=null||other.foe&&(other.windup>0||other.combat>0&&other.kind>=2))return "A hunt is still underway";
                if((other.foe||other.enemyShot)&&(other.pos-b.pos).sqrMagnitude<22*22)return "Hostiles nearby";
            }
            if(!Stats(b).CanRest(seconds))return "Keep at least 10 food and water after rest";
            return null;
        }
        bool CrewPresent(){
            if(!online)return true;
            if(!net||closingPeers.Count!=0||net.ConnectedClientsIds.Count!=party.Count)return false;
            foreach(var id in net.ConnectedClientsIds)if(!party.ContainsKey((int)id))return false;
            return true;
        }
        bool CheckConsent(){
            if(!CrewPresent()){ResetRest("The crew is changing");return false;}
            if(game.buildRevision!=sleepRevision){ResetRest("Construction changed. Check the bed again.");return false;}
            if(wakeAt!=Solar.Next(worldSeconds,destination)){ResetRest("That hour has passed");return false;}
            foreach(var p in party.Values){
                if(p.live&&p.hp>0&&(p.combat>0||p.ArmorDelay(Time.time)>0)){
                    ResetRest("Rest interrupted by danger");return false;
                }
            }
            foreach(var vote in sleepers){
                if(!party.TryGetValue(vote.Key,out var b)){ResetRest("The crew changed");return false;}
                string reason=RestBlock(b,vote.Value,(float)(wakeAt-worldSeconds));
                if(reason!=null){ResetRest(reason);return false;}
            }
            return true;
        }
        void Vote(Body b,Order o){
            if(guest||o.key!=sleepEpoch||!party.TryGetValue(b.id,out var actor)||actor!=b)return;
            if(o.option==0){if(sleepers.ContainsKey(b.id))ResetRest("Rest cancelled");return;}
            if(o.option<1||o.option>2||sleepers.ContainsKey(b.id))return;
            if(!CrewPresent()){ResetRest("Wait for the crew to join");return;}
            if(o.revision!=game.buildRevision){ResetRest("Construction changed. Check the bed again.");return;}
            if(o.boundary!=Solar.Next(worldSeconds,o.option)){ResetRest("That hour has passed");return;}
            if(ready>0&&(o.boundary!=wakeAt||o.option!=destination)){ResetRest("Choose the same time as your crew");return;}
            if(sleepers.ContainsValue(o.angle)){ResetRest("Each traveller needs a separate bed");return;}
            var why=RestBlock(b,o.angle,(float)(o.boundary-worldSeconds));
            if(why!=null){ResetRest(why);return;}
            if(ready==0){sleepRevision=o.revision;wakeAt=o.boundary;destination=o.option;}
            sleepers.Add(b.id,o.angle);ready=sleepers.Count;
            if(!CheckConsent())return;
            foreach(var hero in party.Values)
                if(hero.live&&hero.hp>0&&!sleepers.ContainsKey(hero.id))return;
            long target=wakeAt;
            ResetRest(destination==1?"Dawn   /   The birds are stirring":"Dusk   /   Lanterns on the quay");
            SleepUntil(target);
            Save();
        }
        void SleepUntil(long target){
            float dt=(float)(target-worldSeconds);
            foreach(var b in party.Values){
                if(!b.live||b.hp<=0)continue;
                var t=Stats(b);t.Rest(dt);
                t.spent=Mathf.Max(0,t.spent-Mathf.Max(0,dt-Mathf.Max(0,b.dry))*(t.Wears(3)?16:10));
                t.broken=Mathf.Max(0,t.broken-dt*5);
                b.stable=Mathf.Min(100,b.stable+dt*20);
                b.dry=Mathf.Max(0,b.dry-dt);b.exposure=0;
                b.wait-=dt;b.hook-=dt;b.cast-=dt;b.boost-=dt;b.protect-=dt;b.drift-=dt;
                if(t.stamina>28)b.tired=false;
            }
            foreach(var b in bodies.Values.ToArray()){
                if(b.kind==5){b.wait-=dt;if(b.wait<=0)Vanish(b);}
                if(b.foe){b.wait-=dt;b.stun-=dt;b.combat=Mathf.Max(0,b.combat-dt);}
            }
            // Gardens, weather fronts, tides, bells and patrol recovery use absolute world time.
            // Cooking is instantaneous. No replay of input, combat, harvest or loot during sleep.
            RestEcology(target);
            game.time=clock;survey=0;Track();
        }
        void RestEcology(long target){
            double start=worldSeconds;
            int samples=Math.Max(1,(int)Math.Ceiling((target-start)/10));
            for(int step=1;step<=samples;step++){
                worldSeconds=step==samples?target:start+(target-start)*step/samples;
                foreach(var animal in wild.Values)animal.alarm=Mathf.Max(0,animal.alarm-(float)((target-start)/samples));
                // Reduced-frequency census, one normal motion tick per sample, no giant integration step.
                if(target-start>=.1)WildStep(.1f);
            }
        }
        void OpenRest(int slot){
            openBed=slot;openRevision=game.buildRevision;localVote=0;
            panel="rest";me.input=new Order{aim=eye.transform.forward};
            if(guest)Send(me.input);
        }
        void LeaveBed(){
            if(localVote!=0)RequestRest(0);
            panel="";localVote=0;
        }
        Order Consent(int choice,int bed,int revision)=>new Order{action="rest",option=choice,key=sleepEpoch,
            revision=revision,angle=bed,boundary=Solar.Next(worldSeconds,choice)};
        void RequestRest(int choice){
            if(panel!="rest"||choice!=0&&(localVote!=0||openRevision!=game.buildRevision||destination!=0&&destination!=choice||RestBlock(me,openBed,(float)(Solar.Next(worldSeconds,choice)-worldSeconds))!=null))return;
            var order=Consent(choice,openBed,openRevision);
            localVote=choice;
            if(guest)Send(order);else Vote(me,order);
        }
        static string HorizonName(int choice)=>choice==1?"Dawn":"Dusk";
        void RestWindow(){
            float x=cx-360,y=cy-210;
            Fill(0,0,w,h,Deep,.4f);Fill(x,y,720,420,Deep,.98f);
            Fill(x,y,720,3,Gold);
            Text(x+34,y+19,530,51,"A night on borrowed time",34,Pale,true);
            Text(x+35,y+74,656,30,party.Count==1?"Wayfarer bed   /   Wake here with your belongings":
                $"Crew ready   {ready} / {party.Count}     •     "+(destination==0?"Choose the same hour at separate beds":HorizonName(destination)),19,Mint,true);
            var pack=Stats(me);
            for(int i=1;i<=2;i++){
                long boundary=Solar.Next(worldSeconds,i);
                float dt=(float)(boundary-worldSeconds);
                int secs=Mathf.CeilToInt(dt);
                pack.RestCost(dt,out float hunger,out float thirst);
                string block=RestBlock(me,openBed,dt);
                if(openRevision!=game.buildRevision)block="Reopen the bed after construction";
                if(destination!=0&&destination!=i)block="Your crew chose "+HorizonName(destination);
                float top=y+118+(i-1)*105;
                Fill(x+34,top,652,1,Rock);
                string title=$"{i}    {HorizonName(i)}";
                if(block==null&&localVote==0){
                    if(Button(x+34,top+22,158,title,true,51)){RequestRest(i);return;}
                }else Text(x+34,top+22,158,51,localVote==i?"Waiting…":title,20,Dim,true,true);
                Text(x+216,top+12,454,34,$"In {secs/60} min {secs%60:00} s     •     {hunger:0.0} food     {thirst:0.0} water",19,Pale,true);
                Text(x+216,top+48,466,36,block??$"On waking     {Mathf.FloorToInt(pack.food-hunger)} food     {Mathf.FloorToInt(pack.water-thirst)} water",17,block==null?Dim:Gold);
            }
            if(Button(x+34,y+348,225,localVote==0?"Esc    Leave bed":"Esc    Cancel vote"))LeaveBed();
            Text(x+289,y+350,399,40,"The tide turns while you sleep.",18,Dim);
        }
    }
}
