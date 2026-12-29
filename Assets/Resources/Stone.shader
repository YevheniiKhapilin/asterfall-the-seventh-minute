Shader "Aster/Etched" {
Properties {
 _Color("Wash", Color)=(1,1,1,1)
 _Glow("Luminous ink",Float)=0
 _Pen("Pen width",Float)=1
 _Gust("Sway",Float)=0
 _Grain("Surface family",Float)=0
 _Etch("Carapace",Float)=0
 _Hide("Obstruction",Float)=0
}
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;
 float _Glow, _Pen, _Gust, _Hide, _Etch, _Grain;
 CBUFFER_END
 float _SkyLight;
 float4 _CampLight;
 struct Input { float4 vertex:POSITION; float3 normal:NORMAL; };
 struct Out {float4 pos:SV_POSITION; float3 local:TEXCOORD3;float3 p:TEXCOORD0; half3 n:TEXCOORD1; float fog:TEXCOORD2;};
 float hash(float2 u){float3 p=frac(u.xyx*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
 float valueNoise(float2 p){
   float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
   return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
 }
 Out Main(Input i){
    Out o;
    float3 p=TransformObjectToWorld(i.vertex.xyz);
    p.x+=_Gust*saturate(.52+i.vertex.y)*sin(p.x*.44+p.z*.29+_Time.y*1.52);
    o.local=i.vertex.xyz;o.p=p;o.pos=TransformWorldToHClip(p);o.n=TransformObjectToWorldNormal(i.normal);
    o.fog=ComputeFogFactor(o.pos.z);
    return o;
 }
 Out Outline(Input v) {
    Out o=Main(v);
    float3 outward=TransformObjectToWorldDir(v.vertex.xyz);
    float2 dir=mul((float3x3)UNITY_MATRIX_V,outward).xy;
    float width=(1.68+.46*sin(dot(o.p,float3(3.2,5.1,7.1))))*_Pen;
    o.pos.xy+=width*2*dir*min(o.pos.w,22.0)/_ScreenParams.xy;
    return o;
 }
 half4 Edge(Out i):SV_Target {
    clip(_Pen-.01);clip(hash(i.pos.xy)-_Hide);
    return half4(MixFog(half3(.078,.059,.084),i.fog),1);
 }
 half4 Ink(Out i):SV_Target {
    float grit=hash(i.pos.xy);
    clip(grit-_Hide);
    half3 n=normalize(i.n);
    Light l=GetMainLight(TransformWorldToShadowCoord(i.p));
    float nd=dot(n,l.direction);
    float2 u=i.p.xz+i.p.y*float2(.42,.91);
    float blot=valueNoise(u*.93)+.32*valueNoise(u*4.12);
    float key=(nd*.6+.42)*(.3+.7*l.shadowAttenuation)+.18*(blot-.65);
    float shade=.56+.25*smoothstep(.22,.255,key)+.24*smoothstep(.60,.62,key);
    float2 q=i.pos.xy+.72*sin(i.pos.yx*.073);
    float hatch=step(.73,frac((q.x+q.y*.87)*.127))*(1-smoothstep(.2,.52,key));
    hatch+=step(.84,frac((q.x-q.y*.62)*.146))*(1-smoothstep(.12,.25,key));
    float rim=abs(dot(n,normalize(_WorldSpaceCameraPos-i.p)));
    float3 col=(_Color.rgb*(shade+blot*.13-.075)+float3(.018,.012,.038))*(1-.23*hatch);
    col*=lerp(float3(.51,.45,.69),float3(1,.967,.875),saturate(_SkyLight));
    col*=.52+.48*smoothstep(.05,.21,rim);
    col=lerp(col,_Color.rgb*1.14,_Glow);
    if(_Grain>2.5){
        float patchiness=valueNoise(u*.24)+.42*blot+.12*sin(i.p.y);
        float pasture=smoothstep(.57,1.05,patchiness);
        float fibre=valueNoise(u*float2(6.7,10.4));
        float scree=1-smoothstep(.64,.94,n.y);
        col*=lerp(float3(1.02,.92,.79),float3(.43,.75,.66),pasture);
        col*=lerp(float3(.93,.88,.86),float3(1.13,1.1,1.0),smoothstep(.42,.54,fibre));
        col=lerp(col,col*float3(.6,.52,.65),scree);
    }else if(_Grain>1.5){
        float layer=frac(i.p.y*2.7+.44*blot+u.x*.05);
        float split=abs(layer-.5);
        col*=.72+.28*smoothstep(.02,.06+fwidth(layer),split);
        col+=float3(.032,.024,.002)*smoothstep(.9,1.12,blot);
    }else if(_Grain>.5){
        float grain=valueNoise((i.p.xz*float2(8,9))+i.p.y*.76);
        col*=.65+.46*smoothstep(.22,.44,grain+.14*blot);
    }
    if(_Etch>0){
        float band=i.local.y*7+sin(abs(i.local.x)*13+_Etch)*.34+sin(i.local.z*9)*.3;
        float stripes=abs(frac(band)-.5);
        float edge=max(.012,fwidth(band)*.5);
        col*=.59+.41*smoothstep(.04-edge,.09+edge,stripes);
        col+=float3(.24,.12,.02)*(1-smoothstep(.02,.07+edge,abs(stripes-.14)));
    }
    // One warm pool for the nearest fire. Keep the contours and crosshatching intact.
    #if defined(ASTER_FIRE)
    if(_Glow<.5){
        float3 ray=_CampLight.xyz-i.p;
        float d2=dot(ray,ray);
        float pool=saturate(1-d2*.032);
        float facing=saturate(dot(ray,n)*rsqrt(.04+d2));
        float warmth=pool*pool*_CampLight.w*(.14+.86*facing);
        col+=warmth*(.11+col)*float3(1.48,.57,.12)*(1-.32*hatch);
    }
    #endif
    col=MixFog(col,i.fog)+(grit-.5)*.064;
    return half4(col,1);
 }
 ENDHLSL
 Pass {
  Name "OuterInk" Tags {"LightMode"="SRPDefaultUnlit"}
  Cull Front ZWrite Off
  HLSLPROGRAM
  #pragma vertex Outline
  #pragma fragment Edge
  #pragma multi_compile_fog
  ENDHLSL
 }
 Pass {
  Name "Pigment" Tags {"LightMode"="UniversalForward"}
  HLSLPROGRAM
  #pragma vertex Main
  #pragma fragment Ink
  #pragma multi_compile _ ASTER_FIRE
  #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
  #pragma multi_compile_fog
  ENDHLSL
 }
 Pass {
  Name "ShadowCaster" Tags {"LightMode"="ShadowCaster"}
  ZWrite On ColorMask 0
  HLSLPROGRAM
  #pragma vertex Shadow
  #pragma fragment ShadowCol
  float3 _LightDirection;
  float4 Shadow(Input v):SV_POSITION{
    float3 p=TransformObjectToWorld(v.vertex.xyz);
    return TransformWorldToHClip(ApplyShadowBias(p,TransformObjectToWorldNormal(v.normal),_LightDirection));
  }
  half4 ShadowCol():SV_Target{return 0;}
  ENDHLSL
 }
}
}
