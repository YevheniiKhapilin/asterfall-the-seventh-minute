using UnityEngine;
using System.Linq;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        int Settlement=>game.mission<0?-1:2*game.age+game.mission;
        static readonly string[] station={"Pier","Ward","Signal","Siege gun","Circuit","Anchor","Machine","Furnace","Echo","Clock"};
        static readonly string[] remedy={
            "Cast Tether at the loom. Carry each line to a pier and bind it with E.",
            "Collect a ward with E. Take its people to the ferry. Repeat for all three wards.",
            "The hospital must hear first, the watch last. Relay the signal between them.",
            "Stand beside each siege gun and cast Crush to break the carriage.",
            "Start the dynamo with E. Join circuits before its pulse fades. Restart it as needed.",
            "Give each ward its own law. Cast the gravity field inscribed at its anchor.",
            "Cast Orbit beside the flywheel. Run the stored spin to a machine within eight seconds.",
            "Vent each furnace with E during its cool interval. Follow the countdown.",
            "Stand by each echo. Cast Lens and reverse time with T while the lens holds.",
            "Reverse the clocks with T, starting with the latest hour and working backwards."
        };
        static readonly int[] anchors={0,2,5};
        static readonly int[] signalOrder={1,0,2},reverseOrder={2,1,0};
        static readonly string[] towers={"Exchange","Hospital","Watch"};
        static readonly string[] hubName={"Cable loom","Ferry","","","Dynamo","","Flywheel"};
        int NextWard(int[] order){
            foreach(int i in order)if((game.seals&(1<<i))==0)return i;
            return -1;
        }
        bool Cooling(int id)=>Mathf.Repeat(clock+id*3,9)<4;
        string Inscription(int id){
            switch(Settlement){
                case 2:return towers[id];
                case 5:return powers[anchors[id]]+" anchor";
                case 7:return Cooling(id)?"Vent now":"Cool in "+Mathf.CeilToInt(9-Mathf.Repeat(clock+id*3,9))+"s";
                case 9:return (id+1)+" o'clock";
                default:return station[Settlement]+" "+(id+1);
            }
        }
        string Guidance(Body b){
            var t=Stats(b);
            bool line=t.cargo>0;
            switch(Settlement){
                case 0:return line?"E at an unbound pier":"6 + Q beside the cable loom";
                case 1:return line?"E at the ferry to land ward "+t.cargo:"E to lead a ward to the ferry";
                case 2:return "E at the "+towers[NextWard(signalOrder)]+" signal";
                case 3:return "4 + Q beside a siege gun";
                case 4:return game.pulseUntil>clock?"E to link circuits • "+Mathf.CeilToInt(game.pulseUntil-clock)+"s":"E at the dynamo to start a pulse";
                case 5:return "Match the field on each anchor with Q";
                case 6:return t.spinUntil>clock?"E to restart a machine • "+Mathf.CeilToInt(t.spinUntil-clock)+"s":"5 + Q at the flywheel";
                case 7:return "E beside a furnace when cool";
                case 8:return "7 + Q then T beside each echo";
                default:return "T beside the "+(NextWard(reverseOrder)+1)+" o'clock dial";
            }
        }
        void Instruments(){
            int route=Settlement;
            if(route<hubName.Length&&hubName[route]!=""){
                var hub=Mark("hub",0,F*10,hubName[route],Gold).model.transform;
                Hoop(hub,U*2,1.8f,Gold);
                Hoop(hub,U*2,1.56f,Mint);
                for(int j=0;j<6;j++)Stroke(hub,U*2,U*2+Quaternion.AngleAxis(j*60,F)*U*1.72f,.09f,Bark);
            }
            for(int i=0;i<3;i++){
                V at=new V(i*11-11,0,i==1?20:9);
                var t=Mark("seal",i,at,Inscription(i),hue).model.transform;
                if(route>=8){
                    Hoop(t,U*2,1.34f,route==9?Gold:Mint);
                    for(int j=0;j<12;j++){
                        V d=Quaternion.AngleAxis(j*30,F)*U;
                        Stroke(t,U*2+d*1.07f,U*2+d*1.32f,.11f,Bone);
                    }
                    Stroke(t,U*2,U*2+Quaternion.AngleAxis(-(i+1)*30,F)*U*.95f,.15f,Gold);
                }else if(route==3){
                    Stroke(t,-F*1.5f+U*2.7f,F+U*1.3f,.93f,Soot);
                    foreach(int s in new[]{-1,1})Carve(t,R*s+U,new V(1.9f,.3f,1.9f),Bark,6).Rotate(0,0,90);
                }else if(route==7||route==6){
                    Carve(t,U*1.3f,new V(2.4f,2.7f,2.4f),Rock,5);
                    Gem(t,U*2.9f,.84f,route==7?Red:Gold);
                }else{
                    foreach(int s in new[]{-1,1}){
                        Stroke(t,R*s,R*s+U*(2.5f+i*.41f),.2f,Bark);
                        Gem(t,R*s+U*(2.5f+i*.41f),.34f,Gold);
                    }
                }
            }
        }
        // Only the host resolves a real, paid cast or a nearby interaction.
        void Ritual(Body b,int input){
            if(Settlement<0||game.ending>=0||Area(b.pos)!=-4)return;
            var m=Nearest(b);
            if(m==null||m.area!=-4)return;
            var t=Stats(b);int id=m.index;int route=Settlement;
            if(m.action=="hub"){
                if(route==0&&input==5)t.cargo=1;
                else if(route==4&&input==-1)game.pulseUntil=clock+12;
                else if(route==6&&input==4)t.spinUntil=clock+8;
                else if(route==1&&input==-1&&t.cargo>0){
                    id=t.cargo-1;
                    if((game.seals&(1<<id))!=0){t.cargo=0;Save();return;}
                    FinishWard(b,id,m);return;
                }else{Flash(Guidance(b));return;}
                Spark(m.pos+U,Gold,15);Tone(550);Save();return;
            }
            if(m.action!="seal")return;
            if(bodies.Values.Any(a=>a.live&&a.foe&&(a.pos-m.pos).sqrMagnitude<64)){Flash("Clear the sentinels first");return;}
            if(route==1&&input==-1&&t.cargo==0){
                t.cargo=id+1;Spark(m.pos+U,Gold,15);Tone(540);Save();return;
            }
            bool valid=route switch {
                0=>input==-1&&t.cargo==1,
                2=>input==-1&&id==NextWard(signalOrder),
                3=>input==3,
                4=>input==-1&&game.pulseUntil>clock,
                5=>input==anchors[id],
                6=>input==-1&&t.spinUntil>clock,
                7=>input==-1&&Cooling(id),
                8=>input==8&&b.mode==6&&b.boost>0,
                9=>input==8&&id==NextWard(reverseOrder),
                _=>false
            };
            if(valid)FinishWard(b,id,m);else Flash(Guidance(b));
        }
        void FinishWard(Body b,int id,Point m){
            int old=game.location;
            game.location=-4;
            bool ok=game.Seal(id);
            game.location=old;
            if(!ok)return;
            foreach(var who in game.players){
                if(Settlement==1&&who.cargo==id+1||who==Stats(b)||game.ending>=0){who.cargo=0;who.spinUntil=0;}
            }
            game.Note(b.owner+" • "+fate.order+" / "+(id+1));
            Spark(m.pos+U,Gold,22);Tone(610);Refresh();Save();
            if(game.ending>=0)panel="ending";
        }
    }
}
