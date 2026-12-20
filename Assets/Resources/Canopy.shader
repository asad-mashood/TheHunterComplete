Shader "Canopy/Sun" {
SubShader {
 Tags {"RenderType"="Opaque" "Queue"="Geometry"}
 Cull Off
 Pass {
 Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
 #include "UnityCG.cginc"
 #include "AutoLight.cginc"
 struct v2f {float4 pos:SV_POSITION;float4 col:COLOR;float3 world:TEXCOORD0;SHADOW_COORDS(1)};
 v2f vert(appdata_full v){
  v2f o;
  float3 p=v.vertex.xyz;
  if(v.color.g>v.color.r*1.12 && v.color.g>v.color.b*1.12 && p.y>.05)
   v.vertex.x+=sin(_Time.y*1.65+p.x*.69+p.z*.8)*min(.076,p.y*.11);
  o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.col=v.color;
  TRANSFER_SHADOW(o)
  return o;
 }
 sampler2D _LeafFloor, _Footpath, _BarkTex;
 float _Habitat;
 float _Portrait;
 float4 _Fire;
 float hash(float2 p){float3 q=frac(p.xyx*.1031); q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float noise(float2 p){
  float2 a=floor(p),b=frac(p);b=b*b*(3-2*b);
  return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);
 }
 float3 Out(float3 c){
  #ifndef UNITY_COLORSPACE_GAMMA
  c=GammaToLinearSpace(c);
  #endif
  return c;
 }
 float4 frag(v2f i):SV_Target{
  float3 p=i.world;float2 uv=p.xz;float3 c=i.col.rgb;
  float3 view=p-_WorldSpaceCameraPos;
  float dist=length(view);
  float3 ray=view/max(.01,dist);
  bool campus=p.x>300;
  // Vertex alpha 0 marks things that give off light: lamps, lit windows, screens, the campfire.
  if(i.col.a<.5){
   float3 e=c*1.08;
   if(_Habitat>2.5&&_Habitat<4.5)e=lerp(e,float3(.1,.12,.22),(1-exp(-max(0,dist-30)*.012))*.5);
   return float4(Out(e),1);
  }
  // Classroom and faculty room: even tube-light, no sun or fog.
  if(campus&&p.z>300){
   c*=float3(.98,.99,1.03)*(.95+.07*saturate(p.y/3.4))*1.04;
   return float4(Out(saturate((c-.32)*1.05+.32)),1);
  }
  float n=noise(uv*.54);
  float scatter=noise(uv*3.25);
  float glow=pow(saturate(dot(ray,normalize(float3(.61,.29,.75)))),9);
  float shade=SHADOW_ATTENUATION(i);
  if(abs(p.y)<.0002 && p.x>=-44 && !campus){
   float trail=abs(p.x+12-.7*p.z+1.55*sin(p.z*.31))+.78*(n-.5)+.5*(scatter-.5);
   float path=(1-smoothstep(1.1,2.25,trail))*(1-smoothstep(9,16,p.z));
   path=max(path,1-smoothstep(8,11,length(uv-float2(30,-13))+n));
   c=lerp(float3(.17,.36,.18),float3(.57,.68,.25),.66*n+.34*scatter);
   c=lerp(c,float3(.77,.56,.31)*(.81+.22*scatter+.11*n),path);
   float2 groundUV=uv*.28+(n-.5)*.025;
   float3 floorTex=tex2D(_LeafFloor,groundUV).rgb;
   floorTex=lerp(floorTex,tex2D(_LeafFloor,uv.yx*.133).rgb,.27);
   float canopy=smoothstep(.18,.84,noise(uv*.16));
   floorTex*=lerp(float3(.79,.98,.71),float3(1.1,1.05,.83),canopy);
   float3 pathTex=tex2D(_Footpath,uv*.22).rgb;
   c=lerp(c,lerp(floorTex*float3(1.13,1.34,.97),pathTex*float3(1.31,1.04,.85),path),.79);
   c=lerp(c,float3(.94,.77,.47),1-smoothstep(-43.8,-41.8,p.x+n));
  }
  if(p.x< -44 && p.y<.025 && p.y>=0){
   float v=noise(uv*float2(.85,4.6)+_Time.y*.7);
   c=lerp(float3(.04,.39,.41),float3(.36,.84,.77),v);
   float ripple=noise(uv*float2(.66,8.3)-_Time.y*.67);
   float fres=pow(1-abs(ray.y),3);
   c=lerp(c,float3(.53,.76,.78),fres*.84);
   c+=.36*smoothstep(.75,.95,v*ripple+.24*glow);
  }
  if(!campus && p.y>.2 && p.y<17 && dist>3.4 && c.r>c.g*1.18 && c.g>c.b*1.12 && c.r<.62){
   float3 bark=tex2D(_BarkTex,float2((p.x+p.z)*.56,p.y*.31)).rgb;
   c=lerp(c,bark*float3(1.05,.94,.86),.47);
  }
  if(c.g>c.r*1.08 && c.g>c.b*1.1 && p.y>.05){
   float leaf=noise(p.xz*11+p.y*7);
   c*=float3(.89,.96,.92)*(.84+.27*leaf);
   c+=float3(.16,.17,.035)*glow*shade;
  }
  float dapple=noise((uv-p.y*.38)*.67+_Time.y*.07);
  float sun=shade*(.67+.33*smoothstep(.24,.74,dapple));
  c*=lerp(float3(.46,.59,.68),float3(1.23,1.1,.91),sun);
  c+=float3(.02,.035,.049)*(1-sun);
  if(_Portrait>.5){
   float3 norm=normalize(cross(ddy(p),ddx(p)));
   float rim=pow(1-saturate(abs(dot(norm,ray))),3);
   float soft=.88+.21*abs(dot(norm,normalize(float3(-.65,.68,-.4))));
   c=i.col.rgb*soft+float3(.14,.10,.065)*rim;
  }
  float fog=1-exp(-max(0,dist-4)*.027);
  float3 haze=lerp(float3(.42,.69,.68),float3(1,.82,.48),glow);
  if(_Habitat>.5&&_Habitat<1.5){
   haze=float3(.55,.73,.76);fog=saturate(1.4*fog);
   c*=float3(.74,.91,1.14);glow*=.18;
  }
  if(_Habitat>1.5&&_Habitat<2.5){
   haze=float3(.97,.53,.32);c*=float3(1.15,.83,.77);
   c+=float3(.08,.02,.06)*(1-sun);
  }
  if(_Habitat>2.5&&_Habitat<3.5){
   // campus at dusk: deep blue, warm pools under the path lamps and by the entrance
   haze=float3(.09,.11,.21);fog*=.6;glow=0;
   c*=float3(.52,.58,.86);
   if(campus){
    float lz=clamp(round((p.z+34)/10)*10-34,-34,14);
    float pool=saturate(1-length(float2(abs(p.x-400)-4.2,p.z-lz))/6.5);
    pool*=pool*saturate(1-p.y*.16);
    float hall=saturate(1-length(float2(p.x-400,(p.z-21)*1.4))/9);
    c*=1+float3(1.5,1.2,.75)*pool+float3(1.1,.8,.45)*hall*hall;
   }
  }
  if(_Habitat>3.5&&_Habitat<4.5){
   haze=float3(.04,.055,.11);fog=saturate(fog*1.1);glow=0;
   c*=float3(.42,.5,.78);
  }
  if(_Habitat>4.5){
   haze=float3(.95,.76,.66);c*=float3(1.06,.94,.9);glow*=.6;
  }
  if(_Fire.w>0){
   float fl=saturate(1-length(p-_Fire.xyz)/11);fl*=fl*_Fire.w;
   c*=1+float3(2.6,1.35,.5)*fl;c+=float3(.12,.05,.01)*fl;
   fog*=1-fl*.8;
  }
  if(p.y>23 && abs(p.x)<21 && abs(p.z)<13){
   float lamp=saturate(1-length(float3(abs(p.x)-1.5,p.y-27.56,p.z-4.61))*.23);
   c=i.col.rgb*(float3(.94,.86,.76)+float3(.54,.31,.12)*lamp);
   fog*=.12;
  }
  fog*=.81+.19*saturate(1-p.y*.07);
  c=lerp(c,haze,fog);
  c+=float3(.18,.125,.055)*fog*glow*noise((p.xz-p.y*.45)*.48);
  c=saturate((c-.32)*1.045+.32);
  c+=float3(1,.68,.28)*glow*(.12+.25*fog);
  c=lerp(c,_Habitat>2.5?haze:float3(1,.92,.72),smoothstep(52,100,dist)*.77);
  return float4(Out(c),1);
 }
 ENDCG
 }
 Pass {
 Tags {"LightMode"="ShadowCaster"}
 ZWrite On
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_shadowcaster
 #include "UnityCG.cginc"
 struct v2f {V2F_SHADOW_CASTER;};
 v2f vert(appdata_base v){v2f o;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o;}
 float4 frag(v2f i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
 ENDCG
 }
}
}
