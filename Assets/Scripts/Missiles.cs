using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        const int Rifle=14;
        static bool Bow(int n)=>n==6||n==9||n==13;
        static bool Tome(int n)=>n==7||n==10||n==12;
        static int Threat(Body b)=>b.kind==3?3:b.kind!=2?1:b.home<3?1:b.home<6?2:b.home<8?3:b.home<12?4:5;
        int WeaponHit(Body target,int n,float power){
            var w=designs.arms[n];
            float grade=1+(w.tier-1)*.23f;
            float resistance=Mathf.Pow(.64f,Mathf.Max(0,Threat(target)-w.tier));
            return Mathf.Max(1,Mathf.RoundToInt(power*w.damage*grade*resistance));
        }
        void Recharge(Body b,float dt){
            var p=Stats(b);
            b.dry-=dt;
            if(b.dry<=0)p.spent=Mathf.Max(0,p.spent-dt*(p.Wears(3)?16:10));
            if(Time.time-b.hitAt>6)p.broken=Mathf.Max(0,p.broken-dt*5);
        }
        bool Pay(Body b,int n,bool spend=true){
            var t=Stats(b);int cost=t.Price(designs.arms[n].mana);
            if(cost==0)return true;
            if(t.Mana<cost){
                if(b==me&&b.dry<.35f&&Time.unscaledTime>dryNotice){
                    dryNotice=Time.unscaledTime+1;Flash("Need "+cost+" mana");
                }
                return false;
            }
            if(spend){t.spent+=cost;b.dry=1.2f;}return true;
        }
        float dryNotice;
        void Launch(Body b,int n,V aim,float power){
            var t=Stats(b);
            V start=b.pos+b.up*.42f;
            for(int j=n==9?-1:0;j<=(n==9?1:0);j++){
                V direction=Quaternion.AngleAxis(j*7,b.up)*aim;
                // Start inside the shooter and ignore only that collider. Never skip a thin wall.
                var shot=Spawn(5,start,species:n,morph:1);
                shot.shooter=b;shot.enemyShot=false;shot.swingPower=power*(Bow(n)&&t.Wears(5)?1.25f:1);
                var hull=shot.rb.GetComponent<Collider>();
                foreach(var other in bodies.Values)
                    if(other.human||other.kind==5&&other!=shot&&other.shooter==b)
                        Physics.IgnoreCollision(hull,other.rb.GetComponent<Collider>());
                shot.rb.linearVelocity=direction*(n==13?78:Bow(n)?48:n==8?31:n==11?32:25);
                if(n==7)shot.seeking=bodies.Values.Where(f=>f.foe&&f.live&&V.Dot((f.pos-start).normalized,aim)>.9f&&!Blocked(b,f))
                    .OrderBy(f=>(f.pos-start).sqrMagnitude).FirstOrDefault();
            }
            if(Tome(n))SealFlash(start+aim*.86f,aim,n%8);
            Tone(Tome(n)?745:Bow(n)?339:154);
        }
        void Flight(Body b){
            if(b.species==8&&b.wait<4.48f&&b.shooter!=null&&b.shooter.live){
                V back=b.shooter.pos-b.pos;
                if(back.sqrMagnitude<1.6f){Vanish(b);return;}
                b.rb.linearVelocity=back.normalized*35;
            }
            if(b.species==6||b.species==9||b.species==11)
                b.rb.AddForce(b.gravity*.56f,ForceMode.Acceleration);
        }
        void HitMissile(Body shot,Body struck){
            int n=shot.species;
            var owner=shot.shooter;
            V p=shot.pos;
            bool hit=struck!=null&&struck.foe&&struck.live;
            if(n==11||n==10||n==12&&hit){
                float range=n==12?6:4;
                foreach(var foe in bodies.Values.ToArray()){
                    if(!foe.foe||!foe.live||foe==struck||(foe.pos-p).sqrMagnitude>range*range||Blocked(shot,foe))continue;
                    if(n==10){foe.stun=.95f;foe.force=O;foe.rb.linearVelocity=foe.up*2;}
                    Beam(p,foe.pos,n==11?Gold:Mint);
                    Damage(foe,WeaponHit(foe,n,shot.swingPower*.48f),p);
                }
            }
            if(hit){
                float mass=struck.kind==3?.22f:struck.kind==2?.61f:1;
                if(n==7||n==8||n==10||n==13){
                    struck.stun=(n==10?1.42f:.49f)*mass;struck.force=O;
                    struck.rb.linearVelocity=(n==7&&owner!=null&&owner.live?(owner.pos-p).normalized*15:
                        n==13?-struck.up*24:n==8?struck.rb.linearVelocity*.18f:struck.up*1.7f)*mass;
                }
                if(owner!=null&&owner.live){
                    if(n==8)owner.stable=Mathf.Min(100,owner.stable+8);
                    if(n==12)owner.hp=Mathf.Min(owner.limit,owner.hp+4);
                }
                Damage(struck,WeaponHit(struck,n,shot.swingPower),p);
            }
            Spark(p,Tome(n)?Mint:Gold,n==11?17:6);
            if(n==8&&hit&&shot.wait>=4.48f){
                shot.wait=4.46f;
                Physics.IgnoreCollision(shot.rb.GetComponent<Collider>(),struck.rb.GetComponent<Collider>());
                return;
            }
            Vanish(shot);
        }
        void MissileArt(Body b){
            var t=b.art;int n=b.species;
            if(Bow(n)){
                Stroke(t,-F*.61f,F*.26f,.049f,Bark);
                Stroke(t,F*.14f,F*.45f,.148f,n==13?Mint:Gold,2);
                for(int s=-1;s<=1;s+=2)Stroke(t,-F*.37f,-F*.59f+R*s*.11f,.083f,Bone,2);
            }else if(n==8)Hoop(t,O,.37f,Gold,12);
            else{
                Gem(t,O,.41f,Tome(n)?Mint:Soot);Hoop(t,O,.29f,n==11?Gold:Light,8);
                for(int i=0;i<4;i++)Gem(t,Quaternion.AngleAxis(i*90,F)*U*.31f,.095f,n==7?Mint:n==10?Gold:Red);
            }
            var trace=t.gameObject.AddComponent<TrailRenderer>();
            trace.time=.18f;trace.minVertexDistance=.06f;trace.sharedMaterial=Paint(Tome(n)?Mint:Gold,true);
            trace.startWidth=Bow(n)?.072f:.19f;trace.endWidth=.002f;
        }
    }
}
