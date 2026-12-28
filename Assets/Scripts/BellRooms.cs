using Liminal.Depths;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        readonly DriftPlan[] chimes=new DriftPlan[16];
        readonly V[] stations=new V[16];
        static readonly string[] tones={"DB703E","FFF0CE","B480EE"};
        static readonly V[] normals={V.right,V.left,V.down};
        void Belfry(int id){
            DriftPlan plan=chimes[id]=new DriftPlan(game.seed,id);
            V centre=new V(plan.east,10,plan.north);
            stations[id]=Centre(id)+centre;
            var tower=Group("Storm belfry",centre);
            var dark="453747";
            Shape(tower,-U*.27f,new V(12,.54f,12),dark,PrimitiveType.Cube,true);
            Shape(tower,U*5+F*6.28f,new V(12,10,.56f),Thatch,PrimitiveType.Cube,true);
            for(int j=0;j<3;j++){
                V normal=normals[j];
                var plate=Group("Resonator",U*5-normal*(j==2?5:6),tower);
                plate.localRotation=Quaternion.FromToRotation(F,normal);
                string tint=tones[plan.face[j]];
                Shape(plate,-F*.26f,new V(12,j==2?12:10,.52f),dark,PrimitiveType.Cube,true);
                Shape(plate,F*.02f,new V(10,8,.03f),tint);
                Hoop(plate,F*.09f,3.55f,Bark,20);
                Hoop(plate,F*.1f,3.16f,Gold,20);
                for(int k=0;k<=plan.face[j];k++)Shape(plate,R*(k-plan.face[j]*.5f)*1.1f+F*.14f,new V(.43f,3,.12f),Ink);
            }
            for(int k=-1;k<=1;k++){
                V q=R*k*4+U*6+F*5.8f;
                Stroke(tower,q+U*4,q,.13f,Gold);
                Carve(tower,q,new V(1.7f,2,1.7f),tones[k+1],2);
                Gem(tower,q-U*1.1f,.42f,Gold);
            }
            V foot=new V(30*plan.sign,0,6),entrance=centre-F*5.4f;
            Bridge(foot,entrance);
            Mark("plaque",id,foot+R*plan.sign*2,"Storm belfry",Mint);
            Mark("bellchest",id,centre+F*4,"Belfry treasure",Gold);
            // The temporary path is a shortcut from the central meridian.
            V ledge=new V(plan.sign*13,0,3);
            var road=stormWays[id]=Group("Storm road",(ledge+entrance)*.5f);
            road.localRotation=Quaternion.LookRotation(entrance-ledge);
            float length=(ledge-entrance).magnitude;
            Shape(road,-U*.18f,new V(3,.36f,length+.4f),Mint,PrimitiveType.Cube,true);
            foreach(int s in new[]{-1,1}){
                Shape(road,R*s*1.44f,new V(.14f,.08f,length),Gold);
                for(int j=0;j<10;j++)Gem(road,F*(j*.1f-.45f)*length+R*s*1.46f+U*.17f,.155f,Light);
            }
            road.gameObject.SetActive(false);
        }
        int InsideBell(Body b){
            int id=Area(b.pos);if(id<0||chimes[id]==null)return -1;
            V d=b.pos-stations[id];
            return Mathf.Abs(d.x)<=6.4f&&Mathf.Abs(d.z)<=6.3f&&d.y>=-.2f&&d.y<=10.35f?id:-1;
        }
        int BellSurface(Body b,int id){
            V offset=b.pos-stations[id]-U*5;
            for(int i=0;i<3;i++){
                if(V.Dot(b.up,normals[i])<.98f||!b.grounded)continue;
                if(Mathf.Abs(V.Dot(offset,normals[i])+(i==2?5:6)-1)<.34f)return i;
            }
            return -1;
        }
        void StrikeBell(Body b,int id){
            if(id<0||id>=16||InsideBell(b)!=id)return;
            int face=BellSurface(b,id);
            if(face<0){if(b==me)Flash("Aim at a marked wall or ceiling with G and land on it");return;}
            var c=game.chapters[id];if(c.bells==3)return;
            int tone=chimes[id].face[face];
            c.bells=chimes[id].Step(c.bells,tone);
            Tone(c.bells==0?126:410+tone*110);
            if(b==me)Flash(c.bells==0?"A false note. Begin again.":c.bells==3?"The chest is open":DriftPlan.Names[tone]+" rang true");
            b.reachTime=.45f;Spark(b.pos,tones[tone],12);
            if(c.bells==3)game.Note(b.owner+" • The storm bells of "+book.tales[id].place+" ring together.");
            Save();
        }
        void BellStatus(){
            if(!district||Aloft)return;
            if(InsideBell(me)!=region){
                if(quest.windCache||chimes[region]==null)return;
                float t=fadeAt[region]-clock;
                Text(w-290,210,270,50,t>0?(PathOpen(region)?"Storm road open":"Road fades in "+Mathf.CeilToInt(t)+" s"):
                    "Bell stair  /  "+(chimes[region].sign==1?"East":"West"),16,Gold,true,true);
                return;
            }
            var plan=chimes[region];
            Fill(cx-336,108,672,97,Deep,.93f);
            Text(cx-331,111,662,28,"STORM BELFRY     /     "+quest.bells+" of 3    •    I Copper     II Ivory     III Violet",16,Gold,true,true);
            Text(cx-328,139,656,30,quest.bells==3?"R returns to the floor. Find the chest beneath the bells.":plan.clue,17,Pale,true,true);
            int face=BellSurface(me,region);
            Text(cx-328,169,656,28,face>=0?"E    Ring "+DriftPlan.Names[plan.face[face]]:"G    Aim for the wall or ceiling, then E when landed",16,Mint,true,true);
        }
    }
}
