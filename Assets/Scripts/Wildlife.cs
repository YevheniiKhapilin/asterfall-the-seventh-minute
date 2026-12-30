using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    enum Habit { Watch, Graze, Roam, Bolt, Roost, Lift }
    // A patch keys a small family. Animals point to food, never own inventory or combat ids.
    [Serializable] sealed class Wild
    {
        public int id;
        public bool bird;
        public Habit state;
        public V p,up,forward;
        public float height,speed;
        [NonSerialized] public V home,escape;
        [NonSerialized] public float alarm;
    }

    public partial class Game
    {
        const int WildLimit=16;
        readonly Dictionary<int,Supply> meadows=new Dictionary<int,Supply>();
        readonly Dictionary<int,Wild> wild=new Dictionary<int,Wild>();
        readonly List<int> leaving=new List<int>(WildLimit);
        float wildTime,census;
        void ClearWildlife(){
            foragers.Clear();wild.Clear();meadows.Clear();illustrations.Clear();wildTime=census=0;patrol.Clear();
        }
        // Query actual excavated ground, not the pre-edit procedural height.
        bool Footing(V at,out RaycastHit floor){
            return Physics.Raycast(at+U*1.35f,-U,out floor,2.7f,~0,QueryTriggerInteraction.Ignore)
                &&floor.collider is MeshCollider&&floor.normal.y>.65f&&floor.point.y>tide+.12f;
        }
        void PopulateWild(V player,bool bird){
            var profile=bird?ecology.heron:ecology.hare;
            int count=0;
            foreach(var a in wild.Values)
                if(a.bird==bird&&(a.p-player).sqrMagnitude<68*68)count++;
            if(count>=profile.limit||wild.Count+(bird?1:2)>ecology.wildLimit)return;
            Supply best=null;float score=62*62;
            foreach(var n in meadows.Values){
                if(n.kind!=profile.supply||n.foot.y<profile.low||n.foot.y>profile.high||wild.ContainsKey(n.key*2)||wild.ContainsKey(n.key*2+1))continue;
                float d=(n.foot-player).sqrMagnitude;
                if(d>score||d==score&&best&&n.key>=best.key)continue;
                V candidate=n.foot+Quaternion.AngleAxis(n.key%360,U)*F*1.3f;
                if(!Footing(candidate,out var soil)||soil.normal.y<profile.normal||
                    !Birth(candidate,false,out _))continue;
                bool crowded=false;
                foreach(var a in wild.Values)if((a.home-n.foot).sqrMagnitude<100){crowded=true;break;}
                if(crowded)continue;
                best=n;score=d;
            }
            if(!best)return;
            for(int i=0;i<(bird?1:2);i++){
                int id=best.key*2+i;
                V dir=Quaternion.AngleAxis(best.key%360+170*i,U)*F;
                V point=best.foot+dir*(1.3f+i*.54f);
                if(count+i>=profile.limit||!Footing(point,out var hit)||hit.normal.y<profile.normal||
                    !Birth(point,false,out var site)||site.y<profile.low||site.y>profile.high)break;
                wild[id]=new Wild{id=id,p=site,up=hit.normal,forward=-dir,bird=bird,home=best.foot};
            }
        }
        void WildStep(float dt){
            wildTime+=dt;
            if(wildTime<.09999f)return;
            wildTime-=.1f;
            if(clock>=census)WildCensus();
            foreach(var a in wild.Values)WildMove(a);
        }
        readonly List<Body> foragers=new List<Body>(4);
        void WildCensus(){
            census=clock+.8f;
            leaving.Clear();
            foreach(var a in wild.Values){
                bool stay=false;
                foreach(var b in party.Values)if((b.pos-a.p).sqrMagnitude<84*84){stay=true;break;}
                if(!stay)leaving.Add(a.id);
            }
            foreach(int id in leaving)wild.Remove(id);
            RetryDenizens();SaltwindPatrol();
            // Nearby families share a cap. Resolve competing candidate patches in stable actor order.
            foragers.Clear();
            foreach(var b in party.Values)foragers.Add(b);
            foragers.Sort((a,b)=>a.id.CompareTo(b.id));
            foreach(var b in foragers){PopulateWild(b.pos,false);PopulateWild(b.pos,true);}
        }
        void WildMove(Wild a){
            float phase=clock+a.id%173;
            var profile=a.bird?ecology.heron:ecology.hare;
            float radius=profile.startle;
            float nearest=radius*radius;
            a.alarm-=.1f;
            foreach(var b in bodies.Values){
                if((!b.human&&!b.foe)||!b.live)continue;
                V away=a.p-b.pos;float distance=away.sqrMagnitude;
                if(distance>=nearest)continue;
                nearest=distance;a.alarm=1.25f;
                a.escape=V.ProjectOnPlane(away,U).normalized;
            }
            if((a.id&1)!=0&&wild.TryGetValue(a.id-1,out var lead)&&lead.alarm>a.alarm){
                a.alarm=lead.alarm;a.escape=lead.escape;
            }
            V pull=fields.Sample(a.p+U*.52f),gust=Gust(a.p);
            bool storm=gust.sqrMagnitude>profile.shelterWind*profile.shelterWind;
            bool lift=pull.y> -4;
            V offset=a.home-a.p,plan=O;
            float range=offset.magnitude;
            float cycle=Mathf.Repeat(phase,12);
            bool rest=daylight>profile.restAbove||daylight<profile.restBelow;
            bool food=meadows.ContainsKey((a.id&~1)/2);
            if(lift)a.state=Habit.Lift;
            else if(a.alarm>0&&range<12){
                a.state=Habit.Bolt;plan=a.escape*(a.bird?5.8f:4.7f);
            }else if(storm||rest&&range<3)a.state=Habit.Roost;
            else if(range>3||cycle<4){
                a.state=Habit.Roam;
                float theta=phase*.58f;
                V goal=cycle<2.6f||range>3?R*Mathf.Cos(theta)*1.95f+F*Mathf.Sin(theta)*1.95f:-offset.normalized*.66f;
                plan=V.ClampMagnitude((offset+goal)*1.6f,range>4?2.45f:1.24f);
            }else a.state=food&&cycle<9?Habit.Graze:Habit.Watch;

            // Grounded animals brace into wind. A suspension well floats them off the soil.
            plan+=V.ProjectOnPlane(pull+gust*(lift?.85f:.24f),U)*.15f;
            float hover=lift?1.24f:a.bird&&a.state==Habit.Bolt?1.65f:0;
            a.height=Mathf.MoveTowards(a.height,hover,.23f);
            plan=V.ProjectOnPlane(plan,a.up);
            V step=plan*.1f;
            if(step.sqrMagnitude>.0003f){
                if(!Physics.SphereCast(a.p+U*(.41f+a.height),.21f,step.normalized,out _,step.magnitude,~0,QueryTriggerInteraction.Ignore)
                    &&Footing(a.p+step,out var hit)&&Mathf.Abs(hit.point.y-a.p.y)<.62f){
                    a.speed=(hit.point-a.p).magnitude*10;
                    a.p=hit.point;a.up=hit.normal;a.forward=plan.normalized;
                    return;
                }
                a.escape=V.Cross(a.escape,U);
            }
            a.speed=0;
            if(a.state==Habit.Graze&&range>.1f)a.forward=offset.normalized;
            if(Footing(a.p,out var soil)){a.p=soil.point;a.up=soil.normal;}
        }
        void ObserveWild(Wild[] snapshot){
            if(snapshot==null)return;
            wild.Clear();
            foreach(var a in snapshot)wild[a.id]=a;
        }
    }
}
