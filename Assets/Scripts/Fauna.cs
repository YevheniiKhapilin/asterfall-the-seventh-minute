using UnityEngine;
using System;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Species{
        public int family,pattern;
        public float speed,reach;
        public string id,name,lore,attacks,color;
    }
    [Serializable] public class Bestiary {public Species[] species;}
    public partial class Game
    {
        Bestiary guide;
        Vector2 guideScroll;
        int habitatRoll;
        static readonly string[] trims={"E6CA92","C74638","7ECBA3","B381CE","D58A29","74BCE3"};
        int Habitat(int district,int slot,int day){
            int family=((district<0?9:district)+slot*3)%10;
            int roll=unchecked(game.seed+district*37+slot*193+day*971);
            return family*6+new System.Random(roll).Next(6);
        }
        readonly System.Collections.Generic.List<(int district,V point,int slot)> unplaced=new System.Collections.Generic.List<(int,V,int)>();
        void Denizen(V p,int slot){
            if(!PlaceDenizen(p,slot))unplaced.Add((region,p,slot));
        }
        // Retry only never-filled slots. Slain residents cannot be recreated by a camera turn.
        void RetryDenizens(){
            int prior=context;
            for(int i=unplaced.Count-1;i>=0;i--){
                var site=unplaced[i];context=site.district;
                if(!residents[site.district]||PlaceDenizen(site.point,site.slot))unplaced.RemoveAt(i);
            }
            context=prior;
        }
        bool PlaceDenizen(V p,int slot){
            int species=Habitat(region,slot,(int)(clock/1200)+habitatRoll);
            var rng=new System.Random(unchecked(game.seed+region*715+slot*37+species));
            for(int j=0;j<12;j++){
                V a=p+Quaternion.AngleAxis(rng.Next(360),U)*F*rng.Next(3,8);
                if(!Unseen(a)||!Birth(a,true,out var site))continue;
                Spawn(1,site,species:species,morph:rng.Next(3)).ordinary=true;return true;
            }
            return false;
        }
        void Mould(Body b){
            var t=b.art;var f=guide.species[b.species];int family=f.family;
            if(b.kind==1&&(f.id=="foe.moth.0"||f.id=="foe.hound.0")){
                b.render=new BeastRig(this,b,f.id=="foe.moth.0");return;
            }
            string accent=trims[f.pattern];
            string shell=b.morph==1?Bark:b.morph==2?Thatch:f.color;
            Caste(t,f.pattern,b.morph,accent);
            var breast=Carve(t,O,new V(1.43f,1.42f,1.34f),shell,1);
            var block=new MaterialPropertyBlock();
            block.SetFloat("_Etch",family+1);breast.GetComponent<Renderer>().SetPropertyBlock(block);
            Carve(t,F*.36f,new V(1.31f,1.06f,.89f),Soot,1);
            for(int i=0;i<3;i++)Carve(t,U*(.51f-i*.22f)-F*.31f,new V(1.29f,.22f,1.03f),i==1?accent:Bark,5);
            for(int sign=-1;sign<=1;sign+=2){
                V side=R*sign;
                V q=side*.31f+U*.105f+F*.71f;
                Carve(t,q,new V(.315f,.19f,.17f),accent,1,true).Rotate(0,0,sign*22);
                Gem(t,q+F*.1f,.075f,Light);
                Stroke(t,q+U*.17f-side*.18f,q+U*.31f+side*.22f,.13f,shell,2);
                Stroke(t,side*.26f-U*.22f+F*.71f,side*.17f-U*(.45f+b.morph*.08f)+F*.78f,.14f,Bone,2);
                V shoulder=side*.59f+U*.12f;
                var limb=Group("Pinion",shoulder,t);
                if(sign==1)b.right=limb;else b.left=limb;
                switch(family){
                    case 0:case 3:case 7:
                        for(int j=0;j<5;j++){
                            var tip=side*(1.12f+.45f*Mathf.Cos(j*.65f))+U*(1.08f-j*.41f)-F*(family==3?.94f:.22f);
                            Stroke(limb,O,tip,family==7?.18f:.39f,j%2==0?accent:shell,family==0?1:2);
                            Stroke(limb,tip*.67f,tip*1.08f,.1f,Soot,2);
                        }
                        if(family==3)Stroke(t,F*.65f,F*1.32f-U*.22f,.38f,Gold,2);
                        if(family==7)Stroke(t,-F*.61f,-F*1.52f-U*.55f,.49f,Gold,2);
                        break;
                    case 1:case 4:
                        for(int j=0;j<2;j++){
                            V knee=-U*.55f-F*j*.65f;
                            Stroke(limb,-F*j*.61f,knee,.28f,shell,1);
                            Stroke(limb,knee,knee-U*.42f+F*.17f,.17f,Bone,2);
                        }
                        var crown=side*.35f+U*.53f;
                        Stroke(t,crown,crown+U*(family==1?.56f:1)+side*.37f,.28f,family==1?shell:Bone,2);
                        if(family==4)for(int j=0;j<3;j++)
                            Stroke(t,crown+(U+side*.37f)*(.18f+.21f*j),crown+U*(.52f+j*.26f)+side*(j%2==0?.68f:-.13f),.14f,Bone,2);
                        break;
                    case 2:case 9:
                        Stroke(limb,O,side*.48f-U*.34f,.35f,Bark,2);
                        Carve(limb,side*.67f-U*.22f+F*.37f,new V(.69f,.75f,.81f),shell,family==2?1:5);
                        for(int j=-1;j<=1;j+=2)Stroke(limb,side*.66f+F*.56f-U*.21f,side*.66f+F*1.22f+U*(j*.34f-.23f),.29f,accent,2);
                        break;
                    case 5:case 8:
                        for(int j=0;j<3;j++){
                            V tail=-F*j*.28f;
                            for(int k=0;k<4;k++){
                                V end=tail+side*.13f+U*(family==5?-.4f:.17f*Mathf.Sin(j+k))-F*(family==5?.11f:.43f);
                                Stroke(limb,tail,end,.16f-k*.022f,k%2==0?accent:shell,2);
                                tail=end;
                            }
                            Gem(limb,tail,.121f,accent);
                        }
                        break;
                    case 6:
                        for(int j=0;j<5;j++){
                            V ray=Quaternion.AngleAxis(sign*(j*33+12),F)*U;
                            Stroke(t,ray*.48f,ray*(j%2==0?1.52f:1.04f),.32f,j%2==0?Bone:accent,2);
                        }
                        Carve(limb,side*.5f,new V(.48f,1,.43f),Bone,1);break;
                }
            }
            for(int j=0;j<=b.morph;j++)Gem(t,U*(.48f+j*.159f)+F*(.65f-j*.145f),.151f,accent);
            if(b.kind>=2){
                b.halo=Group("Escapement",O,t);
                Hoop(b.halo,-F*.49f,1.48f,Gold,28);
                for(int j=0;j<9;j++)Gem(b.halo,Quaternion.AngleAxis(j*40,F)*U*1.48f-F*.49f,.174f,accent);
            }
            if(b.kind==3)for(int j=-3;j<=3;j++){
                var dir=Quaternion.AngleAxis(j*15,F)*U;
                Stroke(t,dir*.68f,dir*(2.45f-.24f*Math.Abs(j)),.36f,Gold,2);
                Gem(t,dir*(2.45f-.24f*Math.Abs(j)),.2f,Mint);
            }
        }
        void Flutter(Body b){
            int family=guide.species[b.species].family;
            bool wing=family==0||family==3||family==7;
            float stage=b.kind==3?(b.hp>b.limit*.66f?0:b.hp>b.limit*.33f?1:2):0;
            float wave=Mathf.Sin(Time.time*(wing?11:4)+b.id);
            float charge=b.toll!=null?Mathf.Clamp01(1-(b.toll.end-clock)/b.toll.duration):b.windup>0?1-b.windup/(b.kind==1?.46f:.62f):0;
            b.flare=Mathf.Lerp(b.flare,charge,1-Mathf.Exp(-Time.deltaTime*23));
            if(b.render is BeastRig rig){rig.Animate(b,false);return;}
            float release=Mathf.Clamp01(b.attack/.32f);
            float flinch=Mathf.Clamp01(b.reaction/.22f);
            float fold=(wing?29:9)*wave*(1-b.flare)+b.flare*44-release*29;
            float scissor=wing?0:Mathf.Sin(Time.time*6+b.id)*15;
            b.left.localRotation=Quaternion.Euler(scissor,25*b.flare,fold);
            b.right.localRotation=Quaternion.Euler(-scissor,-25*b.flare,-fold);
            b.art.localRotation=Quaternion.Euler(3*wave-22*b.flare+17*release-12*flinch,0,4*wave+flinch*14);
            b.art.localPosition=F*(release*.18f-b.flare*.11f-flinch*.1f);
            if(b.halo){
                b.halo.localRotation=Quaternion.AngleAxis(Time.time*(17+stage*16)+b.flare*37,F);
                b.halo.localScale=V.one*(1+.11f*b.flare+.07f*stage-.07f*release);
            }
        }
        int Volley(Body b,Body hero,V delta){
            int attack=b.volley++%2==0?b.species/6:10+b.species%6;
            V dir=delta.normalized,side=V.Cross(b.up,dir).normalized;
            switch(attack){
                case 0:for(int j=-1;j<=1;j++)Shoot(b,delta,j*18);break;
                case 1:b.rb.linearVelocity=dir*17;b.stun=.38f;b.force=O;break;
                case 2:Shoot(b,delta-side*.8f,0);Shoot(b,delta+side*.8f,0);break;
                case 3:Shoot(b,delta+hero.rb.linearVelocity*.46f,0);break;
                case 4:hero.rb.AddForce(b.up*8,ForceMode.VelocityChange);Shoot(b,delta+b.up,0);break;
                case 5:hero.rb.AddForce(-dir*9*Stats(hero).Drag,ForceMode.VelocityChange);hero.drift=.24f;break;
                case 6:b.rb.linearVelocity=side*12;b.stun=.28f;b.force=O;Shoot(b,delta,0);break;
                case 7:for(int j=-2;j<=2;j++)Shoot(b,delta,j*8);break;
                case 8:hero.rb.AddForce(side*11,ForceMode.VelocityChange);hero.drift=.22f;Shoot(b,delta,0);break;
                case 9:hero.rb.AddForce(-hero.up*10,ForceMode.VelocityChange);Shoot(b,delta,0);break;
                case 10:for(int j=-1;j<=1;j+=2)Shoot(b,delta,j*19,hero);break;
                case 11:for(int j=-1;j<=1;j++)Shoot(b,delta-hero.up*.53f,j*12);break;
                case 12:hero.stable=Mathf.Max(1,hero.stable-6);b.hp=Mathf.Min(b.limit,b.hp+5);break;
                case 13:hero.rb.AddForce(dir*12,ForceMode.VelocityChange);hero.drift=.32f;break;
                case 14:Shoot(b,delta,0);Shoot(b,delta,25);Shoot(b,delta,-25);break;
                case 15:hero.drift=.32f;hero.rb.linearVelocity*=.38f;Shoot(b,delta,0);break;
            }
            if(delta.sqrMagnitude<10)Damage(hero,9,b.pos,attack==12?Harm.Time:attack==1||attack==9?Harm.Crush:Harm.Cut);
            return attack;
        }
        void Catalogue(float x,float y){
            guideScroll=GUI.BeginScrollView(new Rect(x,y+94,1014,518),guideScroll,new Rect(0,0,970,guide.species.Length*88));
            for(int i=0;i<guide.species.Length;i++){
                var insect=guide.species[i];float row=i*88;
                Text(6,row,310,36,insect.name,21,Gold,true);
                Text(325,row,630,36,insect.attacks,18,Mint,true);
                Text(6,row+34,945,43,insect.lore,17);
                Fill(0,row+83,960,1,Blue);
            }
            GUI.EndScrollView();
        }
    }
}
