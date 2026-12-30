using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.IO;
namespace Liminal
{
    public partial class Game
    {
        bool probe;
#if ASTER_QA || UNITY_EDITOR
        bool capturingFrames;
        Vector3 scriptMove;
        string folder;
        IEnumerator Capture(string label)
        {
            yield return new WaitForSecondsRealtime(.42f);
            yield return new WaitForEndOfFrame();
            var tex=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,label+".png"),tex.EncodeToPNG()); Destroy(tex);
            Debug.Log("PROBE "+label+" / "+Place+" / "+bodies.Count);
        }
        void Check(bool result,string name)
        {
            if(!result){Debug.LogError("FAILED "+name);Application.Quit(2);throw new Exception(name);}
            Debug.Log("PASS "+name);
        }
        void Visit(string label,int i,string command=null)
        {
            var m=points.First(a=>a.area==region&&a.action==label&&a.index==i);
            me.rb.position=m.pos+U;Use(me,command??label,i);
        }
        IEnumerator RuntimeCheck()
        {
            string root=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try{
                var old=new Campaign{version=1,earth=null,seed=0};
                old.Change(2,"anchor","Keeper");
                var f=Path.Combine(root,"migration.json");
                File.WriteAllText(f,JsonUtility.ToJson(old));
                var migrated=saves.Load(f);
                Check(migrated.version==3&&migrated.chapters[2].tuned==7&&migrated.earth!=null,"migrate previous slot");
                saves.Commit(f,migrated);
                File.WriteAllText(f,"{");
                Check(saves.Load(f).chapters[2].anchor&&File.Exists(f+".bak"),"recover damaged slot");
            }finally{Directory.Delete(root,true);}
            var map=new Gravity.FieldMap();
            var volume=new Gravity.Volume{radius=3,Priority=7};
            map.fields.Add(volume);
            foreach(var axis in new[]{R,-R,U,-U,F,-F}){
                volume.vector=axis*23;
                Check(map.Sample(O)==axis*23,"gravity axis "+axis);
            }
            map.fields.Add(new Gravity.Volume{radius=2,vector=F*23,Priority=7});
            Check(map.Sample(O)==O && map.Sample(U*5)==-U*23,"gravity blend and exit");
            map.fields.Add(new Gravity.Volume{radius=2,Priority=9,shape=Gravity.Geometry.Planet});
            Check(map.Sample(R)==-R*23,"gravity priority");
            playing=true;game=new Campaign();Scene(-1);panel="";
            yield return new WaitForSecondsRealtime(.32f);
            Check(me.grounded,"player grounded");
            me.input.aim=F;Act(me,1,0);yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();Check(me.rb.linearVelocity.y>5,"jump impulse");
            var scout=Stats(me);
            scout.fruit=1;scout.food=40;me.wait=0;TrailAction(me,2);
            Check(scout.fruit==0&&scout.food==58,"forage consumption");
            scout.food=100;me.wait=0;
            var before=stage;
            me.rb.position=Centre(1)+U*1.35f;
            StreamGround(true);Survey();Track();
            Check(stage==before&&region==1&&chunks.ContainsKey(Tile(me.pos)),"cross a district without changing stage");
            Visit("rune",2);
            me.rb.position=Centre(0)+U*1.35f;
            StreamGround(true);Survey();Track();
            Visit("rune",1);
            Check(game.chapters[1].tuned==4&&game.chapters[0].tuned==2,"district progress remains independent");
            game.chapters[0].tuned=0;
            Scene(0);
            me.input.aim=F;Act(me,9,0);
            Check(echoBridge.gameObject.activeSelf,"echo span");
            Visit("read",0);
            Check((game.lessons&1)!=0,"archive teaches directional stream");
            Visit("talk",0);
            foreach(int i in tale.sequence)Visit("rune",i);
            Visit("anchor",0);
            Check(quest.anchor&&progress==3,"rune record");
            Visit("talk",0,"give");
            Visit("open",0);int ore=Stats(me).ore;
            Check(quest.chest&&ore==2&&Stats(me).Has(0),"quest, buff and coffer");
            Visit("open",0);
            Check(Stats(me).ore==ore,"no double reward");
            Visit("stairs",0);
            var entry=me.pos;
            Use(me,"stairs",0);
            Check(entry==me.pos,"stair sign does not teleport");
            Physics.SyncTransforms();
            for(int j=1;j<switchback.Length;j++){
                var a=switchback[j-1];var z=switchback[j];bool supported=true;
                for(int k=0;k<=24;k++){
                    var p=Centre(0)+Vector3.Lerp(a,z,k/24f);
                    if(!Physics.Raycast(p+U*1.6f,-U,out var step,2.4f)||step.normal.y<.85f)supported=false;
                }
                Check(supported,"continuous sky stair "+j);
            }
            me.rb.position=Centre(0)+switchback[switchback.Length-1]+U;
            Check(Aloft,"sky vault landing");
            Visit("balance",0);
            Check(!quest.balanced,"reject an unproven answer");
            Visit("trace",0);Visit("trace",1);
            for(int d=0;d<3;d++)for(int k=1;k<plans[0].weight[d];k++)Visit("dial",d);
            Visit("balance",0);
            Check(quest.balanced&&bodies.Values.Any(b=>b.guard),"solve and summon warden");
            Damage(bodies.Values.First(b=>b.guard),10000);
            Visit("relic",0);
            Check(quest.relic&&Stats(me).relics==1,"relic delivered");
            var smithTest=Stats(me);smithTest.wood=6;smithTest.ore=ore+3;
            Make(me,3);Check(smithTest.weapon==0,"deny missing relic");
            Make(me,2);Make(me,2);
            Check(smithTest.weapon==2&&smithTest.wood==1&&smithTest.ore==ore,"craft and re-equip without duplicate cost");
            Visit("stairs",0);
            me.input.aim=F;Act(me,13,0);
            Check((game.practice&1)!=0&&fields.Sample(me.pos).z>20,"learned field alters local fall");
            me.cast=0;
            for(int j=1;j<4;j++)game.Change(j,"anchor","Keeper");
            Act(me,12,0);
            me.input.aim=-F;heading=-F;
            // Run the real fixed-step controller down the entire causeway.
            for(int j=0;j<800&&me.pos.z> -91;j++){
                scriptMove=-F;
                if(j%80==0)Debug.Log("ROUTE "+j+" @ "+me.pos+" grounded "+me.grounded);
                yield return new WaitForFixedUpdate();
            }
            scriptMove=O;Track();Debug.Log("ROUTE end "+me.pos+" near "+Nearest(me)?.action);
            Check(me.pos.z<= -91&&me.pos.y>10&&Nearest(me)?.action=="gate","walk from hearth to guardian");
            Use(me,"gate",-2);
            var positionBefore=me.pos;
            yield return null;yield return null;
            Check(region==-2&&(me.pos-positionBefore).magnitude<1,"guardian starts without teleport");
            var boss=bodies.Values.First(b=>b.kind==3);
            me.input.aim=(boss.pos-me.pos).normalized;
            Act(me,8,7);
            Check(boss.hp<boss.limit,"gravity damage");
            Damage(boss,10000);
            yield return null;
            yield return null;
            Check(region==-3 && panel=="tree" && game.firstAct.Length==8,"guardian to tree");
            panel="";
            game.Change(0,"kill","Keeper");
            Check(!game.firstAct[0].dead && game.chapters[0].dead,"immutable recap");
            var snapshot=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
            Check(snapshot.Valid()&&snapshot.players[0].ore==ore+4&&snapshot.players[0].Owns(10),"Unity save round trip including guardian salvage");
            for(int j=8;j<12;j++)game.Change(j,"anchor","Keeper");
            Visit("choice",1);
            positionBefore=me.pos;
            yield return null;yield return null;
            Check(region==-4,"second act");
            Check((me.pos-positionBefore).magnitude<1,"finale starts without teleport");
            foreach(var t in bodies.Values.Where(b=>b.foe).ToArray())Damage(t,9999);
            for(int i=2;i>=0;i--){
                Visit("seal",i);
                Check((game.seals&(1<<i))==0,"clock requires reversal "+i);
                me.hook=0;me.stable=100;me.input.aim=F;Act(me,9,0);
            }
            Check(game.ending==9&&panel=="ending","ending reached");
            yield return null;
            var tile=new Vector2Int(0,3);
            LandTile(tile);
            var mesh=chunks[tile].sharedMesh;
            Check(mesh.vertexCount>0 && mesh.triangles.Length>0,"generated terrain geometry");
            var cut=new EarthEdit{x=0,y=-1,z=168,radius=3.2f};
            game.earth.Add(cut);
            Recut(cut);
            var modified=mesh.vertices;
            var saved=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
            game=saved;
            ClearGround();
            LandTile(tile);
            Check(saved.earth.Count==1 && modified.SequenceEqual(chunks[tile].sharedMesh.vertices)
                && modified.Any(v=>v.x<2 && Mathf.Abs(v.z-24)<2 && v.y< -2),"terrain cut survives reload");
            ClearGround();
            for(int route=0;route<4;route++){
                game=new Campaign();game.Change(0,"talk","Keeper");
                for(int i=0;i<4;i++)game.Change(i,"anchor","Keeper");
                if(route>0)game.Change(0,new[]{"","give","sell","kill"}[route],"Keeper");
                game.Wake();Scene(8);
                Check(Legacy(8)==route&&points.Exists(m=>m.action=="talk"&&m.index==8),"Second Harbour route "+route);
                game.Change(8,"kill","Keeper");
                foreach(int i in new[]{2,0,1})Visit("rune",i);
                Visit("anchor",8);
                Check(game.chapters[8].anchor&&Legacy(8)==route,"recover without Ada "+route);
            }
            TrialGather();
            Check(TrialHouse(true),"buildable wilderness site");
            Debug.Log("RUNTIME CHECK COMPLETE");
            Application.Quit();
        }
        IEnumerator LongClock(){
            playing=true;game=new Campaign();clock=0;Scene(-1);panel="help";
            var prior=Physics.simulationMode;
            Physics.simulationMode=SimulationMode.Script;
            try{
                var hero=me;
                for(int batch=0;batch<360;batch++){
                    for(int tick=0;tick<1000;tick++){
                        Simulate(.02f);
                        Physics.Simulate(.02f);
                    }
                    if(batch%60==59){
                        game.time=clock;Remember(hero);
                        Check(hero.live&&hero.hp>0&&hero.grounded&&hero.pos.sqrMagnitude<9&&game.Valid(),
                            "hearth day "+((batch+1)/60));
                    }
                    yield return null;
                }
                Check(Mathf.Abs(clock-7200)<.01f,"360000 physics steps retain world time");
                Debug.Log("CLOCK CHECK COMPLETE");
            }finally{Physics.simulationMode=prior;}
            Application.Quit();
        }
        void TrialGather(){
            game=new Campaign();Scene(-1);panel="";Physics.SyncTransforms();
            var bag=Stats(me);
            OpenBook(2);ChoosePiece(0);
            Check(!building&&bag.Known==0,"cannot bypass timber discovery with construction hotkey");
            panel="";near=null;
            for(int k=0;k<3;k++){
                var node=stage.GetComponentsInChildren<Supply>().First(n=>n.kind==k&&n.foot.sqrMagnitude>900);
                int id=node.key;var tile=node.tile;
                var others=chunks[tile].GetComponentsInChildren<Supply>().Where(n=>n.key!=id).ToDictionary(n=>n.key,n=>n.foot);
                me.rb.position=U*1.35f;me.wait=0;Gather(me,id);FindSupplies();
                Check(!closeSupply&&!game.harvested.Contains(id),"out of range hidden and denied "+k);
                me.rb.position=node.foot+U*1.38f-F*1.53f;
                Physics.SyncTransforms();FindSupplies();
                Check(closeSupply==node&&gleam.gameObject.activeSelf,"close resource glint "+k);
                for(int n=0;n<blows[k];n++){
                    me.wait=0;Gather(me,id);
                    if(n+1<blows[k])Check(!game.harvested.Contains(id),"no early material "+k+" hit "+n);
                }
                Physics.SyncTransforms();me.wait=0;Gather(me,id);
                var after=chunks[tile].GetComponentsInChildren<Supply>();
                Check(game.harvested.Count==k+1&&after.Length==others.Count&&after.All(n=>others.TryGetValue(n.key,out var pos)&&pos==n.foot),"harvest once without moving neighbours "+k);
            }
            Check(bag.wood==8&&bag.ore==3&&bag.fruit==2,"three harvest yields");
            OpenBook(2);ChoosePiece(2);
            Check(building&&part==2&&panel=="","learned wall can enter placement");
            DropPreview();bag.wood=bag.fruit=bag.ore=0;
            game=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));Scene(-1);
            Check(game.Valid()&&Stats(me).Knows(7)&&!Stats(me).Knows(8)&&stage.GetComponentsInChildren<Supply>().All(n=>!game.harvested.Contains(n.key)),"spent supplies stay learned and harvested nodes stay gone after reload");
            var visitor=new Traveller{id="Visitor"};
            game.chapters[2].cache=true;game.Reward(visitor,2);
            Check(visitor.Knows(Traveller.Ore)&&!visitor.Knows(Traveller.Timber),"dungeon ore discovery");
            var hunter=new Traveller{id="Hunter"};
            game.chapters[3].hunted=true;game.Reward(hunter,3);
            Check(hunter.Knows(Traveller.Ore)&&hunter.ore==3,"miniboss ore discovery");
        }
        bool TrialHouse(bool report,bool extend=false){
            if(!extend){game=new Campaign();clock=1;Scene(-1);}
            Physics.SyncTransforms();
            var pack=Stats(me);if(!extend)pack.wood=30;
            Order command=null;
            Vector3 spot=O;
            for(int z=32;z<80&&command==null;z+=4)for(int x=-40;x<=40;x+=4){
                var q=new Vector3(x,0,z);
                if(!Physics.Raycast(q+U*11,-U,out var ground,16)||ground.collider.name!="Landscape")continue;
                me.rb.position=ground.point-F*5+U*2;
                me.grounded=true;
                var aim=(ground.point-me.pos-U*.49f).normalized;
                if(PlanPiece(me,aim,0,0,out var foundation,out _)!=null)continue;
                spot=Position(foundation);
                if(Physics.CheckBox(spot+U*2.35f,new Vector3(2.1f,2.34f,2.1f)))continue;
                command=new Order{action="build",aim=aim,revision=game.buildRevision};break;
            }
            if(command==null)return false;
            BuildCommand(me,command);BuildCommand(me,command);
            if(report)Check(game.structures.Count==1&&pack.wood==27,"repeat foundation order charges once");
            me.rb.position=spot-F*5+U*2;
            void Craft(int kind,int angle,Vector3 position,bool remove=false){
                Physics.SyncTransforms();
                var aim=(position-me.pos-U*.49f).normalized;
                if(!remove&&PlanPiece(me,aim,kind,angle,out _,out _) is string reason)Debug.Log("BUILD TRACE "+kind+" "+reason);
                BuildCommand(me,new Order{action=remove?"remove":"build",option=kind,angle=angle,aim=aim,revision=game.buildRevision});
            }
            Craft(2,0,spot);Craft(2,1,spot);Craft(2,3,spot);
            if(report)Check(game.structures.Count==4&&pack.wood==21,"three snapped walls with rotation");
            Craft(0,0,spot,true);
            if(report)Check(game.structures.Count==4,"occupied support cannot be dismantled");
            Craft(5,0,spot+F*1.89f+U*1.62f);
            Craft(3,2,spot);
            Physics.SyncTransforms();
            if(report){
                Check(game.structures.Count==6&&pack.wood==16&&game.Valid(),"gable and open door");
                Check(!Physics.SphereCast(spot-F*3+U,.4f,F,out _,3),"construction door admits a capsule");
                var built=JsonUtility.FromJson<Campaign>(JsonUtility.ToJson(game));
                Check(built.Valid()&&built.structures[4].support==2,"serialized roof support");
                built.structures[4].support=5;
                Check(!built.Valid(),"reject cyclic support");
                Craft(0,0,spot-F*1.885f+R*1.44f+U,true);
                Check(game.structures.Count==5&&pack.wood==17,"dismantle refunds half of the doorway cost");
                Craft(0,0,spot+F*1.89f+U*1.62f,true);
                Check(game.structures.Count==4&&game.Valid()&&game.structures.Exists(c=>c.id=="gable"),"roof transfers load to another wall");
                Physics.SyncTransforms();
                var collapse=new Order{action="remove",option=0,aim=(spot-me.pos-U*.49f).normalized,revision=game.buildRevision,fast=true};
                BuildCommand(me,collapse);BuildCommand(me,collapse);
                Check(game.structures.Count==0&&game.Valid()&&pack.wood==22,"unsupported structure drops once with partial salvaging");
            }
            me.rb.position=spot-F*4+U*1.3f;heading=F;pitch=3;zoomGoal=zoom=4;expires=0;
            return true;
        }
        void BestiaryPlate(){
            var root=Group("Specimens",U*400);
            for(int i=0;i<60;i++){
                var model=Group("Specimen",Vector3.right*(4.5f-i/6)*5+U*(2.5f-i%6)*3.95f,root);
                var specimen=new Body{art=model,species=i,kind=1};
                Mould(specimen);
                model.localRotation=Quaternion.Euler(7,-14,0);
            }
            var mount=Group("Plate lens",F*10,root);
            var lens=mount.gameObject.AddComponent<Camera>();
            lens.enabled=false;lens.orthographic=true;lens.orthographicSize=12;
            lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=Dye("D9BA86");
            mount.localRotation=Quaternion.Euler(0,180,0);
            var target=RenderTexture.GetTemporary(2000,960,24);
            var last=RenderTexture.active;
            lens.targetTexture=target;lens.aspect=2000f/960;lens.Render();
            RenderTexture.active=target;
            var tex=new Texture2D(2000,960,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,2000,960),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(folder,"specimens.png"),tex.EncodeToPNG());
            RenderTexture.active=last;lens.targetTexture=null;RenderTexture.ReleaseTemporary(target);
            Destroy(tex);Destroy(root.gameObject);
        }
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();
            if(args.Contains("-aster-bench")){yield return Benchmark();yield break;}
            if(!args.Contains("-aster-probe"))yield break;
            probe=true;
            if(args.Contains("-feel-test")){TestFeel();Application.Quit();yield break;}
            if(args.Contains("-ward-test")){yield return WardSoak();Application.Quit();yield break;}
            if(args.Contains("-gravity-test")){TestGravity();Application.Quit();yield break;}
            if(args.Contains("-home-test")){TestHome();Application.Quit();yield break;}
            if(args.Contains("-wild-test")){TestWild();Application.Quit();yield break;}
            if(args.Contains("-toll-test")){TestTolls();Application.Quit();yield break;}
            if(args.Contains("-audit-run")){yield return AuditRun();yield break;}
            if(args.Contains("-clock-test")){yield return LongClock();yield break;}
            if(args.Contains("-quest-test")){yield return RuntimeCheck();yield break;}
            folder=Path.Combine(Application.temporaryCachePath,"AsterfallTest");
            Directory.CreateDirectory(folder);
            Debug.Log("PROBE DIR "+folder);
            capturingFrames=args.Contains("-frame-test")||args.Contains("-wild-art")||args.Contains("-home-art");
            if(args.Contains("-cast-run")){capturingFrames=true;yield return CastRun();Application.Quit();yield break;}
            if(args.Contains("-cast-art")){capturingFrames=true;yield return CastStudy();Application.Quit();yield break;}
            if(args.Contains("-gravity-art")){capturingFrames=true;yield return GravityArt();Application.Quit();yield break;}
            if(args.Contains("-home-art")){yield return HomeArt();Application.Quit();yield break;}
            if(args.Contains("-frame-test")){yield return FrameRoute();Application.Quit();yield break;}
            if(args.Contains("-wild-art")){yield return WildArt();Application.Quit();yield break;}
            if(args.Contains("-ferry-crew")){
                int cut=Array.IndexOf(args,"-cut");
                yield return FerryCrew(args.Contains("-crewGuest"),args.Contains("-rejoin"),cut<0?"normal":args[cut+1]);
                Application.Quit();yield break;
            }
            int sleepTest=Array.IndexOf(args,"-sleep-crew");
            if(sleepTest>=0){
                yield return TestCrewRest(args.Contains("-crewGuest"),int.Parse(args[sleepTest+1]));
                Application.Quit();yield break;
            }
            if(args.Contains("-crewHost")||args.Contains("-crewGuest")){
                Connect(args.Contains("-crewGuest"),true);
                float until=Time.realtimeSinceStartup+22;
                while(party.Count<4&&Time.realtimeSinceStartup<until)yield return null;
                yield return new WaitForSecondsRealtime(.8f);
                Debug.Log("PROBE sync "+party.Count+" / local "+local+" / "+region+" / "+error);
                if(!guest){
                    foreach(var b in party.Values){
                        var t=Stats(b);t.wood=3;t.fruit=2;t.relics=1<<18;t.fieldXp=60;
                    }
                    Save();
                }
                until=Time.realtimeSinceStartup+9;
                while((me==null||Stats(me).wood<3)&&Time.realtimeSinceStartup<until)yield return null;
                if(guest){
                    Send(new Order{action="coat",option=1});Send(new Order{action="coat",option=1});
                    Send(new Order{action="socket",option=18,key=1});
                }else{Outfit(me,1);Socket(me,18,1);}
                int Dressed()=>party.Values.Count(b=>{
                    var t=Stats(b);
                    return t.coat==1&&t.ArmorLimit==20&&t.Wears(18)&&t.wood==0&&t.fruit==0;
                });
                until=Time.realtimeSinceStartup+9;
                while(Dressed()<4&&Time.realtimeSinceStartup<until)yield return null;
                Debug.Log("PROBE dressed "+Dressed()+" / "+local);
                if(!guest){
                    foreach(var b in party.Values){
                        var t=Stats(b);t.bulbs=1;t.food=40;t.water=10;
                    }
                    Save();
                }
                until=Time.realtimeSinceStartup+6;
                while((me==null||Stats(me).bulbs==0)&&Time.realtimeSinceStartup<until)yield return null;
                if(guest){Send(new Order{action="camp",option=8});Send(new Order{action="camp",option=8});}
                else TrailAction(me,8);
                int Fed()=>party.Values.Count(b=>Stats(b).bulbs==0&&Stats(b).food>50&&Stats(b).food<=52&&Stats(b).water>36&&Stats(b).water<=38);
                until=Time.realtimeSinceStartup+6;
                while((Fed()!=4||wild.Count==0)&&Time.realtimeSinceStartup<until)yield return null;
                Debug.Log("PROBE meals "+Fed()+" / "+wild.Count+" animals / "+string.Join(",",wild.Keys.OrderBy(id=>id)));
                yield return new WaitForSecondsRealtime(.52f);
                if(!guest && party.Count>1){
                    int j=0;
                    foreach(var b in party.Values){
                        b.rb.position=Centre(j++)+U*1.35f;
                        b.rb.linearVelocity=O;
                    }
                    StreamGround(true);Survey();Track();Save();
                }
                until=Time.realtimeSinceStartup+12;
                while(party.Values.Select(b=>Area(b.pos)).Distinct().Count()<4&&Time.realtimeSinceStartup<until)yield return null;
                yield return new WaitForSecondsRealtime(.8f);
                Debug.Log("PROBE split "+party.Values.Select(b=>Area(b.pos)).Distinct().Count()+" / local area "+region+" / tiles "+chunks.Count);
                Debug.Log("PROBE party "+party.Count+" / "+error);
                // Keep peers alive until the slowest client has observed the split.
                yield return new WaitForSecondsRealtime(6);
                Application.Quit();yield break;
            }
            yield return Capture("title");BestiaryPlate();
            playing=true;if(TrialHouse(false))yield return Capture("timber");
            zoomGoal=zoom=7.4f;playing=true;game=new Campaign();Scene(-1);yield return Capture("isles");
            var heroKit=Stats(me);heroKit.relics=524287;heroKit.weapons=16382;heroKit.fieldXp=720;
            heroKit.Wear(7,true);heroKit.Wear(9,true);heroKit.Wear(18,true);
            heroKit.weapon=10;heroKit.broken=6;heroKit.spent=52;me.hp=74;me.stable=66;me.dry=1.2f;me.hitAt=Time.time-2;
            yield return Capture("dial");
            heroKit.coats=14;heroKit.coat=2;
            OpenBook(5,3);yield return Capture("armor");
            OpenBook(4,9);yield return Capture("relics");OpenBook(1,10);yield return Capture("atlas");
            kitQuery="bow";entry=9;yield return Capture("comparison");
            panel="";heroKit.coat=3;zoom=zoomGoal=3.1f;yield return Capture("keel");
            first=true;yield return Capture("folio");
            heroKit.weapon=6;yield return Capture("archer");
            heroKit.weapon=0;yield return Capture("blade");
            first=false;zoom=zoomGoal=7.4f;
            panel="";game=new Campaign();Scene(-1);
            panel="map";yield return Capture("chart");panel="";
            Scene(-1);heading=R;pitch=12;
            scriptMove=F;yield return Capture("stride");
            scriptMove=O;heading=F;
            Scene(0);yield return Capture("quay");
            clock=(Vector3.Dot(stormWays[0].position,normalOfFront)+game.seed%131)/speedOfFront;
            me.rb.position=Centre(0)+R*chimes[0].sign*13+U*1.3f;
            pitch=-10;heading=F;yield return Capture("front");
            me.rb.position=stations[0]+U*1.1f-F*3;
            pitch=-18;heading=F;zoom=zoomGoal=5;yield return Capture("belfry");
            me.input.aim=R;Act(me,3,0);yield return new WaitForSecondsRealtime(.9f);
            yield return Capture("sideways");
            clock=3;zoom=zoomGoal=7.4f;Scene(0);
            panel="talk";yield return Capture("talk");panel="";
            Visit("read",0);panel="read";yield return Capture("lesson");panel="";
            me.input.aim=F;Act(me,13,0);yield return Capture("gravity");
            me.rb.position=Centre(0)+switchback[switchback.Length-1]+U*1.3f;zoomGoal=zoom=12;pitch=24;
            yield return Capture("vault");
            var watch=TestScales();
            me.rb.position=Centre(0)+FloorAt(0,Depths.Room.Warden)-F*4+U;
            me.rb.linearVelocity=O;pitch=34;heading=F;zoomGoal=zoom=7;
            expires=0;BeginToll(watch,me);
            yield return Capture("toll");
            if(watch.toll!=null)watch.toll.end=clock+.94f;
            yield return Capture("return");
            game=new Campaign();Scene(0);me.rb.position=Centre(0)+switchback[switchback.Length-1]+U*1.3f;
            OpenBook(0);yield return Capture("pack");
            Stats(me).wood=9;Stats(me).ore=4;
            OpenBook(1,1);yield return Capture("weapons");OpenBook(2,2);yield return Capture("construction");panel="";
            zoomGoal=zoom=7.4f;
            Scene(0);Stats(me).wood=9;Visit("talk",0);
            for(int k=0;k<3;k++)Visit("plot",2);
            heading=-F;pitch=12;me.rb.position=Centre(0)+Plot(2)+U*1.3f+F*8;
            yield return Capture("cottage");
            clock=810;yield return Capture("night");clock=5;
            heading=F;
            for(int j=0;j<16;j++){
                if(j==8){game.Wake();announce=true;Scene(-3);yield return Capture("tree");panel="";yield return Capture("city");}
                Scene(j);
                if(j==8){panel="talk";yield return Capture("ada");panel="";pitch=29;zoom=zoomGoal=17;yield return Capture("harbour");}
                game.Change(j,"anchor","Keeper");
                game.Change(j,"talk","Keeper");
                if(j%2==0)game.Change(j,"give","Keeper");
                if(j%5==1)game.Change(j,"kill","Keeper");
                Refresh();yield return null;
                if(j==7){Scene(-2);yield return Capture("guardian");}
            }
            game.Begin(0);Scene(-4);
            yield return Capture("instruments");
            for(int j=0;j<3;j++)game.Seal(j);panel="ending";
            yield return Capture("fate");
            Debug.Log("PROBE COMPLETE"); Application.Quit();
        }
#endif
    }
}
