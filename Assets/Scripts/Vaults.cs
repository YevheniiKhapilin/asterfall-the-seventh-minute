using Liminal.Depths;
using System;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Ruin
    {
        public string id,name,relic,warden,inscription;
        public string[] marks;
    }
    [Serializable] public class Ruins { public Ruin[] sites; }
    public partial class Game
    {
        Ruins ruins;
        readonly VaultPlan[] plans=new VaultPlan[16];
        readonly Transform[,] bars=new Transform[16,3];
        const float altitude=58;
        static readonly V[] switchback={
            new V(-31,0,-12),new V(-31,9,16),new V(-47,14,16),new V(-47,26,-20),
            new V(-31,31,-20),new V(-31,43,16),new V(-15,48,16),new V(-15,58,-19),
            new V(0,58,-19)
        };
        void Stair(int id){
            for(int i=0;i<switchback.Length-1;i++){
                V a=switchback[i],b=switchback[i+1];
                var walk=Box((a+b)*.5f-U*.26f,new V(4,.48f,(b-a).magnitude+.18f),Bark,true);
                walk.localRotation=Quaternion.LookRotation(b-a);
                Box(a-U*.29f,new V(4.5f,.5f,4.5f),Rock,true);
                V outer=a+R*(a.x< -33?-2:2);
                Stroke(stage,outer,outer+U*2,.18f,Bark);
                Gem(stage,outer+U*2,.32f,Gold);
                if(i%2==1)Carve(stage,a-U*3,new V(5,6,5),Rock,4);
            }
            Mark("stairs",id,switchback[0]+F,"Walk up to "+ruins.sites[id].name,Gold);
        }
        bool Aloft=>district&&me!=null&&me.pos.y>altitude-12;
        V FloorAt(int id,Room room){
            var plan=plans[id];
            return new V(plan.x[(int)room]*19,altitude,plan.z[(int)room]*19);
        }
        void RaiseVault(int id){
            var taleOf=ruins.sites[id];
            var plan=plans[id]=new VaultPlan(game.seed,id,taleOf.marks);
            Stair(id);
            int k=0;
            foreach(var e in plan.edges){
                V a=FloorAt(id,e.a),b=FloorAt(id,e.b);
                Bridge(a,b);
                if(e.keys==0)continue;
                var gate=Group("Balance lock",(a+b)*.5f);
                gate.localRotation=Quaternion.LookRotation(b-a);
                Shape(gate,U*2.7f,new V(4.5f,5.4f,.55f),Thatch,PrimitiveType.Cube,true);
                for(int s=-1;s<=1;s++){
                    Shape(gate,U*2.7f+R*s*1.35f,new V(.13f,5.3f,.6f),Gold);
                    Gem(gate,U*2.7f+R*s*1.35f-F*.33f,.54f,Mint);
                }
                bars[id,k++]=gate;
            }
            for(int j=0;j<7;j++){
                V a=FloorAt(id,(Room)j);
                float size=j==4?16:13;
                Box(a-U*.52f,new V(size,1,size),Rock,true);
                Carve(stage,a-U*3.76f,new V(size+1,7,size+1),Bark,4);
                Box(a-U*.06f,new V(size-.52f,.1f,size-.52f),id%2==0?Bark:Thatch);
                foreach(int i in new[]{-1,1})foreach(int z in new[]{-1,1}){
                    var q=a+(R*i+F*z)*(size*.5f-1);
                    Tower(q,4+(id+j)%5,true);
                    if(i==z)Decorate(q+U*3,i);
                }
                if(j==4||j==1)Compass(a,4);
                if(j==4){
                    var shrine=Group("House of the scales",a);
                    string enamel=book.tales[id].color;
                    for(int i=0;i<8;i++){
                        V direction=Quaternion.AngleAxis(45*i+22.5f,U)*R;
                        V foot=direction*7;
                        Stroke(shrine,foot,foot+U*4.2f,.21f,Gold);
                        if(id%4==0)Hoop(shrine,foot+U*4,.87f,enamel,12);
                        else if(id%4==1)Carve(shrine,foot+U*4,new V(1,2.1f,1),Bone,2);
                        else if(id%4==2)Stroke(shrine,foot+U*4,foot*.65f+U*6,.42f,enamel,2);
                        else Shape(shrine,foot+U*3.85f,new V(.94f,2.2f,.09f),enamel).Rotate(0,i*45,6);
                        Gem(shrine,foot+U*4.26f,.48f,enamel);
                    }
                }
                if(j==2||j==3){
                    V q=a+R*plan.x[j]*4;
                    Box(q+U*2.5f,new V(.55f,5,7),Rock,true);
                    Hoop(stage,a+U*2.4f,2.4f,hue);
                }
            }

            Mark("trace",0,FloorAt(id,Room.Witness),"Witness tablet",Mint);
            Mark("trace",1,FloorAt(id,Room.Ledger),"Cargo ledger",Mint);
            for(int i=0;i<3;i++)Mark("dial",i,FloorAt(id,Room.Scales)+R*(i-1)*4,taleOf.marks[i],Light);
            Mark("balance",id,FloorAt(id,Room.Scales)+F*4,"Weigh the cargo",Gold);
            Mark("cache",id,FloorAt(id,Room.Cache),"Smuggler's cache",Gold);
            Mark("relic",id,FloorAt(id,Room.Reliquary),taleOf.relic,Mint);
            VaultDoors();
        }
        void VaultDoors(){
            for(int i=0;i<16;i++){
                if(!bars[i,0])continue;
                var c=game.chapters[i];
                bars[i,0].gameObject.SetActive(c.evidence!=3);
                bars[i,1].gameObject.SetActive(!c.balanced);
                bars[i,2].gameObject.SetActive(!c.warden);
            }
        }
        void Warden(int id){
            if(guest||!quest.balanced||quest.warden)return;
            foreach(var b in bodies.Values)if(b.home==id&&b.guard&&b.live)return;
            var sentinel=Spawn(2,Centre(id)+FloorAt(id,Room.Warden)+U*3);
            sentinel.guard=true;sentinel.mode=(id+2)%4;
            Hoop(sentinel.art,O,1.8f,Red);
        }
        void VaultAct(Body b,string verb,int index){
            int id=region;
            var plan=plans[id];var lore=ruins.sites[id];var c=quest;
            switch(verb){
                case "stairs":Flash(lore.inscription);return;
                case "trace":
                    c.evidence|=1<<index;
                    Flash(index==0?plan.left:plan.right);break;
                case "dial":
                    if(!c.balanced)c.dials=VaultPlan.Turn(c.dials,index);
                    Flash(lore.marks[index]+"   /   "+VaultPlan.Dial(c.dials,index));break;
                case "balance":
                    if(c.evidence!=3){Flash("Find both inscriptions in the side rooms.");return;}
                    if(!plan.Accepts(c.dials)){Flash("The ships do not balance. Check their weights.");Tone(110);return;}
                    c.balanced=true;Warden(id);Flash("The gate yields to "+lore.warden);break;
                case "cache":
                    if(c.evidence!=3||c.cache)return;
                    c.cache=true;game.Note("Smuggler's cache • "+lore.name);break;
                case "relic":
                    if(!c.warden||c.relic)return;
                    c.relic=true;game.Note(lore.relic+" • "+lore.inscription);
                    Flash(lore.relic+"    •    Level "+Traveller.required[id]+"    •    B   Relics");break;
                default:return;
            }
            foreach(var p in game.players)game.Reward(p,id);
            Tone(460);VaultDoors();Refresh();Save();
        }
        void Evidence(){
            var plan=plans[region];if(plan==null)return;
            var c=quest;
            if(c.balanced){VaultWarning();return;}
            Fill(cx-365,80,730,76,Deep,.9f);
            Text(cx-357,81,714,35,(c.evidence%2==1?plan.left:"Seek the witness tablet")+"     /     "+(c.evidence>=2?plan.right:"Seek the cargo ledger"),16,Mint,true,true);
            Text(cx-357,116,714,34,"Use 1, 2 and 3 once each.     "+plan.marks[0]+" "+VaultPlan.Dial(c.dials,0)+"     "+plan.marks[1]+" "+VaultPlan.Dial(c.dials,1)+"     "+plan.marks[2]+" "+VaultPlan.Dial(c.dials,2),16,Gold,true,true);
        }
    }
}
