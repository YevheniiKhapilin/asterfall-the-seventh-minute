using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        // The scale sits entirely on the reserved hearth apron. The north road runs along its east side.
        const string FerryLeaf="Meral’s missing weight   /   The return stub has three cuts. The brass answers with four. A child’s fare was punched seven minutes after the pier disappeared.";
        static readonly V Latch=new V(-7,3.35f,17.1f), RailSocket=new V(-7,3.35f,20.8f);
        static readonly V Pier=new V(-3.55f,1.56f,21.52f);
        Transform railWeight,gangway,ferryLamp,quayBulb;
        readonly Transform[] grains=new Transform[12];
        BoxCollider ferryWall,walkway;
        float lastScale;
        const float SwingTime=2.1f,PullDuration=1.6f;
        Body ferryRider;
        // The scale catches just its operator over the timber apron until the seating pull ends.
        // Leave the actual well running for every other body, including crew and projectiles.
        bool InCatch(Body b){
            if(clock>=game.ferryAt+PullDuration||b.pos.x< -7||b.pos.x> -2.25f||b.pos.z<15.4f||b.pos.z>22.2f){
                ferryRider=null;return false;
            }
            return !b.anchored;
        }

        void ForgeVanes(V start){
            foreach(int s in new[]{-1,1}){
                var root=Group("Sky forge wind staff",start+R*2.35f*s);
                Stroke(root,-U*.14f,U*4.3f,.23f,Bark);
                for(int j=0;j<3;j++){
                    var pin=U*(1.9f+j*.95f);
                    Stroke(root,pin-F*.52f,pin+F*.86f+U*.31f,.09f,Gold);
                    Carve(root,pin-F*.44f,new V(.12f,.62f,.72f),Mint,3).Rotate(-15,0,0);
                    Gem(root,pin+F*.87f+U*.32f,.18f,Gold);
                }
            }
        }
        void BuildFerry(){
            ferryRider=null;
            var frame=Group("Meral’s missing weight",O);
            var wall=Shape(frame,new V(-7.3f,3,18.75f),new V(.6f,6.45f,6.65f),Soot,solid:true);
            ferryWall=wall.GetComponent<BoxCollider>();
            for(int j=0;j<13;j++){
                float z=15.7f+j*.51f;
                Shape(frame,new V(-6.984f,3,z),new V(.04f,6.14f,.485f),j%3==0?"524043":"684C44");
                Shape(frame,new V(-6.954f,5.95f,z),new V(.08f,.1f,.1f),Gold);
                Shape(frame,new V(-6.946f,.67f,z),new V(.08f,j%3==0?.58f:.29f,.07f),Bone);
            }
            // A broad, nearly flush catcher. Both ends are open and the far side leads back to the road.
            Shape(frame,new V(-4.65f,-.17f,18.8f),new V(4.85f,.42f,6.86f),Bark,solid:true);
            for(int i=0;i<16;i++){
                V plank=new V(-4.62f,.039f,15.59f+i*.427f);
                Shape(frame,plank,new V(4.69f,.026f,.402f),i%3==0?"976847":"815944");
            }
            foreach(int sign in new[]{-1,1}){
                V foot=new V(-7,0,18.77f+sign*3.23f);
                Stroke(frame,foot,foot+U*6.79f,.39f,Bark);
                Gem(frame,foot+U*6.88f,.36f,Gold);
                Stroke(frame,Latch+U*.23f*sign+R*.09f,RailSocket+U*.23f*sign+R*.09f,.102f,Gold);
                V elbow=new V(-6.91f,.07f,Latch.z+sign*.44f);
                Stroke(frame,elbow,elbow+R*4.5f,.07f,Gold);
                Stroke(frame,elbow,elbow+U*3.28f,.07f,Gold);
            }
            for(int i=0;i<4;i++){
                V point=new V(-6.9f,1.1f+i*.53f,Latch.z);
                for(int s=-1;s<=1;s+=2)Stroke(frame,point,point-U*.23f+F*.19f*s,.068f,Bone);
            }
            Stroke(frame,new V(-7,6.14f,15.46f),new V(-7,6.14f,22.12f),.27f,Bark);
            // Twin pans, a copper yoke and a tilted pennant mark the scale from the ash.
            var beam=new V(-7,6.56f,18.7f);
            Stroke(frame,beam-U*.52f,beam+U*1.35f,.2f,Soot);
            Stroke(frame,beam-F*2.38f-U*.33f,beam+F*2.38f+U*.33f,.175f,Gold);
            Gem(frame,beam+U*1.48f,.33f,Gold);
            foreach(int s in new[]{-1,1}){
                var pin=beam+(F*2.12f+U*.29f)*s;
                for(int k=-1;k<=1;k+=2)Stroke(frame,pin,pin+F*k*.55f-U*.98f,.045f,Bone);
                Carve(frame,pin-U,new V(.87f,.27f,1.3f),Gold,6);
            }
            for(int i=0;i<grains.Length;i++)
                grains[i]=Shape(frame,O,V.one*.056f,Bone,lit:true);
            var target=RailSocket+R*.095f;
            for(int j=0;j<4;j++){
                var turn=Quaternion.AngleAxis(90*j,R);
                Stroke(frame,target+turn*U*.73f,target+turn*F*.73f,.11f,"74DED5");
            }
            ferryLamp=Gem(frame,target+R*.08f,.33f,Gold);
            railWeight=Group("Restrained brass weight",O,frame);
            Carve(railWeight,O,new V(.49f,1.1f,.82f),Soot,6);
            Carve(railWeight,R*.068f,new V(.53f,.94f,.7f),Gold,6);
            Shape(railWeight,R*.33f,new V(.05f,.24f,.24f),Bark).Rotate(45,0,0);
            quayBulb=Group("Salt bulb wedged in the catch",Latch+R*.19f,frame);
            Carve(quayBulb,O,new V(.55f,.5f,.62f),"5BBDE5",7);
            for(int j=-1;j<2;j++)Stroke(quayBulb,O,U*.42f+F*j*.31f,.1f,Moss);
            points.Add(new Point{area=Shore,pos=Latch+R*.51f-U,action="ferry",index=0,label="Ferry catch",model=Group("Catch",Latch,frame).gameObject});
            Shape(frame,Pier-U*.81f,new V(2.5f,1.62f,1.75f),Bark,solid:true);
            Shape(frame,Pier-U*.13f,new V(2.53f,.13f,1.79f),Gold);
            gangway=Group("Folding gangway",Pier-F*.87f,frame);
            // The incline is solid only once horizontal travel is safe. Its folding art cannot crush a player.
            var tread=Shape(gangway,-F*1.79f-U*.095f,new V(2.28f,.19f,3.58f),Soot,solid:true);
            walkway=tread.GetComponent<BoxCollider>();walkway.enabled=false;
            for(int j=0;j<11;j++)Shape(gangway,-F*(.165f+j*.323f),new V(2.22f,.054f,.30f),j%2==0?Bark:"875848");
            for(int s=-1;s<=1;s+=2)Stroke(gangway,R*s*1.02f,R*s*1.02f-F*3.51f,.076f,Gold);
            // Copper straps and a pair of crossed braces on the exposed underside of the raised leaf.
            foreach(int s in new[]{-1,1}){
                Stroke(gangway,R*s*.93f-U*.22f-F*.12f,-R*s*.93f-U*.22f-F*3.39f,.13f,"946951");
                Stroke(gangway,R*s*1.04f-U*.22f,R*s*1.04f-U*.22f-F*3.51f,.11f,Gold);
                Stroke(frame,Pier+R*s*1.15f-F*.77f-U*1.7f,Pier+R*s*1.15f-F*.77f+U*.16f,.22f,Soot);
            }
            var chest=Group("Return receipts",Pier+F*.28f,frame);
            Shape(chest,U*.36f,new V(1.13f,.72f,.73f),"92532F");
            for(int s=-1;s<=1;s+=2)Shape(chest,U*.36f+R*s*.39f,new V(.09f,.79f,.76f),Gold);
            Gem(chest,U*.4f-F*.4f,.19f,"74DED5");
            points.Add(new Point{area=Shore,pos=Pier,action="ferry",index=1,model=chest.gameObject,label="Ferry locker"});
            lastScale=float.NaN;FerryArt();
        }
        void FerryArt(){
            if(!gangway)return;
            float elapsed=game.ferry>=3?Mathf.Max(0,clock-game.ferryAt):0;
            float phase=game.ferry<3?-3+game.ferry:Mathf.Min(elapsed,SwingTime);
            if(lastScale!=phase){
                float slide=game.ferry==2?-.22f:Mathf.SmoothStep(0,1,elapsed/.77f);
                railWeight.position=V.LerpUnclamped(Latch+F*1.03f,RailSocket,slide)+R*.24f;
                quayBulb.gameObject.SetActive(game.ferry==0);
                ferryLamp.gameObject.SetActive(elapsed<.77f);
                float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.77f,SwingTime,elapsed));
                gangway.rotation=Quaternion.AngleAxis(Mathf.Lerp(86,-25,t),R);
                if(lastScale>=0&&phase>=SwingTime&&me!=null&&(me.pos-Latch).sqrMagnitude<100)Tone(320);
                lastScale=phase;
            }
            if(elapsed>=SwingTime&&!walkway.enabled){
                var deck=walkway.transform;
                int n=Physics.OverlapBoxNonAlloc(deck.position,deck.lossyScale*.5f,spaceHits,deck.rotation,~0,QueryTriggerInteraction.Ignore);
                bool clear=n<spaceHits.Length;
                for(int i=0;i<n;i++)if(spaceHits[i].attachedRigidbody)clear=false;
                if(clear)walkway.enabled=true;
            }
            if(me==null||(me.pos-Latch).sqrMagnitude>40*40)return;
            for(int i=0;i<grains.Length;i++)
                grains[i].localPosition=new V(-6.81f,5.97f-Mathf.Repeat(i*.481f+clock*2.7f,5.63f),17.1f+.26f*Mathf.Sin(i*2.64f));
        }

        bool OnScale(Body b)=>b.anchored&&b.grounded&&V.Dot(b.up,R)>.98f&&
            Physics.Raycast(b.pos,-R,out var foot,1.16f,~0,QueryTriggerInteraction.Ignore)&&foot.collider==ferryWall;
        bool AtCatch(Body b)=>(b.pos-Latch).sqrMagnitude<1.88f*1.88f&&OnScale(b);
        void FerryUse(Body b,int slot){
            if(guest||!b.live||b.hp<=0)return;
            if(b==me&&building){Feedback(b,"N   Leave construction to use the scale");return;}
            var t=Stats(b);
            if(slot==0&&game.ferry<3){
                if(!AtCatch(b)){Feedback(b,"G   Stand on the wall beside the blue bulb");return;}
                if(game.ferry==0){
                    t.bulbs++;
                    game.Note("Meral’s missing weight   /   A salt bulb stopped the scale. The brass slides toward a pull beyond it.");
                    Feedback(b,"+1 bulb    /    2   Singularity    /    Q   Pull toward the diamond");
                }else if(game.ferry==2)Feedback(b,"Catch reset   /   Pull beyond the weight");
                else {Feedback(b,"The catch is clear   /   Pull toward the far diamond");return;}
                game.ferry=1;
            }else if(slot==1&&game.ferry==3){
                if(clock-game.ferryAt<SwingTime||!walkway.enabled||!b.grounded||V.Dot(b.up,U)<.98f||
                    (b.pos-Pier-U).sqrMagnitude>1.46f*1.46f||b.pos.y<Pier.y+.84f){
                    Feedback(b,"Walk up the gangway to the locker");return;
                }
#if ASTER_QA || UNITY_EDITOR
                if(CutFerry(b,"before"))return;
#endif
                game.ferry=4;t.wood+=3;t.fruit++;game.Note(FerryLeaf);
            }else return;
            b.reachTime=.45f;Spark(slot==0?Latch+R*.4f:Pier+U,Gold,9);Tone(550);
            FerryArt();Refresh();Save();
#if ASTER_QA || UNITY_EDITOR
            if(slot==1&&CutFerry(b,"accepted"))return;
#endif
            if(slot==1)Feedback(b,"+3 timber    +1 fruit    /    J   A child’s return stub");
        }
        void PullWeight(Body b,RaycastHit hit){
            if(guest||game.ferry>=3||!ferryWall||(b.pos-Latch).sqrMagnitude>64)return;
            if(hit.collider!=ferryWall&&!OnScale(b))return;
            if(game.ferry!=1){Feedback(b,game.ferry==0?"Clear the blue bulb first":"E   Reset the catch");return;}
            if(!OnScale(b)){Feedback(b,"G   Stand on the scale wall first");return;}
            if(hit.collider!=ferryWall||!SurfaceHit(b,out var aimed)||aimed.collider!=ferryWall||
                (aimed.point-b.pos).sqrMagnitude>64){Feedback(b,"Keep the rail in sight   /   Range 8 m");return;}
            if((aimed.point-RailSocket).sqrMagnitude>.84f*.84f){
                if(Mathf.Abs(aimed.point.y-Latch.y)<.64f&&aimed.point.z<=Latch.z+1.25f){
                    game.ferry=2;FerryArt();Save();Feedback(b,"Wrong side   /   E   Reset beside the catch");
                }else Feedback(b,"Aim beyond the weight at the far diamond");
                return;
            }
            game.ferry=3;game.ferryAt=clock;ferryRider=b;
            game.Note("Meral’s missing weight   /   The balance rang twice. A second fare came back from an absent pier.");
            FerryArt();Refresh();Save();
#if ASTER_QA || UNITY_EDITOR
            if(CutFerry(b,"pull"))return;
#endif
            Feedback(b,"R   Return to the deck   /   The gangway is unfolding");
        }
        string FerryPrompt(int slot){
            if(slot==1)return me.pos.y<Pier.y+.84f?"Walk up the gangway":"E    Open Meral’s locker";
            if(!OnScale(me))return "G    Aim at the scale wall";
            if(!AtCatch(me)&&game.ferry!=1)return "Move to the catch by the falling salt";
            if(game.ferry==0)return "E    Gather the bulb from the catch";
            if(game.ferry==2)return "E    Reset the jammed weight";
            return selected!=1?"2    Select Singularity":"Q    Pull toward the far diamond";
        }
        string FerryHint(){
            if(!ferryWall||game.ferry==4||(me.pos-Latch).sqrMagnitude>9*9)return null;
            if(game.ferry==3)return me.anchored?"R   Return to the catch deck":"Meral’s locker   /   Walk up the gangway";
            if(!OnScale(me))return "Meral’s missing weight    /    Aim at the scale wall and press G";
            if(game.ferry!=1)return "Follow the salt back to the catch";
            return selected==1?"Q    Pull toward the far diamond":"2    Select Singularity";
        }
    }
}
