// 3D text for campus signs. Unlike the built-in font shader it hides behind walls.
Shader "Canopy/SignText"{
 Properties{_MainTex("Font",2D)="white"{}}
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Lighting Off Cull Off ZWrite Off ZTest LEqual Offset -1,-1
  Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   struct In{float4 pos:POSITION;fixed4 col:COLOR;float2 uv:TEXCOORD0;};
   struct V2F{float4 pos:SV_POSITION;fixed4 col:COLOR;float2 uv:TEXCOORD0;};
   V2F vert(In v){V2F o;o.pos=UnityObjectToClipPos(v.pos);o.col=v.col;o.uv=v.uv;return o;}
   fixed4 frag(V2F i):SV_Target{fixed4 c=i.col;c.a*=tex2D(_MainTex,i.uv).a;return c;}
   ENDCG
  }
 }
}
