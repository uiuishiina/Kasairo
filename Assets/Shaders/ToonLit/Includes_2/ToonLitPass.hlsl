#ifndef TOON_LIT_PASS_INCLUDED
#define TOON_LIT_PASS_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

//==================================================
// Texture
//==================================================

//それぞれのTextureの画像の読み取りと設定
TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);

TEXTURE2D(_BumpMap);
SAMPLER(sampler_BumpMap);

TEXTURE2D(_MetallicGlossMap);
SAMPLER(sampler_MetallicGlossMap);

TEXTURE2D(_OcclusionMap);
SAMPLER(sampler_OcclusionMap);

TEXTURE2D(_EmissionMap);
SAMPLER(sampler_EmissionMap);

//==================================================
// Material Properties
//==================================================

CBUFFER_START(UnityPerMaterial)

float4 _BaseMap_ST;
float4 _BaseColor;

float _BumpScale;

float _Metallic;
float _Smoothness;

float _OcclusionStrength;

float4 _EmissionColor;

float4 _ShadowColor;
float _ShadowThreshold;
float _ShadowSmoothness;
float _ShadowStrength;

CBUFFER_END

//==================================================
// Vertex Input
//==================================================

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD0;
};

//==================================================
// Vertex Output
//==================================================

struct Varyings
{
    float4 positionCS : SV_POSITION;

    float2 uv : TEXCOORD0;

    float3 positionWS : TEXCOORD1;
    float3 normalWS : TEXCOORD2;

    float4 tangentWS : TEXCOORD3;

    float4 shadowCoord : TEXCOORD4;

    half fogFactor : TEXCOORD5;
};

//==================================================
// Vertex Shader
//==================================================

Varyings ToonVertex(Attributes input)
{
    Varyings output = (Varyings) 0;

    VertexPositionInputs positionInputs =
        GetVertexPositionInputs(input.positionOS.xyz);

    VertexNormalInputs normalInputs =
        GetVertexNormalInputs(
            input.normalOS,
            input.tangentOS
        );

    output.positionCS = positionInputs.positionCS;
    output.positionWS = positionInputs.positionWS;

    output.normalWS = normalInputs.normalWS;

    output.tangentWS = float4(
        normalInputs.tangentWS,
        input.tangentOS.w * GetOddNegativeScale()
    );

    output.uv = TRANSFORM_TEX(input.uv, _BaseMap);

    output.shadowCoord =
        GetShadowCoord(positionInputs);

    output.fogFactor =
        ComputeFogFactor(positionInputs.positionCS.z);

    return output;
}

//==================================================
// Fragment Shader
//==================================================

half4 ToonFragment(Varyings input) : SV_Target
{
    // Base Color
    half4 baseColor =
        SAMPLE_TEXTURE2D(
            _BaseMap,
            sampler_BaseMap,
            input.uv
        ) * _BaseColor;

    // Normal
    half3 normalWS = normalize(input.normalWS);

#if defined(_NORMALMAP)

     half4 normalSample =
    SAMPLE_TEXTURE2D(
        _BumpMap,
        sampler_BumpMap,
        input.uv
    );

half3 normalTS =
    UnpackNormalScale(
        normalSample,
        _BumpScale
    );

half3 bitangentWS =
    cross(normalWS, input.tangentWS.xyz)
    * input.tangentWS.w;

half3x3 tangentToWorld =
    half3x3(
        input.tangentWS.xyz,
        bitangentWS,
        normalWS
    );

normalWS = normalize(
    TransformTangentToWorld(
        normalTS,
        tangentToWorld
    )
);
#endif

    // Main Light
    Light mainLight =
        GetMainLight(input.shadowCoord);

    half3 lightDir =
        normalize(mainLight.direction);

    half NdotL =
        saturate(dot(normalWS, lightDir));

    // Toon Shadow
    half toonLight =
        smoothstep(
            _ShadowThreshold - _ShadowSmoothness,
            _ShadowThreshold + _ShadowSmoothness,
            NdotL
        );

    half shadowAmount =
        lerp(1.0h, toonLight, _ShadowStrength);

    half3 toonColor =
        lerp(
            _ShadowColor.rgb,
            1.0h.xxx,
            shadowAmount
        );

    // Real Shadow
    toonColor *= lerp(
        1.0h.xxx,
        mainLight.shadowAttenuation.xxx,
        _ShadowStrength
    );

    // Metallic
    half4 metallicSample =
        SAMPLE_TEXTURE2D(
            _MetallicGlossMap,
            sampler_MetallicGlossMap,
            input.uv
        );

    half metallic =
        metallicSample.r * _Metallic;

    half smoothness =
        metallicSample.a * _Smoothness;

    // Specular
    half3 viewDir =
        normalize(GetWorldSpaceViewDir(input.positionWS));

    half3 halfDir =
        normalize(lightDir + viewDir);

    half NdotH =
        saturate(dot(normalWS, halfDir));

    half specularPower =
        exp2(1.0h + smoothness * 10.0h);

    half specular =
        pow(NdotH, specularPower);

    half specularMask =
        step(0.5h, specular);

    half3 specularColor =
        lerp(
            0.04h.xxx,
            baseColor.rgb,
            metallic
        );

    // Occlusion
    half occlusion =
        SAMPLE_TEXTURE2D(
            _OcclusionMap,
            sampler_OcclusionMap,
            input.uv
        ).g;

    occlusion =
        lerp(1.0h, occlusion, _OcclusionStrength);

    // Final Color
    half3 diffuse =
        baseColor.rgb *
        toonColor *
        mainLight.color *
        occlusion;

    half3 specularResult =
        specularColor *
        specularMask *
        mainLight.color *
        mainLight.shadowAttenuation;

    half3 finalColor =
        diffuse + specularResult;

    // Emission
    half3 emission =
        SAMPLE_TEXTURE2D(
            _EmissionMap,
            sampler_EmissionMap,
            input.uv
        ).rgb * _EmissionColor.rgb;

    finalColor += emission;

    // Fog
    finalColor =
        MixFog(finalColor, input.fogFactor);

    return half4(finalColor, baseColor.a);
}

#endif
