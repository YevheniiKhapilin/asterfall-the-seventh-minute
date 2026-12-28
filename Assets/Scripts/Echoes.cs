using UnityEngine;
using System;
using System.Linq;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        Transform echoBridge=>district?spans[region]:null;
        float echoUntil=>district?echoes[region]:0;
        string Reaction(int i)
        {
            Chapter other=game.chapters[i^8];
            int branch=other.dead?2:other.resolution-1;
            return branch<0?"":book.tales[i].echo[branch];
        }

        // Rebuild a missing span from the archive's memory of its last crossing.
        void RestoreSpan()
        {
            if(!echoBridge)return;
            echoes[region]=clock+12;
            echoBridge.gameObject.SetActive(true);
            Spark(echoBridge.position,Mint,20);Tone(600);Flash("Echo restored   /   twelve seconds");
        }
        void Shift(Body b)
        {
            int cost=Stats(b).Charge(18);
            if(b.stable<=cost||b.hook>0)return;
            int at=Area(b.pos);
            if(at>=0){int old=context;context=at;RestoreSpan();context=old;b.stable-=cost;b.hook=.8f;}
            else if(at==-2||at==-4){
                foreach(var t in bodies.Values)if(t.live&&t.kind==5&&Area(t.pos)==at){t.enemyShot=false;t.rb.linearVelocity*=-1;}
                b.stable-=cost;b.hook=2;Ritual(b,8);
            }
        }
        void WindField(Body b,float dt)
        {
            if(!district || b.kind==5 || b.stun>0)return;
            V delta=b.pos-Centre(region);
            if(Mathf.Abs(delta.z-27)>5||Mathf.Abs(delta.x)>10)return;
            V pull=region%4==0?R:region%4==1?-R:region%4==2?U:-U;
            float force=region%4==2?18:9;
            if(b.human&&b.grounded)force*=.4f;
            b.rb.AddForce(pull*(force*dt),ForceMode.VelocityChange);
        }
        void NewSky()
        {
            // Different anchor networks leave different ruins on the common street plan.
            if(!city)return;
            for(int i=0;i<9;i++){
                V p=new V(i%2==0?26:-29,0,i*7-7);
                switch(game.age){
                    case 0:
                        for(int j=0;j<4;j++)Carve(stage,p+U*Dice(-9,11)+R*j,new V(3,10,3),j%2==0?Red:Ink,4).Rotate(i*32,0,j*15);
                        break;
                    case 1:
                        Tower(p-F*2,15);
                        Shape(stage,p+U*9-F*3.3f,new V(2,7,.2f),Red);
                        Carve(stage,p+U*12-F*4,new V(1,8,1),Ink,6).Rotate(75,0,0);
                        break;
                    case 2:
                        Island(p,8,7);Tree(p,2);
                        if(i>1)Bridge(p,p-F*14);
                        break;
                    case 3:
                        for(int j=0;j<4;j++){
                            Carve(stage,p+U*4+R*j,new V(1.3f,14,1.3f),Ink,5);
                            Carve(stage,p+U*11+R*j,new V(1,1+j,1),Gold,0,true);
                        }
                        break;
                    default:
                        Hoop(stage,p+U*6,7,hue);Hoop(stage,p+U*6+F,6,Mint);
                        Carve(stage,p+U*6,new V(3,10,3),hue,0,true);
                        break;
                }
            }
        }
        void Summit()
        {
            for(int i=0;i<3;i++){
                V pos=new V(i*11-11,0,i==1?20:9);
                bool restoring=game.mission==0;
                V q=pos+F*3;
                switch(game.age){
                    case 0:Bridge(q+U*3,F*16+U*6);break;
                    case 1:Carve(stage,q+U*3-F,new V(1,5,1),Ink,6).Rotate(70,0,0);break;
                    case 2:Tree(q+R*2,2);break;
                    case 3:Hoop(stage,q+U*4,2.4f,Gold);break;
                    case 4:Hoop(stage,q+U*4,2.4f,Mint);Gem(stage,q+U*4,2,Light);break;
                }
                if(restoring)Gem(stage,pos+U*4,.7f,Gold);
                else Carve(stage,pos+U*4,new V(1,2,1),Mint,0,true);
            }
        }
        string ForecastReason()
        {
            var c=game.firstAct;
            int[] n={c.Count(t=>t.dead),c.Count(t=>t.resolution==2),c.Count(t=>t.resolution==1),c.Count(t=>t.hunted)};
            return game.age==4?"No faction held enough anchors.":n[game.age]+new[]{" witnesses lost"," records sold"," promises kept"," sentinels felled"}[game.age];
        }
    }
}
