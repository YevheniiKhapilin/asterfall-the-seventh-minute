using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        const string Lagoon="458986", Russet="BC6135";
        sealed class Illustration
        {
            public Transform root,body,neck;
            public Transform[] vanes=new Transform[2],feet=new Transform[2];
            public float size,beat,pace,dip,lift,flight;
            public Habit last;
        }
        readonly Dictionary<int,Illustration> illustrations=new Dictionary<int,Illustration>();
        Illustration DrawAnimal(Wild a){
            var v=new Illustration();
            v.root=Group(a.bird?"Ink heron":"Wickhare",a.p);
            var body=v.body=Group("Breath",O,v.root);
            if(a.bird){
                Carve(body,U*.91f,new V(.58f,.52f,1.04f),Soot,3).Rotate(9,0,0);
                Carve(body,U*.97f+F*.22f,new V(.48f,.44f,.54f),Light,1);
                var neck=v.neck=Group("Crook",U*1.03f+F*.32f,body);
                V head=U*.68f+F*.23f;
                Stroke(neck,O,U*.32f-F*.07f,.186f,Bone,2);
                Stroke(neck,U*.3f-F*.07f,head,.147f,Light,2);
                Carve(neck,head,new V(.34f,.33f,.49f),Lagoon,1);
                Stroke(neck,head-F*.09f,head-F*.68f+U*.21f,.134f,Soot,8);
                Stroke(neck,head+F*.22f,head+F*.91f-U*.1f,.139f,Gold,8);
                for(int i=0;i<2;i++){
                    int s=i*2-1;
                    Carve(neck,head+R*s*.155f+F*.07f,V.one*.103f,Gold,1,true);
                    Carve(neck,head+R*s*.193f+F*.084f,V.one*.065f,Ink,1);
                    var leg=v.feet[i]=Group("Wading",R*s*.115f+U*.81f,body);
                    V knee=-U*.37f-F*.135f,foot=-U*.77f+F*.049f;
                    Stroke(leg,O,knee,.061f,Soot);Stroke(leg,knee,foot,.049f,Gold);
                    Stroke(leg,foot,foot+F*.18f,.05f,Gold,2);
                    var wing=v.vanes[i]=Group("Quills",U*1.11f+R*s*.19f+F*.14f,body);
                    for(int j=0;j<5;j++){
                        V start=R*s*.06f-F*j*.071f;
                        Stroke(wing,start,start+R*s*(.42f+.044f*j)-F*(.54f+.095f*j),.203f,j%2==0?Soot:Lagoon,8);
                    }
                    Stroke(wing,O,R*s*.37f-F*.66f,.32f,Lagoon,3);
                    Stroke(wing,R*s*.27f,R*s*.42f-F*.52f,.062f,Bone,8);
                }
            }else{
                Carve(body,U*.38f,new V(.62f,.57f,.86f),Bone,3);
                Carve(body,U*.45f-F*.35f,new V(.34f,.41f,.42f),Russet,3);
                Carve(body,U*.55f-F*.54f,V.one*.26f,Light,1);
                var face=v.neck=Group("Sniff",U*.56f+F*.32f,body);
                Carve(face,O,new V(.54f,.49f,.52f),Light,3);
                Carve(face,F*.21f-U*.047f,new V(.28f,.22f,.24f),Bone,1);
                Carve(face,F*.33f-U*.03f,V.one*.086f,Soot,0);
                for(int i=0;i<2;i++){
                    int s=i*2-1;
                    V eye=R*s*.18f+U*.025f+F*.17f;
                    Carve(face,eye,V.one*.156f,Soot,1);
                    Carve(face,eye+F*.053f+U*.025f+R*s*.034f,V.one*.055f,Light,1,true);
                    var ear=v.vanes[i]=Group("Wick",U*.13f+R*s*.12f,face);
                    Carve(ear,U*.33f,new V(.205f,.78f,.135f),Soot,3);
                    Carve(ear,U*.31f+F*.038f,new V(.147f,.61f,.097f),Russet,3);
                    Stroke(ear,U*.6f,U*.83f,.14f,Gold,0);
                    var leg=v.feet[i]=Group("Heel",R*s*.196f+U*.23f,body);
                    Carve(leg,-F*.19f+U*.058f,new V(.265f,.43f,.39f),Bone,1);
                    Carve(leg,-F*.143f-U*.142f,new V(.183f,.162f,.48f),Soot,1);
                    Stroke(leg,F*.166f+U*.1f,F*.26f-U*.2f,.136f,Russet,2);
                }
            }
            return v;
        }
        readonly AudioClip[] calls=new AudioClip[2];
        float nextCall;
        void Rustle(bool bird,float distance){
            if(distance>15||Time.time<nextCall||!audioOut)return;
            int k=bird?1:0;
            if(!calls[k]){
                // One breathy falling croak or a double thump in dry grass.
                var noise=new System.Random(843+k);
                var samples=new float[10800];
                float phase=0,low=0;
                for(int i=0;i<samples.Length;i++){
                    float t=i/24000f,n=(float)noise.NextDouble()*2-1;
                    low=Mathf.Lerp(low,n,.29f);
                    phase+=(bird?790-690*t+56*Mathf.Sin(101*t):138-152*t)/24000f;
                    float pulse=bird?t:t% .225f;
                    float env=Mathf.Clamp01(pulse*100)*Mathf.Exp(-pulse*(bird?9:29))*(1-t*2);
                    samples[i]=env*(low*.45f+Mathf.Sin(phase*Mathf.PI*2)*(bird?.13f+n*.04f:.45f));
                }
                calls[k]=AudioClip.Create(bird?"Ink call":"Leaf kick",samples.Length,1,24000,false);
                calls[k].SetData(samples,0);
            }
            audioOut.PlayOneShot(calls[k],.52f*(1-distance/15));nextCall=Time.time+2.4f;
        }
        void DrawWildlife(){
            leaving.Clear();
            float dt=Frozen?0:Time.deltaTime;
            foreach(var pair in illustrations){
                if(wild.ContainsKey(pair.Key)&&(pair.Value.root.position-me.pos).sqrMagnitude<77*77)continue;
                Destroy(pair.Value.root.gameObject);leaving.Add(pair.Key);
            }
            foreach(int id in leaving)illustrations.Remove(id);
            foreach(var a in wild.Values){
                float distance=(me.pos-a.p).magnitude;
                if(distance>75)continue;
                if(!illustrations.TryGetValue(a.id,out var v)){
                    illustrations[a.id]=v=DrawAnimal(a);
                    v.size=distance<45?1:0;
                    V aim=V.ProjectOnPlane(a.forward,a.up);
                    if(aim.sqrMagnitude>.001f)v.root.rotation=Quaternion.LookRotation(aim,a.up);
                }
                float blend=1-Mathf.Exp(-14*dt);
                v.size=Mathf.MoveTowards(v.size,Mathf.Clamp01((74-distance)*.095f),dt*2);
                float scale=(a.id&1)==1?.81f:1;
                v.root.localScale=V.one*(v.size*scale);
                v.root.position=V.Lerp(v.root.position,a.p,blend);
                V face=V.ProjectOnPlane(a.forward,a.up);
                if(face.sqrMagnitude>.001f)v.root.rotation=Quaternion.Slerp(v.root.rotation,Quaternion.LookRotation(face,a.up),blend*.68f);
                if(a.state==Habit.Bolt&&v.last!=a.state)Rustle(a.bird,distance);
                v.last=a.state;
                float t=clock+a.id%71;
                v.pace=Mathf.Lerp(v.pace,Mathf.Clamp01(a.speed*.74f),blend);
                v.lift=Mathf.Lerp(v.lift,a.height,blend);
                v.flight=Mathf.Lerp(v.flight,a.height>.01f?1:0,blend);
                v.dip=Mathf.Lerp(v.dip,a.state==Habit.Graze?.79f+.21f*Mathf.Sin(5*t):a.state==Habit.Roost?.48f:0,blend*.61f);
                v.beat+=dt*(a.bird&&v.flight>.1f?14:4+3.45f*a.speed);
                float beat=Mathf.Sin(v.beat);
                float hop=(a.bird?.046f:.245f)*v.pace*Mathf.Max(0,beat);
                v.body.localPosition=U*(v.lift+hop+.009f*Mathf.Sin(t*4));
                v.neck.localRotation=Quaternion.Euler(v.dip*(a.bird?116:65)+v.flight*27+3*Mathf.Sin(t*4),10*Mathf.Sin(t*1.87f),0);
                for(int i=0;i<2;i++){
                    int sign=i*2-1;
                    float pivot=a.bird?Mathf.Lerp(-72,beat*46,v.flight):11+6*Mathf.Sin(t*2+i);
                    v.vanes[i].localRotation=Quaternion.Euler(a.bird?0:-11-v.pace*35+5*Mathf.Sin(t*4+i),0,sign*pivot);
                    v.feet[i].localRotation=Quaternion.Euler((a.bird?sign*27:23)*v.pace*beat+v.flight*54,0,0);
                }
            }
        }
    }
}
