using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        partial class Rig
        {
            readonly Transform[] shins=new Transform[2],feet=new Transform[2];
            V previous,travel=F;
            float gait,weight,air,landing,fall,lean,gesture;
            bool sampled,touching;
            const float Femur=.39f,Calf=.39f;
            void Boot(Game g,int i,Transform hip){
                g.Carve(hip,-U*.19f,new V(.25f,.42f,.26f),Ink,1);
                var knee=shins[i]=g.Group("Knee",-U*Femur,hip);
                g.Carve(knee,-U*.13f,new V(.236f,.4f,.24f),Bark,1);
                g.Carve(knee,-U*.067f,new V(.28f,.064f,.29f),Gold,6);
                var foot=feet[i]=g.Group("Ankle",-U*Calf,knee);
                g.Carve(foot,F*.055f,new V(.285f,.23f,.426f),"503743",1);
                g.Carve(foot,-U*.082f+F*.061f,new V(.301f,.078f,.443f),Soot,6);
                Bend(i,hip.position-root.up*root.localScale.y*.62f,root.up);
            }
            // Two equal length links. Bend toward the toes within the local gravity frame.
            void Bend(int i,V target,V normal){
                var hip=limbs[i];
                float length=Femur*root.lossyScale.y;
                V delta=target-hip.position;
                float span=Mathf.Clamp(delta.magnitude,.18f,2*length-.001f);
                V axis=delta.sqrMagnitude<.0001f?-root.up:delta.normalized;
                V forward=V.ProjectOnPlane(root.forward,axis);
                if(forward.sqrMagnitude<.001f)forward=V.ProjectOnPlane(root.up,axis);
                V bend=forward.normalized*Mathf.Sqrt(Mathf.Max(0,length*length-.25f*span*span));
                V half=axis*span*.5f;
                hip.rotation=Quaternion.FromToRotation(-root.up,half+bend)*root.rotation;
                shins[i].rotation=Quaternion.FromToRotation(-root.up,half-bend)*root.rotation;
                feet[i].rotation=Quaternion.FromToRotation(root.up,normal)*root.rotation;
            }
            void Perform(Body b){
                float dt=Time.deltaTime;
                var carrier=b.art;
                V up=carrier.up;
                V delta=carrier.position-previous;
                previous=carrier.position;
                if(!sampled||delta.sqrMagnitude>4||dt<=0)delta=O;
                sampled=true;
                V flat=V.ProjectOnPlane(delta,up);
                float pace=dt>0?Mathf.Min(12,flat.magnitude/dt):0;
                float response=1-Mathf.Exp(-16*dt);
                if(flat.sqrMagnitude>.000001f)travel=carrier.InverseTransformDirection(flat.normalized);
                if(!touching&&b.grounded)landing=Mathf.Clamp01(fall/13);
                touching=b.grounded;
                if(dt>0)fall=touching?0:Mathf.Max(0,-V.Dot(delta,up)/dt);
                landing=Mathf.MoveTowards(landing,0,dt*4.6f);
                air=Mathf.Lerp(air,touching?0:1,response);
                weight=Mathf.Lerp(weight,touching?Mathf.Clamp01(pace/2):0,response);
                lean=Mathf.Lerp(lean,Mathf.Clamp(pace*.092f,0,1),response);
                const float stride=2.58f,contact=.347f;
                if(touching)gait=Mathf.Repeat(gait+flat.magnitude/stride,1);
                float step=gait*Mathf.PI*2;
                float swing=Mathf.Cos(step-.89f)*weight;
                V attack=Arc(b.swing,b.attack,out float twist,out float extension);
                V recoil=carrier.InverseTransformDirection(b.recoil);
                float hit=Mathf.Clamp01(b.reaction/.22f);
                hit=hit*hit*(3-2*hit);
                float gestureWeight=Mathf.Clamp01(b.reachTime/.45f);
                root.localPosition=U*(-.045f-.045f*weight*Mathf.Cos(2*step-2)-.14f*landing-.062f*hit)
                    +R*(.038f*swing)+recoil*(.15f*hit)+F*(extension*.24f);
                root.localRotation=Quaternion.Euler(lean*6+landing*13+hit*recoil.z*19,8*swing+twist,-3*swing-6*lean*travel.x-hit*recoil.x*22);
                mask.localRotation=Quaternion.Euler(1.7f*Mathf.Sin(Time.time*2)-lean*4+hit*12,-6*swing,1.8f*Mathf.Cos(Time.time*1.4f));
                legs.localRotation=Quaternion.Euler(0,-11*swing-twist*.42f,swing*2);
                arms.localRotation=Quaternion.Euler(-2*lean,swing*4,2*swing);
                for(int i=0;i<2;i++){
                    int sign=i==0?1:-1;
                    float t=Mathf.Repeat(gait+.5f*i,1);
                    float flight=Mathf.Clamp01((t-contact)/(1-contact));
                    float slide=t<contact?contact*.5f-t:contact*(Mathf.SmoothStep(0,1,flight)-.5f);
                    float lift=Mathf.Sin(flight*Mathf.PI)*weight*(.16f+.15f*lean);
                    V foot=carrier.TransformPoint(R*sign*.135f+travel*(slide*stride*weight));
                    V normal=up;
                    V sole=foot-up*.855f;
                    if(touching&&Physics.Raycast(foot,-up,out var floor,1.38f,~0,QueryTriggerInteraction.Ignore)
                        &&floor.rigidbody!=b.rb&&V.Dot(floor.normal,up)>.46f){
                        sole=floor.point+up*.125f;normal=floor.normal;
                    }
                    V tucked=carrier.TransformPoint(R*sign*.205f-U*(i==0?.58f:.76f)+F*sign*.31f);
                    Bend(i,V.Lerp(sole+up*lift,tucked,air),V.Slerp(normal,up,air));
                    float arm=sign*swing*31-9;
                    float side=sign*(6+air*56);
                    if(i==0){arm+=attack.x-74*extension;side+=attack.z;}
                    else arm-=gestureWeight*76+hit*49;
                    limbs[i+2].localRotation=Quaternion.Euler(arm-air*20-hit*18,i==0?attack.y:hit*12,side);
                    if(i==0){
                        // Let the shoulder roll forward without separating the sleeve from the chest.
                        limbs[2].localPosition=R*.249f+F*(.19f*extension);
                        haft.localRotation=Quaternion.Euler(-arm*.73f-9,0,0);
                    }
                }
                scarf.localRotation=Quaternion.Euler(4+lean*20+air*16+2*Mathf.Sin(Time.time*7),swing*7,0);
                elbows[0].localRotation=Quaternion.Euler(-12+Mathf.Abs(swing)*7,0,0);
                elbows[1].localRotation=Quaternion.Euler(-16-lean*24-gestureWeight*8,0,0);
                for(int i=0;i<2;i++)tails[i].localRotation=Quaternion.Euler(
                    4+lean*17+air*25+(i==0?1:-1)*swing*13,swing*4,(i==0?1:-1)*lean*5);
            }
        }
        void PulseQuest(Body b,Point m){
            b.reachTime=.45f;
            Spark(m.pos+U*.96f,m.action=="rune"?Mint:Gold,8);
        }
    }
}
