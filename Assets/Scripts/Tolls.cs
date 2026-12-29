using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    // One snapshot of the warden's memory, scoped to a single arena. Never stored in a save.
    [System.Serializable] sealed class Toll
    {
        public int caster,site,weight;
        public float end,duration;
        public V room,mark;
        public const float Radius=2.8f,Width=1.86f,Edge=7.8f;
        public bool InRoom(V pos){
            var d=pos-room;
            return Mathf.Abs(d.x)<=Edge&&Mathf.Abs(d.z)<=Edge&&d.y>=-.2f&&d.y<6;
        }
        public bool Covers(V pos){
            V d=pos-mark;
            if(!InRoom(pos))return false;
            if(weight==1)return d.x*d.x+d.z*d.z<=Radius*Radius;
            return Mathf.Abs(weight==2?d.x:d.z)<=Width;
        }
    }
    sealed class TollDial
    {
        public Transform dial,hand;
        public LineRenderer outline;
        public float stamp=-1;
        public bool ready;
    }
    public partial class Game
    {
        const float returnWindow=1;
        static readonly string[] peals={"","Lift","Crosswind","Undertow"};
        bool BeginToll(Body guard,Body target){
            if(!guard.guard||guard.toll!=null||guard.nextToll>clock)return false;
            int id=guard.home;
            V room=Centre(id)+FloorAt(id,Depths.Room.Warden);
            var offset=target.pos-room;
            if(Mathf.Abs(offset.x)>Toll.Edge||Mathf.Abs(offset.z)>Toll.Edge||offset.y<0||offset.y>=6)return false;
            // Each cargo mark retains the weight the player assigned at the scales.
            int weight=Depths.VaultPlan.Dial(game.chapters[id].dials,guard.peal%3);
            float duration=id<8?2.65f:2.25f;
            V mark=room+new V(Mathf.Clamp(offset.x,-6.5f,6.5f),0,Mathf.Clamp(offset.z,-6.5f,6.5f));
            guard.toll=new Toll{caster=guard.id,site=id,weight=weight,room=room,mark=mark,duration=duration,end=clock+duration};
            guard.peal++;
            guard.windup=0;guard.rb.linearVelocity=O;
            return true;
        }
        void ClearToll(Body guard){
            guard.toll=null;
            guard.nextToll=clock+(guard.home<8?3f:2.7f);
            guard.wait=1.05f;guard.windup=0;
            if(guard.dial!=null)guard.dial.dial.gameObject.SetActive(false);
        }
        void TickToll(Body guard){
            var t=guard.toll;
            bool occupied=false;
            foreach(var p in party.Values)if(t.InRoom(p.pos)){occupied=true;break;}
            if(!occupied){ClearToll(guard);return;}
            if(guard.stun<=0)guard.rb.linearVelocity=V.MoveTowards(guard.rb.linearVelocity,O,Time.fixedDeltaTime*24);
            if(clock<t.end)return;
            ClearToll(guard);
            guard.attack=.32f;
            foreach(var b in party.Values){
                if(!t.Covers(b.pos)||b.protect>0)continue;
                // Push toward the centre instead of throwing a new arrival off the sky vault.
                V inward=V.ProjectOnPlane(t.room-b.pos,U).normalized;
                V force=t.weight==1?U*9:t.weight==2?R*Mathf.Sign(inward.x)*7+U*3:inward*9-U*3;
                b.rb.AddForce(force*(t.weight==1?1:Stats(b).Drag),ForceMode.VelocityChange);
                Damage(b,t.site<8?12:17,t.mark,Harm.Time);
            }
            if(me!=null&&t.InRoom(me.pos)){Spark(t.mark+U*.35f,Gold,20);Tone(157);}
        }
        bool AimedAtMark(Body player,Toll t,RaycastHit hit)=>t!=null&&clock<t.end&&hit.normal.y>=.94f&&
            t.InRoom(player.pos)&&t.Covers(hit.point)&&Mathf.Abs(hit.point.y-t.room.y)<=.16f;
        void ReturnToll(Body player,RaycastHit hit){
            foreach(var b in bodies.Values){
                var t=b.toll;
                if(!b.live||!AimedAtMark(player,t,hit))continue;
                if(t.end-clock>returnWindow){
                    if(player==me)Flash("Wait for violet, then pin the marked floor again");
                    return;
                }
                ClearToll(b);
                b.stun=1.45f;b.force=O;b.rb.linearVelocity=O;
                Beam(hit.point+U*.14f,b.pos,Mint);Spark(b.pos,Mint,20);Tone(730);
                // A fixed share of the scaled health pool. A party can return each toll once.
                int back=Mathf.CeilToInt(b.limit*(t.site<8?.2f:.16f));
                Damage(b,back,hit.point);
                if(me!=null&&t.InRoom(me.pos))Flash(b.live?"Toll returned    •    Warden staggered":"Toll returned    •    Reliquary open");
                return;
            }
        }
        void ShowToll(Body b){
            var t=b.toll;
            if(t==null||!t.InRoom(me.pos)&&V.SqrMagnitude(me.pos-t.room)>24*24){
                if(b.dial!=null&&b.dial.dial.gameObject.activeSelf)b.dial.dial.gameObject.SetActive(false);
                return;
            }
            if(b.dial==null){
                var root=Group("Toll",O,b.rb.transform);
                var edge=root.gameObject.AddComponent<LineRenderer>();
                edge.sharedMaterial=Paint(Gold,true);edge.loop=true;edge.useWorldSpace=false;edge.widthMultiplier=.14f;
                edge.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;edge.receiveShadows=false;
                var hand=Group("Borrowed second",U*.08f,root);
                Shape(hand,F*.7f,new V(.078f,.044f,1.44f),Light,PrimitiveType.Cube,false,true);
                Gem(hand,F*1.48f,.135f,Mint);
                for(int i=0;i<12;i++){
                    var a=Quaternion.AngleAxis(i*30,U);
                    Shape(root,a*F*1.5f,new V(.086f,.056f,i%3==0?.38f:.17f),Gold,PrimitiveType.Cube,false,true).localRotation=a;
                }
                b.dial=new TollDial{dial=root,outline=edge,hand=hand};
            }
            var art=b.dial;
            bool ready=t.end-clock<=returnWindow;
            art.dial.gameObject.SetActive(true);
            art.dial.SetPositionAndRotation(t.mark+U*.18f,Quaternion.identity);
            if(art.stamp!=t.end){
                art.stamp=t.end;
                int count=t.weight==1?40:4;
                art.outline.positionCount=count;
                V Inside(V v)=>new V(Mathf.Clamp(v.x,-Toll.Edge,Toll.Edge),0,Mathf.Clamp(v.z,-Toll.Edge,Toll.Edge));
                V offset=t.mark-t.room;
                for(int i=0;i<count;i++){
                    V corner=R*(i<2?1:-1)+F*(i==0||i==3?1:-1);
                    V point=t.weight==1?Quaternion.AngleAxis(i*9,U)*F*Toll.Radius:
                        V.Scale(corner,t.weight==2?new V(Toll.Width,1,16):new V(16,1,Toll.Width));
                    art.outline.SetPosition(i,Inside(offset+point)-offset);
                }
            }
            if(art.outline.sharedMaterial==null||ready!=art.ready){
                art.ready=ready;art.outline.sharedMaterial=Paint(ready?Mint:Gold,true);
            }
            art.hand.localRotation=Quaternion.AngleAxis(360*(1-Mathf.Clamp01((t.end-clock)/t.duration)),U);
        }
        void VaultWarning(){
            if(quest.warden)return;
            Body warden=null;
            foreach(var b in bodies.Values)if(b.live&&b.guard&&b.home==region){warden=b;break;}
            if(warden==null)return;
            Fill(24,93,416,13,Deep,.9f);
            Bar(39,93,386,warden.hp/(float)warden.limit,"DE554D");
            float x=cx-175;
            var t=warden.toll;
            if(t==null){
                Fill(x,22,352,56,Deep,.92f);
                Text(x+6,25,340,49,warden.stun>0?"Staggered    /    Strike now":"The warden repeats your weights.\nDodge or pin the violet floor mark.",16,Light,true,true);
                return;
            }
            float remaining=Mathf.Max(0,t.end-clock);
            bool ready=remaining<=returnWindow;
            string col=ready?Mint:Gold;
            bool onTarget=SurfaceHit(me,out var hit)&&AimedAtMark(me,t,hit);
            string hint=onTarget?(ready?"G    Return the toll now":"On target    /    Wait for violet"):
                ready?"Aim at the mark and press G":"Step out or aim at the marked floor";
            Fill(x,22,352,71,Deep,.94f);
            Text(x+6,23,340,29,peals[t.weight]+"    /    "+remaining.ToString("0.0")+" s    /    "+(t.Covers(me.pos)?"Inside mark":"Clear"),18,col,true,true);
            Text(x+6,48,340,30,hint,16,Pale,true,true);
            Bar(x+13,81,326,Mathf.Clamp01(remaining/t.duration),col);
        }
    }
}
