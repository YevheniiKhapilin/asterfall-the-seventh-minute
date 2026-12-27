Shader "Aster/Evening" {
 Properties { _Zenith ("Zenith", Color)=(.04,.10,.26,1) _Mist ("Mist",Color)=(.94,.72,.48,1) }
 SubShader {
 Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
 float3 _Zenith,_Mist;
 v2f vert(float4 p:POSITION){v2f o;o.pos=UnityObjectToClipPos(p);o.ray=p.xyz;return o;}
 float hash(float2 p){return frac(sin(dot(p,float2(17.37,36.73)))*43758.5);}
 float noise(float2 p){
 float2 a=floor(p),f=frac(p);f=f*f*(3-2*f);
 return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);}
 float4 frag(v2f i):SV_Target{
 float3 d=normalize(i.ray);
 float3 sky=lerp(_Mist,_Zenith,saturate(pow(abs(d.y)*1.32,.56)));
 float2 uv=d.xz/(abs(d.y)+.08)*2+_Time.y*.012;
 float v=noise(uv)*.6+noise(uv*2.7)*.29+noise(uv*6)*.11;
 sky=lerp(sky,float3(.88,.77,.59),smoothstep(.54,.71,v)*.38);
 float q=length(d-normalize(float3(.45,.32,1)));
 sky+=float3(1,.63,.3)*(.24*exp(-q*3)+.82*(1-smoothstep(.087,.091,q))+.65*exp(-abs(q-.145)*390));
 float2 st=d.xz/(.12+abs(d.y))*175;
 sky+=step(.997,hash(floor(st)))*(1-smoothstep(.05,.29,length(frac(st)-.5)))*saturate(d.y*3);
 return float4(sky+.052*(hash(i.pos.xy)-.5),1);}
 ENDCG
 }
 }
}
