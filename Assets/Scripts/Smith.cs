using UnityEngine;
using System;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Weapon
    {
        public string id,name,skill,source;
        public int tier,level,damage,mana;
        public int wood,ore,relics;
    }
    [Serializable] public class Armory { public Weapon[] arms; }
    public partial class Game
    {
        Armory designs;
        void Make(Body actor,int n){
            if(Area(actor.pos)==-2||Area(actor.pos)==-4||n<0||n>=designs.arms.Length)return;
            var t=Stats(actor);var w=designs.arms[n];
            t.Discover();
            if(t.Level<w.level||!t.Owns(n)&&w.source!="craft")return;
            if(n!=0&&(t.weapons&(1<<n))==0){
                if(t.Vaults<w.relics||t.wood<w.wood||t.ore<w.ore){Flash("Recover the required relics and supplies first");return;}
                t.ore-=w.ore;t.wood-=w.wood;t.weapons|=1<<n;
                game.Note(actor.owner+" forged "+w.name);
            }
            actor.pendingHit=false;t.weapon=n;Tone(800);Flash(w.name+" equipped");Save();
        }

        readonly RaycastHit[] blockers=new RaycastHit[24];
        bool Blocked(Body a,Body b){
            V offset=b.pos-a.pos;
            int n=Physics.RaycastNonAlloc(a.pos,offset.normalized,blockers,offset.magnitude,~0,QueryTriggerInteraction.Ignore);
            if(n>=blockers.Length)return true;
            for(int i=0;i<n;i++)if(!blockers[i].rigidbody)return true;
            return false;
        }
        void Strike(Body user,Body[] actors,V dir,float power,int weapon){
            float reach=weapon==1?6:weapon==3?9:weapon==4?5.4f:4.4f;
            float cone=weapon==4?-1:weapon==3?.88f:weapon==1?.46f:-.15f;
            foreach(var t in actors){
                if(!t.live||!t.foe)continue;
                V d=t.pos-user.pos;
                if(d.magnitude>reach||V.Dot(d.normalized,dir)<cone||Blocked(user,t))continue;
                if(weapon==1||weapon==2||weapon==5){
                    t.stun=(weapon==5?1.5f:.48f)*(t.kind==3?.22f:1);
                    t.force=O;
                    t.rb.linearVelocity=weapon==5?O:(d.normalized*(weapon==1?-12:20)+user.up*4)*(t.kind==3?.25f:1);
                    Beam(user.pos,t.pos,weapon==5?Mint:Gold);
                }
                if(weapon==4)user.stable=Mathf.Min(100,user.stable+6);
                Damage(t,WeaponHit(t,weapon,power),user.pos);
            }
        }
    }
}
