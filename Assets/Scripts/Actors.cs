using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Order
    {
        public V aim, move, bearing;
        public bool fast, glide,building;
        public V view;
        public int key,option,angle,revision;
        public long boundary;
        public string action;
    }
    class Body : Gravity.IGravityBody
    {
        public V Position=>pos;
        public float Mass=>rb.mass;
        public V gravity=-V.up*23;
        public bool anchored;
        public void SetGravity(V acceleration){
            gravity=anchored?-up*23:acceleration;
            if(gravity.sqrMagnitude>.001f)
                up=V.RotateTowards(up,-gravity.normalized,Time.fixedDeltaTime*7,0).normalized;
        }
        public Rigidbody rb;
        public RigHandle render;
        public Transform art;
        public Transform left,right,halo;
        public float reaction,reachTime,flare,swingPower;
        public V swingDir,recoil;
        public bool pendingHit;
        public int swing;
        public int species,morph,volley;
        public float windup,dry;
        public Body shooter;
        public Body seeking;
        public int weapon,home,id,hp,limit,kind,mode;
        public string owner;
        public Order input=new Order();
        public V pos=>rb.position;
        public V up=V.up, checkpoint, force, nextPos, hostVelocity;
        public float takeoff,coyote,buffer,wait,cast,boost,stun,attack,stable=100,protect,drift,drive,hook,hitAt,respawn,mark;
        public bool grounded,tired,guard,allyLift,incline;
        public Toll toll;
        public TollDial dial;
        public int peal;
        public float nextToll;
        public float exposure,combat;
        // A hit reconstructed at startup can predate the current process.
        public void RestoreHit(float now,float remaining)=>hitAt=now-(6-remaining);
        public float ArmorDelay(float now)=>Mathf.Clamp(6-(now-hitAt),0,6);
        public bool roaming,ordinary;
        public int quarry=-1;
        public V patrolPoint;
        public bool human=>kind==0;
        public bool foe=>kind>0&&kind<4;
        public bool live=>rb&&rb.gameObject.activeSelf;
        public bool enemyShot,reflected;
        public Renderer core;
        public TrailRenderer trail;
        public bool removed;
    }
    interface RigHandle { void Animate(Body b,bool hide); }
    class CollisionRelay : MonoBehaviour
    {
        internal Body body;
        internal Game game;
        void OnCollisionEnter(Collision hit){ if(game) game.Impact(body,hit); }
    }
    public partial class Game
    {
        partial class Rig:RigHandle
        {
            public Transform root;
            Transform legs,arms,scarf;
            readonly Transform[] limbs=new Transform[4];
            public Rig(Game g,Transform parent,string cloak,int identity=-1)
            {
                root=g.Group("Wayfarer",O,parent);
                legs=g.Group("Step",O,root);arms=g.Group("Guard",U*.38f,root);
                g.Shape(root,U*.14f,new V(.58f,.73f,.37f),Ink);
                mask=g.Group("Face",U*.69f,root);
                g.Carve(mask,O,new V(.96f,.99f,.94f),Soot,1);
                g.Carve(mask,F*.2f,new V(.82f,.86f,.79f),Bone,1);
                for(int s=-1;s<=1;s+=2){
                    var eye=eyes[s==1?1:0]=g.Group("Eye",U*.06f+F*.539f+R*s*.155f,mask);
                    g.Carve(eye,O,new V(.174f,.22f,.13f),Soot,1);
                    g.Carve(eye,U*.038f+F*.062f-R*.02f,new V(.057f,.085f,.057f),Light,1,true);
                }
                if(identity<0){
                    g.Carve(mask,U*.35f,new V(1.34f,.13f,1.21f),Soot,6).Rotate(0,0,-12);
                    g.Carve(mask,U*.56f+R*.064f,new V(.83f,.72f,.79f),Soot,2).Rotate(0,0,-17);
                    g.Carve(mask,U*.44f,new V(.87f,.11f,.86f),cloak,6).Rotate(0,0,-12);
                    g.Stroke(mask,U*.62f+R*.17f,U*1.1f+R*.58f,.068f,Bone,2);
                }
                g.Carve(root,U*.37f,new V(.97f,.28f,.79f),Gold,2);
                g.Carve(root,-U*.1f,new V(.84f,.72f,.68f),Ink,2);
                for(int sign=-1;sign<=1;sign+=2){
                    g.Carve(root,R*.396f*sign+U*.72f,new V(.11f,.47f,.14f),Gold,0).Rotate(0,0,-sign*21);
                    g.Carve(root,R*.394f*sign+U*.32f,new V(.36f,.32f,.64f),Rock,1);
                }
                
                
                g.Shape(root,U*.37f,new V(.76f,.19f,.54f),cloak);
                g.Shape(root,U*-.13f,new V(.63f,.12f,.45f),Gold);
                g.Gem(root,U*.17f-F*.22f,.13f,Mint);
                scarf=g.Group("Cape",-F*.29f+U*.35f,root);
                g.Carve(scarf,-U*.41f,new V(.85f,1.13f,.095f),cloak,2);
                g.Gem(scarf,-U*.35f-F*.089f,.16f,Gold);
                g.Carve(scarf,-U*.56f-F*.061f,new V(.042f,.61f,.038f),Gold,6);
                g.Shape(scarf,-U*.78f,new V(.58f,.055f,.09f),Gold);
                for(int i=0;i<4;i++){
                    int s=i%2==0?1:-1;bool arm=i>=2;
                    var limb=limbs[i]=g.Group("Joint",R*s*(arm?.39f:.16f)-U*(arm?.02f:.23f),arm?arms:legs);
                    if(!arm){Boot(g,i,limb);continue;}
                    g.Carve(limb,-U*.33f,new V(.24f,.62f,.26f),arm?cloak:Ink,1);
                    g.Shape(limb,-U*.63f+F*.045f,new V(.23f,.22f,.32f),arm?Gold:"503743");
                }
                Tailor(g,cloak,identity);
                if(identity>=0)return;
                world=g;Equip(0);
            }
            public void Animate(Body b,bool hide){
                root.gameObject.SetActive(!hide);
                if(hide)return;
                DressMantle(world.Stats(b).coat);
                Blink(Time.time*1.97f);
                mask.localRotation=Quaternion.Euler(4*Mathf.Sin(Time.time*2),0,3*Mathf.Cos(Time.time*1.4f));
                Equip(b.attack>0?b.swing:b.weapon);
                bowArt?.Draw(b.attack);
                Perform(b);
            }
        }
        readonly Dictionary<int,Body> bodies=new Dictionary<int,Body>();
        readonly Dictionary<int,Body> party=new Dictionary<int,Body>();
        int serial=100;
        Body me=>party.TryGetValue(local,out var p)?p:null;
        float danger=>1+.46f*Mathf.Max(0,party.Count-1);
        Body Spawn(int kind,V pos,int id=-1,string owner="",int species=-1,int morph=0)
        {
            if(id<0)id=serial++;
            var t=Group("Body "+id,pos);
            var b=new Body{hitAt=-6,home=region,id=id,kind=kind,owner=owner,checkpoint=pos,nextPos=pos};
            bodies.Add(id,b);
            var rb=b.rb=t.gameObject.AddComponent<Rigidbody>();
            rb.useGravity=false;rb.freezeRotation=true;rb.isKinematic=guest;
            rb.interpolation=guest?RigidbodyInterpolation.None:RigidbodyInterpolation.Interpolate;
            if(!guest)rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            var hit=t.gameObject.AddComponent<CollisionRelay>();hit.game=this;hit.body=b;
            var art=b.art=Group("Model",O,t);
            if(kind==0){
                party[id]=b;
                var c=t.gameObject.AddComponent<CapsuleCollider>();c.height=1.96f;c.radius=.43f;
                b.render=new Rig(this,art,new[]{ "C94839","358F9D","9968CB","CC8F35"}[id%4]);
                b.limit=Stats(b).Life+(game.ending==9?45:0);
            }else if(b.foe){
                var c=t.gameObject.AddComponent<SphereCollider>();c.radius=1;
                float size=kind==1?.88f:kind==2?1.52f:2.55f;
                art.localScale=V.one*size;c.radius=size;
                b.limit=Mathf.RoundToInt((kind==1?65:kind==2?280:1100)*danger*(city?1.55f:1));
                rb.mass=size;
                b.species=species>=0?species:kind==3?38:Habitat(region,kind+2,0);
                b.morph=morph;
                Mould(b);
            } else if(kind==4){
                t.gameObject.AddComponent<BoxCollider>();rb.mass=2;
                Shape(art,O,V.one,Rock);Shape(art,O,new V(1.05f,.24f,1.05f),Gold);
            } else {
                var c=t.gameObject.AddComponent<SphereCollider>();c.radius=.27f;
                b.species=System.Math.Max(0,species);b.morph=morph;if(morph==1)MissileArt(b);else Dart(b);
                b.wait=5;b.enemyShot=morph==0;
            }
            b.hp=b.limit;
            return b;
        }
        Traveller Stats(Body b)=>game.Player(b.owner);
        void Populate()
        {
            if(guest)return;
            if(district){
                V site=Centre(region);
                for(int i=0;i<3;i++){
                    Denizen(site+Node(i)+U*3-F*2,i);
                    Spawn(4,site+Node(i)+R*2+U*2);
                    if(city)Denizen(site+Node(i)+U*3+F*3,i+3);
                }
                if(!quest.hunted) Spawn(2,site+Den+U*3).mode=region%4;
                Spawn(4,site+R*2+U);
                if(region>=8&&Legacy(region)==2)Spawn(1,site-F*23+U*3);
            }else if(region==-2 || region==-4){
                if(region==-2) Spawn(3,Dais+F*10+U*4);
                else for(int i=0;i<6;i++)Spawn(1,Dais+new V(i*4-10,3,10+i%2*6));
                for(int j=0;j<6;j++)Spawn(4,Dais+new V(j*4-10,2,5));
            }
        }
        void Vanish(Body b)
        {
            if(b.removed)return;
            b.removed=true; b.rb.gameObject.SetActive(false);
            if(b.kind==5){bodies.Remove(b.id);Destroy(b.rb.gameObject);}
        }
        void Damage(Body b,int amount,V? from=null,Harm type=Harm.Crush)
        {
            if(b.removed||b.kind>=4||b.protect>0)return;
            if(b.human){
                var pack=Stats(b);
                if(type!=Harm.Cold&&type!=Harm.Hunger)b.combat=12;
                amount=pack.Reduce(amount,type);
                int shield=type==Harm.Hunger?0:Mathf.Min(amount,pack.Armor);
                pack.broken+=shield;amount-=shield;
            }
            if(b.foe)b.combat=12;
            b.hp-=amount;
            b.hitAt=Time.time;b.reaction=.22f;
            b.recoil=from.HasValue?V.ProjectOnPlane(b.pos-from.Value,b.up).normalized:-b.art.forward;
            Spark(b.pos,b.human?Red:Gold,8);
            if(b.hp>0)return;
            if(b.human){Restore(b);return;}
            if(b.kind==1){
                if(b.roaming)game.nextHunter=clock+300;
                foreach(var hero in party.Values)if((hero.pos-b.pos).sqrMagnitude<46*46){
                    var pack=Stats(hero);int prior=pack.Level;
                    pack.fieldXp=Mathf.Min(720,pack.fieldXp+4);
                    if(pack.Level>prior&&hero==me)Flash("Level "+pack.Level+"    •    Inspect your relics with B");
                }
                needsSync=true;
            }
            if(b.guard){
                ClearToll(b);
                game.chapters[b.home].warden=true;
                game.Note(ruins.sites[b.home].warden+" • reliquary opened");
                VaultDoors();Save();
            }else if(b.kind==2&&b.home>=0){
                int old=context;context=b.home;
                Change("hunt",party.Values.OrderBy(p=>(b.pos-p.pos).sqrMagnitude).First(),tale.hunt+" silenced.  +3 ore");
                context=old;
            }
            if(b.kind==3 && game.Wake()){
                foreach(var p in game.players){p.ore+=4;p.Discover();}
                game.Note("The keeper left four ore and the Atlas of the Fall.");
                game.Note(age.name+" • "+age.intro);pending=-3; Save();announce=true;
            }
            Vanish(b);
        }
        void Restore(Body b)
        {
            b.rb.position=b.checkpoint;
            b.rb.linearVelocity=O;b.up=U;b.anchored=false;b.hp=b.limit;
            b.takeoff=b.reachTime=b.reaction=b.stun=b.drift=b.coyote=b.buffer=b.boost=b.attack=b.exposure=0;
            b.allyLift=false;b.pendingHit=false;b.recoil=O;b.grounded=false;b.input=new Order{aim=F};
            b.protect=2;b.stable=100;b.force=O;b.drift=0;
            if(b==me)Flash("Recalled to your last safe ground");
        }
        internal void Impact(Body b,Collision hit)
        {
            if(guest || b.removed || !playing)return;
            var relay=hit.collider.GetComponentInParent<CollisionRelay>();
            var other=relay?relay.body:null;
            if(b.kind==5){
                if(b.morph==1){HitMissile(b,other);return;}
                if(other!=null&&((other.human&&b.enemyShot)||(other.foe&&!b.enemyShot)))Damage(other,b.enemyShot?14:94,b.pos,b.shooter?.kind==3?Harm.Time:Harm.Pierce);
                Vanish(b);return;
            }
            if(b.human&&other==null&&b.protect<=0&&!b.allyLift&&b.pos.y>tide+1){
                // Only the normal component on a floor in the current gravity frame counts.
                float closing=0;
                for(int i=0;i<hit.contactCount;i++){
                    var normal=hit.GetContact(i).normal;
                    if(V.Dot(normal,b.up)>.46f)closing=Mathf.Max(closing,V.Dot(hit.relativeVelocity,normal));
                }
                int cost=Stats(b).Fall(closing,b.gravity.magnitude);
                if(cost>0){Damage(b,cost);b.protect=Mathf.Max(b.protect,.12f);}
            }
            float speed=hit.relativeVelocity.magnitude;
            if(b.foe && speed>8 && Time.time-b.hitAt>.16f && (b.stun>0 || (other!=null&&other.kind==4&&other.stun>0))){
                Damage(b,Mathf.RoundToInt(speed*(other?.rb.mass??1)*3));
            }
        }
    }
}
