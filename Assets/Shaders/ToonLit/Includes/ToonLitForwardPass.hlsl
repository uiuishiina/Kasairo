#ifndef TOON_LIT_FORWARD_PASS_INCLUDED
#define TOON_LIT_FORWARD_PASS_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// 頂点入力
struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD0;
};

// 頂点からフラグメントへのデータ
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

// Toon用ライティング
/*half3 CalculateToonLighting(
    half3 normalWS,
    half3 viewDirWS,
    Light light,
    half3 baseColor)
{
    // 光源方向との内積
    half NdotL = saturate(
        dot(normalWS, light.direction)
    );

    // ライトの減衰と影
    half attenuation =
        light.distanceAttenuation *
        light.shadowAttenuation;

    half lightValue = NdotL * attenuation;

    // Toonの明暗境界
    half toonDiffuse = smoothstep(
        _ToonThreshold - _ToonSmoothness,
        _ToonThreshold + _ToonSmoothness,
        lightValue
    );

    // 暗部と明部
    half3 shadowColor = baseColor * 0.35;
    half3 litColor = baseColor;

    half3 diffuseColor = lerp(
        shadowColor,
        litColor,
        toonDiffuse
    );

    // Toon Specular
    half3 halfDir = normalize(
        light.direction + viewDirWS
    );

    half NdotH = saturate(
        dot(normalWS, halfDir)
    );

    half specPower = lerp(
        8.0,
        128.0,
        _Smoothness
    );

    half spec = pow(NdotH, specPower);

    spec = step(
        _ToonSpecularThreshold,
        spec
    );

    // Metallicによる反射色の変化
    half3 specColor = lerp(
        half3(1, 1, 1),
        baseColor,
        _Metallic
    );

    half3 specularColor =
        specColor * spec * attenuation;

    return (diffuseColor + specularColor) * light.color;
}*/

///--------追記---------
// Toon用ライティング ,リム用
half3 CalculateToonLighting(
    half3 normalWS,
    half3 viewDirWS,
    Light light,
    half3 baseColor)
{
    // 光源方向との内積
    half NdotL = saturate(
        dot(normalWS, light.direction)
    );

    // ライトの減衰と影
    half attenuation =
        light.distanceAttenuation *
        light.shadowAttenuation;

    half lightValue = NdotL * attenuation;

    // --------------------------------
    // 3段階 Toon Shadow
    // --------------------------------

    // 影から中間色
    half shadowMask = smoothstep(
        _ToonThreshold - _ToonSmoothness,
        _ToonThreshold + _ToonSmoothness,
        lightValue
    );

    // 中間色からハイライト
    half highlightMask = smoothstep(
        _ToonHighlightThreshold - _ToonSmoothness,
        _ToonHighlightThreshold + _ToonSmoothness,
        lightValue
    );

    // 3段階の色
    half3 shadowColor = baseColor * _ShadowColor.rgb;
    half3 midColor = baseColor * _MidColor.rgb;
    half3 highlightColor = baseColor * _HighlightColor.rgb;

    half3 diffuseColor = lerp(
        shadowColor,
        midColor,
        shadowMask
    );

    diffuseColor = lerp(
        diffuseColor,
        highlightColor,
        highlightMask
    );

    // --------------------------------
    // Toon Specular
    // --------------------------------

    half3 halfDir = normalize(
        light.direction + viewDirWS
    );

    half NdotH = saturate(
        dot(normalWS, halfDir)
    );

    half specPower = lerp(
        8.0,
        128.0,
        _Smoothness
    );

    half spec = pow(NdotH, specPower);

    spec = step(
        _ToonSpecularThreshold,
        spec
    );

    half3 specColor = lerp(
        half3(1, 1, 1),
        baseColor,
        _Metallic
    );

    half3 specularColor =
        specColor * spec * attenuation;

    // --------------------------------
    // Rim Light
    // --------------------------------

    half rim = 1.0 - saturate(
        dot(normalWS, viewDirWS)
    );

    rim = pow(rim, _RimPower);

    half3 rimColor =
        _RimColor.rgb * rim * _RimIntensity;

    // --------------------------------
    // 最終カラー
    // --------------------------------

    half3 finalColor =
        diffuseColor +
        specularColor +
        rimColor;

    return finalColor * light.color;
}
//-----------------------------

// Vertex
Varyings ToonVertex(Attributes input)
{
    Varyings output = (Varyings) 0;

    VertexPositionInputs positionInputs =
        GetVertexPositionInputs(
            input.positionOS.xyz
        );

    VertexNormalInputs normalInputs =
        GetVertexNormalInputs(
            input.normalOS,
            input.tangentOS
        );

    output.positionCS = positionInputs.positionCS;
    output.positionWS = positionInputs.positionWS;

    output.normalWS = normalInputs.normalWS;

    output.tangentWS = half4(
        normalInputs.tangentWS,
        input.tangentOS.w * GetOddNegativeScale()
    );

    output.uv = TRANSFORM_TEX(
        input.uv,
        _BaseMap
    );

    output.shadowCoord = GetShadowCoord(positionInputs);

    output.fogFactor = ComputeFogFactor(
        positionInputs.positionCS.z
    );

    return output;
}

// Fragment
half4 ToonFragment(Varyings input) : SV_Target
{
    // Base Map
    half4 baseMap = SAMPLE_TEXTURE2D(
        _BaseMap,
        sampler_BaseMap,
        input.uv
    );

    half4 baseColor = baseMap * _BaseColor;

    // Alpha Clip
#if defined(_ALPHATEST_ON)
        clip(baseColor.a - _Cutoff);
#endif

    // Normal
    half3 normalWS = normalize(input.normalWS);

#if defined(_NORMALMAP)

        half4 normalMap = SAMPLE_TEXTURE2D(
            _BumpMap,
            sampler_BumpMap,
            input.uv
        );

        half3 normalTS = UnpackNormalScale(
            normalMap,
            _BumpScale
        );

        half3 tangentWS = normalize(
            input.tangentWS.xyz
        );

        half3 bitangentWS = normalize(
            cross(normalWS, tangentWS)
        ) * input.tangentWS.w;

        normalWS = normalize(
            tangentWS * normalTS.x +
            bitangentWS * normalTS.y +
            normalWS * normalTS.z
        );

#endif

    // View Direction
    half3 viewDirWS = GetWorldSpaceNormalizeViewDir(
        input.positionWS
    );

    half3 color = 0;

    // Main Light
    Light mainLight = GetMainLight(
        input.shadowCoord
    );

    color += CalculateToonLighting(
        normalWS,
        viewDirWS,
        mainLight,
        baseColor.rgb
    );

    // Additional Lights
#if defined(_ADDITIONAL_LIGHTS)

        uint pixelLightCount = GetAdditionalLightsCount();

        for (uint i = 0; i < pixelLightCount; i++)
        {
            Light additionalLight = GetAdditionalLight(
                i,
                input.positionWS
            );

            color += CalculateToonLighting(
                normalWS,
                viewDirWS,
                additionalLight,
                baseColor.rgb
            );
        }

#endif

    // Ambient Light
    //half3 ambient = SampleSH(normalWS);

    //color += ambient * baseColor.rgb;

    //---追記リム用-----
    half3 ambient = SampleSH(normalWS);

// 環境光にも影色を反映
    half3 ambientColor = lerp(
    baseColor.rgb * _ShadowColor.rgb,
    baseColor.rgb,
    saturate(dot(normalWS, half3(0, 1, 0)))
);

    color += ambient * ambientColor;
    //---------------
    
    // Emission
#if defined(_EMISSION)

        half3 emissionMap = SAMPLE_TEXTURE2D(
            _EmissionMap,
            sampler_EmissionMap,
            input.uv
        ).rgb;

        color += emissionMap * _EmissionColor.rgb;

#endif

    // Fog
    color = MixFog(
        color,
        input.fogFactor
    );

    return half4(color, baseColor.a);
}

#endif