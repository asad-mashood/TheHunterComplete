Shader "Canopy/ValleySky"{
 SubShader{Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Habitat;
 struct Out{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
 Out vert(float4 v:POSITION){Out o;o.pos=UnityObjectToClipPos(v);o.ray=v.xyz;return o;}
 float hash(float2 v){return frac(sin(dot(v,float2(93.7,41.3)))*4217.1);}
 float n(float2 v){float2 i=floor(v),u=frac(v);u=u*u*(3-2*u);return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);}
 float4 frag(Out i):SV_Target{
 float3 ray=normalize(i.ray);float h=saturate(ray.y);
 float3 low=_Habitat>1.5?float3(1,.63,.35):_Habitat>.5?float3(.71,.83,.85):float3(.98,.91,.71);
 float3 high=_Habitat>1.5?float3(.24,.24,.46):_Habitat>.5?float3(.35,.48,.58):float3(.12,.42,.72);
 float3 sky=lerp(low,high,sqrt(h));
 float2 uv=ray.xz/(.18+h)*2+_Time.y*.008;
 float cloud=n(uv)*.55+n(uv*2.2)*.27+n(uv*5.1)*.13+n(uv*13)*.05;
 sky=lerp(sky,lerp(low,1,.48),smoothstep(.46,.75,cloud)*.76);
 float s=saturate(dot(ray,normalize(float3(.61,.29,.75))));
 sky+=float3(1,.72,.37)*(.35*pow(s,24)+.94*pow(s,1300));
 #ifndef UNITY_COLORSPACE_GAMMA
 sky=GammaToLinearSpace(sky);
 #endif
 return float4(sky,1);}
 ENDCG
 }
 }
}