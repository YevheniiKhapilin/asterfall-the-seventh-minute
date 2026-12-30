using UnityEngine;
using V=UnityEngine.Vector3;
using static Liminal.Game.Wash;

namespace Liminal
{
    public partial class Game
    {
        sealed class BeastRig:RigHandle
        {
            const int ash=0x291e2c,brass=0xe6a24e,warm=0xffdb9c,coal=0x211926;
            readonly bool wing;
            readonly Transform body,head,jaw,pendant,tail;
            readonly Transform[] legs=new Transform[4],knees=new Transform[4],paws=new Transform[4];
            readonly V[] seats=new V[4];
            readonly int[] a=new int[4],k=new int[4],p=new int[4];
            readonly int neck,bite,bell,train;
            V last;
            float tread,pace;
            bool sampled;
            public BeastRig(Game g,Body b,bool winged){
                wing=winged;
                body=g.Group(wing?"Wick Mother":"Toll Hound",O,b.art);
                var m=new CastMesh(body);
                V skull=wing?new V(0,.27f,.11f):new V(0,.12f,.64f);
                head=g.Group("Skull",skull,body);
                neck=m.Joint(head,skull);
                if(wing){
                    tail=g.Group("Wax spindle",-U*.12f,body);
                    train=m.Joint(tail,tail.localPosition);
                    for(int i=0;i<2;i++){
                        V seat=new V(i==0?.17f:-.17f,.18f,-.044f);
                        legs[i]=g.Group("Forewing",seat,body);a[i]=m.Joint(legs[i],seat);
                        legs[i+2]=g.Group("Train",seat-U*.21f,body);a[i+2]=m.Joint(legs[i+2],legs[i+2].localPosition);
                    }
                }else{
                    jaw=g.Group("Long jaw",-U*.135f+F*.088f,head);
                    bite=m.Joint(jaw,skull+jaw.localPosition);
                    pendant=g.Group("Sentence bell",new V(0,-.17f,.672f),body);
                    bell=m.Joint(pendant,pendant.localPosition);
                    tail=g.Group("Brush",new V(0,-.05f,-.71f),body);
                    train=m.Joint(tail,tail.localPosition);
                    for(int j=0;j<4;j++){
                        bool fore=j<2;
                        var seat=seats[j]=new V((j%2==0?1:-1)*(fore?.253f:.205f),fore?.035f:-.116f,fore?.336f:-.537f);
                        legs[j]=g.Group(fore?"Shoulder":"Haunch",seat,body);
                        knees[j]=g.Group(fore?"Elbow":"Hock",-U*(fore?.46f:.4f),legs[j]);
                        paws[j]=g.Group("Pad",knees[j].localPosition,knees[j]);
                        a[j]=m.Joint(legs[j],seat);
                        k[j]=m.Joint(knees[j],seat+knees[j].localPosition);
                        p[j]=m.Joint(paws[j],seat+2*knees[j].localPosition);
                    }
                }
                b.left=legs[1];b.right=legs[0];
                if(m.Begin(-1-b.species*4-b.morph)){
                    if(wing)Wick(m,b.morph);else Hound(m,b.morph);
                    m.Finish();
                }
            }
            void Wick(CastMesh m,int morph){
                int shell=morph==0?0x674268:morph==1?0x984528:0x305369;
                int wax=morph==0?0xffbe6e:morph==1?0xffdf8d:0x8be4c4;
                m.Form(0,ash,Fur,16,new Ring(-U*.23f,.098f,.11f),new Ring(O,.247f,.206f),new Ring(U*.16f,.277f,.227f),new Ring(U*.28f,.154f,.137f));
                m.Form(train,shell,Wax,14,new Ring(-U*.863f-F*.166f,.029f,.034f),new Ring(-U*.758f-F*.14f,.104f,.109f),
                    new Ring(-U*.55f-F*.11f,.149f,.153f),new Ring(-U*.32f-F*.051f,.115f,.112f),new Ring(-U*.108f,.082f,.094f));
                for(int j=0;j<4;j++){
                    var q=-U*(.326f+.123f*j)-F*(.055f+.026f*j);
                    float r=j==0?.122f:j==3?.137f:.155f;
                    m.Form(train,j%2==0?brass:ash,Brass,14,new Ring(q-U*.015f,r,r),new Ring(q+U*.021f,r,r));
                }
                m.Oval(train,wax,Wash.Light,-U*.796f-F*.14f,.084f,.126f,.089f);
                m.Oval(neck,shell,Fur,new V(0,.274f,.147f),.222f,.182f,.167f,16);
                for(int i=0;i<2;i++){
                    int s=i==0?1:-1;
                    V X=R*s;
                    V q=X*.122f+U*.293f+F*.273f;
                    m.Oval(neck,ash,Hair,q,.085f,.096f,.054f);
                    m.Oval(neck,wax,Wash.Light,q+F*.041f,.047f,.062f,.023f);
                    var antenna=U*.373f+X*.078f+F*.168f;
                    var tip=antenna+X*(.326f+morph*.04f)+U*.46f;
                    m.Stroke(neck,ash,Fur,antenna,tip,.029f,.007f);
                    for(int j=0;j<7;j++){
                        V bud=V.Lerp(antenna,tip,.28f+.087f*j);
                        m.Stroke(neck,warm,Fur,bud,bud-X*.044f+U*(.15f-.009f*j),.023f,.002f);
                    }
                    for(int j=0;j<3;j++){
                        V hip=U*(.132f-.106f*j)+X*.15f+F*.11f;
                        V knee=hip+X*(.26f+j*.059f)+U*(.17f-j*.12f)+F*.2f;
                        m.Stroke(0,shell,Fur,hip,knee,.045f,.021f);
                        m.Stroke(0,ash,Hair,knee,knee-U*(.253f+.031f*j)-X*.086f+F*.18f,.024f,.005f);
                    }
                    // Jagged outer margins, dark branching veins and a lozenge of candle wax.
                    for(int panel=0;panel<2;panel++){
                        int bone=a[i+2*panel];
                        bool top=panel==0;
                        int n=top?23+2*morph:15+morph;
                        V[] root=new V[n],rim=new V[n],panelLine=new V[n];
                        for(int j=0;j<n;j++){
                            float t=(float)j/(n-1),arc=Mathf.Sin(t*Mathf.PI);
                            float scallop=j%3==1?.105f:0;
                            if(j==n-5||j==7+morph)scallop=.29f;
                            float x=top?.31f+t*.76f+arc*.94f:.27f+.32f*t+.91f*arc;
                            float y=top?.43f+1.07f*arc-.47f*t:.068f-1.026f*t-.092f*arc;
                            root[j]=X*(.118f+.085f*arc)+U*((top?.33f:.062f)-.284f*t)-F*.068f;
                            rim[j]=X*(x-scallop)+U*(y+(top?-1:1)*scallop*.43f)-F*(.27f+.082f*arc+.036f*Mathf.Cos(j*2.7f));
                            panelLine[j]=V.Lerp(root[j],rim[j],.76f)+F*.025f;
                            if(j>0)m.Stroke(bone,ash,Hair,rim[j-1],rim[j],.021f,.02f,6);
                            if(j%3==0){
                                m.Stroke(bone,ash,Hair,root[j]+F*.014f,rim[j]+F*.012f,.026f,.008f,6);
                                m.Stroke(bone,brass,Wax,root[j]+F*.038f,panelLine[j]+F*.007f,.012f,.004f,5);
                            }
                        }
                        m.Sheet(bone,wax,Wax,root,panelLine);
                        m.Sheet(bone,shell,Wax,panelLine,rim);
                        V disc=panelLine[n/2]+F*.035f;
                        m.Oval(bone,ash,Fur,disc,.166f,.182f,.048f,14);
                        m.Oval(bone,brass,Wax,disc+F*.029f,.122f,.137f,.038f,12);
                        m.Oval(bone,shell,Wax,disc+F*.053f,.074f,.102f,.028f);
                        m.Oval(bone,warm,Wash.Light,disc+F*.078f,.027f,.061f,.012f);
                    }
                }
            }
            void Hound(CastMesh m,int morph){
                int hide=morph==0?0x9b432e:morph==1?0x503643:0x847267;
                int mane=morph==0?0x502332:morph==1?0x282132:0x3c3438;
                m.Loft(0,0,hide,Fur,18,R,-U,
                    new Ring(new V(0,-.071f,-.814f),.085f,.097f),new Ring(new V(0,-.086f,-.62f),.26f,.26f),
                    new Ring(new V(0,-.072f,-.414f),.263f,.253f),new Ring(new V(0,-.043f,-.184f),.213f,.221f),
                    new Ring(new V(0,-.016f,.04f),.284f,.356f),new Ring(new V(0,.026f,.28f),.363f,.43f),
                    new Ring(new V(0,.046f,.462f),.317f,.367f),new Ring(new V(0,.093f,.609f),.235f,.243f));
                m.Loft(0,0,ash,Leather,16,R,-U,new Ring(new V(0,.087f,.46f),.345f,.373f),new Ring(new V(0,.106f,.612f),.293f,.33f));
                m.Loft(0,0,brass,Brass,16,R,-U,new Ring(new V(0,.102f,.578f),.316f,.348f),new Ring(new V(0,.106f,.607f),.308f,.349f));
                V hook=new V(0,-.226f,.673f);
                m.Stroke(bell,brass,Brass,hook,hook-U*.147f,.026f,.026f);
                m.Form(bell,brass,Brass,14,new Ring(hook-U*.374f,.135f,.132f),new Ring(hook-U*.343f,.14f,.133f),
                    new Ring(hook-U*.282f,.104f,.103f),new Ring(hook-U*.171f,.09f,.09f),new Ring(hook-U*.126f,.045f,.046f));
                m.Oval(bell,coal,Brass,hook-U*.38f,.06f,.078f,.062f);
                m.Form(bell,ash,Leather,14,new Ring(hook-U*.314f,.131f,.126f),new Ring(hook-U*.292f,.122f,.12f));
                m.Loft(neck,neck,mane,Fur,16,R,-U,
                    new Ring(new V(0,.135f,.513f),.216f,.212f),new Ring(new V(0,.103f,.697f),.27f,.274f),
                    new Ring(new V(0,.106f,.812f),.244f,.228f),new Ring(new V(0,.059f,.933f),.159f,.143f),
                    new Ring(new V(0,.012f,1.21f),.122f,.095f));
                m.Oval(neck,coal,Leather,new V(0,.044f,1.197f),.125f,.079f,.084f);
                m.Loft(bite,bite,ash,Leather,13,R,-U,new Ring(new V(0,-.078f,.699f),.175f,.091f),
                    new Ring(new V(0,-.114f,.912f),.145f,.065f),new Ring(new V(0,-.15f,1.148f),.108f,.041f));
                for(int s=-1;s<=1;s+=2){
                    V X=s*R;
                    V ear=X*.143f+U*.269f+F*.673f;
                    V tip=ear+X*.158f+U*(s>0?.315f:.257f)-F*(.209f+.063f*morph);
                    m.Stroke(neck,mane,Fur,ear,tip,.119f,.012f,9);
                    m.Stroke(neck,hide,Fur,ear+F*.084f,tip+F*.013f,.064f,.006f);
                    V eye=X*.147f+U*.149f+F*.961f;
                    m.Stroke(neck,0xffbb39,Wash.Light,eye-X*.049f,eye+X*.066f+U*.047f-F*.075f,.024f,.022f);
                    m.Stroke(neck,hide,Fur,eye-X*.063f+U*.026f,eye+X*.099f+U*.112f-F*.137f,.033f,.053f);
                    for(int j=0;j<4;j++){
                        V fang=X*(.148f-.009f*j)+F*(.91f+.068f*j)-U*(.05f+.008f*j);
                        m.Stroke(neck,warm,Brass,fang,fang-U*(j==2?.172f:.078f)-X*.016f,.031f,.005f);
                    }
                    for(int j=0;j<5+morph;j++){
                        V tuft=X*(.125f+.048f*j)+U*(.344f-.067f*j)+F*.443f;
                        m.Stroke(0,j%2==0?mane:hide,Fur,tuft,tuft+X*.077f+U*(.184f-j*.056f)-F*.426f,.119f,.006f,9);
                    }
                    for(int j=0;j<3;j++)
                        m.Oval(0,brass,Brass,X*(.281f+.043f*Mathf.Sin(j*1.52f))+U*(.224f-.133f*j)+F*.548f,.039f,.037f,.041f,8);
                }
                V rump=new V(0,-.05f,-.71f);
                m.Stroke(train,hide,Fur,rump,rump+U*.122f-F*.342f,.085f,.107f);
                m.Stroke(train,mane,Fur,rump+U*.122f-F*.342f,rump+U*.49f-F*.657f,.107f,.01f,10);
                for(int j=0;j<4;j++){
                    V seat=seats[j],knee=seat+knees[j].localPosition,pad=knee+paws[j].localPosition;
                    float r=j<2?.195f:.145f;
                    m.Form(a[j],j<2?mane:hide,Fur,13,new Ring(knee-U*.054f,.087f,.071f),new Ring(knee+U*.136f,.12f,.117f),
                        new Ring(seat-U*.079f,r,r*1.22f),new Ring(seat+U*.083f,r*.85f,r*1.04f),new Ring(seat+U*.155f,r*.5f,r*.64f));
                    m.Form(k[j],ash,Fur,11,new Ring(pad,.064f,.071f),new Ring(pad+U*.109f,.074f,.081f),
                        new Ring(knee-U*.075f,.094f,.081f),new Ring(knee+U*.039f,.074f,.076f));
                    m.Form(k[j],brass,Brass,11,new Ring(pad+U*.078f,.082f,.09f),new Ring(pad+U*.135f,.086f,.095f));
                    m.Oval(p[j],mane,Fur,pad+F*.049f,.117f,.084f,.164f);
                    for(int t=-1;t<=1;t++){
                        V nail=pad+F*.149f+R*(t*.067f);
                        m.Stroke(p[j],warm,Brass,nail,nail+F*.085f-U*.054f,.034f,.003f);
                    }
                }
            }
            public void Animate(Body b,bool hide){
                float release=Mathf.Clamp01(b.attack/.32f);
                float load=b.flare*(1-release),hit=Mathf.Clamp01(b.reaction/.22f);
                float wave=Mathf.Sin(Time.time*11+b.id);
                if(wing){
                    body.localPosition=U*(.107f+.051f*wave-.146f*load)+F*(release*.142f-.081f*load);
                    body.localRotation=Quaternion.Euler(9*wave-17*load+22*release,0,hit*16);
                    for(int i=0;i<4;i++){
                        int sign=i%2==0?1:-1;
                        float flap=i<2?wave:Mathf.Sin(Time.time*11+b.id-.8f);
                        legs[i].localRotation=Quaternion.Euler(0,sign*(22+flap*18+load*44-release*24),
                            sign*((i<2?13:-9)*flap+load*(i<2?28:41)-9*release));
                    }
                    tail.localRotation=Quaternion.Euler(11*wave-22*load+29*release,0,wave*4);
                    head.localRotation=Quaternion.Euler(-wave*7+load*22,0,-wave*3);
                    return;
                }
                V origin=b.art.position;
                V up=b.art.up;
                float distance=V.ProjectOnPlane(origin-last,up).magnitude;
                if(!sampled||distance>2)distance=0;
                sampled=true;last=origin;
                float dt=Time.deltaTime;
                if(dt>0)pace=Mathf.Lerp(pace,Mathf.Clamp01(distance/(dt*2)),1-Mathf.Exp(-16*dt));
                tread=Mathf.Repeat(tread+distance/1.94f,1);
                float pulse=Mathf.Sin(tread*4*Mathf.PI)*pace;
                body.localPosition=U*(-.036f-.029f*pulse-.151f*load)+F*(-.129f*load+.086f*release);
                body.localRotation=Quaternion.Euler(4*pulse+7*load-4*release,0,hit*9);
                head.localRotation=Quaternion.Euler(12*load-9*release-12*hit-2*pulse,Mathf.Sin(Time.time*1.35f)*4,0);
                jaw.localRotation=Quaternion.Euler(6+release*28+load*13,0,0);
                pendant.localRotation=Quaternion.Euler(-16*pulse+27*load-34*release,0,Mathf.Sin(Time.time*3)*6);
                tail.localRotation=Quaternion.Euler(8*pulse-28*load,Mathf.Sin(Time.time*4)*19,0);
                for(int i=0;i<4;i++){
                    var thigh=legs[i];
                    float phase=Mathf.Repeat(tread+(i==0||i==3?0:.5f),1);
                    float flight=Mathf.Clamp01((phase-.38f)/.62f);
                    float slide=phase<.38f?.19f-phase:.38f*(Mathf.SmoothStep(0,1,flight)-.5f);
                    float stretch=(i<2?1:-1)*load*.17f;
                    var contact=b.art.TransformPoint(new V(seats[i].x,-.916f+.19f*pace*Mathf.Sin(flight*Mathf.PI),seats[i].z+slide*1.94f*pace+stretch));
                    float length=-knees[i].localPosition.y*b.art.lossyScale.y;
                    V step=contact-thigh.position;
                    V half=V.ClampMagnitude(step*.5f,length-.001f);
                    V bend=V.ProjectOnPlane(b.art.forward,step).normalized*((i<2?-1:1)*Mathf.Sqrt(Mathf.Max(0,length*length-half.sqrMagnitude)));
                    thigh.rotation=Quaternion.FromToRotation(-up,half+bend)*b.art.rotation;
                    knees[i].rotation=Quaternion.FromToRotation(-up,half-bend)*b.art.rotation;
                    paws[i].rotation=b.art.rotation;
                }
            }
        }
    }
}
