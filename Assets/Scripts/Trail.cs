using System;
using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Formula
    {
        public string id,name,description;
        public int wood,fruit,ore,soil;
    }
    [Serializable] public class Workshop {public Formula[] recipes;}
    public partial class Game
    {
        Workshop recipes;
        readonly List<Transform> camps=new List<Transform>();
        int pinned=-1;
        float sunTime=>Mathf.Repeat(clock/1200f,1);
        float daylight=>Mathf.Clamp01(.54f+.77f*Mathf.Cos((sunTime-.17f)*Mathf.PI*2));
        bool NearCamp(V p,string id,float range,out Structure found){
            found=null;
            foreach(var c in game.structures){
                if(c.id==id&&(new V(c.x,c.y,c.z)-p).sqrMagnitude<range*range){found=c;return true;}
            }
            return false;
        }
        void Climate(Body b,float dt,bool sheltered){
            if(Court)return;
            var t=Stats(b);
            bool fire=NearCamp(b.pos,"fire",6,out _);
            bool hut=NearCamp(b.pos,"shelter",4,out _)||NearCamp(b.pos,"gable",3.1f,out _);
            bool wet=b.pos.y<tide+1;
            float demand=b.input.fast&&b.drive>.5f&&b.grounded?1:0;
            t.stamina=Mathf.Clamp(t.stamina+(demand>0&&!b.tired?-10:14*(t.water<20?.5f:1))*dt,0,100);
            if(t.stamina<=0)b.tired=true;
            if(t.stamina>28)b.tired=false;
            t.food=Mathf.Max(0,t.food-dt*(1+demand*.25f)/24);
            t.water=Mathf.Max(0,t.water-dt*(1+demand*.38f)/16);
            t.heat=Mathf.Clamp(t.heat+dt*(fire||hut||sheltered?4:wet?-1.35f:daylight<.24f||b.pos.y>48?-.22f:.4f),0,100);
            if(t.food<=0||t.water<=0||t.heat<=0){
                b.exposure+=dt;
                if(b.exposure>=4){b.exposure=0;Damage(b,3);}
            }
            if(fire||hut)b.stable=Mathf.Min(100,b.stable+dt*20);
        }
        int lastRevision=-1;
        void CampModels(){
            if(lastRevision!=game.buildRevision){
                foreach(var old in camps)if(old){old.gameObject.SetActive(false);Destroy(old.gameObject);}
                camps.Clear();lastRevision=game.buildRevision;
            }
            while(camps.Count<game.structures.Count){
                var c=game.structures[camps.Count];
                V p=new V(c.x,c.y,c.z);
                var t=Group(c.id,p);camps.Add(t);
                if(Modular(c)){
                    t.rotation=Quaternion.LookRotation(Edge(c.turn));
                    t.gameObject.AddComponent<SitePiece>().slot=camps.Count-1;
                    Joinery(t,Array.IndexOf(parts,c.id),true);
                }else if(c.id=="fire"){
                    for(int i=0;i<8;i++)Carve(t,Quaternion.AngleAxis(i*45,U)*R*.7f+U*.16f,V.one*.49f,Rock,1);
                    for(int i=-1;i<=1;i++)Carve(t,R*i*.21f+U*.61f,new V(.43f,1.15f,.45f),i==0?Gold:Red,3,true).Rotate(0,0,i*17);
                }else if(c.id=="shelter"){
                    foreach(int sign in new[]{-1,1}){
                        for(int end=-1;end<=1;end+=2)Stroke(t,F*end*1.7f+R*sign*2,F*end*1.7f+U*3.6f,.25f,Bark);
                        Shape(t,R*sign+U*1.7f,new V(.23f,4.1f,4),sign==1?Red:Thatch,PrimitiveType.Cube,true).Rotate(0,0,sign*30);
                    }
                    Stroke(t,F*2+U*3.5f,-F*2+U*3.5f,.28f,Gold);
                    Gem(t,U*2.85f-F*1.65f,.4f,Gold);
                }else{
                    Shape(t,O,new V(2,.27f,2),Bark);
                    for(int i=0;i<9;i++){
                        V a=R*(i%3-1)*.54f+F*(i/3-1)*.54f;
                        Stroke(t,a,a+U*.68f,.13f,Moss);
                        Gem(t,a+U*.68f,.32f,Gold);
                    }
                }
            }
        }
        void TrailAction(Body b,int choice){
            if(Area(b.pos)==-2||Area(b.pos)==-4||b.wait>0||choice<0||choice>=recipes.recipes.Length)return;
            Formula r=recipes.recipes[choice];var t=Stats(b);
            if(t.wood<r.wood||t.fruit<r.fruit||t.ore<r.ore||t.soil<r.soil){Flash("Missing supplies");return;}
            switch(r.id){
                case "forage":
                    if(!b.grounded||Area(b.pos)>=0||b.pos.sqrMagnitude<23*23){Flash("Gather on dry land outside town");return;}
                    int patch=(Mathf.FloorToInt(b.pos.x/12)+256)*512+Mathf.FloorToInt(b.pos.z/12)+256;
                    if(game.harvested.Contains(patch)){Flash("Picked clean • move twelve metres");return;}
                    game.harvested.Add(patch);t.wood+=3;t.fruit+=2;break;
                case "water":
                    if(b.pos.y>tide+1.6f&&!NearCamp(b.pos,"shelter",5,out _)&&b.pos.sqrMagnitude>13*13){
                        Flash("Visit the hearth, a tent or the tide");return;
                    }
                    t.water=100;break;
                case "eat":t.food=Mathf.Min(100,t.food+18);break;
                case "stew":
                    if(!NearCamp(b.pos,"fire",6,out _)){Flash("Stand by a campfire");return;}
                    t.food=100;t.heat=100;b.hp=Mathf.Min(b.limit,b.hp+38);break;
                case "crop":
                    if(!NearCamp(b.pos,"garden",4,out var plot)){Flash("Stand by your garden");return;}
                    if(plot.ready>clock){Flash("Growing • "+Mathf.CeilToInt(plot.ready-clock)+" seconds");return;}
                    t.fruit+=5;plot.ready=clock+120;break;
                case "shelter":case "fire":case "garden":
                    V target=b.pos+V.ProjectOnPlane(b.input.aim,U).normalized*4.5f;
                    if(!b.grounded||(Mathf.Abs(target.x)<22&&target.z<0&&target.z> -129)||target.sqrMagnitude<25*25||Area(target)>=0||
                        !Physics.Raycast(target+U*3,-U,out var hit,7)||hit.collider.name!="Landscape"||
                        hit.point.y<tide+1||hit.normal.y<.92f||Physics.CheckBox(hit.point+U*2.1f,new V(2,1.1f,2))){
                        Flash("Face clear, level wilderness four metres ahead");return;
                    }
                    foreach(var built in game.structures)if((hit.point-new V(built.x,built.y,built.z)).sqrMagnitude<20){Flash("Too close to another structure");return;}
                    game.structures.Add(new Structure{id=r.id,x=hit.point.x,y=hit.point.y,z=hit.point.z,ready=clock+120});
                    CampModels();break;
                default:return;
            }
            t.wood-=r.wood;t.fruit-=r.fruit;t.ore-=r.ore;t.soil-=r.soil;b.wait=.45f;
            Tone(510);Flash(r.name+" • complete");Save();
        }
        void Pack(float x,float y){
            var t=Stats(me);
            Text(x,y+88,1000,40,$"Timber {t.wood}     Fruit {t.fruit}     Soil {t.soil}     Ore {t.ore}           Day {(int)(clock/1200)+1}   /   {(int)((sunTime*24+8)%24):00} h",22,Gold,true);
            if(Button(x,y+599,488,"Camp",!smith,40))smith=false;
            if(Button(x+500,y+599,500,"Craft weapons & inspect relics",smith,40))smith=true;
            if(smith){Workbench(x,y,t);return;}
            Text(x,y+130,1000,36,$"Stamina {(int)t.stamina}    Food {(int)t.food}    Water {(int)t.water}    Warmth {(int)t.heat}       N    Construction",18,Mint,true);
            for(int i=0;i<recipes.recipes.Length;i++){
                var r=recipes.recipes[i];
                float row=y+182+i*49;
                if(Button(x,row,210,r.name,false,42)){
                    if(guest)Send(new Order{action="camp",option=i,aim=eye.transform.forward});else TrailAction(me,i);
                }
                Text(x+228,row,649,42,r.description,16);
                if(Button(x+900,row,110,pinned==i?"Pinned":"Pin",pinned==i,42))pinned=pinned==i?-1:i;
            }
        }
    }
}
