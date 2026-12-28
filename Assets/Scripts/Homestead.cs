using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        static readonly string[] lots={"West","East"};
        static V Plot(int side)=>new V(side==1?-17:17,0,-28);
        readonly Transform[] cottages=new Transform[16];
        readonly int[] builtPhase=new int[16];
        static V AtHome(Chapter c)=>Plot(c.lot)+R*1.52f+F*(c.seat<3?3.72f:1.04f);
        void SurveyPosts(int id){
            cottages[id]=null;builtPhase[id]=0;
            for(int side=1;side<=2;side++){
                var m=Mark("plot",side,Plot(side)-R*3.4f+F*3.6f,lots[side-1]+" plot",Gold);
                var sign=m.model.transform;
                Stroke(sign,U*.9f,U*2.6f,.13f,Bark);
                Shape(sign,U*2.28f,new V(1.38f,.46f,.14f),Bark).Rotate(0,0,6);
                Shape(sign,U*2.31f+F*.08f,new V(.94f,.066f,.03f),Bone).Rotate(0,0,6);
            }
            SyncHome(id);
        }
        string BuildingLabel(int id,int side){
            var c=game.chapters[id];
            if(c.house==0)return lots[side-1]+" plot • 3 timber";
            if(c.house==1)return "Roof & walls • 6 timber";
            if(c.dead)return "Leave a lantern";
            if(c.house==2)return "Invite "+book.tales[id].npc;
            return "Rest by the stove";
        }
        bool ClearPlot(int id,int side,bool porch){
            V centre=Centre(id)+Plot(side);
            V pad=centre+R*1.52f+F*3.72f;
            foreach(var a in bodies.Values){
                if(!a.live)continue;
                V q=a.pos-centre;
                if(porch){
                    if((a.pos-pad-U).sqrMagnitude<2.25f||(a.pos-pad+F*2.68f-U).sqrMagnitude<2.25f)return false;
                }else if(Mathf.Abs(q.x)<3.35f&&Mathf.Abs(q.z)<3.22f&&q.y>-.6f&&q.y<7)return false;
            }
            return true;
        }
        void RaiseHome(Body b,int id,int side){
            if(!game.CanEnter(id)||side<1||side>2)return;
            var c=game.chapters[id];var bag=Stats(b);
            if(c.house!=0&&side!=c.lot)return;
            string line;
            if(c.house<2){
                int price=c.house==0?3:6;
                if(bag.wood<price){Flash("Gather "+price+" timber outside town with B");return;}
                if(!ClearPlot(id,side,false)){Flash("Clear the building site first");return;}
                bag.Discover();bag.wood-=price;c.lot=side;c.house++;
                line=c.house==1?"The frame is up. Six more timber will close the roof.":"A bed, a stove and a spare key. Invite the local witness here.";
            }else if(c.dead){
                if(c.lit)return;
                c.lit=true;line="The window will stay lit for "+book.tales[id].npc+".";
            }else if(c.house==2){
                if(!c.spoken){Flash("Introduce yourself to "+book.tales[id].npc+" first");return;}
                if(!ClearPlot(id,side,true)){Flash("Make room at the door");return;}
                c.house=3;c.seat=daylight<.32f?3:0;
                line=book.tales[id].npc+(c.resolution==2?" took the key without looking at you.":" hung a second cup beside the stove.");
            }else{
                bag.heat=100;bag.stamina=100;Flash("The stove is warm");Save();return;
            }
            game.Note(book.tales[id].place+" • "+line);
            Refresh();Flash(line);Spark(Centre(id)+Plot(side)+U*3,Gold,12);Tone(460);Save();
        }
        void SyncHome(int id){
            if(!sites[id])return;
            var c=game.chapters[id];
            var m=witnesses[id];
            if(m!=null){
                V dest=c.house==3?AtHome(c):seats[c.seat];
                m.model.transform.localPosition=dest;m.pos=m.model.transform.position;
            }
            if(c.house==0)return;
            int phase=c.house+(c.lit?4:0);
            if(builtPhase[id]==phase)return;
            builtPhase[id]=phase;
            if(cottages[id]){
                cottages[id].gameObject.SetActive(false);Destroy(cottages[id].gameObject);
            }
            var home=cottages[id]=Group("Lamplighter cottage",Plot(c.lot),sites[id]);
            void Plank(V at,V size,string dye,bool solid=false)=>Shape(home,at,size,dye,PrimitiveType.Cube,solid);
            Plank(-U*.13f,new V(5.65f,.3f,4.95f),Rock,true);
            for(int j=0;j<10;j++)Plank(R*(j-4.5f)*.54f+U*.025f,new V(.525f,.04f,4.72f),j%3==0?"755444":"946951");
            foreach(int s in new[]{-1,1}){
                foreach(int f in new[]{-1,1})Plank(R*s*2.6f+F*f*2.28f+U*1.66f,new V(.26f,3.4f,.26f),Bark,true);
                Stroke(home,R*s*2.8f+U*3.18f+F*2.3f,U*5.36f+F*2.3f,.24f,Bark);
                Plank(R*s*2.6f+U*3.14f,new V(.25f,.31f,4.87f),Bark);
            }
            if(c.house==1)return;
            string tint=book.tales[id].color;
            Plank(U*1.58f-F*2.31f,new V(5.2f,3.2f,.17f),"B59467",true);
            foreach(int s in new[]{-1,1}){
                Plank(R*s*2.62f+U*1.57f,new V(.18f,3.16f,4.61f),"B59467",true);
                Plank(R*s*1.88f+U*1.55f+F*2.32f,new V(1.52f,3.1f,.16f),Bark,true);
                var window=R*s*1.89f+U*1.8f+F*2.43f;
                Shape(home,window,new V(1.07f,1.34f,.09f),c.lit||c.house==3&&!c.dead?Gold:Bone,PrimitiveType.Cube,false,true);
                Plank(window+F*.07f,new V(.085f,1.4f,.1f),Soot);
                Plank(window+F*.08f,new V(1.16f,.1f,.1f),Soot);
                V ridge=U*5.36f,eave=R*s*3.29f+U*2.93f;
                for(int j=0;j<8;j++){
                    var row=Shape(home,V.Lerp(eave,ridge,(j+.51f)/8),new V(.22f,.62f,5.97f-.055f*j),j%3==0?Thatch:Soot,PrimitiveType.Cube,true);
                    row.localRotation=Quaternion.FromToRotation(U,(ridge-eave).normalized);
                }
            }
            for(int j=0;j<7;j++)Plank(U*(3.28f+j*.31f)+F*2.32f,new V(5.4f-.75f*j,.32f,.2f),j%2==0?Bark:Thatch);
            Plank(U*3.04f+F*2.33f,new V(5.44f,.24f,.27f),tint,true);
            Plank(U*3.2f-R*1.72f-F*1.35f,new V(.79f,5.7f,.73f),Rock,true);
            Plank(U*6.08f-R*1.72f-F*1.35f,new V(1,.27f,.92f),Soot);
            Plank(U*.52f-R*1.72f-F*1.15f,new V(1.12f,1.16f,1.04f),Soot,true);
            Gem(home,U*.55f-R*1.7f-F*.6f,.45f,Gold);
            Plank(U*.29f+R*1.1f-F*1.58f,new V(2.22f,.59f,1.02f),Bark,true);
            Plank(U*.63f+R*1.1f-F*1.58f,new V(2.14f,.18f,.95f),tint);
            Plank(U*.81f+R*1.85f-F*1.58f,new V(.47f,.22f,.81f),Bone);
            Hoop(home,U*4.01f+F*2.51f,.54f,Gold,12);
            Gem(home,U*4.01f+F*2.54f,.43f,c.lit?Gold:tint);
            foreach(int side in new[]{-1,1}){
                V ledge=R*side*1.89f+F*2.52f+U*1.07f;
                Plank(ledge,new V(1.37f,.12f,.29f),tint);
                for(int s=-1;s<=1;s+=2){
                    Plank(ledge+U*.72f+R*s*.65f,new V(.19f,1.42f,.13f),tint);
                    Plank(ledge+U*.36f+R*s*.65f+F*.07f,new V(.24f,.086f,.043f),Gold);
                }
                V hook=R*side*2.78f+F*2.53f+U*3.13f;
                Stroke(home,hook,hook-U*.59f,.041f,Gold);
                Gem(home,hook-U*.65f,.26f,c.house==3&&!c.dead?Gold:tint);
                for(int j=0;j<=id%4;j++)
                    Stroke(home,hook-U*(.91f+.1f*j),hook-U*(.99f+.1f*j),.063f,j%2==0?Gold:tint);
            }
        }
    }
}
