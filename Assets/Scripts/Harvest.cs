using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    sealed class Supply:MonoBehaviour
    {
        public int key,kind,blows;
        public Vector2Int tile;
        public V foot;
        public Collider hull;
    }
    public partial class Game
    {
        static readonly string[] harvestNames={"Chop pine","Break ore stone","Collect windfall","Pick embercaps","Lift tide bulbs"};
        static readonly int[] blows={3,2,1,1,1};
        static int SourceId(Vector2Int tile,int slot)=>-1-((tile.x+128)*256+tile.y+128)*128-slot;
        readonly Collider[] gathering=new Collider[64];
        Transform gleam;
        Supply closeSupply;
        void Source(Collider hull,Vector2Int tile,int slot,V p,int kind){
            var n=hull.gameObject.AddComponent<Supply>();
            n.kind=kind;n.hull=hull;n.key=SourceId(tile,slot);n.foot=p;n.tile=tile;
            if(kind>=3)meadows[n.key]=n;
        }
        // A short, unobstructed reach. The host repeats this test for every strike.
        Supply InReach(Body b){
            int count=Physics.OverlapSphereNonAlloc(b.pos,2.45f,gathering,~0,QueryTriggerInteraction.Collide);
            float best=2.45f*2.45f;
            Supply item=null;
            for(int j=0;j<count;j++){
                if(!gathering[j].TryGetComponent<Supply>(out var n)||!n.isActiveAndEnabled)continue;
                V centre=n.hull.ClosestPoint(b.pos);
                float distance=(b.pos-centre).sqrMagnitude;
                if(distance>=best||Mathf.Abs(b.pos.y-n.foot.y)>2.48f)continue;
                if(Physics.Linecast(b.pos,centre,out var wall,~0,QueryTriggerInteraction.Ignore)&&wall.collider!=n.hull&&wall.rigidbody!=b.rb)continue;
                best=distance;item=n;
            }
            return item;
        }
        void FindSupplies(){
            closeSupply=panel!=""||building||Court||near!=null?null:InReach(me);
            if(!closeSupply){
                if(gleam)gleam.gameObject.SetActive(false);
                return;
            }
            if(!gleam){
                gleam=Group("Resin flecks",O);
                Gem(gleam,O,.081f,Gold);
                Gem(gleam,U*.13f+R*.053f,.047f,Bone);
                Gem(gleam,-U*.1f-R*.067f,.044f,Gold);
            }
            gleam.gameObject.SetActive(true);
            V q=closeSupply.hull.ClosestPoint(me.pos);
            gleam.position=V.MoveTowards(q,me.pos,.18f)+U*(.14f+Mathf.Sin(clock*3)*.042f);
            gleam.localScale=V.one*Mathf.Lerp(.48f,1,1-(me.pos-q).magnitude/2.45f);
        }
        void Gather(Body b,int id){
            if(b.wait>0)return;
            var find=InReach(b);
            if(!find||find.key!=id||game.harvested.Contains(id))return;
            int k=find.kind;
            if(k<2){
                BeginStroke(b,Stats(b).weapon,(find.foot-b.pos).normalized,1);
                b.pendingHit=false;
            }else{b.reachTime=.45f;b.wait=.28f;}
            V hit=find.hull.ClosestPoint(b.pos);
            Spark(hit,k==1?Light:Gold,6);Tone(k==0?121:k==1?413:659);
            if(++find.blows<blows[k])return;
            var stock=Stats(b);
            string label;
            if(k==0){stock.wood+=5;label="+5 timber";}
            else if(k==1){stock.ore+=3;label="+3 ore";}
            else if(k==2){stock.wood+=3;stock.fruit+=2;label="+3 timber   +2 fruit";}
            else if(k==3){stock.caps+=2;label="+2 embercaps    •    B   Camp   /   Roast at a fire";}
            else{stock.bulbs+=2;label="+2 tide bulbs    •    B   Camp   /   Eat for water";}
            game.harvested.Add(id);
            if(k<2)Scatter(find.foot,k);
            LandTile(find.tile);
            if(b==me)Flash(label);
            Save();
        }
        void Scatter(V p,int kind){
            for(int j=0;j<4;j++){
                V dir=Quaternion.AngleAxis(j*91,U)*F;
                var chip=Carve(stage,p+U*.8f+dir*.38f,kind==0?new V(.17f,.62f,.2f):V.one*.29f,kind==0?Bark:Rock,kind==0?6:1);
                var rb=chip.gameObject.AddComponent<Rigidbody>();
                rb.linearVelocity=dir*1.6f+U*(2+j*.24f);
                rb.angularVelocity=V.Cross(dir,U)*7;
                Destroy(chip.gameObject,.64f);
            }
        }
        void SyncHarvest(int previous){
            for(int i=previous;i<game.harvested.Count;i++){
                int key=game.harvested[i];if(key>=0)continue;
                int value=(-1-key)/128;
                var tile=new Vector2Int(value/256-128,value%256-128);
                if(chunks.ContainsKey(tile))LandTile(tile);
            }
        }
    }
}
