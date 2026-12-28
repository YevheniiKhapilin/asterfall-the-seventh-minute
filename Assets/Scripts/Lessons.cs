using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        static readonly string[] schools={"Slipstream","Little moon","Axle","Still hour"};
        static readonly string[] memories={
            "Meral sent sound along a towline. Ada answered before the echo came back. A falling body can follow that same line.",
            "A kiln kept the warmth of its workers long after they died. Give a point their weight and loose stone will fall toward it.",
            "The ration wheel did more than count grain. Each basket fell sideways toward its spindle, even when the mill stood still.",
            "The singers kept one breath between notes for the sailors they lost. Inside that breath even a stone can wait."
        };
        static readonly string[] drills={
            "Stand on the road and aim above the far bank. The stream carries you and nearby bodies along your aim.",
            "Aim beyond a group. A short-lived moon draws bodies inward from all directions.",
            "Place a vertical axis beside a tower. Objects fall sideways toward it, keeping their vertical momentum.",
            "Cast at your feet to remove local gravity. Jump before entering to drift across a gap."
        };
        int lesson;
        void Learn(int place){
            int n=place%4;
            if((game.lessons&(1<<n))!=0)return;
            game.lessons|=1<<n;
            game.Note(book.tales[place].place+" • "+schools[n]+"\n"+memories[n]);
            lesson=n;Tone(690);
        }
        void CycleLesson(){
            for(int j=1;j<=4;j++){
                int k=(lesson+j)%4;
                if((game.lessons&(1<<k))!=0){lesson=k;Flash(schools[k]+"   /   Y to cast");return;}
            }
            Flash("Read a district archive to learn a field");
        }
        void Technique(Body b,int n){
            if(n<0||n>3||(game.lessons&(1<<n))==0){Flash("Study the district archives first");return;}
            int cost=Stats(b).Charge(24);
            if(b.stable<=cost||b.cast>0)return;
            V dir=b.input.aim.normalized;
            if(dir.sqrMagnitude<.9f)return;
            var target=Aim(b,21,out var hit)?hit.point:b.pos+dir*9;
            var field=new Gravity.Volume{centre=target,Priority=35,radius=8,strength=22};
            if(n==0){
                field.shape=Gravity.Geometry.Stream;field.radius=3.5f;
                field.knots=new[]{b.pos-dir,b.pos+dir*9+b.up*2,b.pos+dir*24};
                field.strength=32;b.drift=.85f;b.anchored=false;
            }else if(n==1)field.shape=Gravity.Geometry.Planet;
            else if(n==2){field.shape=Gravity.Geometry.Cylinder;field.axis=b.up;field.strength=30;}
            else field.shape=Gravity.Geometry.Still;
            fields.fields.Add(field);eddies.Add((field,clock+4.5f));
            b.reachTime=.45f;b.cast=3;b.stable-=cost;game.practice|=1<<n;
            var frame=Group(schools[n],n==0?b.pos:target);
            frame.rotation=Quaternion.LookRotation(dir);
            for(int i=0;i<3;i++){
                var ring=Group("Arc",n==0?F*(2+i*7):O,frame);
                ring.localRotation=n==0?Quaternion.identity:n==2?Quaternion.Euler(90,0,0):Quaternion.Euler(60*i,60*i,0);
                if(n==2)ring.localPosition=U*(i-1)*2;
                Hoop(ring,O,n==0?2:3+i*.63f,i==0?Gold:Mint,24);
            }
            fieldArt.Add((field,frame));
            Tone(315+n*90);Spark(target,Mint,12);Save();
        }
        readonly System.Collections.Generic.List<(Gravity.Volume field,Transform art)> fieldArt=new System.Collections.Generic.List<(Gravity.Volume,Transform)>();
        void FieldArt(){
            for(int i=fieldArt.Count-1;i>=0;i--){
                var item=fieldArt[i];
                if(!fields.fields.Contains(item.field)){
                    if(item.art)Destroy(item.art.gameObject);fieldArt.RemoveAt(i);
                }else if(item.art)item.art.Rotate(0,0,Time.deltaTime*23);
            }
        }
        void Archive(float x,float y){
            int i=region%4;
            Text(x,y+94,1000,108,tale.history,22);
            Text(x,y+216,1000,46,schools[i]+"    /    "+((game.practice&(1<<i))!=0?"Practised":"Field lesson"),26,Gold,true);
            Text(x,y+278,990,90,memories[i],20);
            Text(x,y+380,990,86,drills[i],20,Mint);
            Text(x,y+473,994,60,"Y    Cast for "+Stats(me).Charge(24)+" stability       U    Switch technique       R    Release wall gravity",19,Gold,true);
            if(Button(x,y+554,454,"Equip "+schools[i],true)){lesson=i;panel="";}
        }
    }
}
