using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    sealed class SitePiece:MonoBehaviour { public int slot; }
    public partial class Game
    {
        static readonly string[] parts={"plinth","board","partition","arch","steps","gable","rail","ward","bed"};
        static readonly string[] captions={"Foundation","Floor","Timber wall","Doorway","Staircase","Gabled roof","Railing","Hearth Ward","Wayfarer bed"};
        static readonly int[] price={3,2,2,2,3,3,1,6,4};
        int part,turn,underCursor,bearing;
        bool building;
        string fault;
        Transform ghost;
        int ghostPart=-1;
        MaterialPropertyBlock wash;
        Renderer[] ghostInk;
        static V Position(Structure c)=>new V(c.x,c.y,c.z);
        static V Edge(int angle)=>angle switch {0=>F,1=>R,2=>-F,_=>-R};
        static bool Modular(Structure c)=>System.Array.IndexOf(parts,c.id)>=0;
        static bool Deck(string id)=>id=="plinth"||id=="board";
        static bool Border(string id)=>id=="partition"||id=="arch"||id=="rail";
        void DropPreview(){
            building=false;fault=null;
            if(ghost)ghost.gameObject.SetActive(false);
        }
        void Joinery(Transform parent,int kind,bool solid){
            void BeamAt(V p,V size,string dye,bool collision=true){
                Shape(parent,p,size,dye,PrimitiveType.Cube,solid&&collision);
            }
            void Planks(float y){
                for(int i=0;i<8;i++){
                    var a=R*(i-3.5f)*.5f;
                    BeamAt(a+U*y,new V(.486f,.16f,3.98f),i%3==0?"946951":"775143",false);
                    for(int s=-1;s<=1;s+=2)BeamAt(a+U*(y+.085f)+F*s*1.78f,new V(.049f,.024f,.049f),Soot,false);
                }
            }
            if(kind==8){BedModel(parent,solid);return;}
            if(kind==7){WardModel(parent,false,true);return;}
            if(kind<=1){
                Planks(-.08f);
                if(solid){
                    var col=parent.gameObject.AddComponent<BoxCollider>();
                    col.size=new V(4,.22f,4);col.center=-U*.11f;
                }
                for(int s=-1;s<=1;s+=2){
                    BeamAt(F*s*1.74f-U*.24f,new V(3.98f,.23f,.22f),Bark,false);
                    if(kind==0)for(int j=-1;j<=1;j+=2){
                        var post=R*j*1.75f+F*s*1.75f;
                        BeamAt(post-U*.68f,new V(.33f,1.3f,.33f),Bark);
                        BeamAt(post-U*.44f,new V(.36f,.11f,.36f),Gold,false);
                    }
                }
            }else if(kind==4){
                var ramp=Group("Stringer",U*1.44f,parent);
                ramp.localRotation=Quaternion.LookRotation(F*4+U*3);
                if(solid){
                    var col=ramp.gameObject.AddComponent<BoxCollider>();col.size=new V(3.66f,.15f,5.08f);
                }
                for(int i=0;i<12;i++)
                    BeamAt(F*((i+.5f)*4/12-2)+U*((i+.62f)*.25f-.12f),new V(3.6f,.18f,.39f),i%2==0?Bark:"946951",false);
                foreach(int s in new[]{-1,1}){
                    var a=R*s*1.76f-F*2;
                    Stroke(parent,a,a+F*4+U*3,.25f,Soot);
                    Stroke(parent,a+U*.89f,a+F*4+U*3.89f,.12f,Gold);
                    for(int k=0;k<4;k++)Stroke(parent,a+(F*4+U*3)*(k/3f),a+(F*4+U*3)*(k/3f)+U*.91f,.13f,Bark);
                }
            }else if(kind==5){
                foreach(int s in new[]{-1,1}){
                    V eave=R*s*2.15f+U*2.89f,ridge=U*4.48f;
                    var slope=Group("Shingles",(eave+ridge)*.5f,parent);
                    slope.localRotation=Quaternion.FromToRotation(R*s,(eave-ridge).normalized);
                    if(solid){var col=slope.gameObject.AddComponent<BoxCollider>();col.size=new V(2.69f,.2f,4.14f);}
                    for(int j=0;j<7;j++)Shape(slope,R*s*(3-j)*.38f+U*(j*.013f),new V(.44f,.14f,4.12f),j%2==0?Thatch:Soot);
                    Stroke(parent,eave-F*2.12f,ridge-F*2.12f,.15f,Bark);
                }
                BeamAt(U*4.54f,new V(.25f,.2f,4.39f),Bark,false);
                foreach(int g in new[]{-1,1}){
                    var face=F*(g*1.93f);
                    for(int i=0;i<8;i++)
                        BeamAt(face+U*(3.03f+i*.17f),new V(3.76f-i*.46f,.18f,.12f),i%2==0?Bark:"875848");
                    BeamAt(face+U*3.58f,new V(.14f,1.19f,.17f),Soot,false);
                    Gem(parent,face+U*3.56f+F*(g*.14f),.21f,Gold);
                }
            }else{
                float height=kind==6?1:3;
                V centre=F*1.885f;
                foreach(int s in new[]{-1,1}){
                    V post=centre+R*s*1.81f;
                    BeamAt(post+U*height*.5f,new V(.22f,height,.23f),Soot);
                    BeamAt(post+U*(height-.28f),new V(.24f,.09f,.25f),Gold,false);
                }
                if(kind==6){
                    BeamAt(centre+U*.9f,new V(3.8f,.17f,.17f),Bark);
                    BeamAt(centre+U*.45f,new V(3.8f,.11f,.16f),Bark);
                }else{
                    for(int j=0;j<8;j++){
                        if(kind==3&&j>=2&&j<=5)continue;
                        BeamAt(centre+R*(j-3.5f)*.46f+U*1.48f,new V(.464f,2.95f,.14f),j%3==0?"996643":"805541");
                    }
                    BeamAt(centre+U*2.85f,new V(3.93f,.27f,.25f),Bark);
                    BeamAt(centre+U*2.68f,new V(3.89f,.06f,.21f),Gold,false);
                    if(kind==2)Stroke(parent,centre-R*1.68f+U*.18f-F*.12f,centre+R*1.68f+U*2.61f-F*.12f,.17f,Bark);
                    else Gem(parent,centre+U*2.68f-F*.2f,.22f,Gold);
                }
            }
        }
        // The posts allow up to 1.3 m of clearance. Tuck the top lip just into the deck.
        // Only a doorway on a ground foundation owns this approach, never an upstairs arch.
        void DoorSill(Transform arch){
            var top=F*1.96f+U*.025f;
            var span=F*1.78f-U*1.33f;
            var ramp=Group("Door sill",top+span*.5f,arch);
            ramp.localRotation=Quaternion.LookRotation(span);
            var col=ramp.gameObject.AddComponent<BoxCollider>();
            col.center=-U*.06f;col.size=new V(1.82f,.12f,span.magnitude);
            for(int j=0;j<7;j++){
                var foot=top+span*((j+.5f)/7);
                Shape(arch,foot-U*.061f,new V(1.81f,.15f,.265f),j%2==0?Bark:"875848");
            }
            foreach(int s in new[]{-1,1}){
                V start=top+R*(s*.87f)-U*.13f;
                Stroke(arch,start,start+span,.14f,Soot);
            }
        }
        bool ProtectedSite(V p){
            if(Mathf.Abs(p.x)>2992||Mathf.Abs(p.z)>2992||p.y>23||p.y< -4||p.sqrMagnitude<29*29||
               Mathf.Abs(p.x)<25&&p.z<0&&p.z> -146)return true;
            for(int i=0;i<16;i++)if(V.ProjectOnPlane(p-Centre(i),U).sqrMagnitude<66*66)return true;
            return false;
        }
        string SiteCheck(Body b,Structure next,int kind){
            var p=Position(next);
            if(ProtectedSite(p))return "Build in open wilderness outside town";
            if(game.structures.Count>=360)return "Camp limit reached";
            if(kind==7){
                var reason=WardPlan(b,next);
                if(reason!=null)return reason;
            }
            if(kind==0){
                for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2){
                    var foot=p+new V(x*1.78f,1.8f,z*1.78f);
                    if(!Physics.Raycast(foot,-U,out var probe,3.1f)||probe.collider.name!="Landscape"||
                        probe.point.y>p.y+.02f||probe.point.y< -3.27f||probe.normal.y<.76f)return "All four posts need dry, level earth";
                }
            }
            int root=next.support-1;
            if(kind!=0){
                if(root<0||root>=game.structures.Count)return "Aim at a foundation or floor";
                var basePiece=game.structures[root];
                if(kind==1||kind==5){
                    if(basePiece.id!="partition"&&basePiece.id!="arch"&&!(kind==1&&(basePiece.id=="steps"||basePiece.id=="board")))
                        return "Aim at a supporting wall, doorway or stairs";
                }else if(!Deck(basePiece.id))return "Aim at the floor tile";
            }
            for(int i=0;i<game.structures.Count;i++){
                var c=game.structures[i];
                V d=Position(c)-p;
                if(!Modular(c)&&d.sqrMagnitude<22)return "Move away from the camp";
                if(Mathf.Abs(d.y)>=2.9f)continue;
                if(Deck(c.id)&&Deck(next.id)&&Mathf.Abs(d.x)<3.94f&&Mathf.Abs(d.z)<3.94f)return "Tile already occupied";
                if(Border(next.id)&&Border(c.id)&&(d+2*(Edge(c.turn)-Edge(next.turn))).sqrMagnitude<.1f)return "Edge occupied";
                if(Mathf.Abs(d.x)>=3.94f||Mathf.Abs(d.z)>=3.94f)continue;
                if((c.id=="ward"||c.id=="bed")&&kind==4||kind>=7&&c.id=="steps")return "Keep the stairs clear";
                if((next.id=="bed"&&c.id=="arch"||next.id=="arch"&&c.id=="bed")&&next.turn==c.turn)return "Rotate the bed away from the door";
                if(c.id==next.id&&!Border(c.id)||c.id=="steps"&&kind==5||c.id=="gable"&&kind==4)return "Piece already occupies this space";
                if(kind==4&&Border(c.id)&&next.turn%2==c.turn%2||c.id=="steps"&&Border(next.id)&&next.turn%2==c.turn%2)
                    return "Keep both ends of stairs clear";
            }
            if(Timberwork.Strength(game.structures,next)<=0)return "Span too weak. Build another support.";
            var face=Edge(next.turn);
            V box=Border(next.id)?new V(1.87f,kind==6?.5f:1.45f,.13f):
                kind==4?new V(1.79f,1.44f,1.95f):new V(1.94f,kind==5?.84f:.18f,1.94f);
            V centre=p+(Border(next.id)?face*1.88f+U*box.y:kind==4?U*1.52f:kind==5?U*3.7f:-U*.1f);
            if(kind==8){box=new V(1.05f,.28f,.42f);centre=Pillow(next);}
            if(kind==7){box=new V(.32f,.92f,.32f);centre=p+U*.96f;}
            foreach(var h in Physics.OverlapBox(centre,box,Quaternion.LookRotation(face),~0,QueryTriggerInteraction.Ignore)){
                if(h.GetComponentInParent<SitePiece>()||kind==0&&h.name=="Landscape")continue;
                return h.attachedRigidbody?"Clear people and objects first":"Blocked by terrain or scenery";
            }
            return Stats(b).wood<price[kind]?"Gather more timber with B":null;
        }
        string PlanPiece(Body b,V aim,int kind,int angle,out Structure next,out int slot){
            slot=-1;next=null;
            if(kind<0||kind>=parts.Length||angle<0||angle>=4||!(aim.sqrMagnitude>.8f&&aim.sqrMagnitude<=1.1f))return "Invalid plan";
            if(!Physics.Raycast(b.pos+b.up*.49f,aim,out var hit,10,~0,QueryTriggerInteraction.Ignore))return "Aim within ten metres";
            var hitPiece=hit.collider.GetComponentInParent<SitePiece>();
            if(hitPiece)slot=hitPiece.slot;
            var p=hit.point;
            if(kind==0){
                if(hit.collider.name!="Landscape")return "Aim at dry ground for the posts";
                p.x=4*Mathf.Round(p.x/4);p.z=4*Mathf.Round(p.z/4);
                if(!Physics.Raycast(p+U*2,-U,out var dirt,4)||dirt.collider.name!="Landscape")return "Cannot find firm soil";
                p.y=dirt.point.y+.49f;
                foreach(var c in game.structures)if(c.id=="plinth"&&Mathf.Abs(c.y-p.y)<.46f&&
                   V.ProjectOnPlane(Position(c)-p,U).sqrMagnitude<17){p.y=c.y;break;}
            }else{
                if(slot<0||slot>=game.structures.Count)return "Aim at a support";
                var c=game.structures[slot];p=Position(c);
                if(kind==1)p+=c.id=="board"?Edge(angle)*4:U*3+(c.id=="steps"?Edge(c.turn)*4:O);
            }
            next=new Structure{id=parts[kind],x=p.x,y=p.y,z=p.z,turn=angle,support=kind==0?0:slot+1,owner=kind==7?b.owner:null};
            return SiteCheck(b,next,kind);
        }
        void BuildCommand(Body b,Order o){
            if(!b.grounded||Area(b.pos)==-2||Area(b.pos)==-4||o.revision!=game.buildRevision)return;
            var why=PlanPiece(b,o.aim,o.option,o.angle,out var piece,out int slot);
            var pack=Stats(b);
            if(o.action=="remove"){
                if(slot<0||slot>=game.structures.Count)return;
                var removing=game.structures[slot];
                if(removing.id=="ward"&&removing.owner!=b.owner){if(b==me)Flash("Only the ward keeper can dismantle it");return;}
                int index=System.Array.IndexOf(parts,removing.id);
                if(index<0)return;
                var keep=Timberwork.Unseat(game.structures,slot,out var falling);
                if(falling.Exists(c=>c.id=="ward"&&c.owner!=b.owner)){
                    if(b==me)Flash("This would dislodge another keeper’s ward");
                    return;
                }
                if(falling.Count>0&&!o.fast){Flash("Remove supported pieces first");return;}
                bool Occupied(Structure c){
                    if(!Deck(c.id)&&c.id!="steps")return false;
                    foreach(var player in party.Values){
                        V q=player.pos-Position(c);
                        if(Mathf.Abs(q.x)<2.39f&&Mathf.Abs(q.z)<2.39f&&q.y>-.5f&&q.y<(c.id=="steps"?5:2.1f))return true;
                    }
                    return false;
                }
                if(Occupied(game.structures[slot])||falling.Exists(Occupied)){
                    Flash("Step off the platform first");return;
                }
                game.structures=keep;
                pack.wood+=price[index]/2;
                foreach(var item in falling){
                    pack.wood+=price[System.Array.IndexOf(parts,item.id)]/2;
                    Scatter(Position(item)+U*(item.id=="gable"?2:.5f),0);
                }
            }else{
                if(why!=null){if(b==me)Flash(why);return;}
                if(!pack.Knows(Traveller.Timber))return;
                pack.Discover();pack.wood-=price[o.option];game.structures.Add(piece);
            }
            game.buildRevision++;
            CampModels();Save();Tone(280);
            if(o.option==7&&o.action=="build"&&b==me)Flash("Hearth Ward active   /   "+ecology.wardRadius+" m");
        }
        void Blueprint(Order input){
            if(!building)return;
            if(Court){DropPreview();return;}
            if(Input.GetKeyDown(KeyCode.Q)){turn=(turn+1)%4;ghostPart=-1;}
            fault=PlanPiece(me,input.aim,part,turn,out var plan,out underCursor);
            bearing=plan==null?0:Timberwork.Strength(game.structures,plan);
            if(!me.grounded)fault="Stand on solid ground";
            if(ghostPart!=part||!ghost){
                if(ghost)Destroy(ghost.gameObject);
                ghost=Group("Carpenter preview",O);ghostPart=part;Joinery(ghost,part,false);
                ghostInk=ghost.GetComponentsInChildren<Renderer>();wash??=new MaterialPropertyBlock();
            }
            ghost.gameObject.SetActive(plan!=null);
            if(plan!=null){
                ghost.SetPositionAndRotation(Position(plan),Quaternion.LookRotation(Edge(turn)));
                wash.SetFloat("_Hide",.52f);wash.SetColor("_Color",Dye(fault!=null?"E14637":bearing<30?"E69E42":bearing==100?"82BFF7":"65DFB1"));
                foreach(var r in ghostInk)r.SetPropertyBlock(wash);
            }
            if(!Input.GetMouseButtonDown(0)&&!Input.GetMouseButtonDown(1))return;
            var o=new Order{aim=input.aim,option=part,angle=turn,revision=game.buildRevision,fast=Input.GetKey(KeyCode.LeftShift),
                action=Input.GetMouseButtonDown(1)?"remove":"build"};
            if(guest)Send(o);else BuildCommand(me,o);
        }
        void WorkshopHud(){
            Fill(cx-341,h-157,682,139,Deep,.97f);
            Text(cx-331,h-152,662,32,captions[part]+"    /    "+price[part]+" timber     •     "+Stats(me).wood+" carried      "+turn*90+"°",19,Gold,true,true);
            Text(cx-332,h-116,664,25,Time.unscaledTime<expires&&message!=Place?message:fault??("Ready    •    Support "+bearing+"%"),16,fault==null?Mint:Gold,true,true);
            Text(cx-331,h-86,662,24,"Wheel   Piece       Q   Rotate       Left   Build       Right   Dismantle",16,Pale,true,true);
            Text(cx-331,h-55,662,24,"N   Leave      •      Shift + right click   Remove with unsupported pieces",15,Dim,true,true);
        }
    }
}
