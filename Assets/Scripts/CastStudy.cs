#if ASTER_QA || UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        bool timingCast;
        long castStarted,castBytes,totalBytes;
        int timedFrames;
        double[] poseMs;
        void BeginRenderSample(){
            castBytes=GC.GetAllocatedBytesForCurrentThread();
            castStarted=System.Diagnostics.Stopwatch.GetTimestamp();
        }
        void EndRenderSample(){
            var elapsed=System.Diagnostics.Stopwatch.GetTimestamp()-castStarted;
            totalBytes+=GC.GetAllocatedBytesForCurrentThread()-castBytes;
            if(timedFrames<poseMs.Length)poseMs[timedFrames++]=elapsed*(1000d/System.Diagnostics.Stopwatch.Frequency);
        }
        IEnumerator CastRun(){
            QualitySettings.SetQualityLevel(2,true);QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            playing=true;game=new Campaign{seed=71407};clock=6;party.Clear();Scene(-1);panel="";
            first=false;heading=-F;pitch=12;zoomGoal=zoom=4;
            int turns=0;
            var frame=new WaitForEndOfFrame();
            poseMs=new double[32768];
            var times=new double[poseMs.Length];
            using var calls=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count");
            yield return new WaitForSecondsRealtime(3);
            int n=0;
            long draws=0;
            double start=Time.realtimeSinceStartupAsDouble,last=start;
            scriptMove=-F;timingCast=true;
            while(last-start<60&&n<times.Length){
                if(scriptMove.z<0&&me.pos.z< -56||scriptMove.z>0&&me.pos.z> -7){
                    scriptMove=-scriptMove;turns++;
                }
                yield return frame;
                double now=Time.realtimeSinceStartupAsDouble;
                if(calls.Valid)draws+=calls.LastValue;
                times[n++]=now-last;last=now;
            }
            timingCast=false;scriptMove=O;
            Array.Sort(times,0,n);Array.Sort(poseMs,0,timedFrames);
            Check(turns>=4&&n<times.Length&&last-start>=60&&timedFrames>0,"minute of causeway travel");
            int slow=(int)Math.Ceiling(n*.01);
            double low=slow/times.Skip(n-slow).Take(slow).Sum();
            Debug.Log(FormattableString.Invariant($"CAST RUN COMPLETE {Screen.width}x{Screen.height} turns {turns} frames {n} mean {n/(last-start):F2} low {low:F2} p95 {1000*times[(int)Math.Ceiling(n*.95)-1]:F2} ms pose p95 {poseMs[(int)Math.Ceiling(timedFrames*.95)-1]:F4} ms pose bytes {totalBytes} draws {draws/n}"));
        }
        IEnumerator CastStudy(){
            playing=true;game=new Campaign{seed=71407};clock=6;party.Clear();Scene(0);
            panel="pause";first=false;zoomGoal=zoom=5;
            yield return null;
            var centre=Centre(0)+U*1.01f;
            var moth=Spawn(1,centre+R*2.35f,species:0);
            var hound=Spawn(1,centre-R*2.35f,species:6);
            var cast=new[]{me,moth,hound};
            foreach(var actor in cast)actor.rb.interpolation=RigidbodyInterpolation.None;
            var lens=Group("Costume study",O).gameObject.AddComponent<Camera>();
            lens.enabled=false;lens.fieldOfView=38;
            int w=Screen.width,h=Screen.height;
            lens.aspect=(float)w/h;
            var target=RenderTexture.GetTemporary(w,h,24);
            var previous=RenderTexture.active;
            lens.targetTexture=target;
            var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
            void Shot(string label,V focus,V offset){
                lens.transform.position=focus+offset;
                lens.transform.LookAt(focus);
                lens.Render();RenderTexture.active=target;
                tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
                File.WriteAllBytes(Path.Combine(folder,label+".png"),tex.EncodeToPNG());
                RenderTexture.active=previous;
                Debug.Log("PROBE "+label+" / cast / "+w+"x"+h);
            }
            void Pose(V anchor,float angle,float wind=0,float strike=0){
                for(int i=0;i<cast.Length;i++){
                    var b=cast[i];
                    b.rb.transform.SetPositionAndRotation(anchor+R*(i==0?0:i==1?-2.65f:2.28f)-U*(i==0?0:.1f),Quaternion.Euler(0,angle,0));
                    b.grounded=true;b.flare=wind;b.attack=strike;
                    if(b.foe){b.windup=.46f*(1-wind);Flutter(b);}
                    else b.render.Animate(b,false);
                }
                Physics.SyncTransforms();
            }
            try{
                Pose(centre,23);
                Shot("quay-cast",centre,F*7.7f+U*1.15f);
                Pose(centre,36,1);
                Shot("brace",centre,F*7.7f+U*1.15f);
                Pose(centre,36,0,.32f);
                Shot("release",centre,F*7.7f+U*1.15f);
                lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=Dye("CAB58D");
                RenderSettings.fog=false;
                centre=U*400;
                Pose(centre,15,1);
                yield return null;
                Pose(centre,15,1);
                Shot("fold",centre,F*8.46f+U*.35f);
                Pose(centre,15,0,.32f);
                yield return null;
                Pose(centre,15,0,.32f);
                Shot("fan",centre,F*8.46f+U*.35f);
                Pose(centre,77,1);
                yield return null;
                Pose(centre,77,1);
                Shot("crouch",centre,F*8.46f+U*.35f);
                Pose(centre,77,0,.32f);
                yield return null;
                Pose(centre,77,0,.32f);
                Shot("rush",centre,F*8.46f+U*.35f);
                foreach(var pose in new[]{("front",0),("rear",180),("profile",90),("quarter",40)}){
                    Pose(centre,pose.Item2);
                    yield return null;
                    Pose(centre,pose.Item2);
                    Shot(pose.Item1,centre,F*7.4f+U*.35f);
                }
                Pose(centre,30);
                Shot("face",centre+U*.53f,F*1.82f);
                Pose(centre,158);
                Shot("back",centre,F*3.65f+U*.43f);
                for(int i=0;i<4;i++){
                    Stats(me).coat=i;
                    Pose(centre,35);
                    yield return null;
                    Pose(centre,35);
                    Shot("coat"+i,centre,F*3.86f);
                }
                Stats(me).coat=0;Pose(centre,52);
                yield return null;
                Pose(centre,52);
                var black=Paint("000000",true);
                black.SetFloat("_Glow",1);black.SetFloat("_Pen",0);
                foreach(var actor in cast){
                    var renderers=actor.art.GetComponentsInChildren<Renderer>();
                    int triangles=actor.art.GetComponentsInChildren<MeshFilter>().Sum(m=>(int)m.sharedMesh.GetIndexCount(0)/3);
                    int skins=0;
                    foreach(var r in renderers){
                        if(r is SkinnedMeshRenderer skin){skins++;triangles+=(int)skin.sharedMesh.GetIndexCount(0)/3;}
                        r.SetPropertyBlock(null);r.sharedMaterial=black;
                    }
                    Debug.Log($"CAST model {actor.kind}/{actor.species} renderers {renderers.Length} skinned {skins} tris {triangles}");
                }
                lens.orthographic=true;
                foreach(int pixels in new[]{160,80,40}){
                    lens.orthographicSize=.98f*h/pixels;
                    Shot("outline"+pixels,centre,F*9);
                }
                Check(me.rb.GetComponent<CapsuleCollider>().height==1.96f&&me.rb.GetComponent<CapsuleCollider>().radius==.43f&&
                    cast.All(b=>b.art.GetComponentsInChildren<Collider>().Length==0),"unchanged capsule and visual hierarchy");
                me.render.Animate(me,true);
                Check(!me.art.GetComponentsInChildren<Renderer>().Any(),"no hero art in close view");
                Debug.Log("CAST STUDY COMPLETE "+w+"x"+h);
            }finally{
                RenderTexture.active=previous;lens.targetTexture=null;RenderTexture.ReleaseTemporary(target);
                Destroy(tex);Destroy(lens.gameObject);
            }
        }
    }
}
#endif
