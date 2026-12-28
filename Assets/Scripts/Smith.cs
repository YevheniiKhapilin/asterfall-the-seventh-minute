using UnityEngine;
using System;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Weapon
    {
        public string id,name,skill;
        public int wood,ore,relics;
    }
    [Serializable] public class Armory { public Weapon[] arms; }
    public partial class Game
    {
        Armory designs;
        bool smith;
        Vector2 relicScroll;
        void Make(Body actor,int n){
            if(Area(actor.pos)==-2||Area(actor.pos)==-4||n<0||n>=designs.arms.Length)return;
            var t=Stats(actor);var w=designs.arms[n];
            if(n!=0&&(t.weapons&(1<<n))==0){
                if(t.Count(t.relics)<w.relics||t.wood<w.wood||t.ore<w.ore){Flash("Recover the required relics and supplies first");return;}
                t.ore-=w.ore;t.wood-=w.wood;t.weapons|=1<<n;
                game.Note(actor.owner+" forged "+w.name);
            }
            t.weapon=n;Tone(800);Flash(w.name+" equipped");Save();
        }
        void Workbench(float x,float y,Traveller t){
            Text(x,y+128,960,38,"Weapons   /   "+t.Count(t.relics)+" relics recovered. Relics unlock designs and stay in your collection.",17,Mint);
            for(int i=0;i<designs.arms.Length;i++){
                var w=designs.arms[i];float row=y+173+i*54;
                bool made=i==0||(t.weapons&(1<<i))!=0;
                bool ready=t.Count(t.relics)>=w.relics&&t.wood>=w.wood&&t.ore>=w.ore;
                string status=t.weapon==i?"In hand":made?"Equip":ready?"Craft":"Locked";
                if(Button(x,row,270,status+"   /   "+w.name,t.weapon==i,47)){
                    if(guest)Send(new Order{action="make",option=i});else Make(me,i);
                }
                Text(x+289,row,710,23,w.skill,16);
                Text(x+289,row+21,710,22,made?"In your pack":w.wood+" timber     "+w.ore+" ore     "+w.relics+" relics",15,ready||made?Gold:Dim);
            }
            relicScroll=GUI.BeginScrollView(new Rect(x,y+503,1010,91),relicScroll,new Rect(0,0,970,Mathf.Max(89,t.Count(t.relics)*56)));
            int j=0;
            if(t.relics==0)Text(0,0,965,74,"Climb the lantern stair southwest of the archive. Read the tablets in its side rooms, balance the weights and defeat the warden to claim a relic.",18,Dim);
            for(int i=0;i<16;i++)if((t.relics&(1<<i))!=0){
                var site=ruins.sites[i];
                Text(0,j*56,964,24,site.relic+"    /    "+site.name,17,Gold,true);
                Text(0,j*56+24,964,28,site.inscription,16);j++;
            }
            GUI.EndScrollView();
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
                Damage(t,(int)(power*(weapon==2?68:weapon==3?57:weapon==4?38:43)));
            }
        }
    }
}
