Shader "Aster/Stone" {
 Properties { _Color ("Color", Color)=(1,1,1,1) _Glow ("Glow",Float)=0 }
 SubShader {
 Tags {"RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 #include "AutoLight.cginc"
 struct v2f {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 world:TEXCOORD1;SHADOW_COORDS(2) UNITY_FOG_COORDS(3)};
 float4 _Color;float _Glow;
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);TRANSFER_SHADOW(o);UNITY_TRANSFER_FOG(o,o.pos);return o;}
 fixed4 frag(v2f i):SV_Target{
 float3 n=normalize(i.normal);float3 view=normalize(_WorldSpaceCameraPos-i.world);
 float light=saturate(dot(n,_WorldSpaceLightPos0.xyz)*.6+.42)*(.3+.7*SHADOW_ATTENUATION(i));
 float rim=pow(1-saturate(dot(n,view)),4);
 float grain=sin(i.world.y*5+sin(i.world.x*2)+sin(i.world.z*4))*.023;
 float3 col=_Color.rgb*(float3(.39,.46,.62)+float3(.88,.76,.53)*light+grain+_Glow)+rim*float3(.15,.16,.19);
 fixed4 c=fixed4(col,1);UNITY_APPLY_FOG(i.fogCoord,c);return c;}
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
