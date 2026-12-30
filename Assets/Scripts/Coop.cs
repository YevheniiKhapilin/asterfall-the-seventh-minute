using System;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Collections;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using V=UnityEngine.Vector3;

namespace Liminal
{
    [Serializable] class Pose
    {
        public int id,kind,hp,max,species,morph,swing,home;
        public float food,water,heat,empty,fed,combat,stamina;
        public bool hostile;
        public float windup,reaction,reachTime,spent,broken,dry,armorDelay;
        public V p,u,recoil,velocity;
        public Quaternion q;
        public string owner;
        public float stable,drive,attack,cast;
        public bool ground,guard,anchored;
    }
    [Serializable] class Sync
    {
        // JsonUtility can materialize a default inline Campaign for a null field.
        // Never replace an actual world with that object on pose-only updates.
        public bool full;
        public Campaign campaign;
        public Pose[] poses;
        public Toll[] tolls;
        public Wild[] wildlife;
        public int location,sleepEpoch,destination,ready;
        public string sleepNotice;
        public float[] bridges;
        public float clock, echo;
    }
    public partial class Game
    {
        NetworkManager net;
        float heartbeat;
        bool lost;
        static string LocalAddress()
        {
            foreach(var nic in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()){
                if(nic.OperationalStatus!=System.Net.NetworkInformation.OperationalStatus.Up)continue;
                foreach(var u in nic.GetIPProperties().UnicastAddresses){
                    if(u.Address.AddressFamily!=AddressFamily.InterNetwork)continue;
                    var a=u.Address.GetAddressBytes();
                    if(a[0]==10 || a[0]==192&&a[1]==168 || a[0]==172&&a[1]>=16&&a[1]<=31)return u.Address.ToString();
                }
            }
            return "127.0.0.1";
        }
        async void Connect(bool join,bool loop=false)
        {
            if(busy||online||net)return;
            busy=true;error="";
            try{
                var go=new GameObject("Crew");
                var transport=go.AddComponent<UnityTransport>();
                net=go.AddComponent<NetworkManager>();
                net.NetworkConfig=new NetworkConfig{NetworkTransport=transport,EnableSceneManagement=false,ConnectionApproval=true};
                string id=Guid.NewGuid().ToString("N");
                string pass="";
                invite="";
#if ASTER_QA || UNITY_EDITOR
                if(loop&&join&&probePeer!=null)id=probePeer;
#endif
                if(loop)transport.SetConnectionData("127.0.0.1",7977);
                else if((join&&code.Contains("/"))||(!join&&string.IsNullOrEmpty(Application.cloudProjectId))){
                    string ip;
                    if(join){
                        var fields=code.Trim().Split('/');
                        if(fields.Length!=2||!IPAddress.TryParse(fields[0],out var addr)||addr.AddressFamily!=AddressFamily.InterNetwork)
                            throw new Exception("Enter the full invitation from your host.");
                        ip=addr.ToString();pass=fields[1];
                    }else{
                        ip=LocalAddress();pass=Guid.NewGuid().ToString("N").Substring(0,12);
                        invite=ip+"/"+pass;
                    }
                    if(!PlayerPrefs.HasKey("crew"))PlayerPrefs.SetString("crew",id);
                    id=PlayerPrefs.GetString("crew");
                    transport.SetConnectionData(ip,7977,ip);
                }else{
                    if(string.IsNullOrEmpty(Application.cloudProjectId))throw new Exception("Enter a LAN invite from another player on your network.");
                    await UnityServices.InitializeAsync();
                    if(!AuthenticationService.Instance.IsSignedIn)await AuthenticationService.Instance.SignInAnonymouslyAsync();
                    id=AuthenticationService.Instance.PlayerId;
                    if(join){
                        var allocation=await RelayService.Instance.JoinAllocationAsync(code.Trim().ToUpperInvariant());
                        transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));
                    }else{
                        var allocation=await RelayService.Instance.CreateAllocationAsync(3);
                        invite=await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                        transport.SetRelayServerData(allocation.ToRelayServerData("dtls"));
                    }
                }
                net.NetworkConfig.ConnectionData=Encoding.UTF8.GetBytes(pass+"|"+id);
                net.ConnectionApprovalCallback=(request,response)=>{
                    response.Approved=net.ConnectedClientsIds.Count<4 && request.Payload.Length<=100;
                    if(response.Approved){
                        var fields=Encoding.UTF8.GetString(request.Payload).Split('|');
                        if(fields.Length!=2||fields[0]!=pass){response.Approved=false;response.Pending=false;return;}
                        var raw=fields[1];
                        if(raw.Length<4||!raw.All(char.IsLetterOrDigit))raw="Peer"+request.ClientNetworkId;
                        names[request.ClientNetworkId]="Guest-"+raw;
                    }
                    response.CreatePlayerObject=false;response.Pending=false;
                };
                net.OnClientConnectedCallback+=Joined;
                net.OnClientDisconnectCallback+=Left;
                online=true;guest=join;lost=false;
                if(!(join?net.StartClient():net.StartHost()))throw new Exception("Could not start the transport.");
                net.CustomMessagingManager.RegisterNamedMessageHandler("order",Receive);
                net.CustomMessagingManager.RegisterNamedMessageHandler("world",Observe);
                if(join)net.CustomMessagingManager.RegisterNamedMessageHandler("notice",ReadNotice);
                if(join){
                    playing=true;panel="waiting";local=-1;
                }else{Play();if(!playing)StopNet();}
            }catch(Exception e){error=e.Message;StopNet();}
            finally{busy=false;}
        }
        void Joined(ulong id)
        {
            if(guest){local=(int)net.LocalClientId;return;}
            if(id==0)return;
            needsSync=true;
        }
        // Netcode drains queued messages before the disconnect callback. Once a
        // close is requested, a queued interaction can no longer change this campaign.
        readonly System.Collections.Generic.HashSet<ulong> closingPeers=new System.Collections.Generic.HashSet<ulong>();
        void ClosePeer(ulong id){
            if(closingPeers.Add(id))net.DisconnectClient(id);
        }
        void Left(ulong id)
        {
            if(!online)return;
            if(probe)Debug.Log("PROBE left "+id+" / guest "+guest+" / party "+party.Count);
            if(guest){lost=true;return;}
            closingPeers.Remove(id);names.Remove(id);
            ResetRest("A traveller disconnected");
            if(party.TryGetValue((int)id,out var b)){Remember(b);Vanish(b);party.Remove((int)id);bodies.Remove((int)id);Destroy(b.rb.gameObject);Rescale();Save();}
        }
        void StopNet()
        {
            online=false;guest=false;lost=false;
            if(!net)return;
            var closing=net;
            closing.OnClientConnectedCallback-=Joined;
            closing.OnClientDisconnectCallback-=Left;
            // Shutdown queues a transport close for the next network update. Destroying
            // the driver this frame leaves the host with a ghost character until timeout.
            closing.Shutdown();
            StartCoroutine(FinishClose(closing));
        }
        System.Collections.IEnumerator FinishClose(NetworkManager closing){
            while(closing&&closing.ShutdownInProgress)yield return null;
            if(closing)Destroy(closing.gameObject);
            if(net==closing){net=null;names.Clear();closingPeers.Clear();}
        }
        void Feedback(Body actor,string text){
            if(actor==me){Flash(text);return;}
            if(guest||!online||!net||!net.IsServer||closingPeers.Contains((ulong)actor.id)||!net.ConnectedClients.ContainsKey((ulong)actor.id))return;
            using var writer=new FastBufferWriter(512,Allocator.Temp);
            writer.WriteValueSafe(text);
            net.CustomMessagingManager.SendNamedMessage("notice",(ulong)actor.id,writer,NetworkDelivery.ReliableSequenced);
        }
        void ReadNotice(ulong sender,FastBufferReader reader){
            if(!guest||sender!=0||reader.Length>512)return;
            reader.ReadValueSafe(out string text);
            Flash(text);
        }
        void Send(Order o)
        {
            if(!net||!net.IsConnectedClient)return;
            using var w=new FastBufferWriter(1024,Allocator.Temp);
            w.WriteValueSafe(JsonUtility.ToJson(o),true);
            net.CustomMessagingManager.SendNamedMessage("order",0,w,o.key==0&&string.IsNullOrEmpty(o.action)?NetworkDelivery.UnreliableSequenced:NetworkDelivery.ReliableSequenced);
        }
        void Receive(ulong sender,FastBufferReader r)
        {
            if(!online||guest||!playing||sender==0||r.Length>1024||closingPeers.Contains(sender)||!net.ConnectedClients.ContainsKey(sender))return;
            r.ReadValueSafe(out string json,true);
            var o=JsonUtility.FromJson<Order>(json);
            if(o==null)return;
            if(!party.TryGetValue((int)sender,out var b)){
                if(o.action!="join"||party.Count>=4)return;
                string tag=net.ConnectedClients[sender].ClientId.ToString();
                if(names.TryGetValue(sender,out var name))tag=name;
                if(party.Values.Any(x=>x.owner==tag)){ClosePeer(sender);return;}
                AddPlayer((int)sender,tag);Save();return;
            }
            if(!string.IsNullOrEmpty(o.action)){
                if(o.action=="build"||o.action=="remove"){BuildCommand(b,o);return;}
                // An interaction and the preceding movement packet can arrive out of order.
                // Read mode on the reliable interaction itself.
                if(o.action=="ferry"&&o.building){Feedback(b,"N   Leave construction to use the scale");return;}
                if(o.action=="rest"){Vote(b,o);return;}
                if(o.action=="ward"){ToggleWard(b,o);return;}
                if(o.action=="ring"){StrikeBell(b,o.option);return;}
                if(o.action=="gather"){Gather(b,o.option);return;}
                if(o.action=="coat"){Outfit(b,o.option);return;}
                if(o.action=="socket"){Socket(b,o.option,o.key);return;}
                if(o.action=="make"){Make(b,o.option);return;}
                if(o.action=="camp"){if(o.aim.sqrMagnitude<=1.1f)b.input.aim=o.aim;TrailAction(b,o.option);}else if(o.action!="join")Use(b,o.action,o.option,o.key);
                return;
            }
            if(!(o.view.sqrMagnitude<=1.1f&&o.move.sqrMagnitude<=2.1f&&o.bearing.sqrMagnitude<=1.1f))return;
            if(!(o.aim.sqrMagnitude<=1.1f)){if(o.key!=4)return;o.aim=O;}
            b.input=o;b.mark=Time.unscaledTime;
            Act(b,o.key,o.option);
        }
        readonly System.Collections.Generic.Dictionary<ulong,string> names=new System.Collections.Generic.Dictionary<ulong,string>();
        void Observe(ulong sender,FastBufferReader r)
        {
            if(!guest||sender!=0)return;
            local=(int)net.LocalClientId;
            r.ReadValueSafe(out string json);
            var s=JsonUtility.FromJson<Sync>(json);
            if(!s.full)s.campaign=null;
            int old=game.age,previous=game.ending;

            int localPlace=game.location;
            bool rebuild=me==null||(s.campaign!=null&&(s.campaign.age!=old||game.battle!=s.campaign.battle||game.mission!=s.campaign.mission));
            int edits=game.earth.Count,picked=game.harvested.Count;
            if(s.campaign!=null){
                game=s.campaign;
                if(!rebuild){
                    game.location=localPlace;SyncHarvest(picked);
                    for(int i=edits;i<game.earth.Count;i++)Recut(game.earth[i]);
                }
            }
            if(rebuild){
                if(s.campaign==null)return;
                announce=old<0&&game.age>=0; Scene(s.location);
            }
            if(previous<0&&game.ending>=0)panel="ending";
            if(s.sleepEpoch!=sleepEpoch&&panel=="rest"){panel="";Flash(s.sleepNotice??"Rest cancelled");}
            sleepEpoch=s.sleepEpoch;destination=s.destination;ready=s.ready;
            clock=s.clock;if(s.bridges!=null)echoes=s.bridges;
            foreach(var b in bodies.Values.ToArray()){
                if(!s.poses.Any(p=>p.id==b.id)){bodies.Remove(b.id);party.Remove(b.id);Destroy(b.rb.gameObject);}
            }
            foreach(var p in s.poses){
                if(!bodies.TryGetValue(p.id,out var b))b=Spawn(p.kind,p.p,p.id,p.owner,p.species,p.morph);
                if((b.pos-p.p).sqrMagnitude>400)b.rb.position=p.p;
                if(b.human){
                    var pack=Stats(b);
                    pack.spent=p.spent;pack.broken=p.broken;
                    pack.food=p.food;pack.water=p.water;pack.heat=p.heat;pack.stamina=p.stamina;
                    pack.fed=p.fed;pack.empty=p.empty;b.combat=p.combat;
                    b.dry=p.dry;b.RestoreHit(Time.time,p.armorDelay);
                }
                b.hostVelocity=p.velocity;b.home=p.home;b.swing=p.swing;b.recoil=p.recoil;b.enemyShot=p.hostile;
                b.anchored=p.anchored;b.reaction=p.reaction;b.reachTime=p.reachTime;b.windup=p.windup;b.guard=p.guard;b.nextPos=p.p;b.up=p.u;b.hp=p.hp;b.limit=p.max;b.stable=p.stable;
                b.rb.rotation=p.q;b.drive=p.drive;b.grounded=p.ground;b.attack=p.attack;b.cast=p.cast;
            }
            ObserveWild(s.wildlife);
            foreach(var body in bodies.Values)if(body.guard)body.toll=null;
            if(s.tolls!=null)foreach(var t in s.tolls)
                if(bodies.TryGetValue(t.caster,out var guard)&&guard.guard)guard.toll=t;
            if(me!=null&&rebuild){StreamGround(true);Survey();}
            if(s.campaign!=null){
                CampModels();Refresh();
                if(game.journal.Count>0 && !rebuild)Flash(game.journal.Last());
            }
        }
        static void ExpireInput(Body b,float now){
            if(now-b.mark<=.22f)return;
            b.input.move=O;b.input.fast=b.input.glide=false;b.input.key=0;
        }
        void NetworkTick()
        {
            if(!online||!net)return;
            if(lost){Home();error="Session closed. The host can reopen the campaign.";return;}
            heartbeat+=Time.unscaledDeltaTime;
            if(guest){
                if(me==null&&heartbeat>.5f){Send(new Order{action="join"});heartbeat=0;}
                foreach(var b in bodies.Values)b.rb.position=V.Lerp(b.pos,b.nextPos,1-Mathf.Exp(-23*Time.deltaTime));
                return;
            }
            if(heartbeat<.067f||party.Count<2)return;
            heartbeat=0;
            if((int)(clock*15)%45==0)needsSync=true;
            foreach(var b in party.Values)if(b.id!=0)ExpireInput(b,Time.unscaledTime);
            var s=new Sync{full=needsSync,sleepEpoch=sleepEpoch,destination=destination,ready=ready,sleepNotice=sleepNotice,campaign=needsSync?game:null,clock=clock,echo=echoUntil,location=region,bridges=echoes,
                wildlife=wild.Values.ToArray(),
                tolls=bodies.Values.Where(b=>b.live&&b.toll!=null).Select(b=>b.toll).ToArray(),
                poses=bodies.Values.Where(b=>b.live).Select(b=>new Pose{id=b.id,home=b.home,
                    food=b.human?Stats(b).food:0,water=b.human?Stats(b).water:0,heat=b.human?Stats(b).heat:0,
                    stamina=b.human?Stats(b).stamina:0,empty=b.human?Stats(b).empty:0,fed=b.human?Stats(b).fed:0,combat=b.combat,
                    dry=Mathf.Max(b.dry,0),armorDelay=b.human?b.ArmorDelay(Time.time):0,
                    spent=b.human?Stats(b).spent:0,broken=b.human?Stats(b).broken:0,swing=b.swing,recoil=b.recoil,hostile=b.enemyShot,species=b.species,morph=b.morph,windup=b.windup,reachTime=b.reachTime,reaction=b.reaction,p=b.pos,q=b.rb.rotation,u=b.up,hp=b.hp,kind=b.kind,
                    max=b.limit,owner=b.owner,velocity=b.human?b.rb.linearVelocity:O,stable=b.stable,drive=b.drive,ground=b.grounded,guard=b.guard,anchored=b.anchored,attack=b.attack,cast=b.cast}).ToArray()};
            var data=JsonUtility.ToJson(s);
            using var w=new FastBufferWriter(data.Length*2+16,Allocator.Temp);
            w.WriteValueSafe(data);
            foreach(var id in net.ConnectedClientsIds)if(id!=0&&!closingPeers.Contains(id))net.CustomMessagingManager.SendNamedMessage("world",id,w,NetworkDelivery.ReliableFragmentedSequenced);
            needsSync=false;
        }
    }
}
