using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        readonly Rig[] townsfolk=new Rig[16];
        readonly Point[] witnesses=new Point[16];
        static readonly V[] seats={new V(-3,0,3),new V(-12,0,-5),new V(7,0,-10),new V(-2,0,10),new V(12,0,3)};
        void Roster(){
            var rng=new System.Random(GuidSeed());
            foreach(var c in game.chapters)if(!c.dead)c.seat=(c.seat+1+rng.Next(seats.Length-1))%seats.Length;
        }
        int householdTick=-1;
        void HouseholdHours(){
            int tick=(int)(clock/5);
            if(householdTick==tick)return;
            householdTick=tick;
            bool night=daylight<.32f;
            for(int i=0;i<CountSites;i++){
                var c=game.chapters[i];
                if(c.dead||c.house!=3||night==(c.seat>=3))continue;
                if(sites[i]&&!ClearPlot(i,c.lot,true))continue;
                c.seat=night?3:0;SyncHome(i);needsSync=true;
            }
        }
        int GuidSeed()=>System.Guid.NewGuid().GetHashCode();
        void LookAlive(){
            for(int i=0;i<CountSites;i++){
                var rig=townsfolk[i];
                if(rig==null||!rig.root||!rig.root.gameObject.activeInHierarchy)continue;
                V q=rig.root.position;
                var dir=V.ProjectOnPlane(me.pos-q,U);
                if(dir.sqrMagnitude>40*40)continue;
                rig.Idle(i,dir,panel=="talk"&&region==i);
            }
        }
        bool Conversation(){
            if(panel!="talk"||!district||quest.dead)return false;
            var rig=townsfolk[region];
            if(rig==null||!rig.root)return false;
            var face=rig.root;
            V focus=face.position+U*.32f;
            V pos=focus+face.forward*3.95f+face.right*.54f+U*.29f;
            var look=Quaternion.LookRotation(focus-pos,U);
            eye.fieldOfView=42;
            pos=CameraStop(focus,pos);
            eye.transform.SetPositionAndRotation(pos,look*Quaternion.Euler(0,18,0));
            return true;
        }

        partial class Rig
        {
            Transform mask;
            readonly Transform[] eyes=new Transform[2];
            static readonly string[] hair={"9D4229","33303A","574239","3D253D","CCC3A6","563128","504842","292636","BE592F","DFCE9B","201F28","4E2C27","977456","38483E","6A4D32","E2CCAF"};
            public void Idle(int i,V dir,bool speaking){
                gesture=Mathf.MoveTowards(gesture,speaking?1:0,Time.unscaledDeltaTime*4);
                float phase=Time.unscaledTime*(1.9f+.08f*(i%4))+i*3.64f;
                var wanted=Quaternion.LookRotation(dir.sqrMagnitude<100&&dir.sqrMagnitude>.06f?dir:-F);
                root.localRotation=Quaternion.Slerp(root.localRotation,wanted,1-Mathf.Exp(-7*Time.unscaledDeltaTime));
                root.localPosition=U*(root.localScale.y*.96f);
                arms.localPosition=U*(.38f+.018f*Mathf.Sin(phase));
                mask.localPosition=U*(.69f+.014f*Mathf.Sin(phase));
                mask.localRotation=Quaternion.Euler((2+gesture*3)*Mathf.Sin(phase*1.6f),Mathf.Cos(phase*.55f)*7,Mathf.Sin(phase*.74f)*4);
                limbs[3].localRotation=Quaternion.Euler(-14-gesture*19+(6+gesture*22)*Mathf.Sin(phase*1.4f),0,13);
                limbs[2].localRotation=Quaternion.Euler(-11+Mathf.Cos(phase)*3,0,-11);
                scarf.localRotation=Quaternion.Euler(9+Mathf.Cos(phase)*4,0,0);
                Blink(phase);
            }
            void Blink(float t){
                float open=Mathf.Lerp(.1f,1,Mathf.SmoothStep(0,1,Mathf.Abs(Mathf.Repeat(t,8.75f)-.15f)/.145f));
                foreach(var e in eyes)e.localScale=new V(1,open,1);
            }
            void Tailor(Game g,string cloth,int i){
                bool traveller=i<0;
                string h=traveller?"553335":hair[i];
                Transform C(Transform parent,V at,float w,float y,float z,string pigment,int form=1)=>g.Carve(parent,at,new V(w,y,z),pigment,form);
                void Rod(Transform parent,V a,V b,float width,string pigment)=>g.Stroke(parent,a,b,width,pigment);
                var hat=mask;
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<4;j++){
                        float a=j*.69f;
                        V p=R*s*(.37f-.042f*j)+U*(.05f+.065f*j)+F*(.27f-j*.128f);
                        C(hat,p,.33f,.54f+.08f*Mathf.Cos(a),.33f,h).Rotate(0,0,s*(15+j*6));
                    }
                    C(hat,R*s*.39f+U*.24f+F*.24f,.27f,.43f,.27f,h,2).Rotate(0,0,22*s);
                    if(i==8||i==5||i==3||i==10||i==13){
                        for(int j=0;j<4;j++)C(hat,R*s*(.49f+.046f*Mathf.Sin(j*2))-U*(.1f+.122f*j)+F*.12f,.25f-j*.023f,.25f,.2f,j==3?cloth:h);
                    }
                    V ear=R*s*.426f-U*.12f+F*.23f;
                    g.Gem(hat,ear,.078f,Gold);
                    V brow=R*s*.16f+U*.206f+F*.53f;
                    Rod(hat,brow-R*.093f,brow+R*.093f+U*s*.032f,.037f,Soot);
                    var limb=limbs[s==1?2:3];
                    C(limb,-U*.52f,.29f,.11f,.29f,Bark,6);
                    C(limb,-U*.44f,.284f,.05f,.28f,Gold,6);
                    C(limb,-U*.65f,.26f,.26f,.29f,Soot);
                    Rod(scarf,R*.08f*s-F*.05f,R*s*.342f-U*.78f-F*.05f,.036f,Gold);
                    C(root,R*s*.31f-U*.2f+F*.14f,.22f,.286f,.232f,Bark,5);
                    C(root,R*s*.31f-U*.16f+F*.26f,.063f,.082f,.049f,Gold);
                }
                C(hat,-U*.054f+F*.57f,.093f,.111f,.12f,"B9815D",2);
                Rod(hat,-U*.139f+F*.592f-R*.088f,-U*.128f+F*.592f+R*.055f,.023f,Soot);
                for(int n=0;n<3;n++)C(root,U*(.24f-n*.103f)+F*.305f,.053f,.053f,.04f,Gold);
                Rod(root,U*.34f+R*.27f+F*.317f,-U*.16f-R*.24f+F*.317f,.074f,Bark);
                if(traveller){
                    for(int j=0;j<6;j++){
                        V a=U*(.69f+j*.074f)+R*(.29f+j*.052f);
                        Rod(hat,a,a+R*.17f+U*.027f,.051f,j%2==0?Gold:Bone);
                    }
                    C(scarf,-U*.29f-F*.125f,.47f,.31f,.22f,Bark,5);
                    C(scarf,-U*.215f-F*.135f,.49f,.12f,.25f,"A46038",5);
                    C(scarf,-U*.293f-F*.24f,.11f,.09f,.05f,Gold,6);
                    Rod(scarf,-R*.3f-U*.107f-F*.15f,R*.3f-U*.107f-F*.15f,.12f,Bone);
                    return;
                }
                root.localScale=V.one*(i==8?.85f:i==4||i==12?1.12f:1);
                C(root,-U*.17f,.84f,.72f,.71f,cloth,2);
                C(root,-U*.44f,.81f,.087f,.68f,Gold,6);
                if(i==0){
                    foreach(var eye in eyes)eye.gameObject.SetActive(false);
                    C(hat,U*.064f+F*.54f,.82f,.24f,.158f,"394D56",5).Rotate(0,0,-6);
                    for(int n=0;n<3;n++)C(hat,F*.61f+R*(n-1)*.111f+U*.065f,.043f,.041f,.043f,Gold);
                }
                if(i==4||i==6||i==11||i==15)C(hat,-U*.296f+F*.326f,.67f,.55f,.5f,h,4);
                if(i==2||i==13||i==1){
                    C(hat,U*.44f,1.04f,.25f,.96f,Bone,6);
                    for(int n=-1;n<=1;n++)C(hat,R*n*.269f+U*.63f,.58f,i==2?.59f:.36f,.83f,Bone);
                    C(hat,U*.428f+F*.5f,.14f,.13f,.053f,Red,6);
                }else if(i==3||i==5||i==8||i==10){
                    C(hat,U*.348f,.94f,.384f,.97f,h);
                    C(hat,U*.38f,.954f,.094f,.987f,cloth,6);
                    C(hat,U*.405f+F*.381f+R*.317f,.217f,.201f,.206f,Gold,1);
                }else{
                    C(hat,U*.426f,1.24f,.11f,1.16f,Soot,6).Rotate(0,0,9);
                    C(hat,U*.511f,.96f,i%2==0?.294f:.6f,.87f,cloth,5).Rotate(0,0,9);
                    C(hat,U*.5f+F*.452f,.161f,.2f,.11f,Gold,0);
                }
                var tool=g.Group("Instrument",-U*.61f+F*.27f+R*.17f,limbs[2]);
                Rod(tool,-U*.4f,U*.68f,.072f,Bark);
                switch(i){
                    case 0:case 9:case 14:
                        g.Hoop(tool,U*.81f,.19f,Gold,14);
                        Rod(tool,U*.64f,U*.99f,.035f,Bone);
                        Rod(tool,U*.81f-R*.19f,U*.81f+R*.19f,.03f,Bone);break;
                    case 8:case 3:case 5:
                        C(tool,U*.63f,.41f,.47f,.4f,Gold,2);g.Gem(tool,U*.37f,.14f,Bone);break;
                    case 6:case 11:
                        g.Hoop(tool,U*.78f,.15f,Gold,10);
                        for(int n=0;n<3;n++)Rod(tool,U*(n*.119f),U*(n*.119f)+R*.15f,.065f,Gold);break;
                    case 1:case 13:
                        C(tool,U*.61f,.22f,.33f,.22f,Mint,5);
                        C(tool,U*.83f,.15f,.15f,.15f,Bark,6);break;
                    case 7:case 15:
                        C(tool,U*.84f,.154f,.53f,.138f,i==7?Red:Light,0).Rotate(0,0,22);break;
                    default:C(tool,U*.84f,.27f,.48f,.25f,i==2?Bark:Bone,0);break;
                }
            }
        }
    }
}
