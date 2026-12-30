using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [System.Serializable] sealed class HabitatProfile {
        public string id,biome;
        public int supply,limit;
        public float low,high,normal,restBelow,restAbove,shelterWind,startle;
    }
    [System.Serializable] sealed class HabitatSettings {
        public int safeDistance,wardRadius,spacing,maxWards,wildLimit;
        public HabitatProfile[] profiles;
        [System.NonSerialized] public HabitatProfile hare,heron,hunter;
        public void Validate(){
            if(profiles==null||profiles.Length!=3||safeDistance<25||safeDistance>100||
               wardRadius<1||wardRadius>30||spacing<2*wardRadius||maxWards<1||maxWards>24||wildLimit<2||wildLimit>16)
                throw new System.FormatException("Invalid habitat limits");
            HabitatProfile Profile(string id,int food){
                var p=System.Array.Find(profiles,a=>a!=null&&a.id==id);
                if(p==null||string.IsNullOrWhiteSpace(p.biome)||p.supply!=food||p.limit<1||p.limit>wildLimit||
                   !(p.low<p.high&&p.normal>=.6f&&p.normal<=1&&p.startle>0&&p.startle<40&&
                     p.restBelow<p.restAbove&&p.shelterWind>0))throw new System.FormatException("Invalid habitat "+id);
                return p;
            }
            hare=Profile("wickhare",3);heron=Profile("inkHeron",4);hunter=Profile("quayHunter",3);
        }
    }
    public partial class Game
    {
        HabitatSettings ecology;
        const float BirthMargin=1,SteerMargin=1.7f;
        readonly List<int> wards=new List<int>(),beds=new List<int>();
        Campaign indexWorld;
        int indexRevision,indexCount;
        // Structure slots are stable only until the next authoritative construction change.
        void IndexHome(){
            if(indexWorld==game&&indexRevision==game.buildRevision&&indexCount==game.structures.Count)return;
            indexWorld=game;indexRevision=game.buildRevision;indexCount=game.structures.Count;
            wards.Clear();beds.Clear();
            for(int i=0;i<indexCount;i++){
                string id=game.structures[i].id;
                if(id=="ward")wards.Add(i);
                if(id=="bed")beds.Add(i);
            }
        }
        bool WardAllowed(V place){
            if(ProtectedSite(place))return false;
            float limit=62+ecology.wardRadius;
            for(int i=0;i<16;i++)
                if(V.ProjectOnPlane(place-Centre(i),U).sqrMagnitude<limit*limit)return false;
            return (place-Dais).sqrMagnitude>45*45;
        }
        bool ActiveWard(int index)=>WardState(index)==null;
        string WardState(int index){
            IndexHome();
            if(index<0||index>=game.structures.Count)return "Missing";
            var w=game.structures[index];
            if(w.id!="ward"||Timberwork.Strength(game.structures,w)<=0)return "Unsupported";
            if(w.disabled)return "Off";
            if(!WardAllowed(Position(w)))return "Restricted area";
            int rank=0;
            foreach(int other in wards){
                if(other>=index)break;
                var earlier=game.structures[other];
                if((Position(earlier)-Position(w)).sqrMagnitude<ecology.spacing*ecology.spacing)return "Overlap";
                rank++;
            }
            return rank<ecology.maxWards?null:"Ward limit";
        }
        bool WardAt(V p,out V centre,float margin=0){
            IndexHome();
            float range=ecology.wardRadius+margin;
            foreach(int i in wards){
                var w=game.structures[i];
                V q=Position(w);
                if((q-p).sqrMagnitude>range*range||!ActiveWard(i))continue;
                centre=q;return true;
            }
            centre=O;return false;
        }
        string WardPlan(Body builder,Structure w,int existing=-1){
            IndexHome();
            if(w.support<1||w.support>game.structures.Count||game.structures[w.support-1].id!="plinth"||
                Timberwork.Strength(game.structures,w)==0)return "Unsupported   /   Aim at a foundation";
            V p=Position(w);
            if(!WardAllowed(p))return "Too close to a district or encounter";
            if(existing<0&&wards.Count>=ecology.maxWards)return "Ward limit reached";
            foreach(int i in wards)
                if(i!=existing&&(Position(game.structures[i])-p).sqrMagnitude<ecology.spacing*ecology.spacing)
                    return "Overlap   /   Space wards "+ecology.spacing+" m apart";
            if(builder.combat>0||game.battle||game.mission>=0&&game.ending<0)return "Finish the fight first";
            float range=ecology.wardRadius+10;
            foreach(var b in bodies.Values)
                if(b.live&&(b.foe||b.enemyShot||b.human&&b.combat>0)&&(p-b.pos).sqrMagnitude<range*range)
                    return "Danger nearby   /   Wait for safety";
            return null;
        }
        bool WardReach(Body b,out int index){
            index=-1;
            if(b==me?building:b.input.building)return false;
            IndexHome();
            foreach(int i in wards){
                V top=Position(game.structures[i])+U;
                if((b.pos-top).sqrMagnitude>2.65f*2.65f)continue;
                if(Physics.Linecast(b.pos,top,out var hit,~0,QueryTriggerInteraction.Ignore)&&
                    hit.transform.GetComponentInParent<SitePiece>()?.slot!=i)continue;
                index=i;return true;
            }
            return false;
        }
        string WardPrompt(int i){
            var w=game.structures[i];
            string state=WardState(i)??("Active   /   "+ecology.wardRadius+" m");
            if(w.owner!=me.owner)return "Hearth Ward    /    "+state;
            return "E    "+(w.disabled?"Enable":"Disable")+" ward    /    "+state;
        }
        void ToggleWard(Body b,Order o){
            if(o.revision!=game.buildRevision||!WardReach(b,out int index)||index!=o.option)return;
            var w=game.structures[index];
            if(w.owner!=b.owner)return;
            if(w.disabled&&WardPlan(b,w,index) is string reason){if(b==me)Flash(reason);return;}
            w.disabled=!w.disabled;game.buildRevision++;
            CampModels();Save();Tone(w.disabled?176:524);
        }
        void WardModel(Transform t,bool solid,bool on){
            var hue=on?"75D6CF":Thatch;
            if(solid){
                var post=t.gameObject.AddComponent<CapsuleCollider>();
                post.center=U*.8f;post.height=1.6f;post.radius=.19f;
            }
            Carve(t,U*.15f,new V(.58f,.33f,.58f),Rock,3);
            Stroke(t,O,U*1.16f,.19f,Bark,2);
            for(int j=0;j<3;j++)
                Carve(t,U*(.34f+j*.29f),new V(.22f,.073f,.22f),Gold,6);
            var head=Group("Compass rose",U*1.24f,t);
            head.localScale=V.one*.64f;
            Hoop(head,O,.48f,Gold,16);
            for(int i=0;i<8;i++){
                V d=Quaternion.AngleAxis(45*i,F)*U;
                Stroke(head,d*.42f,d*(i%2==0?.71f:.53f),.098f,hue,8);
            }
            Carve(head,O,new V(.35f,.71f,.38f),hue,0,on);
            if(solid)return;
            for(int plane=0;plane<3;plane++){
                var arc=Group("Hearth Ward boundary",O,t);
                if(plane!=0)arc.localRotation=Quaternion.AngleAxis(90,plane==1?R:F);
                DrawArc(arc.gameObject.AddComponent<LineRenderer>());
            }
            void DrawArc(LineRenderer ring){
                ring.sharedMaterial=Paint(hue,true);ring.useWorldSpace=false;ring.loop=true;ring.widthMultiplier=.14f;
                ring.positionCount=80;
                for(int i=0;i<80;i++)ring.SetPosition(i,Quaternion.AngleAxis(i*4.5f,U)*F*ecology.wardRadius);
            }
        }

        readonly List<Body> patrol=new List<Body>();
        void SaltwindPatrol(){
            var profile=ecology.hunter;
            bool hunting=daylight<=profile.restAbove;
            for(int i=patrol.Count-1;i>=0;i--){
                var b=patrol[i];
                if(!b.live){patrol.RemoveAt(i);bodies.Remove(b.id);if(b.rb)Destroy(b.rb.gameObject);continue;}
                bool close=false;
                foreach(var p in party.Values)if((p.pos-b.pos).sqrMagnitude<86*86){close=true;break;}
                if(!close&&b.combat<=0){patrol.RemoveAt(i);bodies.Remove(b.id);Destroy(b.rb.gameObject);continue;}
                b.patrolPoint=b.checkpoint;
                if(!hunting)continue;
                V point=b.checkpoint+Quaternion.AngleAxis(clock*14+b.id,U)*F*4;
                foreach(var prey in wild.Values)if(!prey.bird&&(prey.p-b.checkpoint).sqrMagnitude<100){
                    point=prey.p;break;
                }
                if(Footing(point,out var floor)&&!WardAt(point,out _,2))b.patrolPoint=floor.point+U*1.3f;
            }
            if(!hunting||patrol.Count>=profile.limit||clock<game.nextHunter)return;
            foreach(var n in meadows.Values){
                V p=n.foot;
                if(n.kind!=profile.supply||p.z<46||p.z>100||Mathf.Abs(p.x)>56||p.y<profile.low||p.y>profile.high||
                    Gust(p).sqrMagnitude>profile.shelterWind*profile.shelterWind)continue;
                bool nearby=false;
                foreach(var hero in party.Values)if((p-hero.pos).sqrMagnitude<55*55){nearby=true;break;}
                if(!nearby||!Birth(p,true,out var spawn)||!Footing(p,out var ground)||ground.normal.y<profile.normal)continue;
                bool occupied=false;
                foreach(var other in patrol)if((p-other.checkpoint).sqrMagnitude<16*16)occupied=true;
                if(occupied)continue;
                int prior=context;context=Shore;
                var hunter=Spawn(1,spawn,species:Habitat(0,1,(int)(clock/1200)),morph:patrol.Count);
                context=prior;
                hunter.ordinary=hunter.roaming=true;hunter.patrolPoint=spawn;patrol.Add(hunter);
                game.nextHunter=clock+45;
                break;
            }
        }
        // Test a conservative view cone on the host. A client cannot request a spawn.
        bool Unseen(V q){
            foreach(var traveller in party.Values){
                V ray=q-traveller.pos;
                if(ray.sqrMagnitude<ecology.safeDistance*ecology.safeDistance)return false;
                V direction=traveller.input.view;
                if(direction.sqrMagnitude<.1f)direction=traveller.input.aim;
                if(direction.sqrMagnitude<.1f)direction=traveller.rb.rotation*F;
                if(V.Dot(direction.normalized,ray.normalized)>-.12f)return false;
                if(traveller==me&&eye){
                    V pixel=eye.WorldToViewportPoint(q);
                    if(pixel.z>0&&pixel.x>-.1f&&pixel.x<1.1f&&pixel.y>-.1f&&pixel.y<1.1f)return false;
                }
            }
            return true;
        }
        bool Birth(V at,bool predator,out V site){
            site=O;
            if(!Physics.Raycast(at+U*4,-U,out var soil,10,~0,QueryTriggerInteraction.Ignore)||
               !(soil.collider is MeshCollider)||soil.normal.y<.67f||soil.point.y<tide+.17f)return false;
            if(soil.collider.name!="Landscape"||(soil.point-Dais).sqrMagnitude<35*35)return false;
            // Wildlife positions are foot contacts. Hunters store their body centre.
            site=predator?soil.point+U*1.32f:soil.point;
            V centre=predator?site:site+U*.48f;
            if(!Unseen(site)||!predator&&!Unseen(centre)||UnderRoof(centre)||predator&&WardAt(site,out _,BirthMargin))return false;
            if(V.Dot(-fields.Sample(site).normalized,soil.normal)<.63f)return false;
            return !Physics.CheckSphere(centre,predator?1f:.28f,~0,QueryTriggerInteraction.Ignore);
        }
    }
}
