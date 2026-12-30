using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        const string Bark="493934", Soot="251D23", Thatch="625051",Bone="E2C899",Moss="878256";
        // Join two local points with a tapered limb or a straight timber.
        Transform Stroke(Transform parent,V start,V end,float radius,string colour,int profile=6)
        {
            var t=Carve(parent,(start+end)*.5f,new V(radius,(end-start).magnitude+.025f,radius),colour,profile);
            t.localRotation=Quaternion.FromToRotation(U,(end-start).normalized);return t;
        }
        void Thorn(Transform parent,V a,V direction,float width,int count)
        {
            V b=a+direction;
            Stroke(parent,a,b,width,count>1?Bark:Soot,2);
            if(count<=1)return;
            V next=Quaternion.Euler(Dice(-32,31),Dice(-24,22),Dice(-42,45))*direction*.84f;
            Thorn(parent,b,next,width*.69f,count-1);
            Thorn(parent,b,Quaternion.Euler(12,75,47)*next*.73f,width*.56f,count-1);
        }
        void Tree(V p,float size)
        {
            Transform root=Group("Gallows pine",p);
            var trunk=root.gameObject.AddComponent<CapsuleCollider>();
            trunk.height=4;trunk.center=U*2;trunk.radius=.46f;
            root.localScale=V.one*size;root.Rotate(0,Dice(0,359),0);
            V a=O;
            for(int i=0;i<5;i++){
                V b=a+U*(1.17f-i*.11f)+R*(i%2==0?.41f:-.24f)+F*.13f;
                Stroke(root,a-U*.14f,b+U*.16f,.74f-i*.115f,Bark,2);
                for(int s=0;s<2;s++){
                    V v=Quaternion.AngleAxis(i*87+s*157,U)*R;
                    if(i==0){Stroke(root,U*.77f,v*1.1f-U*.12f,.37f,Soot,2);continue;}
                    var tip=b+v*(2.15f-.23f*i)+U*(.33f*i-.72f);
                    Stroke(root,a,tip,.21f,Bark,2);
                    Thorn(root,tip,(v*.35f+U*.78f)*.77f,.14f,2);
                    if(i>=2){
                        Carve(root,tip+U*.28f,new V(1.72f,1.94f,1.56f),i==2?"395145":"54623F",7).Rotate(12,i*53,14);
                        if((s+i)%2==1){
                            Stroke(root,tip,tip-U*.67f,.047f,Soot);
                            Gem(root,tip-U*.82f,.24f,Gold);
                        }
                    }
                }
                a=b;
            }
            Thorn(root,a,R*.57f+U*.97f,.21f,4);
            for(int i=0;i<4;i++){
                float r=4.37f-.83f*i;
                var cone=Carve(root,a+U*(i*.64f-.6f)+R*(.23f*i),new V(r,2.76f,r),i==3?"889058":i==2?"636F46":i==1?"43533C":"303F38",7);
                cone.Rotate(4,21*i,i*7-13);
            }
            for(int i=0;i<7;i++){
                var d=Quaternion.AngleAxis(i*51,U)*R;
                Stroke(root,d*.4f,d*1.23f+U*Dice(.17f,.8f),.27f,Moss,0);
            }
        }
        void House(V p,float yaw,float size)
        {
            var t=Group("The watchmaker's house",p);t.Rotate(0,yaw,0);t.localScale=V.one*size;
            var shell=Shape(t,U*2,new V(4,4,3.8f),"BF9D6B",PrimitiveType.Cube,true);shell.Rotate(0,0,-4);
            for(int i=-1;i<=1;i+=2){
                V top=U*7.9f+R*.9f,eave=R*i*2.7f+U*3.53f;
                V ridge=top-eave;
                for(int j=0;j<7;j++){
                    var row=Shape(t,V.Lerp(eave,top,(j+.44f)/7),new V(.28f,ridge.magnitude/6,5.6f-j*.145f),j%2==0?Thatch:Bark,PrimitiveType.Cube,true);
                    row.localRotation=Quaternion.FromToRotation(U,ridge.normalized);
                }
                Stroke(t,top-F*2.36f,eave-F*2.82f,.24f,Soot);
                Stroke(t,R*1.94f*i-F*1.99f,R*1.94f*i+U*4-F*1.99f+R*.3f,.23f,Bark);
                for(int j=0;j<2;j++){
                    var q=U*(1.42f+j*1.6f)-F*2.02f+R*(i*1.36f+.13f*j);
                    Shape(t,q,new V(.85f,1.18f,.12f),Soot);
                    Shape(t,q-F*.08f,new V(.63f,.99f,.09f),Gold,PrimitiveType.Cube,false,true);
                    Shape(t,q-F*.16f,new V(.074f,1.1f,.12f),Bark);
                    Shape(t,q-F*.15f,new V(.73f,.08f,.1f),Bark);
                }
            }
            for(int j=0;j<9;j++)Shape(t,U*(4+j*.38f)+R*(.18f+j*.085f),new V(4.35f-.47f*j,.4f,3.9f),"997652");
            Shape(t,U*1.17f-F*2,new V(1.3f,2.34f,.23f),Soot).Rotate(0,0,-4);
            Gem(t,U*1.27f+R*.4f-F*2.24f,.13f,Gold);
            var clockFace=Group("Broken clock",U*5.18f-F*2.12f+R*.46f,t);
            var face=Carve(clockFace,O,new V(1.54f,.22f,1.54f),Bone,6);face.Rotate(90,0,0);
            Hoop(clockFace,-F*.15f,.78f,Soot,16);
            Stroke(clockFace,-F*.2f,U*.52f-F*.2f,.095f,Soot);
            Stroke(clockFace,-F*.2f,-R*.36f-U*.26f-F*.2f,.11f,Soot);
            var stack=Shape(t,R*1.9f+U*6.2f+F,new V(.74f,4,.72f),Bark);
            stack.Rotate(0,0,-11);
            Stroke(t,U*7.5f+R,U*9.7f+R*.6f,.12f,Soot);
            Carve(t,U*9.29f+R*.09f,new V(1.59f,.61f,.1f),Red,3);
        }
        readonly RaycastHit[] viewHits=new RaycastHit[32];
        float zoom=7.4f,zoomGoal=7.4f,armLength=24,shoulderRoom=.65f;
        const float ArmRail=.4f, ExtraRoom=.65f;
        bool closeView;

        // Sweep from inside the hero capsule, including the offset to the shoulder.
        // Cover all four near-plane corners, even on a wide-aspect display.
        V CameraStop(V source,V destination){
            var v=destination-source;float length=v.magnitude;
            if(length<.0001f)return source;
            float half=Mathf.Tan(eye.fieldOfView*Mathf.Deg2Rad*.5f)*eye.nearClipPlane;
            float radius=Mathf.Max(.18f,Mathf.Sqrt(half*half*(1+eye.aspect*eye.aspect)+eye.nearClipPlane*eye.nearClipPlane)+.045f);
            V dir=v/length;
            var hits=viewHits;
            int n=Physics.SphereCastNonAlloc(source,radius,dir,hits,length,~0,QueryTriggerInteraction.Ignore);
            if(n==hits.Length){
                hits=Physics.SphereCastAll(source,radius,dir,length,~0,QueryTriggerInteraction.Ignore);
                n=hits.Length;
            }
            for(int j=0;j<n;j++){
                var h=hits[j];
                if(h.rigidbody){
                    var relay=h.rigidbody.GetComponent<CollisionRelay>();
                    if(relay&&relay.body!=null&&relay.body.kind!=4)continue;
                }
                float safe=Mathf.Max(0,h.distance-.04f);
                if(safe>=length)continue;
                length=safe;
#if ASTER_QA || UNITY_EDITOR
                if(traceCamera)cameraBlock=h.collider;
#endif
            }
            return source+dir*length;
        }
        void Follow()
        {
            zoom=Mathf.Lerp(zoom,zoomGoal,1-Mathf.Exp(-8*Time.unscaledDeltaTime));
            float high=first?0:Mathf.InverseLerp(6,23,zoom);
            float tilt=Mathf.Lerp(pitch,58,high);
            var facing=Quaternion.LookRotation(heading,axis)*Quaternion.Euler(tilt,0,0);
            eye.fieldOfView=Mathf.Lerp(67,36,high);
            V body=me.rb.transform.position;
            V anchor=CameraStop(body,body+axis*.56f);
            V view=anchor;
            if(!first){
                // Keep the boom inside the hero's shoulder width. An open shoulder
                // can move sideways, never reach farther around a corner.
                var rail=anchor+facing*new V(ArmRail,.55f,-zoom);
                var core=CameraStop(body,CameraStop(anchor,rail));
                var right=facing*R;
                float fraction=Mathf.Clamp01(V.Dot(anchor-core,facing*F)/zoom);
                var side=CameraStop(core,core+right*(ExtraRoom*fraction));
                shoulderRoom=Mathf.Min((side-core).magnitude,shoulderRoom+Time.unscaledDeltaTime*4);
                var target=core+right*shoulderRoom;
                var stop=CameraStop(body,CameraStop(anchor,target));
                var offset=stop-body;
                armLength=Mathf.Min(offset.magnitude,armLength+Time.unscaledDeltaTime*13);
                // The interpolated view must still pass both direct sweeps.
                view=CameraStop(body,CameraStop(anchor,body+offset.normalized*armLength));
            }
            // Forward depth determines how much of the reticle the hat covers.
            // Keep a small release band to avoid toggling the rig against uneven stone.
            float depth=V.Dot(body-view,facing*F);
            closeView=depth<(closeView?2.28f:2.08f);
            eye.transform.SetPositionAndRotation(view,facing);
        }
    }
}
