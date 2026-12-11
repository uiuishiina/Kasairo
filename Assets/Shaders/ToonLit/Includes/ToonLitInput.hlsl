#ifndef TOON_LIT_INPUT_INCLUDED
#define TOON_LIT_INPUT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// テクスチャ
TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

TEXTURE2D(_BumpMap);
SAMPLER(sampler_BumpMap);

TEXTURE2D(_EmissionMap);
SAMPLER(sampler_EmissionMap);

// Material Properties
CBUFFER_START(UnityPerMaterial)

float4 _BaseMap_ST;
float4 _BaseColor;

float _Metallic;
float _Smoothness;

float _BumpScale;

float4 _EmissionColor;

float _Cutoff;

float _ToonThreshold;
float _ToonSmoothness;
float _ToonSpecularThreshold;

CBUFFER_END

#endif