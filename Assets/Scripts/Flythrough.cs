#if ASTER_QA || UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Liminal
{
    public partial class Game
    {
        bool flying;
        float flight;
        void Fly()
        {
            if(!flying)return;
            float a=flight*Mathf.PI*2;
            var target=Centre(region)+F*(region==0?flight*36:5)+U*1.6f;
            eye.transform.position=target+R*Mathf.Sin(a)*8+U*(5+2*Mathf.Sin(a))-F*9;
            eye.transform.LookAt(target);
        }
        IEnumerator Benchmark()
        {
            probe=true;
            QualitySettings.SetQualityLevel(2,true);
            QualitySettings.vSyncCount=0; Application.targetFrameRate=-1;
            Screen.SetResolution(1920,1080,FullScreenMode.Windowed);
            yield return new WaitForEndOfFrame();
            Debug.Log("BENCH READY "+Screen.width+"x"+Screen.height+" "+SystemInfo.graphicsDeviceName);
            playing=true;game=new Campaign();flying=true;
            var endFrame=new WaitForEndOfFrame();
            foreach(int area in new[]{-1,0,-2}){
                flight=0;
                double before=Time.realtimeSinceStartupAsDouble;
                Scene(area);
                double construct=(Time.realtimeSinceStartupAsDouble-before)*1000;
                yield return new WaitForSecondsRealtime(1.5f);
                var frames=new List<double>(4096);
                double start=Time.realtimeSinceStartupAsDouble,last=start;
                long bytes=GC.GetAllocatedBytesForCurrentThread();
                while(last-start<7){
                    flight=(float)(last-start)/7;
                    yield return endFrame;
                    double now=Time.realtimeSinceStartupAsDouble;
                    frames.Add(now-last);last=now;
                }
                long alloc=GC.GetAllocatedBytesForCurrentThread()-bytes;
                frames.Sort();
                int n=frames.Count;
                double low=1/frames.Skip(n-(int)Math.Ceiling(n*.01)).Average();
                Debug.Log(FormattableString.Invariant($"BENCH RESULT {area} {n} {n/(last-start):F2} {low:F2} {1000*(last-start)/n:F2} {construct:F2} {alloc/n}"));
                Debug.Log(FormattableString.Invariant($"BENCH P95 {area} {1000*frames[(int)Math.Ceiling(n*.95)-1]:F2} ms"));
            }
            Debug.Log("BENCH DONE");
            Application.Quit();
        }
    }
}
#endif
