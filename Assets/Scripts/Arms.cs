using UnityEngine;
using System.Linq;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        static readonly float[] recovery={.38f,.46f,.72f,.56f,.54f,.5f,.64f,.74f,.79f,.81f,.94f,1.19f,.89f,.7f,.52f};
        static readonly float[] contact={.11f,.17f,.26f,.16f,.19f,.17f,.26f,.22f,.2f,.32f,.33f,.21f,.31f,.29f,0};
        void BeginStroke(Body b,int style,V axis,float power){
            b.swing=style;b.swingDir=axis;b.swingPower=power;
            b.attack=b.wait=recovery[style];b.pendingHit=style<Rifle;
        }
        void Contact(Body b){
            if(!b.pendingHit||b.attack>recovery[b.swing]-contact[b.swing])return;
            b.pendingHit=false;
            if(!b.live||b.hp<=0||Stats(b).weapon!=b.swing)return;
            if(b.swing>=6){if(Pay(b,b.swing))Launch(b,b.swing,b.swingDir,b.swingPower);return;}
            Strike(b,bodies.Values.ToArray(),b.swingDir,b.swingPower,b.swing);
        }
        // Keep the times used for damage and animation on the same simulation clock.
        static V Arc(int style,float remaining,out float twist,out float extension){
            twist=extension=0;
            if(remaining<=0)return O;
            float age=recovery[style]-remaining;
            float lead=contact[style];
            float wind=lead>0?Mathf.Sin(Mathf.PI*Mathf.Clamp01(age/lead)):0;
            float thrust=lead>0?Mathf.SmoothStep(0,1,(age/lead-.48f)*1.93f):1;
            float follow=Mathf.SmoothStep(0,1,(age-lead)/.13f);
            float fade=Mathf.SmoothStep(0,1,remaining/(recovery[style]-lead)*1.35f);
            float reach=thrust*fade,cut=wind-reach*(.25f+follow);
            switch(style){
                case 0:twist=24*cut;return new V(-41*reach,53*cut,22*cut);
                case 1:twist=-18*reach;extension=.22f*(reach-follow*fade*1.6f);return new V(-24*reach,-31*cut,34*wind);
                case 2:twist=28*cut;return new V(-116*wind+32*follow*fade,29*cut,15*reach);
                case 3:twist=-32*reach;extension=.41f*reach-.23f*wind;return new V(-12*reach,7*wind,7*reach);
                case 4:twist=66*cut;return new V(-13*reach,83*cut,46*reach);
                case 5:twist=13*cut;return new V(-72*wind-26*reach,15*reach,-35*cut);
                case 6:case 9:case 13:twist=29*wind-18*reach;extension=.25f*reach;return new V(-56*reach-31*wind,-21*wind,17*reach);
                case 7:case 10:case 12:twist=-18*reach;return new V(-44*reach-72*wind,24*wind,17*reach);
                case 8:twist=52*cut;return new V(-48*reach,64*cut,27*reach);
                case 11:twist=9*wind;extension=-.31f*follow*fade;return new V(-51*reach+25*wind,7*cut,19*reach);
                default:twist=-19*fade;extension=-.16f*fade;return new V(-36*fade,13*fade,9*fade);
            }
        }
        partial class Rig
        {
            Game world;
            Transform haft;
            int equipped=-1;
            void Equip(int style){
                if(style==equipped)return;
                equipped=style;
                if(haft){haft.gameObject.SetActive(false);Object.Destroy(haft.gameObject);}
                haft=world.Group("Grip",-U*.61f,limbs[2]);
                world.WeaponArt(haft,style);
            }
        }
        void WeaponArt(Transform h,int style){
            float len=style==3?1.95f:style==0?.58f:style==Rifle?.86f:1.13f;
            void Line(V a,V b,float w,string col,int model=6)=>Stroke(h,a,b,w,col,model);
            if(Bow(style)){
                string trim=style==6?Bone:style==9?Gold:Mint;
                V centre=F*.21f;
                Line(-U*.19f+centre,U*.19f+centre,.14f,Gold);
                foreach(int s in new[]{-1,1}){
                    V bend=centre+U*s*.55f+F*.16f;
                    V tipBow=centre+U*s*.98f-F*.22f;
                    Line(centre,bend,.111f,Bark);Line(bend,tipBow,.083f,trim);
                    Line(tipBow,-F*.17f,.024f,Bone);
                    Gem(h,bend,.109f,trim);
                    if(style!=6)Line(bend,bend+F*.24f+U*s*.19f,.116f,trim,2);
                }
                Line(-F*.23f,F*.75f,.043f,Light);Line(F*.64f,F*.91f,.14f,trim,2);return;
            }
            if(Tome(style)){
                string dye=style==7?"527C77":style==10?"844975":"97403B";
                var binding=Group("Folio",F*.27f+U*.16f,h);
                binding.localRotation=Quaternion.Euler(-28,0,0);
                foreach(int s in new[]{-1,1}){
                    var leaf=Group("Leaves",O,binding);leaf.localRotation=Quaternion.Euler(0,0,s*21);
                    V centre=R*s*.17f;
                    Shape(leaf,centre,new V(.36f,.092f,.48f),dye);
                    Shape(leaf,centre+U*.06f,new V(.32f,.061f,.44f),Bone);
                    for(int i=0;i<5;i++)Shape(leaf,centre+U*.096f+F*(i-2)*.063f,new V(.21f,.008f,.018f),Soot);
                    Gem(leaf,centre+U*.29f,.119f,style==10?Gold:Mint);
                }
                return;
            }
            if(style==8){Hoop(h,F*.31f,.43f,Gold,16);Hoop(h,F*.31f,.34f,Mint,12);return;}
            if(style==11){
                Line(-F*.28f,F*1.03f,.42f,Soot);
                for(int i=0;i<4;i++)Line(F*i*.28f,F*(i*.28f+.087f),.49f,Gold);
                return;
            }
            Line(-F*.28f,F*len,.09f,Bark);
            for(int j=-2;j<3;j++)Line(F*(j*.09f-.035f),F*(j*.09f+.035f),.117f,j%2==0?Gold:Soot);
            V tip=F*len;
            Gem(h,-F*.28f,.135f,Mint);
            switch(style){
                case 0:
                    Line(F*.2f-U*.24f,F*.2f+U*.19f,.09f,Gold);
                    Line(F*.23f,F*1.06f+U*.13f,.215f,Bone,2);
                    Line(F*.26f-U*.074f,F*1.06f+U*.13f,.063f,Mint,2);break;
                case 1:
                    for(int i=0;i<8;i++){
                        V Hook(int j)=>tip+U*.26f+Quaternion.AngleAxis(j*29,R)*(-U*.26f);
                        Line(Hook(i),Hook(i+1),.115f-i*.009f,i==0?Gold:Bone);
                    }
                    Line(tip,tip+F*.38f,.13f,Gold,2);break;
                case 2:
                    Shape(h,tip,new V(.45f,.79f,.43f),Soot);
                    for(int i=-1;i<=1;i++){
                        Shape(h,tip+U*i*.31f,new V(.5f,.11f,.48f),i==0?Gold:Bone);
                        Gem(h,tip+R*.25f+U*i*.17f,.11f,Mint);
                    }break;
                case 3:
                    Line(tip-F*.19f,tip+F*.61f,.23f,Bone,2);
                    for(int i=-1;i<=1;i+=2){
                        Line(tip-F*.24f,tip+U*.18f*i,.075f,Gold);
                        Line(tip+U*.18f*i,tip+F*.34f,.048f,Mint);
                    }break;
                case 4:
                    for(int j=0;j<12;j++){
                        V Horn(int i)=>tip+U*.35f+Quaternion.AngleAxis((i-2)*18,R)*(-U*.49f);
                        Line(Horn(j),Horn(j+1),.17f-j*.012f,j<3?Gold:Mint);
                        Line(Horn(j)-U*.052f,Horn(j+1)-U*.052f,.05f,Bone);
                    }break;
                case 5:
                    var dial=Group("Escapement",tip,h);
                    dial.localRotation=Quaternion.AngleAxis(90,U);
                    Hoop(dial,O,.39f,Gold,16);
                    for(int i=0;i<6;i++)Gem(dial,Quaternion.AngleAxis(i*60,F)*U*.38f,.076f,Bone);
                    Stroke(dial,-U*.14f,U*.31f,.063f,Mint);
                    Stroke(dial,O,R*.2f,.073f,Bone);Gem(dial,O,.166f,Mint);break;
                case Rifle:
                    Shape(h,-F*.12f,new V(.2f,.25f,.76f),Bark);
                    Line(U*.12f-F*.22f,U*.12f+F*1.1f,.14f,Soot);
                    for(int j=0;j<3;j++)Line(U*.12f+F*(.8f+.1f*j),U*.12f+F*(.86f+.1f*j),.18f,Gold);
                    Gem(h,U*.22f+F*.88f,.074f,Red);break;
            }
        }
    }
}
