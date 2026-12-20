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
 // 0 meadow, 1 mist, 2 dusk, 3 campus evening, 4 night at camp, 5 sunrise
 float3 low=_Habitat>4.5?float3(1,.7,.55):_Habitat>3.5?float3(.08,.1,.19):_Habitat>2.5?float3(.2,.22,.38):_Habitat>1.5?float3(1,.63,.35):_Habitat>.5?float3(.71,.83,.85):float3(.98,.91,.71);
 float3 high=_Habitat>4.5?float3(.44,.6,.86):_Habitat>3.5?float3(.01,.015,.05):_Habitat>2.5?float3(.025,.035,.1):_Habitat>1.5?float3(.24,.24,.46):_Habitat>.5?float3(.35,.48,.58):float3(.12,.42,.72);
 float3 sky=lerp(low,high,sqrt(h));
 float2 uv=ray.xz/(.18+h)*2+_Time.y*.008;
 float cloud=n(uv)*.55+n(uv*2.2)*.27+n(uv*5.1)*.13+n(uv*13)*.05;
 bool night=_Habitat>2.5&&_Habitat<4.5;
 sky=lerp(sky,lerp(low,night?low*1.4:float3(1,1,1),.48),smoothstep(.46,.75,cloud)*(night?.35:.76));
 if(night){
  // stars and a moon
  float2 sp=ray.xz/(ray.y+.3)*70;
  float star=step(.9965,hash(floor(sp)))*smoothstep(.05,.35,ray.y)*smoothstep(.22,.06,length(frac(sp)-.5));
  sky+=star*(.55+.45*sin(_Time.y*2+hash(floor(sp))*40))*(1-smoothstep(.5,.75,cloud));
  float m=dot(ray,normalize(float3(.42,.38,-.82)));
  sky+=smoothstep(.99935,.9996,m)*float3(.92,.93,.98)+pow(saturate(m),180)*float3(.12,.13,.18);
 }else{
  float s=saturate(dot(ray,normalize(float3(.61,.29,.75))));
  sky+=float3(1,.72,.37)*(.35*pow(s,24)+.94*pow(s,1300));
 }
 #ifndef UNITY_COLORSPACE_GAMMA
 sky=GammaToLinearSpace(sky);
 #endif
 return float4(sky,1);}
 ENDCG
 }
 }
}
