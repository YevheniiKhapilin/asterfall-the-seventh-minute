using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        Transform hand,grip,rifle;
        BowRig drawn;
        int wielded=-1;
        float stride,handWeight;
        V previousHand;
        bool trackingHand;
        void MakeGauntlet(Transform root){
            var wrist=Group("Seventh gauntlet",O,root);
            wrist.localRotation=Quaternion.Euler(0,0,23);
            Stroke(wrist,-U*.14f,-U*.69f-F*.33f,.278f,"783D32");
            Stroke(wrist,-U*.15f,-U*.38f-F*.14f,.326f,Soot);
            for(int j=0;j<3;j++){
                V a=-U*(.161f+j*.094f)-F*(.012f+j*.057f);
                Stroke(wrist,a,a-U*.027f-F*.016f,.339f,j==1?Mint:Gold);
            }
            Carve(wrist,-U*.075f,new V(.25f,.31f,.29f),Bark,1);
            for(int i=0;i<4;i++){
                V joint=F*(i*.065f-.089f);
                Stroke(wrist,joint+R*.092f,joint+U*.086f,.089f,i==2?Gold:"A76442");
                Stroke(wrist,joint+U*.086f,joint-R*.092f,.082f,"733B31");
            }
            Stroke(wrist,-R*.115f-U*.12f-F*.05f,-R*.087f+U*.044f-F*.095f,.112f,"C57B48");
            Gem(wrist,-U*.205f-F*.214f,.1f,Gold);
            Gem(wrist,-U*.205f-F*.25f,.062f,Mint);
        }
        void Hands(){
            var cam=eye.transform;
            bool show=first&&panel==""&&!building&&me.live;
            if(show){
                // Keep the entire view model on this side of walls, including the long lance.
                V p=cam.position;
                show=(CameraStop(p,p+cam.forward*.49f)-p).sqrMagnitude>.47f*.47f;
            }
            if(!show){trackingHand=false;handWeight=0;if(hand)hand.gameObject.SetActive(false);return;}
            if(!hand||hand.parent!=stage){
                hand=Group("First person",O);wielded=-1;rifle=null;grip=null;
                MakeGauntlet(hand);
            }
            hand.gameObject.SetActive(true);
            var b=me;
            int n=b.attack>0?b.swing:b.weapon;
            if(n==Rifle){
                if(!rifle){rifle=Group("Service rifle",O,hand);WeaponArt(rifle,Rifle);}
            }else if(wielded!=n){
                if(grip){grip.gameObject.SetActive(false);Destroy(grip.gameObject);}
                grip=Group("Primary",O,hand);drawn=WeaponArt(grip,n);wielded=n;
            }
            if(rifle)rifle.gameObject.SetActive(n==Rifle);
            if(grip)grip.gameObject.SetActive(n!=Rifle);
            if(n!=Rifle)drawn?.Draw(b.attack);
            bool book=Tome(n),bow=Bow(n),gun=n==Rifle||n==11;
            float size=book?.173f:n==3?.098f:bow?.121f:n==8?.143f:.135f;
            // Drive the gait with real ground displacement, including strafing on a wall.
            V location=b.rb.transform.position;
            float distance=V.ProjectOnPlane(location-previousHand,b.up).magnitude;
            if(!trackingHand||!b.grounded||distance>1.8f)distance=0;
            trackingHand=true;previousHand=location;
            float pace=Time.deltaTime>0?Mathf.Clamp01(distance/Time.deltaTime*.31f):0;
            handWeight=Mathf.Lerp(handWeight,pace,1-Mathf.Exp(-16*Time.deltaTime));
            float walking=reducedMotion?0:handWeight;
            stride=Mathf.Repeat(stride+distance*1.41f,Mathf.PI*2);
            float sway=Mathf.Sin(stride)*walking;
            float bob=Mathf.Cos(stride*2)*walking;
            float flinch=Mathf.Clamp01(b.reaction/.22f)*(reducedMotion?.22f:1);
            float casting=Mathf.Sin(Mathf.PI*Mathf.Clamp01(b.reachTime/.45f));
            var arc=Arc(n,b.attack,out float twist,out float extension);
            V start=new V(bow?.089f:book?.103f:.115f,book?-.116f:bow?-.063f:-.084f,.202f);
            V angles=book?new V(-7,-16,-7):bow?new V(-6,-18,-16):
                gun?new V(-8,-18,-6):n==8?new V(-15,-12,14):new V(n==3?-35:-47,-12,11);
            float action=b.attack>0?Mathf.Clamp01(b.attack/recovery[n]):0;
            float impulse=gun?Mathf.Pow(action,5):0;
            start+=new V(sway*.005f+twist*.00058f,(reducedMotion?0:.002f*Mathf.Sin(Time.time*1.67f))+bob*.003f-flinch*.02f-casting*.041f,
                extension*size-impulse*.021f);
            angles+=arc*(book?.25f:bow?.19f:gun?.22f:.59f)+new V(9*flinch,0,sway*2+9*flinch);
            // Preserve the silhouette at narrow aspect ratios without changing attack direction.
            float scale=Mathf.Clamp(eye.aspect/1.5f,.64f,1);
            start.x*=scale;hand.localScale=V.one*size*scale;
            hand.SetPositionAndRotation(cam.position+cam.rotation*start,cam.rotation*Quaternion.Euler(angles));
        }
    }
}
