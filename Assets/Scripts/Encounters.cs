using UnityEngine;
using System;
using System.Linq;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        AudioSource breeze;
        void Air()
        {
            // Two filters turn noise into the wind around the suspended cables.
            int rate=24000,n=rate*10;
            var samples=new float[n];
            var rand=new System.Random(147);
            float fast=0,slow=0;
            for(int j=0;j<n;j++){
                float s=(float)rand.NextDouble()*2-1;
                fast+=.09f*(s-fast);slow+=.018f*(s-slow);
                float t=j/(float)n;
                samples[j]=(fast-slow)*(.45f+.21f*Mathf.Sin(12.566f*t)+.18f*Mathf.Sin(31.416f*t))*Mathf.Clamp01(Mathf.Min(t,1-t)*28);
            }
            var clip=AudioClip.Create("Cable wind",n,1,rate,false);clip.SetData(samples,0);
            breeze=eye.gameObject.AddComponent<AudioSource>();breeze.clip=clip;
            breeze.loop=true;breeze.volume=.22f;breeze.Play();
        }
        void Rescale()
        {
            foreach(var b in bodies.Values)if(b.live&&b.foe){
                int max=Mathf.RoundToInt((b.kind==1?65:b.kind==2?280:1100)*danger*(b.home>=8||b.home==-4?1.55f:1));
                b.hp=Math.Max(1,Mathf.RoundToInt(b.hp*(float)max/b.limit));b.limit=max;
            }
        }
        void Counter(Body b,Body player,V delta)
        {
            b.mode=region%4;
            int stageIndex=(int)++b.mark;
            if(b.kind==3){
                int phase=b.hp>b.limit*.66f?0:b.hp>b.limit*.33f?1:2;
                if(stageIndex%4==0){
                    foreach(var p in party.Values){
                        if(Area(p.pos)!=-2)continue;
                        if(phase==0)p.rb.linearVelocity=U*11;
                        if(phase==1)p.rb.linearVelocity=(b.pos-p.pos).normalized*15*Stats(p).Drag;
                        if(phase==2){p.stable=Mathf.Max(6,p.stable-16);Shoot(b,p.pos-b.pos,0);}
                    }
                    Flash(new[]{"The guardian lifts the court","The guardian draws you in","The guardian takes a second"}[phase]);
                }
                return;
            }
            if(stageIndex%3!=0)return;
            switch(region){
                case 0:player.rb.linearVelocity=-delta.normalized*12*Stats(player).Drag+U*5;break;
                case 1:for(int a=-30;a<=30;a+=15)Shoot(b,delta,a);break;
                case 2:b.rb.linearVelocity=delta.normalized*19; b.stun=.38f;b.force=O;break;
                case 3:player.stable=Mathf.Max(6,player.stable-20);break;
                case 4:b.rb.position=player.pos-delta.normalized*5+U*2;break;
                case 5:foreach(var stone in bodies.Values.Where(t=>t.kind==4&&t.live&&t.home==b.home))stone.rb.linearVelocity=(player.pos-stone.pos).normalized*18;break;
                case 6:player.stun=.46f;player.force=-U*48;break;
                case 7:b.hp=Math.Min(b.limit,b.hp+14);Spark(b.pos,Gold,15);break;
                case 8:player.rb.linearVelocity=R*16+U*6;break;
                case 9:Shoot(b,delta+player.rb.linearVelocity*.6f,0);break;
                case 10:player.rb.linearVelocity=-player.rb.linearVelocity+U*5;break;
                case 11:player.hook=2.2f;player.cast=1.5f;break;
                case 12:for(int j=0;j<12;j++)Shoot(b,delta,j*30);break;
                case 13:if(player.stable>25){player.stable-=18;b.hp=Math.Min(b.limit,b.hp+18);}break;
                case 14:player.stun=.63f;player.force=U*34;break;
                case 15:b.rb.position=b.checkpoint;Shoot(b,player.pos-b.pos,0);break;
            }
            Spark(b.pos,hue,10);
        }
    }
}
