using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        // The entire party samples the same front using host time and world position.
        const float spacing=178f, speedOfFront=2.4f;
        static readonly V normalOfFront=new V(.28f,0,1).normalized;
        static readonly V across=V.Cross(V.up,normalOfFront);
        Transform stormCurtain,reticle;
        readonly Transform[] streamers=new Transform[42];
        float Front(V p)=>Mathf.Repeat(V.Dot(p,normalOfFront)-clock*speedOfFront+(game.seed%131)+89,spacing)-89;
        float Pressure(V p){
            if(p.y>47||p.y< -6||p.sqrMagnitude<29*29||Mathf.Abs(p.x)<22&&p.z<0&&p.z> -138)return 0;
            return Mathf.SmoothStep(0,1,Mathf.Clamp01((23-Mathf.Abs(Front(p)))/11));
        }
        V Gust(V p){
            float amount=Pressure(p);
            if(amount==0)return O;
            float wave=Mathf.Sin(clock*.48f+p.x*.018f);
            return amount*(across*(12+4*wave)+U*(9+6*wave));
        }
        void WeatherForce(Body b){
            if(b.human&&b.anchored||b.gravity.sqrMagnitude<.001f||b.stun>0)return;
            V flow=Gust(b.pos);
            if(flow.sqrMagnitude<.001f||b.human&&UnderRoof(b.pos))return;
            float factor=b.kind==3?.17f:b.kind==2?.55f:b.human&&b.grounded?.27f:b.kind==5?.66f:1;
            if(b.human)factor*=Stats(b).Drag;
            b.rb.AddForce(flow*factor,ForceMode.Acceleration);
        }
        bool PathOpen(int id)=>stormWays[id]&&Mathf.Abs(Front(stormWays[id].position))<23;
        readonly Transform[] stormWays=new Transform[16];
        readonly float[] fadeAt=new float[16];
        void WeatherArt(){
            for(int i=0;i<CountSites;i++){
                var bridge=stormWays[i];if(!bridge)continue;
                if(PathOpen(i))fadeAt[i]=clock+3;
                bool on=clock<fadeAt[i];
                if(bridge.gameObject.activeSelf!=on)bridge.gameObject.SetActive(on);
            }
            if(me==null||!playing)return;
            if(!stormCurtain){
                stormCurtain=Group("Walking storm",O);
                for(int i=0;i<streamers.Length;i++){
                    var t=streamers[i]=Group("Rain of brass",O,stormCurtain);
                    Stroke(t,-U*(2+i%4),U*(3+i%5),.053f,i%3==0?Gold:Mint);
                    Gem(t,O,.16f+i%4*.065f,i%3==0?Gold:Mint);
                }
            }
            var p=me.pos;
            bool outside=!UnderRoof(p);
            if(stormCurtain.gameObject.activeSelf!=outside)stormCurtain.gameObject.SetActive(outside);
            if(!outside)return;
            stormCurtain.position=p-normalOfFront*Front(p)-U*p.y;
            for(int i=0;i<streamers.Length;i++){
                float a=i*2.39f+clock*.91f;
                streamers[i].localPosition=across*(Mathf.Repeat(i*9.3f+clock*5,130)-65)+normalOfFront*Mathf.Sin(a)*7+U*(9+6*Mathf.Cos(a*.76f));
                // Do not run decorative storm threads through the player's sightline in the sheltered hearth.
                bool hidden=streamers[i].position.sqrMagnitude<29*29;
                if(streamers[i].gameObject.activeSelf==hidden)streamers[i].gameObject.SetActive(!hidden);
                streamers[i].localRotation=Quaternion.AngleAxis(-35+Mathf.Sin(a)*25,normalOfFront);
            }
        }
        static V RotateView(V up,V next,V bearing,float delta){
            if(V.Dot(up,next)<-.999f)return Quaternion.AngleAxis(Mathf.Min(180,delta*Mathf.Rad2Deg),bearing)*up;
            return V.RotateTowards(up,next,delta,0).normalized;
        }
        bool SurfaceHit(Body b,out RaycastHit pin){
            pin=default;
            V aim=b.input.aim.normalized;
            if(aim.sqrMagnitude<.95f)return false;
            float range=game.ending==5?50:34;
            // Keep the exact plane normal at the centre of the pin, but require
            // the same visible surface as the full-width field cast.
            return Physics.Raycast(AimOrigin(b),aim,out pin,range,~0,QueryTriggerInteraction.Ignore)
                &&!pin.rigidbody&&!pin.collider.GetComponentInParent<CollisionRelay>()
                &&pin.collider.GetComponentInParent<ResidentMarker>()==null
                &&Aim(b,range,out var cast)&&cast.collider==pin.collider
                &&V.Dot(cast.normal,pin.normal)>.9f;
        }
        void GravityPin(Body b){
            if(!SurfaceHit(b,out var hit)){
                Feedback(b,"G   Aim at a solid surface within "+(game.ending==5?50:34)+" m");
                return;
            }
            ReturnToll(b,hit);
            TurnFloor(b,hit.normal.normalized,true);
            Beam(b.pos+hit.normal*.2f,hit.point,Mint);Spark(hit.point+hit.normal*.12f,Mint,9);Tone(440);
        }
        void ShowPin(){
            if(!playing||me==null)return;
            bool aimed=SurfaceHit(me,out var hit)&&panel==""&&!building;
            bool show=aimed&&(V.Dot(hit.normal,me.up)<.93f||me.anchored);
            if(aimed&&!show&&Aloft&&quest.balanced&&!quest.warden){
                foreach(var b in bodies.Values)if(b.live&&AimedAtMark(me,b.toll,hit)){show=true;break;}
            }
            FallPreview(show,hit);
            if(!show){if(reticle)reticle.gameObject.SetActive(false);return;}
            if(!reticle){
                reticle=Group("Fall target",O);
                for(int j=0;j<4;j++){
                    var d=Quaternion.AngleAxis(90*j,F);
                    Stroke(reticle,d*R*.34f,d*R*.53f,.055f,Mint);
                }
                Gem(reticle,F*.11f,.065f,Gold);
            }
            reticle.gameObject.SetActive(true);
            reticle.position=hit.point+hit.normal*.05f;
            reticle.rotation=Quaternion.FromToRotation(F,hit.normal)*Quaternion.AngleAxis(reducedMotion?0:clock*24,F);
        }
        void WeatherHud(){
            if(me.anchored&&!FieldDetail){
                V g=-me.up;
                string dir=Mathf.Abs(g.y)>.82f?(g.y>0?"Ceiling":"Floor"):Mathf.Abs(g.x)>.82f?(g.x>0?"East wall":"West wall"):Mathf.Abs(g.z)>.82f?(g.z>0?"North wall":"South wall"):"Slope";
                LandingLabel(dir+"    /    R   Return",returnLine);
            }else if(!FieldDetail&&turnLine!=null&&turnLine.visible&&near==null){
                LandingLabel("G   Turn floor",turnLine);
            }
            if(Court||Aloft||UnderRoof(me.pos))return;
            float front=Front(me.pos);
            if(Pressure(me.pos)>.02f||front>23&&front<44){
                Fill(w-247,68,223,56,Deep,.9f);
                Text(w-245,68,219,28,front>23?"Front in "+Mathf.CeilToInt((front-23)/speedOfFront)+" s":"Walking storm",16,Gold,true,true);
                Text(w-245,94,219,26,"G   Anchor against wind",15,Mint,true,true);
            }
        }
    }
    sealed class ResidentMarker:MonoBehaviour {}
}
