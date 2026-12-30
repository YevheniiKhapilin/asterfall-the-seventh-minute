using System;
using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] public class Formula
    {
        public string id,name,description;
        public int wood,fruit,ore,soil,caps,bulbs,cakes;
    }
    [Serializable] public class Workshop {public Formula[] recipes;}
    public partial class Game
    {
        Workshop recipes;
        readonly List<Transform> camps=new List<Transform>();
        int pinned=-1;
        float sunTime=>Mathf.Repeat(clock/Solar.Day,1);
        float daylight=>Mathf.Clamp01(.54f+.77f*Mathf.Cos((sunTime-.17f)*Mathf.PI*2));
        bool NearCamp(V p,string id,float range,out Structure found){
            found=null;
            foreach(var c in game.structures){
                if(c.id==id&&(new V(c.x,c.y,c.z)-p).sqrMagnitude<range*range){found=c;return true;}
            }
            return false;
        }
        void Climate(Body b,float dt,bool sheltered){
            b.combat=Mathf.Max(0,b.combat-dt);
            if(Court){b.exposure=0;return;}
            var t=Stats(b);
            bool fire=NearCamp(b.pos,"fire",6,out _);
            bool hut=UnderRoof(b.pos);
            bool wet=b.pos.y<tide+1;
            float demand=b.input.fast&&b.drive>.5f&&b.grounded?1:0;
            t.stamina=Mathf.Clamp(t.stamina+(demand>0&&!b.tired?-10:(t.fed>0?19:14)*(t.water<20?.6f:1))*dt,0,100);
            if(t.stamina<=0)b.tired=true;
            if(t.stamina>28)b.tired=false;
            bool storm=Pressure(b.pos)>.55f||Tempest&&!sheltered;
            t.Metabolize(dt,demand>0&&!b.tired,storm,hut&&demand==0);
            t.heat=Mathf.Clamp(t.heat+dt*(fire||hut||sheltered?4:t.Wears(1)?.15f:wet?-1.35f:daylight<.24f||b.pos.y>48?-.22f:.4f),0,100);
            bool starving=t.empty>=Traveller.Grace&&b.combat<=0&&!hut&&b.hp>20;
            if(starving||t.heat<=0){
                b.exposure+=dt;
                if(b.exposure>=(t.heat<=0?4:9)){
                    b.exposure=0;
                    if(t.heat<=0)Damage(b,3,null,Harm.Cold);
                    else Damage(b,Mathf.Min(3,b.hp-20),null,Harm.Hunger);
                }
            }else b.exposure=0;
            if(fire||hut)b.stable=Mathf.Min(100,b.stable+dt*20);
        }
        int lastRevision=-1;
        void CampModels(){
            if(lastRevision!=game.buildRevision){
                foreach(var old in camps)if(old){old.gameObject.SetActive(false);Destroy(old.gameObject);}
                camps.Clear();fires.Clear();lastRevision=game.buildRevision;
            }
            while(camps.Count<game.structures.Count){
                var c=game.structures[camps.Count];
                V p=new V(c.x,c.y,c.z);
                var t=Group(c.id,p);camps.Add(t);
                if(Modular(c)){
                    t.rotation=Quaternion.LookRotation(Edge(c.turn));
                    t.gameObject.AddComponent<SitePiece>().slot=camps.Count-1;
                    if(c.id=="ward"){
                        WardModel(t,true,ActiveWard(camps.Count-1));
                    }else {
                        Joinery(t,Array.IndexOf(parts,c.id),true);
                        if(c.id=="arch"&&c.support>0&&game.structures[c.support-1].id=="plinth")DoorSill(t);
                    }
                }else if(c.id=="fire"){
                    SetKettle(t);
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
        bool UnderRoof(V at){
            foreach(var c in game.structures){
                if(c.id!="shelter"&&c.id!="gable")continue;
                V d=at-Position(c);
                if(d.y<.15f||d.y>2.86f||Mathf.Abs(d.z)>2.02f)continue;
                // The tent narrows as it rises. Do not warm players outside the fabric,
                // above the shingles, or on another storey directly below a roof.
                if(Mathf.Abs(d.x)<=(c.id=="gable"?2.02f:2.08f-d.y*.56f))return true;
            }
            return false;
        }
        static bool Ingredients(Traveller t,Formula r)=>t.caps>=r.caps&&t.bulbs>=r.bulbs&&t.cakes>=r.cakes;
        static bool Stocked(Traveller t,Formula r)=>t.wood>=r.wood&&t.fruit>=r.fruit&&t.ore>=r.ore&&t.soil>=r.soil&&Ingredients(t,r);
        string CampBlock(Body b,Formula r,Traveller t){
            if(Area(b.pos)==-2||Area(b.pos)==-4)return "Leave the court to use this design.";
            if(!Frozen&&b.wait>0)return "Finish your current action first.";
            if((r.id=="stew"||r.id=="roast"||r.id=="parcel")&&!NearCamp(b.pos,"fire",6,out _))return "Move within six metres of your campfire.";
            if(r.id=="parcel"&&!UnderRoof(b.pos))return "Stand by a tent or under a roof near the fire.";
            if(r.id=="parcel"&&t.cakes>98)return "Make room in your pack for two cakes.";
            if(r.id=="eat"&&t.food>=99||r.id=="bulb"&&t.food>=99&&t.water>=99||r.id=="roast"&&t.food>=99&&t.heat>=99||
                r.id=="cake"&&t.food>=99&&t.heat>=99&&t.water>=99&&t.fed>0||
                r.id=="stew"&&t.food>=99&&t.heat>=99&&b.hp==b.limit)return "Already full. Save it for the road.";
            if(r.id=="water"&&b.pos.y>tide+1.6f&&!NearCamp(b.pos,"shelter",5,out _)&&!UnderRoof(b.pos)&&b.pos.sqrMagnitude>13*13)
                return "Visit the hearth, shelter or tide.";
            return null;
        }
        void TrailAction(Body b,int choice){
            if(choice<0||choice>=recipes.recipes.Length)return;
            Formula r=recipes.recipes[choice];var t=Stats(b);
            t.Discover();
            if(!t.Knows(Needs(r)))return;
            if(!Stocked(t,r)){if(b==me)Flash("Missing supplies");return;}
            var reason=CampBlock(b,r,t);
            if(reason!=null){if(b==me)Flash(reason);return;}
            switch(r.id){
                case "forage":
                    var node=InReach(b);
                    if(node)Gather(b,node.key);else if(b==me)Flash("Approach a marked tree, stone, plant or windfall");
                    return;
                case "water":
                    t.Eat(0,100,0);break;
                case "eat":
                    t.Eat(18,0,0);break;
                case "bulb":
                    t.Eat(12,28,0);break;
                case "roast":
                    t.Eat(32,0,45);break;
                case "parcel":
                    t.cakes+=2;break;
                case "cake":
                    t.Eat(44,16,20);t.fed=180;break;
                case "stew":
                    t.Eat(100,0,100);b.hp=Mathf.Min(b.limit,b.hp+38);break;
                case "crop":
                    if(!NearCamp(b.pos,"garden",4,out var plot)){Flash("Stand by your garden");return;}
                    if(plot.ready>clock){Flash("Growing • "+Mathf.CeilToInt(plot.ready-clock)+" seconds");return;}
                    t.fruit+=5;plot.ready=clock+120;break;
                case "shelter":case "fire":case "garden":
                    V target=b.pos+V.ProjectOnPlane(b.input.aim,U).normalized*4.5f;
                    if(!b.grounded||(Mathf.Abs(target.x)<22&&target.z<0&&target.z> -129)||target.sqrMagnitude<25*25||Area(target)>=0||
                        !Physics.Raycast(target+U*3,-U,out var hit,7,~0,QueryTriggerInteraction.Ignore)||hit.collider.name!="Landscape"||
                        hit.point.y<tide+1||hit.normal.y<.92f||Physics.CheckBox(hit.point+U*2.1f,new V(2,1.1f,2),Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){
                        Flash("Face clear, level wilderness four metres ahead");return;
                    }
                    foreach(var built in game.structures)if((hit.point-new V(built.x,built.y,built.z)).sqrMagnitude<20){Flash("Too close to another structure");return;}
                    game.structures.Add(new Structure{id=r.id,x=hit.point.x,y=hit.point.y,z=hit.point.z,ready=clock+120});
                    CampModels();break;
                default:return;
            }
            t.wood-=r.wood;t.fruit-=r.fruit;t.ore-=r.ore;t.soil-=r.soil;
            t.caps-=r.caps;t.bulbs-=r.bulbs;t.cakes-=r.cakes;
            // Offline guide actions are discrete clicks. A paused combat clock cannot expire here.
            if(!Frozen)b.wait=Mathf.Max(b.wait,.45f);
            if(b==me){Tone(510);Flash(r.id=="parcel"?"Two tide cakes wrapped   •   B to eat on the road":r.name+" • complete");}
            t.Discover();Save();
        }

    }
}
