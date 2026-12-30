using UnityEngine;
using V=UnityEngine.Vector3;
using static Liminal.Game.Wash;

namespace Liminal
{
    public partial class Game
    {
        partial class Rig
        {
            readonly Transform[] elbows=new Transform[2],tails=new Transform[2];
            readonly int[] hipPins=new int[2],kneePins=new int[2],ankles=new int[2],upper=new int[2],lower=new int[2],hem=new int[2],lids=new int[2];
            CastMesh suit;
            int collar,skull,hips,chest,colour;
            const int iron=0x26202c,boot=0x493039,flax=0xf2daac,ochre=0xe6a348,hide=0x8a4930,skinTone=0xc67c54;
            void Wayfarer(Game g,string cloth){
                world=g;colour=System.Convert.ToInt32(cloth,16);
                suit=new CastMesh(root);
                arms.localPosition=U*.482f;
                hips=suit.Joint(legs,O);chest=suit.Joint(arms,arms.localPosition);
                mask=g.Group("Face",U*.718f,root);skull=suit.Joint(mask,mask.localPosition);
                scarf=g.Group("Rain mantle",U*.547f,root);collar=suit.Joint(scarf,scarf.localPosition);
                for(int i=0;i<2;i++){
                    int s=i==0?1:-1;
                    V hip=R*(s*.119f)-U*.096f, shoulder=U*.482f+R*(s*.249f);
                    limbs[i]=g.Group("Thigh",hip,legs);
                    shins[i]=g.Group("Knee",-U*Femur,limbs[i]);
                    feet[i]=g.Group("Ankle",-U*Calf,shins[i]);
                    limbs[i+2]=g.Group("Shoulder",R*(s*.249f),arms);
                    elbows[i]=g.Group("Elbow",-U*.313f,limbs[i+2]);
                    tails[i]=g.Group("Split hem",R*(s*.11f)-F*.15f-U*.036f,legs);
                    hipPins[i]=suit.Joint(limbs[i],hip);
                    kneePins[i]=suit.Joint(shins[i],hip-U*Femur);
                    ankles[i]=suit.Joint(feet[i],hip-U*(Femur+Calf));
                    upper[i]=suit.Joint(limbs[i+2],shoulder);lower[i]=suit.Joint(elbows[i],shoulder-U*.313f);
                    hem[i]=suit.Joint(tails[i],tails[i].localPosition);
                    var p=new V(-s*.055f,.831f,.116f);
                    eyes[i]=g.Group("Lid",p-mask.localPosition,mask);lids[i]=suit.Joint(eyes[i],p);
                }
                DressMantle(0);Equip(0);
            }
            static Ring Level(float y,float rx,float rz,float z=0,float x=0,float mix=0)=>new Ring(new V(x,y,z),rx,rz,mix);
            void CutCoat(int style){
                if(!suit.Begin((style<<24)|colour))return;
                int dye=style==1?0x227e73:style==2?0xa64a24:style==3?0x334a63:colour;
                int trim=style==3?0x86efd2:style==1?flax:ochre;
                var m=suit;
                m.Loft(hips,chest,0x293345,Linen,18,R,F,
                    Level(-.158f,.17f,.119f),Level(-.091f,.219f,.16f),Level(.05f,.182f,.134f),
                    Level(.153f,.16f,.12f,0,0,.24f),Level(.264f,.195f,.15f,0,0,.64f),
                    Level(.389f,.236f,.171f,.007f,0,1),Level(.486f,.262f,.14f,0,0,1),
                    Level(.538f,.186f,.122f,0,0,1),Level(.568f,.117f,.11f,0,0,1));
                m.Form(hips,boot,Leather,18,Level(-.027f,.213f,.161f),Level(.058f,.196f,.151f),Level(.075f,.192f,.147f));
                m.Form(hips,ochre,Brass,18,Level(.055f,.2f,.154f),Level(.068f,.198f,.153f));
                m.Oval(hips,ochre,Brass,F*.16f+U*.021f,.055f,.046f,.013f);
                m.Oval(hips,iron,Leather,F*.173f+U*.021f,.034f,.028f,.009f);
                for(int s=-1;s<=1;s+=2){
                    V[] a={new V(-.183f,.514f,s*.122f),new V(-.104f,.4f,s*.176f),new V(.012f,.28f,s*.164f),new V(.09f,.15f,s*.123f),new V(.174f,.033f,s*.093f)};
                    for(int j=1;j<a.Length;j++){
                        m.Stroke(0,boot,Leather,a[j-1],a[j],.041f,.04f,9);
                        m.Stroke(0,flax,Linen,a[j-1]+F*(s*.012f),a[j]+F*(s*.012f),.034f,.033f,9);
                    }
                    m.Oval(0,ochre,Brass,a[2]+F*(s*.041f),.045f,.055f,.018f);
                    m.Oval(0,iron,Leather,a[2]+F*(s*.058f),.032f,.037f,.014f);
                    m.Oval(0,0x98ffe8,Wash.Light,a[2]+F*(s*.07f),.011f,.023f,.009f);
                }
                m.Form(hips,hide,Leather,13,Level(-.226f,.053f,.049f,-.044f,.222f),Level(-.18f,.107f,.112f,-.041f,.239f),
                    Level(-.078f,.096f,.117f,-.04f,.236f),Level(-.048f,.061f,.081f,-.04f,.229f));
                m.Form(hips,boot,Leather,12,Level(-.105f,.101f,.116f,-.043f,.24f),Level(-.042f,.094f,.109f,-.04f,.238f),Level(.042f,.054f,.086f,-.02f,.209f));
                m.Stroke(hips,ochre,Brass,new V(.218f,.045f,-.118f),new V(.252f,-.098f,-.177f),.011f,.01f);
                m.Oval(hips,ochre,Brass,new V(.252f,-.135f,-.174f),.04f,.051f,.027f);
                m.Form(0,skinTone,Skin,12,Level(.55f,.101f,.089f),Level(.77f,.078f,.091f));
                m.Form(0,iron,Linen,18,Level(.50f,.143f,.136f),Level(.56f,.223f,.202f,-.02f),Level(.638f,.172f,.183f,-.03f));
                // The hood folds into a roll below the ear. Its lining shows from behind.
                m.Form(0,dye,Linen,20,Level(.39f,.08f,.055f,-.169f),Level(.463f,.155f,.091f,-.162f),
                    Level(.54f,.219f,.099f,-.145f),Level(.63f,.187f,.1f,-.122f),Level(.654f,.146f,.079f,-.105f));
                m.Form(0,dye,Linen,20,Level(.51f,.134f,.174f),Level(.579f,.203f,.199f),Level(.618f,.18f,.189f),
                    Level(.645f,.172f,.172f),Level(.673f,.14f,.145f));
                m.Form(0,trim,Brass,18,Level(.59f,.201f,.202f),Level(.604f,.194f,.199f));
                m.Form(collar,dye,Linen,16,Level(.215f,.052f,.10f,-.098f,-.321f),Level(.289f,.128f,.205f,-.044f,-.263f),
                    Level(.376f,.193f,.222f,-.018f,-.209f),Level(.484f,.208f,.211f,-.009f,-.178f),
                    Level(.545f,.166f,.192f,0,-.153f),Level(.598f,.101f,.15f,0,-.115f));
                // Brass repair stitches on the diagonal edge of the storm cape.
                for(int j=0;j<6;j++){
                    V stitch=new V(-.145f-.033f*j,.502f-.035f*j,.192f-.011f*j);
                    m.Stroke(collar,flax,Linen,stitch,stitch+new V(-.006f,-.027f,0),.005f,.005f,5);
                }
                m.Form(collar,trim,Linen,16,Level(.268f,.122f,.196f,-.054f,-.276f),Level(.289f,.14f,.214f,-.044f,-.263f));
                for(int i=0;i<2;i++)FitLimbs(i,dye,trim,style);
                Portrait();m.Finish();
            }
            void FitLimbs(int i,int dye,int trim,int style){
                int s=i==0?1:-1;
                float x=.119f*s,a=.249f*s;
                var m=suit;
                m.Loft(hipPins[i],kneePins[i],0x38313d,Linen,12,R,F,
                    Level(-.516f,.072f,.078f,0,x,1),Level(-.468f,.084f,.097f,0,x,.47f),Level(-.412f,.096f,.105f,0,x),
                    Level(-.326f,.105f,.117f,0,x),Level(-.193f,.119f,.131f,.003f,x),Level(-.071f,.105f,.112f,0,x));
                m.Form(kneePins[i],boot,Leather,13,Level(-.883f,.084f,.079f,0,x),Level(-.78f,.075f,.082f,0,x),
                    Level(-.637f,.098f,.104f,-.014f,x),Level(-.553f,.096f,.099f,0,x),Level(-.489f,.079f,.088f,.01f,x));
                m.Form(kneePins[i],hide,Leather,12,Level(-.605f,.101f,.117f,0,x),Level(-.551f,.111f,.12f,0,x));
                m.Oval(kneePins[i],style>1?ochre:hide,style>1?Brass:Leather,new V(x,-.503f,.074f),.074f,.084f,.033f);
                for(int j=0;j<3;j++)m.Stroke(kneePins[i],ochre,Brass,new V(x-.05f,-.65f-.05f*j,.082f),new V(x+.05f,-.659f-.05f*j,.082f),.008f,.009f);
                m.Form(ankles[i],iron,Leather,14,Level(-.999f,.095f,.166f,.062f,x),Level(-.968f,.109f,.184f,.068f,x),Level(-.945f,.11f,.177f,.068f,x));
                m.Form(ankles[i],boot,Leather,14,Level(-.95f,.107f,.179f,.066f,x),Level(-.905f,.103f,.177f,.069f,x),
                    Level(-.872f,.095f,.153f,.052f,x),Level(-.823f,.086f,.095f,.016f,x));
                m.Oval(ankles[i],hide,Leather,new V(x,-.907f,.177f),.095f,.052f,.075f);
                m.Loft(lower[i],upper[i],0x364059,Linen,13,R,F,
                    Level(.09f,.073f,.072f,0,a),Level(.156f,.081f,.082f,0,a,.25f),Level(.205f,.077f,.091f,0,a,.76f),
                    Level(.26f,.09f,.096f,0,a,1),Level(.401f,.102f,.114f,0,a,1),Level(.47f,.114f,.127f,0,a,1),Level(.535f,.064f,.081f,0,a,1));
                m.Form(lower[i],hide,Leather,12,Level(-.085f,.06f,.055f,0,a),Level(.047f,.079f,.084f,0,a),
                    Level(.131f,.096f,.094f,0,a),Level(.156f,.086f,.091f,0,a));
                m.Form(lower[i],trim,Brass,12,Level(-.061f,.066f,.067f,0,a),Level(-.023f,.073f,.074f,0,a));
                m.Oval(lower[i],boot,Leather,new V(a,-.117f,.014f),.068f,.087f,.079f);
                for(int j=0;j<4;j++)m.Oval(lower[i],hide,Leather,new V(a-s*.026f,-.067f-j*.032f,.064f),.052f,.022f,.028f,7);
                m.Oval(lower[i],hide,Leather,new V(a-s*.052f,-.088f,.012f),.032f,.048f,.034f);
                int folds=style==0?1:style;
                for(int j=0;j<folds;j++){
                    float y=.411f-.071f*j,p=a+(.018f+j*.018f)*s;
                    m.Form(upper[i],style>=2?(style==2?0xaa582b:0x445470):dye,style>=2?Brass:Linen,14,
                        Level(y-.039f,.131f,.146f,0,p),Level(y+.022f,.132f,.144f,0,p),Level(y+.107f,.098f,.116f,0,p),Level(y+.139f,.037f,.069f,0,p));
                    m.Form(upper[i],trim,Brass,14,Level(y-.04f,.135f,.149f,0,p),Level(y-.023f,.134f,.149f,0,p));
                    m.Oval(upper[i],trim,Brass,new V(p,y+.008f,.143f),.016f,.018f,.012f,6);
                }
                float end=i==0?-.38f:-.475f;
                m.Form(hem[i],dye,Linen,12,Level(end,.048f,.028f,-.234f,.196f*s),Level(end+.063f,.099f,.038f,-.211f,.165f*s),
                    Level(-.231f,.108f,.041f,-.179f,.139f*s),Level(-.113f,.102f,.039f,-.142f,.123f*s),Level(.011f,.09f,.032f,-.115f,.097f*s));
                m.Form(hem[i],trim,Linen,12,Level(end+.043f,.089f,.042f,-.224f,.177f*s),Level(end+.059f,.104f,.042f,-.212f,.166f*s));
            }

            void Portrait(){
                var m=suit;
                const int hairInk=0x291e27,hairEdge=0x693a31;
                m.Form(skull,skinTone,Skin,20,Level(.684f,.044f,.054f,.048f),Level(.72f,.08f,.089f,.024f),
                    Level(.776f,.116f,.108f,.015f),Level(.809f,.125f,.124f,.005f),Level(.841f,.12f,.119f,.003f),
                    Level(.878f,.123f,.127f),Level(.928f,.114f,.126f,-.004f),Level(.963f,.092f,.086f));
                m.Form(skull,hairInk,Hair,20,Level(.724f,.104f,.072f,-.09f),Level(.807f,.144f,.112f,-.062f),
                    Level(.894f,.144f,.146f,-.018f),Level(.948f,.136f,.147f,-.014f),Level(.989f,.116f,.112f,-.014f,-.022f),
                    Level(1.007f,.066f,.065f,0,-.041f));
                for(int i=0;i<2;i++){
                    int s=i==0?-1:1;
                    m.Oval(skull,skinTone,Skin,new V(s*.123f,.795f,.015f),.027f,.047f,.024f);
                    m.Oval(skull,ochre,Brass,new V(s*.137f,.756f,.034f),.012f,.02f,.009f,7);
                    V e=new V(s*.054f,.83f,.114f);
                    m.Oval(lids[i],iron,Skin,e,.044f,.021f,.013f);
                    m.Oval(lids[i],flax,Skin,e+F*.006f-U*.002f,.033f,.014f,.014f);
                    m.Oval(lids[i],0x293d39,Skin,e+F*.015f,.015f,.015f,.009f);
                    m.Oval(lids[i],flax,Wash.Light,e+F*.024f+U*.005f-R*.004f,.004f,.004f,.003f,6);
                    m.Stroke(skull,iron,Hair,e+new V(-s*.032f,.024f,.012f),e+new V(s*.036f,i==0?.045f:.035f,-.012f),.009f,.006f);
                    m.Stroke(skull,0x96442f,Skin,e+new V(s*.006f,-.031f,.006f),e+new V(s*.034f,-.026f,-.009f),.003f,.006f);
                    for(int j=0;j<4;j++){
                        float z=.087f-j*.056f;
                        V p=new V(.117f*s,.91f,z);
                        m.Stroke(skull,j==0?hairEdge:hairInk,Hair,p,p+new V(s*.03f,-.14f-j*.016f,-.038f),.038f,.005f,9);
                    }
                }
                m.Form(skull,0xd18c60,Skin,8,Level(.777f,.021f,.021f,.13f),Level(.792f,.019f,.021f,.142f),Level(.856f,.009f,.009f,.117f));
                m.Stroke(skull,0x72332c,Skin,new V(-.032f,.749f,.118f),new V(.034f,.753f,.118f),.004f,.003f);
                for(int j=0;j<6;j++){
                    var start=new V(-.108f+j*.032f,.951f-.003f*j,.091f);
                    var end=new V(-.046f+j*.031f,.902f-.022f*Mathf.Sin(j*1.52f),.128f-.006f*j);
                    m.Stroke(skull,j%3==0?hairEdge:hairInk,Hair,start,end,.039f,.004f,10);
                }
                for(int j=-4;j<=4;j++){
                    var p=new V(.028f*j,.923f,-.136f+j*j*.0028f);
                    var q=p+new V(.041f,-.204f-.039f*Mathf.Cos(j*1.52f),.021f);
                    m.Stroke(skull,j%3==1?0x4e2d2c:hairInk,Hair,p,q,.041f,.005f,8);
                    m.Stroke(skull,hairEdge,Hair,p-F*.041f,q-F*.004f,.005f,.002f,5);
                }
                for(int j=0;j<5;j++){
                    var forelock=new V(-.053f+j*.018f,.973f,.055f);
                    var swept=forelock+new V(.105f-.007f*j,.049f-.009f*j,.038f);
                    m.Stroke(skull,hairInk,Hair,forelock,swept,.036f,.026f,9);
                    m.Stroke(skull,j==0?hairEdge:hairInk,Hair,swept,swept+new V(.073f,-.067f,.024f),.026f,.003f,9);
                }
                m.Stroke(skull,ochre,Brass,new V(-.141f,.889f,.053f),new V(-.132f,.94f,-.04f),.01f,.009f);
            }
        }
    }
}
