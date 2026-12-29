using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal
{
    public partial class Game
    {
        sealed class Kettle {
            public Transform root;
            public Transform[] tongues=new Transform[3];
        }
        readonly List<Kettle> fires=new List<Kettle>();
        static readonly int campLight=Shader.PropertyToID("_CampLight");
        Transform[] embers;
        bool litCamp;
        void EnableCampLight(bool on){
            if(litCamp==on)return;
            litCamp=on;
            if(on)Shader.EnableKeyword("ASTER_FIRE");else Shader.DisableKeyword("ASTER_FIRE");
        }
        void SetKettle(Transform t){
            var fire=new Kettle{root=t};fires.Add(fire);
            for(int i=0;i<9;i++){
                V d=Quaternion.AngleAxis(i*40,U)*F;
                Carve(t,d*.76f+U*.14f,new V(.45f,.34f+.08f*(i%3),.39f),i%2==0?Rock:Thatch,3).Rotate(0,i*40,0);
            }
            for(int i=0;i<3;i++){
                V d=Quaternion.AngleAxis(i*120+15,U)*F;
                Stroke(t,U*.14f+d*.6f,U*.3f-d*.41f,.177f,Soot);
                Stroke(t,d*.94f-U*.12f,U*2.15f-d*.098f,.082f,Bark,2);
                Stroke(t,d*.76f+U*.29f,d*.68f+U*.48f,.093f,Gold);
                fire.tongues[i]=Carve(t,d*.2f+U*.51f,new V(.37f,.7f,.36f),i==0?Gold:"DF6032",8,true);
            }
            Stroke(t,U*1.72f,U*2.08f,.078f,Thatch);
            Carve(t,U*1.93f,new V(.23f,.096f,.23f),Gold,6);
            for(int s=-1;s<=1;s+=2){
                V handle=U*1.16f+R*s*.426f;
                Stroke(t,handle,U*1.76f,.043f,Soot);
                Gem(t,handle,.093f,Gold);
            }
            Carve(t,U*1.04f,new V(.81f,.46f,.81f),Soot,3);
            Carve(t,U*.99f,new V(.84f,.26f,.84f),"98562E",3);
            Carve(t,U*1.22f,new V(.8f,.084f,.8f),Soot,6);
            Carve(t,U*1.267f,new V(.68f,.033f,.68f),"C6672C",6);
            for(int i=0;i<4;i++)Carve(t,Quaternion.AngleAxis(i*90,U)*F*.186f+U*1.28f,new V(.13f,.069f,.096f),i%2==0?Moss:Gold,1);
        }
        void CampLight(){
            if(fires.Count==0&&embers==null)return;
            Kettle closest=null;
            float best=26*26;
            foreach(var fire in fires){
                float d=(me.pos-fire.root.position).sqrMagnitude;
                if(d<best){best=d;closest=fire;}
                if(d>34*34)continue;
                for(int i=0;i<3;i++){
                    float a=clock*8+i*2.09f;
                    float h=.71f+.16f*Mathf.Sin(a)+.11f*Mathf.Cos(a*1.61f);
                    var flame=fire.tongues[i];
                    flame.localScale=new V(.39f,h,.39f);
                    flame.localPosition=Quaternion.AngleAxis(i*120+15,U)*F*.21f+U*(.22f+h*.42f);
                    flame.localRotation=Quaternion.Euler(12*Mathf.Cos(a),0,17*Mathf.Sin(a));
                }
            }
            if(closest==null){
                EnableCampLight(false);
                if(embers!=null)foreach(var spark in embers)spark.gameObject.SetActive(false);
                return;
            }
            EnableCampLight(true);
            V source=closest.root.position;
            float strength=reducedMotion?1:.94f+.055f*Mathf.Sin(clock*7)+.035f*Mathf.Cos(clock*10.4f);
            strength*=Mathf.Clamp01((26-Mathf.Sqrt(best))*.2f);
            Shader.SetGlobalVector(campLight,new Vector4(source.x,source.y+.71f,source.z,strength));
            if(embers==null){
                embers=new Transform[10];
                for(int i=0;i<embers.Length;i++)embers[i]=Gem(stage,source,.049f,i%3==0?Red:Gold);
            }
            V wind=Gust(source);
            for(int i=0;i<embers.Length;i++){
                var spark=embers[i];spark.gameObject.SetActive(true);
                float rise=Mathf.Repeat(clock*(.63f+i*.052f)+i*.376f,1);
                V outward=Quaternion.AngleAxis(i*137+rise*60,U)*R;
                spark.position=source+U*(.32f+rise*1.98f)+outward*(.39f+.24f*rise)+wind*rise*rise*.1f;
                spark.localScale=new V(.038f,.096f,.038f)*Mathf.Sin(rise*Mathf.PI);
            }
        }
    }
}
