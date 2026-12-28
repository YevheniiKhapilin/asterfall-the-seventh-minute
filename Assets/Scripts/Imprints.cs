using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        void Caste(Transform t,int caste,int morph,string accent){
            // The profile telegraphs the secondary attack even without colour.
            for(int s=-1;s<=1;s+=2){
                V side=R*s;
                V brow=side*.19f+U*.54f+F*.38f;
                V end=brow+U*(.56f+.12f*morph)+side*.36f;
                if(caste==0){
                    Stroke(t,brow,end,.079f,Soot);
                    Gem(t,end,.245f,accent);Gem(t,end+F*.12f,.096f,Bone);
                }else if(caste==1){
                    Stroke(t,brow-side*.15f,end+side*.38f,.285f,accent,2);
                    Stroke(t,brow-U*.94f,brow-U*1.23f+side*.82f,.187f,Bone,2);
                }else if(caste==2){
                    V neck=side*.29f-U*.24f+F*.56f;
                    V tip=neck-U*.72f+F*.42f;
                    Stroke(t,neck,tip,.21f,Bone);Stroke(t,tip,tip+U*.23f+F*.27f,.132f,accent);
                    Carve(t,brow,new V(.36f,.42f,.45f),accent,5);
                }else if(caste==3){
                    V horn=end-U*.43f+F*.17f;
                    Stroke(t,brow,horn,.26f,Gold);
                    Carve(t,horn,new V(.55f,.52f,.36f),accent,5);
                    Gem(t,horn+F*.195f,.19f,Soot);
                }else if(caste==4){
                    for(int i=0;i<3;i++){
                        V vane=brow+side*(.45f+i*.21f)+U*(.9f-i*.35f);
                        Stroke(t,brow,vane,.23f,i==1?Bone:accent,2);
                    }
                }else{
                    Stroke(t,brow,end,.095f,Gold);
                    Stroke(t,end,U*1.44f+F*.39f,.075f,accent);
                    Stroke(t,end,side*.79f+U*.08f+F*.65f,.077f,Bone);
                }
            }
            if(caste==5)Gem(t,U*1.06f+F*.45f,.34f,accent);
        }
        void Dart(Body b){
            int n=b.species%6;
            var t=b.art;
            Gem(t,O,.41f,Red).Rotate(90,0,0);
            b.core=Gem(t,F*.21f,.295f,Light).GetComponent<Renderer>();
            for(int j=0;j<2+n%3;j++){
                var d=Quaternion.AngleAxis(j*360f/(2+n%3),F)*U;
                Stroke(t,d*.28f-F*(n<3?.69f:.29f),F*.32f,.11f,trims[n],2);
            }
            if(n>=3)Hoop(t,-F*.14f,.34f,Gold,8);
            b.trail=b.rb.gameObject.AddComponent<TrailRenderer>();
            b.trail.sharedMaterial=Paint("EF6135",true);b.trail.time=.25f;b.trail.minVertexDistance=.09f;
            b.trail.startWidth=.23f;b.trail.endWidth=.005f;b.trail.numCapVertices=3;
        }
        void SpinDart(Body b){
            if(b.morph==0&&b.reflected==b.enemyShot){
                b.reflected=!b.enemyShot;
                b.trail.sharedMaterial=Paint(b.enemyShot?"EF6135":Mint,true);
                b.core.sharedMaterial=Paint(b.enemyShot?Light:Mint,true);
            }
            V dir=b.rb.isKinematic?b.nextPos-b.pos:b.rb.linearVelocity;
            if(dir.sqrMagnitude>.0001f)
                b.art.rotation=Quaternion.FromToRotation(F,dir.normalized)*Quaternion.AngleAxis(clock*380,F);
        }
        void SealFlash(V point,V dir,int mode){
            var t=Group("Gravity imprint",point);
            t.rotation=Quaternion.FromToRotation(F,-dir);
            int rays=3+mode;
            string dye=mode%2==0?Gold:Mint;
            Hoop(t,O,.95f,dye,18);
            for(int j=0;j<rays;j++){
                V a=Quaternion.AngleAxis(j*360f/rays,F)*U;
                Stroke(t,a*.54f,Quaternion.AngleAxis(12,F)*a*1.46f,.092f,dye,2);
                Gem(t,a*.89f,.097f,Light);
            }
            t.gameObject.AddComponent<Imprint>().inward=mode==1||mode==5||mode==7;
        }
    }
    sealed class Imprint:MonoBehaviour
    {
        public bool inward;
        float age;
        void Update(){
            age+=Time.deltaTime*2.35f;
            if(age>=1){Destroy(gameObject);return;}
            transform.Rotate(0,0,Time.deltaTime*(inward?-190:190));
            transform.localScale=V.one*Mathf.Lerp(.16f,1.52f,inward?1-age:age);
        }
    }
}
