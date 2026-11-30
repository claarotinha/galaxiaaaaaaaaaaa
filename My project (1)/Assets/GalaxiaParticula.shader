Shader "Galaxia/Particula" {
Properties { _MainTex("Texture",2D)="white"{} _DstBlend("Destination blend",Float)=1 _Tipo("Perfil radial",Float)=0 }
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
Pass {
Tags { "LightMode"="SRPDefaultUnlit" }
Blend SrcAlpha [_DstBlend]
ZWrite Off
Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float _Tipo;
TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
struct Attributes { float4 positionOS:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; };
struct Varyings { float4 positionCS:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; };
Varyings vert(Attributes v){ Varyings o; o.positionCS=TransformObjectToHClip(v.positionOS.xyz); o.color=v.color; o.uv=v.uv; return o; }
half4 frag(Varyings i):SV_Target { float2 uv=i.uv*2-1; float r2=dot(uv,uv); float a=(_Tipo<0.5?exp(-4.8*r2):_Tipo<1.5?exp(-13*r2):(.72*exp(-45*r2)+.28*exp(-5.2*r2)))*saturate((1-r2)*3); return half4(i.color.rgb,i.color.a*a); }
ENDHLSL
}
}
}
