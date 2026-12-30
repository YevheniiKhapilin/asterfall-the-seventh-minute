using UnityEngine;
using System;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        int context=99;
        bool Court=>region==-2||region==-4;
        int Encounter=>game.age<0&&game.battle?-2:game.mission>=0?-4:99;
        int Shore=>game.age<0?-1:-3;
        int CountSites=>game.age<0?8:16;
        int progress=>district?Stats(me).Count(quest.tuned):0;
        readonly Transform[] spans=new Transform[16],sites=new Transform[16];
        readonly bool[] residents=new bool[16];
        float[] echoes=new float[16];
        float survey;
        int waypoint=0;
        int Area(V p){
            if(Encounter!=99&&p.y>6&&(p-Dais-F*9).sqrMagnitude<29*29)return Encounter;
            for(int i=0;i<CountSites;i++){
                V a=Centre(i)-p;
                if(a.x*a.x+a.z*a.z<62*62)return i;
            }
            return Shore;
        }
        void ClearReach(){
            ClearGround();unplaced.Clear();
            Array.Clear(townsfolk,0,16);Array.Clear(witnesses,0,16);
            Array.Clear(bars,0,bars.Length);Array.Clear(plans,0,16);
            Array.Clear(stormWays,0,16);Array.Clear(chimes,0,16);Array.Clear(fadeAt,0,16);
            Array.Clear(spans,0,16);Array.Clear(sites,0,16);
            Array.Clear(residents,0,16);Array.Clear(echoes,0,16);
            survey=0;context=99;
        }
        void Track(){
            if(me==null)return;
            int at=Area(me.pos);
            if(at!=game.location){
                game.location=at;
                hue=city?age.color:district?tale.color:Mint;
                Flash(Place);
                if(panel=="talk"||panel=="read"||panel=="kill"||panel=="sell")panel="";
            }
            StreamGround();
            for(int i=0;i<CountSites;i++)if(spans[i]&&spans[i].gameObject.activeSelf!=(clock<echoes[i]))
                spans[i].gameObject.SetActive(clock<echoes[i]);
            if(clock>=survey){survey=clock+.24f;Survey();if(!guest)HouseholdHours();}
        }
        void Survey(){
            for(int i=0;i<CountSites;i++){
                float d=float.MaxValue;
                foreach(var b in party.Values)d=Mathf.Min(d,V.ProjectOnPlane(b.pos-Centre(i),U).sqrMagnitude);
                if(d<112*112&&!sites[i])BuildSite(i);
                if(sites[i]&&sites[i].gameObject.activeSelf!=(d<134*134))sites[i].gameObject.SetActive(d<134*134);
                if(guest)continue;
                if(d<62*62&&!residents[i]){
                    context=i;Populate();Warden(i);context=99;residents[i]=true;
                }
                if(d>90*90&&residents[i]){
                    foreach(var b in new List<Body>(bodies.Values)){
                        if(b.human||b.home!=i)continue;
                        bodies.Remove(b.id);Destroy(b.rb.gameObject);
                    }
                    for(int j=unplaced.Count-1;j>=0;j--)if(unplaced[j].district==i)unplaced.RemoveAt(j);
                    residents[i]=false;
                }
            }
        }
        // Seven seed lanterns grow against the fall. The old north road stays clear.
        const string AshNote="Lantern Ash  /  Wickhares feed on red caps inland. Follow herons to blue bulbs on the shore. Pack both with fruit and timber under a roof beside a fire.";
        void LanternAsh(){
            var tree=Group("Lantern Ash",R*5+F*13);
            points.Add(new Point{area=Shore,pos=tree.position,label="Read the forager’s sign",model=tree.gameObject,action="ash",index=-1});
            var hull=tree.gameObject.AddComponent<CapsuleCollider>();
            hull.center=U*2.35f;hull.radius=.84f;hull.height=5;
            V elbow=U*3.4f+R*.37f,heart=U*6.2f-R*1.14f+F*.38f;
            Stroke(tree,-U*.85f,elbow+U*.9f,2.1f,Bark,2);
            Stroke(tree,elbow-U,heart+U*.7f,1.52f,Soot,2);
            Stroke(tree,elbow-F*.41f,heart-F*.27f,.21f,Gold,2);
            for(int j=0;j<7;j++){
                V dir=Quaternion.AngleAxis(j*137,U)*R;
                Stroke(tree,U*1.21f,dir*1.85f-U*.1f,.65f,Bark,2);
                V knuckle=heart+dir*(2.85f-.19f*j)+U*(j*.78f-1.6f);
                V tip=knuckle+dir*1.54f+U*(1.46f+.34f*(j%3));
                Stroke(tree,j<3?elbow:heart,knuckle,.66f-j*.032f,Bark,2);
                Stroke(tree,knuckle,tip,.32f,Soot,2);
                Stroke(tree,knuckle,knuckle-dir*.8f+U*1.68f,.18f,Bark,2);
                V lamp=knuckle-U*(.76f+.26f*(j%3));
                Stroke(tree,knuckle,lamp,.054f,Gold);
                Gem(tree,lamp,.44f,Gold);
                for(int k=0;k<3;k++){
                    V crown=tip+dir*(k-1)*.84f+U*k*.42f;
                    Carve(tree,crown,new V(3.55f-k*.42f,2.18f,2.72f),
                        k==0?"74372B":k==1?"BD582F":"DC8F32",7).Rotate(9,43*j,16*k-14);
                }
            }
            Shape(tree,U*1.45f-F*.86f,new V(1.62f,.62f,.12f),Bark);
            Stroke(tree,U*1.48f-F*.94f-R*.6f,U*1.48f-F*.94f+R*.6f,.06f,Gold);
            foreach(int s in new[]{-1,1})Gem(tree,U*1.48f-F*.97f+R*.48f*s,.25f,s<0?Red:"81CFCB");
        }
        void OpenReach(){
            RenderSettings.fogDensity=.0125f;
            Water();
            var old=hue;
            context=Shore;
            Compass(O,5);Garden(stage,-1);
            Mark("forge",0,R*-5+F*2,"Temper gear",Gold);
            if(game.age>=0)NewSky();
            V start=-F*12,stop=Dais+F*26+U*.04f;
            var road=Box((start+stop)*.5f-U*.27f,new V(6,.5f,(stop-start).magnitude+.5f),Bark,true);
            road.localRotation=Quaternion.LookRotation(stop-start);
            for(int j=0;j<=10;j++){
                var foot=V.Lerp(start,stop,j/10f);
                for(int sign=-1;sign<=1;sign+=2){
                    V post=foot+R*sign*2.88f;
                    Stroke(stage,post-U*4,post+U*1.1f,.27f,Bark);
                    Gem(stage,post+U*1.32f,.33f,Gold);
                }
            }
            var sceneRoot=stage;
            stage=Group("Southern court",Dais,sceneRoot);
            if(Encounter!=99)context=Encounter;
            Arena();
            if(Encounter==99){
                if(game.age<0)Mark("gate",-2,F*20,"Challenge the guardian",Gold);
                else for(int j=0;j<2;j++)Mark("choice",j,new V(j*8-4,0,20),age.fates[j].name,age.color);
            }
            stage=sceneRoot;context=Shore;
            House(new V(-10,0,7),25,1.15f);
            Tree(new V(8,0,6),1.2f);Tree(new V(-9,0,-5),.9f);
            Tower(new V(-5,0,13),12,true);
            Shape(stage,new V(-5,6,11.67f),new V(1.7f,5,.13f),Red);
            LanternAsh();
            for(int i=0;i<CountSites;i++){
                hue=book.tales[i].color;
                Tower(Centre(i)+F*12+R*(i%2==0?5:-5),18+i%4*3,true);
                var a=Centre(i)+R*23;
                var field=new Gravity.Volume{centre=a+U*6,radius=6,Priority=3,vector=U*-7};
                switch(i%4){
                    case 1:field.shape=Gravity.Geometry.Still;break;
                    case 2:field.shape=Gravity.Geometry.Planet;field.strength=8;break;
                    case 3:field.shape=Gravity.Geometry.Cylinder;field.strength=10;break;
                }
                fields.fields.Add(field);
            }
            context=99;hue=old;
            if(district)BuildSite(region);
        }
        V Node(int i){
            float a=region*.83f+i*2.0943951f;
            return (R*Mathf.Cos(a)+F*Mathf.Sin(a))*(18+region%5);
        }
        V Den=>new V(-26,0,21);
        void BuildSite(int id){
            if(sites[id])return;
            var world=stage;string old=hue;context=id;
            stage=sites[id]=Group(book.tales[id].place,Centre(id),world);
            random=new System.Random(game.seed+id*173);
            hue=tale.color;
            var home=seats[quest.seat];
            House(new V(8,0,8),-25,1.1f);
            Tree(new V(-9,0,6),1.15f);Tree(new V(12,0,-8),.8f);
            Compass(O,4);Garden(stage,id);
            Mark("talk",id,home,tale.npc,hue);
            Mark("read",id,R*4+F*3,"Archive",Light);
            for(int j=0;j<3;j++){
                V p=Node(j);
                Decorate(p+p.normalized*4,j-1);
                Mark("rune",j,p,new[]{"I","II","III"}[j],new[]{Gold,Mint,Red}[j]);
                Tower(p+V.Cross(U,p.normalized)*4,5+j*2,true);
            }
            V end=F*31;
            Mark("anchor",id,end,"Recover "+tale.record,hue);
            for(int sign=-1;sign<=1;sign+=2){
                V wall=end+R*sign*6;
                Box(wall+U*2,new V(3,4,.65f),Rock,true);
                if((id%2==0?-1:1)==sign){
                    Box(wall+U*2.8f-F*.38f,new V(1.1f,2.5f,.14f),"ED823B");
                    Mark("open",id,wall+F*2,"Hidden coffer",Gold);
                }
            }
            Hoop(stage,Den+U*5,5,Red);
            V start=R*23,top=start+F*17+U*6;
            var span=spans[id]=Box((start+top)*.5f-U*.18f,new V(3,.38f,(top-start).magnitude+.4f),Mint,true);
            span.localRotation=Quaternion.LookRotation(top-start);span.gameObject.SetActive(false);
            Island(top,8,7,false);
            Mark("forge",id,top,"Sky forge",Gold);
            for(int j=0;j<3;j++)Hoop(stage,start+U*(2+j*3),2+j*.25f,Mint);
            if(id>=8)Inheritance(id);
            RaiseVault(id);SurveyPosts(id);Belfry(id);
            stage=world;context=99;hue=old;
            foreach(var m in points)if(m.area==id)m.model.SetActive(m.Active(this));
        }
        int Legacy(int id){
            var c=game.firstAct[id-8];
            return c.dead?3:c.resolution;
        }
        void Inheritance(int id){
            int legacy=Legacy(id);
            for(int j=0;j<7;j++){
                V q=-F*(36-j*4);
                if(legacy==3){
                    V p=q+R*(j%2==0?2:-2);
                    Box(p+U*.52f,new V(3,1,3),Rock,true).Rotate(0,0,j%2==0?11:-11);
                    Carve(stage,p+U*2,new V(1,4,1),Bark,4).Rotate(0,0,-20);
                }else if(legacy==2){
                    int side=j%2==0?1:-1;
                    Box(q+R*side*1.6f+U*1.5f,new V(6,3,.6f),Bark,true);
                    Box(q+R*side*3+U*3,new V(1,4,.1f),Red);
                }else if(legacy==1){
                    Box(q-U*.09f,new V(6,.3f,3.98f),Bark,true);
                    for(int sign=-1;sign<=1;sign+=2){
                        Box(q+R*3*sign+U*1.4f,new V(.25f,3,.25f),Ink,true);
                        Gem(stage,q+R*3*sign+U*3,.52f,Gold);
                    }
                }else Hoop(stage,q+U*2,2.5f,Mint);
            }
        }
    }
}
