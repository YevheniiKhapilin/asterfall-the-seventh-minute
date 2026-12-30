Shader "Aster/Pigment" {
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
  Pass {
   Name "Dyed linen" Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex Draw
   #pragma fragment Shade
   #pragma multi_compile_fog
   #pragma multi_compile _ ASTER_FIRE
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   float _SkyLight;
   float4 _CampLight;
   struct Vertex {float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 paint:COLOR;};
   struct Pixel {float4 pos:SV_POSITION;float3 world:TEXCOORD0;half3 n:TEXCOORD1;float2 uv:TEXCOORD2;half4 paint:COLOR;half fog:TEXCOORD3;};
   Pixel Draw(Vertex v){
    Pixel o;
    o.world=TransformObjectToWorld(v.p.xyz);
    o.pos=TransformWorldToHClip(o.world);
    o.n=TransformObjectToWorldNormal(v.n);
    o.paint=v.paint;o.uv=v.uv;o.fog=ComputeFogFactor(o.pos.z);
    return o;
   }
   half4 Shade(Pixel i):SV_Target {
    half3 n=normalize(i.n), view=normalize(_WorldSpaceCameraPos-i.world);
    Light l=GetMainLight(TransformWorldToShadowCoord(i.world));
    half key=(dot(n,l.direction)*.5+.5)*(.5+.5*l.shadowAttenuation);
    half light=.64+.18*smoothstep(.22,.255,key)+.24*smoothstep(.62,.656,key);
    float2 uv=i.uv;
    float kind=round(i.paint.a*255);
    float grain=sin(uv.x*57+sin(uv.y*8)+.4*sin(uv.y*19));
    float tooth=sin(uv.x*289+uv.y*28)*saturate(1-95*fwidth(uv.x));
    float edge=1-smoothstep(.018,.056,min(uv.y,1-uv.y));
    half3 dye=i.paint.rgb;
    half rim=abs(dot(n,view));
    half glint=saturate(dot(n,normalize(view+l.direction)));
    if(kind==0) dye*=1+.07*grain+.07*tooth+.15*edge;
    if(kind==1) dye*=1+.18*edge+.08*grain+.055*tooth;
    if(kind==2) dye+=half3(.45,.32,.16)*(smoothstep(.85,.96,glint)+.34*edge+.09*grain);
    if(kind==3) dye*=half3(1,.95+.05*uv.y,.92+.08*uv.y);
    if(kind==4||kind==6) dye*=.88+.12*grain+.14*tooth+.16*uv.y;
    if(kind==5) dye*=.74+.28*sin(uv.y*2.9)+.12*grain+.13*tooth;
    half3 c=(dye*light+half3(.018,.012,.033))*lerp(half3(.53,.46,.7),half3(1,.97,.91),saturate(_SkyLight));
    float hatch=step(.73,frac((i.pos.x+i.pos.y*.87)*.127))*(1-smoothstep(.21,.54,key));
    c*=1-hatch*.20;
    c*=.39+.61*smoothstep(.05,.29,rim);
    #if defined(ASTER_FIRE)
    c+=half3(.26,.12,.04)*saturate(1-dot(_CampLight.xyz-i.world,_CampLight.xyz-i.world)*.032)*_CampLight.w;
    #endif
    if(kind==7)c=dye*1.14;
    return half4(MixFog(c,i.fog),1);
   }
   ENDHLSL
  }
  UsePass "Aster/Etched/ShadowCaster"
 }
}
