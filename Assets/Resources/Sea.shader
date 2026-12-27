Shader "Aster/Tide" {
 Properties { _Shore ("Shore", Color)=(.38,.43,.40,1) }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Shore;
 CBUFFER_END
 struct Out {float4 position:SV_POSITION;float3 world:TEXCOORD0;float fog:TEXCOORD1;};
 Out vert(float3 v:POSITION){
    Out o;o.world=TransformObjectToWorld(v);o.position=TransformWorldToHClip(o.world);
    o.fog=ComputeFogFactor(o.position.z);return o;
 }
 float4 frag(Out i):SV_Target {
   float2 p=i.world.xz;float t=_Time.y;
   float s=sin(p.x*.62+sin(p.y*1.3)+t)*.6+cos(p.y*2.7+.3*sin(p.x*3.1)+t)*.33;
   float a=sin(p.y*14+sin(p.x*2+p.y)+t);
   float3 c=_Shore.rgb+step(.42,s)*.09-step(.64,a)*.067+step(.77,s)*step(.25,a)*.34;
   return float4(MixFog(c,i.fog),1);
 }
 ENDHLSL
 }
 }
}
