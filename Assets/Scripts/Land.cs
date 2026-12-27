using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    class Point
    {
        public V pos;
        public string action,label;
        public int index;
        public GameObject model;
        public bool Active(Game g)
        {
            var c=g.game;
            if(index>=0 && index<16){
                var q=c.chapters[index];
                if(action=="anchor") return !q.anchor;
                if(action=="talk") return !q.dead;
                if(action=="open") return !q.chest && q.resolution==1;
                if(action=="seal") return (c.seals&(1<<index))==0;
            }
            return true;
        }
    }

    public partial class Game : MonoBehaviour
    {
        static readonly V U=V.up,R=V.right,F=V.forward,O=V.zero;
        const string Gold="FFC262",Ink="19243E",Light="FFE4B6",Mint="61E6D0",Red="ED6358",Rock="445772";
        Transform stage;
        readonly List<Point> points=new List<Point>();
        readonly Dictionary<string,Material> paints=new Dictionary<string,Material>();
        readonly Dictionary<PrimitiveType,Mesh> meshes=new Dictionary<PrimitiveType,Mesh>();
        System.Random random;
        string hue;
        int region=>game.location;
        bool district=>region>=0;
        bool city=>region==-3 || region>=8 || region==-4;
        Tale tale=>district?book.tales[region]:null;
        Chapter quest=>game.chapters[region];
        Age age=>game.age>=0?book.ages[game.age]:null;
        Fate fate=>age!=null && game.mission>=0?age.fates[game.mission]:null;
        string Place=>district?tale.place:region==-1?"The Windward Isles":region==-2?"The Seventh Minute":region==-3?age.name:fate.name;
        float Dice(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)random.NextDouble());
        static Color Dye(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
        Material Paint(string color,bool lit=false)
        {
            var key=color+(lit?"!":"");
            if(!paints.TryGetValue(key,out var m)){
                m=new Material(Resources.Load<Shader>("Stone"));
                m.color=Dye(color);m.SetFloat("_Glow",lit?.8f:0);paints.Add(key,m);
            }
            return m;
        }
        Transform Group(string name,V p,Transform parent=null)
        {
            var tr=new GameObject(name).transform;
            tr.SetParent(parent?parent:stage,false);tr.localPosition=p;return tr;
        }
        Transform Shape(Transform root,V pos,V scale,string color,PrimitiveType type=PrimitiveType.Cube,bool solid=false,bool lit=false)
        {
            if(!meshes.TryGetValue(type,out var mesh)){
                var tmp=GameObject.CreatePrimitive(type);tmp.SetActive(false);
                meshes[type]=mesh=tmp.GetComponent<MeshFilter>().sharedMesh; Destroy(tmp);
            }
            var t=Group(color,pos,root); t.localScale=scale;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(color,lit);
            if(solid)t.gameObject.AddComponent<BoxCollider>();
            return t;
        }
        Transform Box(V p,V s,string color,bool solid=false)=>Shape(stage,p,s,color,PrimitiveType.Cube,solid);
        Transform Gem(Transform t,V p,float size,string color)
        {
            var a=Carve(t,p,new V(size,size*1.69f,size),color,0,true);
            a.localRotation=Quaternion.Euler(0,0,0);return a;
        }
        void Hoop(Transform root,V center,float radius,string color,int sides=20)
        {
            for(int j=0;j<sides;j++){
                float a=j*Mathf.PI*2/sides;
                var t=Shape(root,center+(U*Mathf.Cos(a)+R*Mathf.Sin(a))*radius,
                    new V(radius*6.4f/sides,.09f,.12f),color,PrimitiveType.Cube,false,true);
                t.localRotation=Quaternion.Euler(0,0,-a*Mathf.Rad2Deg);
            }
        }
        void Tree(V p,float size)
        {
            var root=Group("Wind pine",p); root.localScale=V.one*size;
            Shape(root,U*1.35f,new V(.26f,2.7f,.28f),"633F43").Rotate(1,0,-9);
            for(int i=0;i<7;i++){
                var a=i*2.39f; V dir=R*Mathf.Cos(a)+F*Mathf.Sin(a);
                var b=Carve(root,U*(1.9f+.25f*i)+dir*(1.25f-i*.145f)+R*.32f,
                    new V(2.1f-i*.074f,1.22f,2.1f),i>4?"FFB858":i>1?"DF6A40":"AD4443",3);
                b.Rotate(Dice(-14,14),a*57,Dice(-16,16));
            }
        }
        void Island(V p,float width,float depth,bool trees=true)
        {
            Box(p-U*.51f,new V(width,1,depth),Rock,true);
            Box(p-U*.052f,new V(width+.05f,.14f,depth+.05f),city?"63789A":"51948A");
            for(int i=0;i<9;i++){
                float h=Dice(2,7);
                var s=Carve(stage,p+new V(Dice(-.32f,.32f)*width,-h*.65f-1,Dice(-.3f,.3f)*depth),new V(width*.49f,h*1.25f,depth*.54f),i%2==0?Ink:"36425D",4);
                s.Rotate(Dice(-13,13),Dice(-26,26),Dice(-13,13));
            }
            if(trees){Tree(p+new V(-width*.39f,0,depth*.33f),Dice(.85f,1.62f));Tree(p+new V(width*.4f,0,-depth*.34f),1);}
            for(int i=0;i<20;i++){
                V a=p+new V((i%2==0?1:-1)*Dice(.32f,.48f)*width,0,Dice(-.49f,.49f)*depth);
                Shape(stage,a,new V(.15f,Dice(.2f,.8f),.14f),i%4==0?Gold:"82CDA3").Rotate(15,0,Dice(-25,25));
            }
        }
        void Tower(V p,float h,bool solid=false)
        {
            var pillar=Carve(stage,p+U*h*.5f,new V(2.4f,h,2.4f),Ink,5); if(solid)pillar.gameObject.AddComponent<BoxCollider>();
            Carve(stage,p+U*h*.68f,new V(2.32f,h*.62f,2.32f),Rock,5);
            Carve(stage,p+U*h,new V(2.6f,.37f,2.6f),Gold,6);
            Box(p+U*h*.72f-F*1.16f,new V(.35f,h*.42f,.07f),hue);
            Crown(p+U*h,1.06f);
        }
        void Bridge(V a,V b)
        {
            var v=b-a;
            var t=Box((a+b)*.5f-U*.19f,new V(3,.4f,v.magnitude+.3f),"916955",true);
            t.rotation=Quaternion.LookRotation(v);
            foreach(int side in new[]{-1,1}){
                var rail=Box(t.position+t.right*1.45f*side+U*.2f,new V(.1f,.14f,v.magnitude),Gold);
                rail.rotation=t.rotation;
            }
        }
        Point Mark(string action,int id,V p,string label,string color)
        {
            var root=Group(label,p); var m=new Point{action=action,index=id,pos=p,label=label,model=root.gameObject};points.Add(m);
            if(action=="talk"){ var rig=new Rig(this,root,color); rig.root.localPosition=U;rig.root.Rotate(0,180,0);}
            else if(action=="open"){
                Shape(root,U*.45f,new V(1.3f,.9f,.85f),Ink);
                Shape(root,U*.83f,new V(1.4f,.12f,.93f),Gold); Gem(root,U*.55f-F*.48f,.23f,Gold);
            } else if(action=="gate"||action=="return"){
                Hoop(root,U*1.65f,1.62f,color);
                foreach(int s in new[]{-1,1}) Shape(root,R*1.72f*s+U*1.48f,new V(.42f,3.2f,.64f),Rock);
            } else {
                Shape(root,U*.45f,new V(1,.9f,1),Ink);
                Shape(root,U*.88f,new V(1.1f,.12f,1.1f),Gold);
                Gem(root,U*1.56f,.58f,color);
            }
            return m;
        }
        void Terrain()
        {
            random=new System.Random(23071+region*731+Math.Max(0,game.age));
            hue=city?age.color:district?tale.color:Mint;
            RenderSettings.fog=true; RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogDensity=.008f;
            RenderSettings.fogColor=Color.Lerp(Dye("FFD6B3"),Dye(hue),.26f);
            sky.SetColor("_Mist",RenderSettings.fogColor);
            sky.SetColor("_Zenith",Color.Lerp(Dye("173054"),Dye(hue),.17f));
            for(int i=0;i<52;i++){
                float a=i*2.39996f;
                V v=(R*Mathf.Sin(a)+F*Mathf.Cos(a))*Dice(61,155)+U*Dice(-32,16)+F*18;
                float k=Dice(3,14);
                var shard=Carve(stage,v-U*k*1.4f,new V(k*1.8f,k*3.1f,k*1.8f),i%2==0?"465678":Rock,4);
                shard.Rotate(12,i*53,18);
                if(i%3==0)Tower(v,Dice(6,23));
            }
            NewSky();
            if(region==-1 || region==-3) Hub();
            else if(district) Vault();
            else Arena();
        }
        void Hub()
        {
            Island(O,24,22);
            Compass(O,4.35f);
            for(int j=0;j<4;j++){
                float sign=j<2?-1:1;
                Tower(R*sign*9+F*(j%2==0?7:-7),4,true);
                Shape(stage,R*sign*9+F*(j%2==0?5.8f:-8.2f)+U*2.1f,new V(1.13f,2.7f,.08f),city?hue:"C74733");
            }
            Mark("forge",0,new V(-5,0,2),"Temper gear",Gold);
            Mark("gate",region==-1?(game.age<0?-2:-3):-1,F*8,
                region==-1?(game.age<0?"Guardian":"Returned city"):"Windward Isles",Gold);
            if(region==-3){
                if(game.mission<0)for(int j=0;j<2;j++)Mark("choice",j,new V(j*8-4,0,7),age.fates[j].name,hue);
                else if(game.ending<0)Mark("gate",-4,R*5+F*5,fate.name,hue);
            }
            for(int i=0;i<8;i++){
                int id=i+(city?8:0);
                V a=new V(i<4?-17:17,0,(i%4)*6-9);
                Island(a,6,5,false);Bridge(a,a-R*Mathf.Sign(a.x)*6);
                var pt=Mark("gate",id,a,book.tales[id].place,book.tales[id].color);
                pt.model.transform.Rotate(0,90,0);
                Tower(a+R*Mathf.Sign(a.x)*3,5+i%4*2);
            }
            for(int j=0;j<7;j++)Tower(new V(j*4-12,-6,26+Mathf.Abs(j-3)),9+Mathf.Abs(3-j)*3);
            Hoop(stage,F*26+U*11,8,hue,44);
        }
        V Node(int i){
            float turn=region%8;
            float x=i==1?-2-turn*.34f:Mathf.Sin((i+1)*(turn+1))*(3+turn*.42f);
            float rise=turn%3==0?1:turn%3==1?3:2;
            return new V(x,i==1?rise:0,14+i*13);
        }
        void Vault()
        {
            Island(O,17,14);
            Mark("return",region<8?-1:-3,-F*5,"Return to hub",Gold);
            Mark("talk",region,R*-3+F*3,tale.npc,hue);
            Mark("read",region,R*4+F*3,"Archive",Light);
            V last=F*5;
            for(int i=0;i<3;i++){
                V p=Node(i);Island(p,11,10,i!=1);Decorate(p-R*4+F,i-1);Compass(p,2.45f);
                if((region+i)%3!=0)Bridge(last,p);
                else {
                    echoBridge=Box((last+p)*.5f-U*.19f,new V(3,.4f,(p-last).magnitude+.3f),Mint,true);
                    echoBridge.rotation=Quaternion.LookRotation(p-last);
                    echoBridge.gameObject.SetActive(false);
                }
                Mark("rune",i,p,new[]{"I","II","III"}[i],new[]{Gold,Mint,Red}[i]);
                Tower(p+R*4.6f,6+i*1.6f,true);
                if(i==1)Box(p+U*5+R*2,new V(5,.4f,7),Rock,true);
                last=p;
            }
            V end=F*54;
            Island(end,19,15);Bridge(last,end);
            Mark("anchor",region,end,"Recover "+tale.record,hue);
            Mark("return",region<8?-1:-3,end+F*5,"Return to hub",Gold);
            for(int i=-1;i<=1;i+=2){
                V wall=end+R*i*6;
                Box(wall+U*2,new V(3,4,.65f),Rock,true);
                if((region%2==0?-1:1)==i){
                    Box(wall+U*2.8f-F*.38f,new V(1.1f,2.5f,.14f),"ED823B");
                    Mark("open",region,wall+F*2,"Hidden coffer",Gold);
                }
            }
            Island(F*28-R*19,15,16,false);Bridge(Node(1),F*28-R*19);
            Hoop(stage,F*34-R*19+U*4,4,Red);
        }
        void Arena()
        {
            Island(F*9,33,34); if(region==-4)Summit();
            Mark("return",region==-2?-1:-3,-F*5,"Retreat",Light);
            Hoop(stage,F*22+U*8,8,hue,48);
            for(int i=0;i<3;i++){
                V p=new V(i*11-11,0,i==1?20:9);
                Tower(p+F*3,9,true);
                if(region==-4) Mark("seal",i,p,fate.order,hue);
            }
        }
    }
}
