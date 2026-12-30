using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        static readonly string[] fieldEffects={
            "Push a cone of foes","Pull into one point","Hang targets in air","Slam toward your floor",
            "Orbit loose debris","Pull a target to you","Reflect incoming shots","Collapse a wide field"};
        static bool ToolConflict(int key)=>key==3||key==6||key==7||key==8||key==9||key==13;
        bool FieldDetail=>!probe&&(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt));
        static int FieldCost(Traveller p,int choice)=>p.Charge(choice==7?45:13);
        float FieldDelay(Traveller p,int choice)=>(choice==7?6:.85f)*(game.ending==8?.55f:1)*(p.Wears(14)?.75f:1);
        void ChooseField(int number,float scroll,bool alt){
            if(panel!="")return;
            int wheel=System.Math.Sign(scroll);
            if(building){part=(part+wheel+parts.Length)%parts.Length;return;}
            if(number>=0&&number<powers.Length)selected=number;
            if(alt){selected=(selected+wheel+powers.Length)%powers.Length;return;}
            zoomGoal=Mathf.Clamp(zoomGoal-scroll*1.35f,2.4f,23);
        }
        void FieldCard(Traveller p,bool details){
            float left=w-273,top=h-135;
            int cost=FieldCost(p,selected);
            bool low=me.stable<=cost;
            string colour=low?"FF987F":Gold;
            Fill(left,top,249,110,Deep,.92f);
            Fill(left+12,top+29,225,1,"B58B59");
            Text(left+14,top+2,221,26,designs.arms[p.weapon].name,16,Pale,true);
            Lacquer(diamond,left+10,top+35,32,32,colour);
            Lacquer(diamond,left+12,top+37,28,28,Soot);
            Text(left+10,top+34,32,32,""+(selected+1),16,colour,true,true);
            Text(left+48,top+35,126,30,"Q   "+powers[selected],18,colour,true);
            Text(left+161,top+36,85,29,cost+" stability",14,Mint,true,true);
            Text(left+14,top+64,225,22,fieldEffects[selected],16,Pale);
            string state=me.cast>0?"Ready in "+me.cast.ToString("0.00")+" s":low?"Needs over "+cost+" stability":
                details?"Recovery   "+FieldDelay(p,selected).ToString("0.00")+" s":"1–8    /    Alt + wheel    Select";
            Text(left+14,top+85,225,22,state,15,low?"FF987F":Dim,true);
        }

        // Transport the intended heading all the way to the support, even as the eye eases into a roll.
        static Quaternion FloorTurn(V from,V to,V bearing){
            if(V.Dot(from,to)>-.999f)return Quaternion.FromToRotation(from,to);
            var axis=V.ProjectOnPlane(bearing,from);
            if(axis.sqrMagnitude<.001f)axis=V.Cross(from,Mathf.Abs(from.y)>.9f?F:U);
            return Quaternion.FromToRotation(-from,to)*Quaternion.AngleAxis(180,axis.normalized);
        }
        static V FloorMove(V up,V heading,V floor,float x,float y){
            V forward=V.ProjectOnPlane(FloorTurn(up,floor,heading)*heading,floor).normalized;
            return forward*y+V.Cross(floor,forward)*x;
        }
        void TurnFloor(Body b,V normal,bool lockOn){
            // The input frame belongs to the sender. A wall-facing character can be
            // looking straight down, where its model rotation has no useful bearing.
            V forward=b.input.bearing.sqrMagnitude>.5f?b.input.bearing:b.rb.rotation*F;
            var turn=FloorTurn(b.up,normal,forward);
            b.input.move=turn*b.input.move;
            b.input.bearing=turn*forward;
            b.up=normal;b.anchored=lockOn;b.grounded=false;b.coyote=b.buffer=0;
            b.drift=lockOn?.24f:.18f;b.reachTime=.45f;b.takeoff=.08f;
            // Do not change linear velocity. The next fixed tick accelerates along the new down.
        }
        readonly RaycastHit[] sightHits=new RaycastHit[32];
        V SightLine(V camera,V forward,Body b,bool inside){
            float limit=inside?52:zoom+52;
            int n=Physics.RaycastNonAlloc(camera,forward,sightHits,limit,~0,QueryTriggerInteraction.Ignore);
            if(n==sightHits.Length)return O;
            V aim=forward;
            for(int i=0;i<n;i++){
                var h=sightHits[i];
                if(h.rigidbody==b.rb||h.distance>=limit)continue;
                // The nearest non-self hit always wins, even between eye and hand.
                // Looking past such a corner must not select the wall behind it.
                limit=h.distance;
                V toward=h.point-AimOrigin(b);
                aim=V.Dot(toward,forward)>.1f?toward.normalized:O;
            }
            return aim;
        }

        sealed class FallGuide {
            public Transform root,print;
            public LineRenderer line;
            public bool visible,landed,clear;
            public float drop;
            public V landing;
            public Material normal,warning;
            public void Hide(){visible=false;if(root&&root.gameObject.activeSelf)root.gameObject.SetActive(false);}
        }
        FallGuide turnLine,returnLine;
        readonly Collider[] spaceHits=new Collider[20];
        FallGuide MakeGuide(string color){
            var g=new FallGuide{normal=Paint(color,true),warning=Paint("FF987F",true),root=Group("Plumb line",O)};
            g.line=g.root.gameObject.AddComponent<LineRenderer>();
            g.line.useWorldSpace=true;g.line.widthMultiplier=.032f;
            g.line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;g.line.receiveShadows=false;
            g.print=Group("Boot marks",O,g.root);
            foreach(int s in new[]{-1,1}){
                V sole=R*s*.145f+F*s*.07f;
                Shape(g.print,sole,new V(.14f,.02f,.27f),color,lit:true);
                Shape(g.print,sole-F*.21f,new V(.14f,.02f,.082f),color,lit:true);
                Stroke(g.print,R*s*.18f+U*.52f,U*.31f,.052f,color);
            }
            Stroke(g.print,U*.32f,U*.91f,.049f,color);
            return g;
        }
        bool RoomForBoots(Body b,V centre,V normal){
            int n=Physics.OverlapCapsuleNonAlloc(centre+normal*.55f,centre-normal*.55f,.425f,spaceHits,~0,QueryTriggerInteraction.Ignore);
            if(n==spaceHits.Length)return false;
            for(int i=0;i<n;i++)if(spaceHits[i].attachedRigidbody!=b.rb)return false;
            return true;
        }
        // A no-input estimate. Stop on the first obstacle. Never steer the character to the pin.
        void TraceFall(FallGuide g,Body b,V up,float drift){
            g.visible=true;g.clear=g.landed=false;g.drop=0;
            if(!g.root.gameObject.activeSelf)g.root.gameObject.SetActive(true);
            V start=b.pos,p=start,v=guest?b.hostVelocity:b.rb.linearVelocity;
            const int count=22;
            g.line.positionCount=count+1;g.line.SetPosition(0,p);
            for(int i=0;i<count;i++){
                V end=p;
                for(int j=0;j<5;j++){
                    drift-=.02f;
                    if(drift<=0)v-=V.ClampMagnitude(V.ProjectOnPlane(v,up),.4f);
                    v-=up*.46f;end+=v*.02f;
                }
                V step=end-p;
                if(step.sqrMagnitude>.000001f&&Physics.CapsuleCast(p+up*.55f,p-up*.55f,.418f,step.normalized,out var h,step.magnitude,~0,QueryTriggerInteraction.Ignore)){
                    g.landed=true;g.landing=h.point;
                    g.drop=V.Dot(start-h.point,up);
                    g.clear=!h.rigidbody&&V.Dot(h.normal,up)>.62f&&RoomForBoots(b,h.point+up*1.02f,up);
                    g.line.SetPosition(i+1,h.point+up*.12f);g.line.positionCount=i+2;
                    g.print.position=h.point+h.normal*.035f;
                    g.print.rotation=Quaternion.FromToRotation(U,h.normal);
                    break;
                }
                p=end;g.line.SetPosition(i+1,p);
            }
            g.print.gameObject.SetActive(g.clear);
            g.line.sharedMaterial=g.clear?g.normal:g.warning;
        }
        void FallPreview(bool show,RaycastHit hit){
            bool back=me.anchored&&panel==""&&!building&&V.Dot(me.up,U)<.98f;
            if(back){
                if(returnLine==null||!returnLine.root)returnLine=MakeGuide(Gold);
                TraceFall(returnLine,me,U,.18f);
            }else returnLine?.Hide();
            if(show&&V.Dot(hit.normal,me.up)<.93f&&(!back||V.Dot(hit.normal,U)<.98f)){
                if(turnLine==null||!turnLine.root)turnLine=MakeGuide(Mint);
                TraceFall(turnLine,me,hit.normal,.24f);
            }else turnLine?.Hide();
        }
        void LandingLabel(string action,FallGuide g){
            bool preview=g!=null&&g.visible;
            string info=preview?(!g.landed?"No floor in sight":!g.clear?"Obstructed":
                (g.drop>11?"Long fall   /   ":"Clear   /   ")+g.drop.ToString("0.0")+" m"):null;
            Fill(cx-189,h-73,378,31,Deep,.92f);
            Text(cx-188,h-73,376,31,preview?action+"    ·    "+info:action,16,
                preview&&(!g.clear||g.drop>11)?"FF987F":Mint,true,true);
        }
    }
}
