using UnityEngine;

namespace Liminal
{
    public partial class Game
    {
        Texture2D clockFace,plate,diamond;
        float echoHealth;
        static Texture2D Enamel(int width,int height,System.Func<float,float,Color> paint){
            var tex=new Texture2D(width,height,TextureFormat.RGBA32,false);
            var pix=new Color32[width*height];
            for(int j=0;j<height;j++)for(int i=0;i<width;i++)
                pix[(height-1-j)*width+i]=paint((i+.5f)*2/width-1,(j+.5f)*2/height-1);
            tex.SetPixels32(pix);tex.wrapMode=TextureWrapMode.Clamp;tex.Apply(false,true);return tex;
        }
        void MakeDial(){
            Color gold=Dye("D49A53"),edge=Dye("FFDA88"),bronze=Dye("795138"),ink=Dye("201C24"),slate=Dye("3B3030");
            clockFace=Enamel(288,288,(x,y)=>{
                float d=Mathf.Sqrt(x*x+y*y),a=Mathf.Atan2(y,x);
                float point=Mathf.Pow(Mathf.Abs(Mathf.Cos(2*a)),28);
                float rim=.865f+.124f*point;
                if(d>rim)return Color.clear;
                var metal=Color.Lerp(bronze,edge,.49f-.32f*y+.15f*Mathf.Sin(7*a));
                if(d>rim-.05f)return ink;
                if(d>.801f)return metal;
                if(d>.759f)return bronze;
                if(d>.55f){
                    float tick=Mathf.Abs(Mathf.Sin(24*a));
                    if(d>.707f&&tick<.23f||d>.62f&&Mathf.Abs(Mathf.Sin(6*a))<.052f)return gold;
                    return ink;
                }
                if(d>.53f)return metal;
                if(d>.49f)return ink;
                return Color.Lerp(slate,ink,.5f+y);
            });
            diamond=Enamel(64,64,(x,y)=>{
                float q=Mathf.Abs(x)+Mathf.Abs(y);
                if(q>.99f)return Color.clear;
                float k=q>.68f?.56f:y<0?1:.78f;
                return new Color(k,k,k,1);
            });
            plate=Enamel(144,54,(x,y)=>{
                if(Mathf.Abs(x+.13f*y)>.85f)return Color.clear;
                float k=y<-.55f?1:y<0?.91f:y<.63f?.8f:.56f;
                return new Color(k,k,k,1);
            });
        }
        void Lacquer(Texture2D tex,float x,float y,float width,float height,string color){
            GUI.color=Dye(color);GUI.DrawTexture(new Rect(x,y,width,height),tex);GUI.color=Color.white;
        }
        void Dial(Traveller p){
            if(!clockFace)MakeDial();
            float x=17,y=h-148;
            float life=me.hp/(float)me.limit;
            if(Event.current.type==EventType.Repaint)echoHealth=Mathf.Max(life,Mathf.MoveTowards(echoHealth,life,Time.unscaledDeltaTime*.62f));
            const string copper="B58B59",ruby="DE554D",aqua="64C5E7",ivory="FFDB90";
            Fill(x+69,y+12,314,109,Deep,.9f);
            Fill(x+76,y+13,300,1,copper);Fill(x+76,y+119,300,1,copper);
            float l=x+132;
            void Gauge(float top,float width,float height,float filled,string color,string light,float trail=0){
                Fill(l-2,top-2,width+4,height+4,Soot);
                Fill(l,top,width,height,"52413E");
                if(trail>filled)Fill(l,top,width*trail,height,ivory);
                if(filled>0){
                    Fill(l,top,width*filled,height,color);
                    Fill(l,top,width*filled,2,light,.87f);
                    Fill(l,top+height-3,width*filled,3,Soot,.31f);
                }
            }
            Text(l,y+15,228,23,"Vitality    "+me.hp+" / "+me.limit,16,Pale,true);
            Gauge(y+39,229,12,life,ruby,"FFAC80",echoHealth);
            int seats=Mathf.Clamp((p.ArmorLimit+4)/5,3,11);
            Text(l,y+53,110,22,"Armor  "+p.Armor+" / "+p.ArmorLimit,15,ivory,true);
            float span=126f/seats;
            for(int i=0;i<seats;i++){
                float amount=p.ArmorLimit==0?0:Mathf.Clamp01(p.Armor*seats/(float)p.ArmorLimit-i);
                Lacquer(plate,l+103+i*span,y+59,span,11,"685249");
                if(amount>0)Lacquer(plate,l+103+i*span,y+59,span*amount,11,ivory);
            }
            // The hairline fills during the quiet period, then gives way to plate repairs.
            float quiet=Mathf.Clamp01((Time.time-me.hitAt)/6);
            if(p.broken>0&&p.ArmorLimit>0&&quiet<1)Fill(l+103,y+71,126*quiet,1,copper);
            int cost=p.Price(designs.arms[p.weapon].mana);
            string casts=cost==0?"": "    /    "+(int)(p.Mana/cost)+" casts";
            Text(l,y+74,235,22,"Mana    "+(int)p.Mana+" / "+p.ManaLimit+casts,15,cost>p.Mana?Gold:"ADE3F4",true);
            Gauge(y+98,229,9,p.Mana/p.ManaLimit,aqua,"CBF7FF");
            if(cost>0)for(int j=cost;j<p.ManaLimit;j+=cost)Fill(l+229f*j/p.ManaLimit,y+97,2,11,Soot,.8f);
            if(me.dry>0&&p.spent>0)Fill(l,y+109,229*Mathf.Clamp01(1-me.dry/1.2f),1,"B7E3ED");
            GUI.DrawTexture(new Rect(x,y+3,126,126),clockFace);
            for(int j=0;j<32;j++){
                float a=(j/31f*290-235)*Mathf.Deg2Rad;
                Lacquer(diamond,x+59+42*Mathf.Cos(a),y+62+42*Mathf.Sin(a),8,8,me.stable>j*3.125f?Mint:"443745");
            }
            Text(x+31,y+38,64,32,""+(int)me.stable,22,Mint,true,true);
            Text(x+26,y+66,74,21,"Stability",13,Pale,true,true);
            int socket=0;
            for(int i=0;i<3;i++){
                while(socket<Traveller.required.Length&&!p.Wears(socket))socket++;
                string stone=socket==Traveller.required.Length?Soot:socket==7||socket==9||socket==3?aqua:
                    socket==12||socket==18?ivory:socket==6||socket==16?ruby:Mint;
                if(socket<Traveller.required.Length)socket++;
                var a=(i-1)*.39f;
                float px=x+63+44*Mathf.Sin(a),py=y+66+44*Mathf.Cos(a);
                Lacquer(diamond,px-9,py-9,18,18,Gold);
                Lacquer(diamond,px-6,py-6,12,12,stone);
            }
            if(p.stamina<99)Gauge(y+126,229,4,p.stamina/100,"80C99F",Pale);
        }
    }
}
