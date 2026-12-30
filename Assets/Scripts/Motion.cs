using UnityEngine;
using System;
using System.Linq;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        readonly Gravity.FieldMap fields=new Gravity.FieldMap();
        readonly System.Collections.Generic.List<(Gravity.Volume field,float end)> eddies=new System.Collections.Generic.List<(Gravity.Volume,float)>();
        void CastWell(V centre,bool still){
            var field=new Gravity.Volume{centre=centre,radius=still?5:9,Priority=30,
                shape=still?Gravity.Geometry.Still:Gravity.Geometry.Planet,strength=19};
            fields.fields.Add(field);eddies.Add((field,clock+(still?2.4f:PullDuration)));
        }
        static readonly string[] powers={"Repel","Singularity","Suspend","Crush","Orbit","Tether","Lens","Horizon"};
        bool Storm=>city||district||region==-2;
        float Pulse=>Mathf.Repeat(clock,45);
        bool Tempest=>Storm && Pulse>31;
        void Simulate(float dt)
        {
            AdvanceClock(dt);
            if(ready>0&&!guest)CheckConsent();
            WildStep(dt);
            for(int i=eddies.Count-1;i>=0;i--){
                if(clock<eddies[i].end)continue;
                fields.fields.Remove(eddies[i].field);eddies.RemoveAt(i);
            }
            foreach(var b in bodies.Values.ToArray()){
                context=99;
                if(b.removed)continue;
                b.reaction=Mathf.Max(0,b.reaction-dt);b.reachTime=Mathf.Max(0,b.reachTime-dt);
                b.wait-=dt;b.cast-=dt;b.boost-=dt;b.stun-=dt;b.attack-=dt;b.protect-=dt;b.drift-=dt;b.hook-=dt;
                var rb=b.rb;
                if(b.pos.y< -22||b.pos.y>240||Mathf.Abs(b.pos.x)>3000||Mathf.Abs(b.pos.z)>3000){
                    if(b.human)Restore(b);
                    else if(b.foe){
                        if(b.stun>0)Damage(b,4000);
                        else {rb.position=b.checkpoint;rb.linearVelocity=O;}
                    }else if(b.kind==4){rb.position=b.checkpoint;rb.linearVelocity=O;}
                    else Vanish(b);
                    continue;
                }
                context=b.human?Area(b.pos):b.home;
                if(b==ferryRider&&InCatch(b))b.SetGravity(-U*23);
                else fields.Apply(b);
                WindField(b,dt);WeatherForce(b);
                if(b.human){Recharge(b,dt);Contact(b);Walk(b,dt);}
                else if(b.kind==5){
                    if(b.morph==1){Flight(b);if(b.removed)continue;}
                    if((b.enemyShot||b.morph==1)&&b.seeking!=null&&b.seeking.live&&b.wait>4.22f){
                        V v=rb.linearVelocity;
                        rb.linearVelocity=V.RotateTowards(v,(b.seeking.pos-b.pos).normalized*v.magnitude,dt*.72f,0);
                    }
                    rb.AddForce((b.gravity-fields.fallback)*.22f,ForceMode.Acceleration);
                    if(b.wait<0)Vanish(b);
                }
                else if(b.toll!=null)TickToll(b);
                else if(b.foe && b.stun<=0)Think(b,dt);
                else if(b.stun<=0)rb.AddForce(b.gravity,ForceMode.Acceleration);
                if(b.stun>0)rb.AddForce(b.force,ForceMode.Acceleration);
                if(city && (game.age==0||game.age==4) && Tempest && b.kind!=5)
                    rb.AddForce(game.age==0?R*8:U*(9+8*Mathf.Sin(clock*2)),ForceMode.Acceleration);
                context=99;
            }
        }
        void Walk(Body b,float dt)
        {
            var o=b.input;var p=Stats(b);var rb=b.rb;
            var up=b.up;
            var v=rb.linearVelocity;
            b.takeoff-=dt;
            bool supported=b.grounded;
            RaycastHit ground=default;
            b.grounded=b.takeoff<=0&&Physics.SphereCast(b.pos,.34f,-up,out ground,.76f,~0,QueryTriggerInteraction.Ignore)&&V.Dot(ground.normal,up)>.46f;
            // A bed edge can be the first hit of the boot sweep while the sole is on the deck.
            if(!b.grounded&&b.takeoff<=0&&ground.collider&&
                Physics.Raycast(b.pos,-up,out var sole,1.025f,~0,QueryTriggerInteraction.Ignore)&&V.Dot(sole.normal,up)>.62f){
                ground=sole;b.grounded=true;
            }
            V horizontal=V.ProjectOnPlane(o.move,up).normalized;
            if(horizontal.sqrMagnitude<.1f)horizontal=O;
            b.drive=horizontal.magnitude;
            var dir=V.ProjectOnPlane(o.aim,up);
            if(dir.sqrMagnitude<.001f){
                dir=V.ProjectOnPlane(rb.rotation*F,up);
                if(dir.sqrMagnitude<.001f)dir=V.ProjectOnPlane(rb.rotation*R,up);
            }
            rb.MoveRotation(Quaternion.LookRotation(dir,up));
            if(b.grounded){
                // The ground sweep anticipates contact. Keep launch protection until the descent has stopped.
                if(b.stun<=0&&Mathf.Abs(V.Dot(v,up))<1)b.allyLift=false;
                b.coyote=.1f;
                // A sweep can see the floor before impact. Let PhysX resolve the fall first.
                if(b.buffer>0&&CanLaunch(b))Jump(b,p);
            }else b.coyote-=dt;
            b.buffer-=dt;
            if(b.grounded && V.Dot(up,U)>.98f && ground.collider.GetComponentInParent<CollisionRelay>()==null && Mathf.Abs(v.y)<.8f){
                if(Physics.Raycast(b.pos+horizontal*.85f,-U,1.35f,~0,QueryTriggerInteraction.Ignore))b.checkpoint=b.pos+U*.16f;
            }
            if(b.drift<=0&&b.stun<=0&&(b.gravity.sqrMagnitude>.001f||horizontal!=O)){
                float sprint=o.fast&&!b.tired?10.3f+p.Bonus(7)*1.5f+(p.Wears(17)?2:0):6.4f;
                if(o.glide && !b.grounded)sprint=(game.ending==1?16:10)+(p.Wears(8)?4:0)+(p.coat==1?2:0);
                // Follow a walkable pitch through both lips of a ramp. Only a previously
                // supported walker can stick to it. Falls and launch impulses keep their momentum.
                float grade=V.Dot(ground.normal,up);
                bool ramp=grade<.998f&&grade>.62f;
                bool follow=supported&&b.grounded&&ground.rigidbody==null&&grade>.62f&&
                    (ramp||b.incline)&&Mathf.Abs(V.Dot(v,up))<9;
                b.incline=b.grounded&&ramp;
                V plane=follow?ground.normal:up;
                V wish=follow?V.ProjectOnPlane(horizontal,plane).normalized:horizontal;
                V flat=V.ProjectOnPlane(v,plane);
                V change=V.ClampMagnitude(wish*sprint-flat,(b.grounded?62:20)*dt);
                if(follow)change-=plane*Mathf.Max(0,V.Dot(v,plane)+.45f);
                rb.AddForce(change,ForceMode.VelocityChange);
            }
            if(o.glide && !b.grounded && b.takeoff<=0 && V.Dot(v,up)<-3)rb.AddForce(up*(-3-V.Dot(v,up)),ForceMode.VelocityChange);
            if(b.stun<=0){
                rb.AddForce(b.gravity,ForceMode.Acceleration);
                if(!Court&&b.pos.y<tide+.96f){
                    // The free surface is horizontal. A wall lock still pulls the swimmer sideways.
                    float wet=Mathf.Clamp01((tide+.96f-b.pos.y)/1.16f);
                    float lift=Mathf.Clamp(50-v.y*10+(o.glide?19:0),-12,96)*wet;
                    rb.AddForce(U*lift-V.ProjectOnPlane(v,U)*(wet*1.28f),ForceMode.Acceleration);
                    if(wet>.2f)b.grounded=false;
                }
            }
            bool shelter=false;
            foreach(var m in points)if(m.action!="rune"&&(m.pos-b.pos).sqrMagnitude<16&&m.Active(this)){shelter=true;break;}
            Climate(b,dt,shelter);
            var decay=(city&&game.age==3?14:10)*(1-.22f*p.Bonus(1))*(p.Wears(11)?.6f:1);
            b.stable=Mathf.Clamp(b.stable+dt*(Tempest&&!shelter&&game.ending!=7?-decay:shelter?26:9),0,100);
            if(shelter && Time.time-b.hitAt>5 || game.ending==4){
                b.respawn+=dt;
                if(b.respawn>.5f){b.hp=Mathf.Min(b.limit,b.hp+(p.Wears(13)?7:3));b.respawn=0;}
            }
            if(b.stable<=0){int hp=b.hp;Restore(b);b.hp=hp;}
            if(b.boost>0 && (b.mode==4||b.mode==6)){
                foreach(var t in bodies.Values){
                    if(t.removed || V.Distance(b.pos,t.pos)>7)continue;
                    if(t.kind==5 && t.enemyShot){
                        t.enemyShot=false;t.rb.linearVelocity=-t.rb.linearVelocity*1.35f;
                    }
                    if(t.kind==4 && b.mode==4){
                        float a=Time.time*4+t.id*2.39f;
                        t.stun=.26f;t.force=O;
                        V radial=Quaternion.FromToRotation(U,up)*(R*Mathf.Cos(a)+F*Mathf.Sin(a));
                        t.rb.linearVelocity=V.ClampMagnitude((b.pos+3*radial-t.pos)*10,43);
                    }
                }
            }
        }
        void Think(Body b,float dt)
        {
            bool ordinary=b.ordinary;
            b.combat=Mathf.Max(0,b.combat-dt);
            Body target=null;float nearest=float.MaxValue;
            foreach(var p in party.Values){
                float distance=(b.pos-p.pos).sqrMagnitude;
                if(distance>=nearest||!p.live)continue;
                if(ordinary&&WardAt(p.pos,out _)&&(b.combat<=0||b.quarry>=0&&b.quarry!=p.id))continue;
                nearest=distance;target=p;
            }
            if(ordinary&&b.combat<=0&&WardAt(b.pos,out var hearth,SteerMargin)){
                V away=V.ProjectOnPlane(b.pos-hearth,b.up).normalized;
                if(away.sqrMagnitude<.01f)away=V.ProjectOnPlane(Mathf.Abs(b.up.z)>.9f?R:F,b.up).normalized;
                b.windup=0;
                // Arrest only inward patrol motion. Knockback, combat and scripted pursuit still use physics.
                V velocity=b.rb.linearVelocity;
                float inward=V.Dot(velocity,away);
                if(inward<0)velocity-=away*inward;
                b.rb.linearVelocity=V.MoveTowards(velocity,away*4,dt*22);
                if(away!=O)b.rb.MoveRotation(Quaternion.RotateTowards(b.rb.rotation,Quaternion.LookRotation(away,b.up),230*dt));
                return;
            }
            if(target==null){
                b.windup=0;
                b.rb.linearVelocity=V.MoveTowards(b.rb.linearVelocity,V.ClampMagnitude(b.checkpoint-b.pos,3),dt*16);
                return;
            }
            V delta=target.pos-b.pos; float d=delta.magnitude;
            float radius=b.kind==3?46:b.kind==2?13:b.roaming?ecology.hunter.startle:14;
            bool awake=d<radius&&(b.pos-b.checkpoint).sqrMagnitude<radius*radius*2.25f&&!Blocked(b,target);
            float range=b.kind==1?guide.species[b.species].reach:b.kind==3?8:b.mode==1?7:2;
            if(b.roaming&&b.combat<=0&&daylight>ecology.hunter.restAbove)awake=false;
            if(awake){b.combat=12;b.quarry=target.id;}
            V destination=awake?target.pos-delta.normalized*range:b.roaming?b.patrolPoint:b.checkpoint;
            float speed=b.kind==1?guide.species[b.species].speed:city?5.7f:4;
            if(b.mode==2)speed=8;
            V desired=V.ClampMagnitude((destination-b.pos)*2,speed);
            if(b.kind==2 && b.mode==3)desired+=V.Cross(U,delta.normalized)*4;
            desired=V.ProjectOnPlane(desired,b.up)+b.up*Mathf.Clamp((V.Dot(destination-b.pos,b.up)+Mathf.Sin(clock*2+b.id)*.4f+(b.kind==3?2.3f:.6f))*3,-6,6);
            b.rb.linearVelocity=V.MoveTowards(b.rb.linearVelocity,desired,dt*22);
            if(d>.1f){
                V top=Mathf.Abs(V.Dot(delta.normalized,b.up))>.98f?b.rb.rotation*R:b.up;
                var aim=Quaternion.LookRotation(delta,top);
                b.rb.MoveRotation(Quaternion.RotateTowards(b.rb.rotation,aim,(b.kind==3?175:390)*dt));
            }
            if(!awake){b.windup=0;return;}
            target.combat=12;
            if(b.wait>0)return;
            if(b.windup==0&&BeginToll(b,target))return;
            if(b.windup==0){b.windup=b.kind==1?.46f:.62f;return;}
            b.windup=Mathf.Max(0,b.windup-dt);
            if(b.windup>0)return;
            b.attack=.32f;
            b.wait=(b.kind==3&&b.hp<b.limit/2?.9f:b.kind==1?2.4f:1.55f)*(city&&game.age==1&&game.ending!=3?.64f:1)*(game.ending==3?1.7f:1);
            if(b.kind==1){Volley(b,target,delta);return;}
            if(b.kind>=2&&!b.guard)Counter(b,target,delta);
            if(d<3.35f){Damage(target,21,b.pos,Harm.Crush);target.rb.AddForce(delta.normalized*6,ForceMode.VelocityChange);}
            else {
                Shoot(b,delta,0);
                if(b.kind==3||b.mode==1){Shoot(b,delta,13);Shoot(b,delta,-13);}
            }
            if(b.kind==3||b.mode==2){
                target.rb.AddForce((U-delta.normalized)*6,ForceMode.VelocityChange);
                target.drift=.24f;
            }
        }
        void Shoot(Body b,V delta,float angle,Body seeker=null)
        {
            V dir=Quaternion.AngleAxis(angle,b.up)*delta.normalized;
            var ball=Spawn(5,b.pos+dir*(b.kind==3?3:b.kind==2?1.94f:1.35f),species:b.species);
            ball.seeking=seeker;ball.shooter=b;
            ball.rb.linearVelocity=dir*(city?15:11);
        }
        static V AimOrigin(Body b)=>b.pos+b.up*.52f;
        readonly RaycastHit[] castHits=new RaycastHit[32];
        bool Aim(Body b,float range,out RaycastHit hit,float radius=.18f)
        {
            var buffer=castHits;
            var origin=AimOrigin(b);
            var n=Physics.SphereCastNonAlloc(origin,radius,b.input.aim,buffer,range,~0,QueryTriggerInteraction.Ignore);
            if(n==buffer.Length){
                buffer=Physics.SphereCastAll(origin,radius,b.input.aim,range,~0,QueryTriggerInteraction.Ignore);
                n=buffer.Length;
            }
            hit=default;
            for(int i=0;i<n;i++){
                var h=buffer[i];
                if(h.rigidbody==b.rb||hit.collider&&h.distance>=hit.distance)continue;
                hit=h;
            }
            return hit.collider;
        }
        static bool CanLaunch(Body b)=>b.stun<=0&&V.Dot(b.rb.linearVelocity,b.up)>=-3;
        void Jump(Body b,Traveller p){
            float descending=Mathf.Min(0,V.Dot(b.rb.linearVelocity,b.up));
            b.rb.AddForce(b.up*(10.8f-descending+p.Bonus(2)+(p.Wears(10)?2:0)+(game.ending==0?2:0)),ForceMode.VelocityChange);
            b.grounded=false;b.coyote=b.buffer=0;b.takeoff=.13f;b.drift=.13f;
        }
        void Act(Body b,int key,int option)
        {
            if(key==0||guest||!b.live||b.hp<=0||key==8&&b==me&&panel!="")return;
            if((b.input.building||b==me&&building)&&ToolConflict(key)){
                Feedback(b,"N   Leave construction to use gravity");return;
            }
            if(key==4){
                TurnFloor(b,U,false);
                return;
            }
            if(key==3){GravityPin(b);return;}
            var p=Stats(b);V dir=b.input.aim.normalized;
            if(key==8){
                if(option<0||option>=powers.Length||!(dir.sqrMagnitude>.95f)){Feedback(b,"Select a field and aim");return;}
                if(b.cast>0){Feedback(b,"Field recovering   /   "+b.cast.ToString("0.00")+" s");return;}
                if(b.stable<=FieldCost(p,option)){Feedback(b,"Need over "+FieldCost(p,option)+" stability");return;}
            }
            if(key==13){Technique(b,option);return;}
            if(key==12&&Area(b.pos)!=-2&&Area(b.pos)!=-4){
                b.checkpoint=U*1.35f+R*(b.id%4)*1.25f;
                if(!chunks.ContainsKey(Tile(b.checkpoint)))LandTile(Tile(b.checkpoint));
                int life=b.hp;float stable=b.stable,protection=b.protect;
                Restore(b);b.hp=life;b.stable=stable;b.protect=protection;return;
            }
            if(dir.sqrMagnitude<.5f)return;
            if(key==10||key==11){Dig(b,key==11);return;}
            float range=game.ending==5?50:34;
            bool found=Aim(b,range,out var hit);
            V focus=found?hit.point:b.pos+dir*11;
            Body target=found?hit.collider.GetComponentInParent<CollisionRelay>()?.body:null;
            float power=p.Power*(game.ending==6?1.32f:1);
            if(key==9){Shift(b);return;}
            if(key==1){
                if(b.grounded||b.coyote>0){
                    if(CanLaunch(b))Jump(b,p);else b.buffer=.12f;
                    return;
                }
                b.buffer=.12f;
                V flat=V.ProjectOnPlane(dir,b.up).normalized;
                if(V.Dot(b.rb.linearVelocity,b.up)<2&&Physics.Raycast(b.pos,flat,1.1f,~0,QueryTriggerInteraction.Ignore)&&!Physics.Raycast(b.pos+b.up,flat,1.1f,~0,QueryTriggerInteraction.Ignore)){
                    b.rb.linearVelocity=b.up*8+flat*4;b.drift=.28f;b.buffer=0;
                }
            }
            if(key==2 && b.hook<=0){
                b.hook=1.45f-p.Bonus(6)*.32f-(p.Wears(4)?.38f:0);
                b.rb.linearVelocity=dir*20+b.up*4;b.drift=.38f;
                Beam(b.pos,focus,Mint);
            }
            if(key==5 && b.wait<=0){
                b.rb.linearVelocity=(b.grounded?V.ProjectOnPlane(dir,b.up).normalized:-b.up)*23;
                b.wait=.68f;b.drift=.32f;b.protect=.32f;
                foreach(var t in bodies.Values.Where(t=>t.live&&t.foe&&V.Distance(t.pos,b.pos)<5&&!Blocked(b,t)).ToArray())Damage(t,(int)((!b.grounded&&p.coat==3?48:32)*power));
            }
            if((key==6||key==7)&&b.wait<=0){
                bool melee=key==6;
                if(melee&&!Pay(b,p.weapon,false))return;
                BeginStroke(b,melee?p.weapon:Rifle,dir,power);
                if(!melee){
                    if(target!=null&&target.foe){
                        Damage(target,(int)(26*power*(1+p.Bonus(4)*.26f)));
                        if(p.weapon==5)foreach(var other in bodies.Values.ToArray()){
                            if(!other.live||!other.foe||target==other||V.Distance(other.pos,focus)>7||Blocked(target,other))continue;
                            Beam(focus,other.pos,Mint);Damage(other,(int)(16*power));
                        }
                    }
                    Beam(b.pos+b.up*.36f,focus,Gold);
                }
                if(!melee||p.weapon<6)Tone(melee?180:490);
            }
            if(key!=8)return;
            b.reachTime=.45f;b.cast=FieldDelay(p,option);b.stable-=FieldCost(p,option);b.mode=option;b.boost=3;
            if(option==1)PullWeight(b,hit);
            Ritual(b,option);SealFlash(focus-dir*.12f,dir,option);
            if(option==1||option==2)CastWell(focus,option==2);
            float amp=1+.22f*p.Bonus(3);
            Beam(b.pos,focus,hue);Spark(focus,hue,14);Tone(260+option*24);
            foreach(var t in bodies.Values.ToArray()){
                if(!t.live||t==b)continue;
                V v=t.pos-b.pos;
                bool selected=t==target || (v.magnitude<11 && V.Dot(v.normalized,dir)>.64f);
                if(option==1||option==7) selected=V.Distance(t.pos,focus)<(option==7?14:9);
                if(!selected || option==4||option==6||Blocked(b,t))continue;
                float scale=t.kind==3?.28f:t.kind==2?.61f:1;
                t.stun=scale*(option==2?2.4f:.74f);
                t.force=O;
                V kick=dir*21+b.up*4;
                switch(option){
                    case 1:kick=V.ClampMagnitude((focus-t.pos)*4,24);break;
                    case 2:kick=b.up*1.65f;break;
                    case 3:kick=-b.up*24;t.force=-b.up*44;break;
                    case 5:kick=V.ClampMagnitude((b.pos+b.up-t.pos)*2,22);break;
                    case 7:kick=(focus-t.pos).normalized*26+b.up*6;break;
                }
                if(t.kind==5)t.enemyShot=false;
                if(t.human)t.allyLift=true;
                t.rb.linearVelocity=kick*amp*scale;
                if(t.foe)Damage(t,(int)(power*amp*(option==7?110:option==3?43:23)));
            }
        }
    }
}
