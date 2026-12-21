
Shader "Custom/ToonWater"
{
    Properties
    {
        [Header(Base Color)]
        _BaseColor ("Base Color", Color) = (0.1, 0.65, 1, 0.8)
        _ShadowColor ("Shadow Color", Color) = (0.02, 0.18, 0.55, 1)
        _HighlightColor ("Highlight Color", Color) = (0.65, 0.95, 1, 1)

        [Header(Toon Lighting)]
        _ShadowThreshold ("Shadow Threshold", Range(0, 1)) = 0.25
        _LightThreshold ("Light Threshold", Range(0, 1)) = 0.65
        _BandSmoothness ("Band Smoothness", Range(0.001, 0.3)) = 0.05

        [Header(Water Flow)]
        _FlowSpeed ("Flow Speed", Range(0, 5)) = 1.5
        _FlowTiling ("Flow Tiling", Range(1, 30)) = 10
        _StreakCount ("Streak Count", Range(1, 40)) = 12
        _StreakStrength ("Streak Strength", Range(0, 2)) = 0.7

        [Header(Fresnel)]
        _RimColor ("Rim Color", Color) = (0.55, 0.95, 1, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
        _RimStrength ("Rim Strength", Range(0, 3)) = 1.5

        [Header(Vertex Animation)]
        _WaveAmplitude ("Wave Amplitude", Range(0, 0.3)) = 0.04
        _WaveFrequency ("Wave Frequency", Range(0, 20)) = 5

        [Header(Transparency)]
        _Alpha ("Alpha", Range(0, 1)) = 0.8
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)

                float4 _BaseColor;
                float4 _ShadowColor;
                float4 _HighlightColor;

                float _ShadowThreshold;
                float _LightThreshold;
                float _BandSmoothness;

                float _FlowSpeed;
                float _FlowTiling;
                float _StreakCount;
                float _StreakStrength;

                float4 _RimColor;
                float _RimPower;
                float _RimStrength;

                float _WaveAmplitude;
                float _WaveFrequency;

                float _Alpha;

            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float3 viewDirWS : TEXCOORD3;
                float4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 positionOS = input.positionOS.xyz;

                // 水柱を左右に揺らす
                float wave =
                    sin(positionOS.y * _WaveFrequency + _Time.y * 3.0)
                    * _WaveAmplitude;

                float2 radialDir = normalize(
                    float2(positionOS.x, positionOS.z) + 0.0001
                );

                positionOS.xz += radialDir * wave;

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(positionOS);

                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;

                output.normalWS = TransformObjectToWorldNormal(
                    input.normalOS
                );

                output.viewDirWS = GetWorldSpaceViewDir(
                    positionInputs.positionWS
                );

                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDir = normalize(input.viewDirWS);

                // メインライト
                Light mainLight = GetMainLight();

                float NdotL = saturate(
                    dot(normalWS, mainLight.direction)
                );

                // トゥーン調の3段階の陰影
                float shadow = smoothstep(
                    _ShadowThreshold - _BandSmoothness,
                    _ShadowThreshold + _BandSmoothness,
                    NdotL
                );

                float light = smoothstep(
                    _LightThreshold - _BandSmoothness,
                    _LightThreshold + _BandSmoothness,
                    NdotL
                );

                float3 toonColor = lerp(
                    _ShadowColor.rgb,
                    _BaseColor.rgb,
                    shadow
                );

                toonColor = lerp(
                    toonColor,
                    _HighlightColor.rgb,
                    light * 0.55
                );

                // 縦方向に流れる水模様
                float flowUV =
                    input.uv.y * _FlowTiling
                    - _Time.y * _FlowSpeed;

                float streak = sin(
                    (
                        input.uv.x
                        + sin(flowUV * 0.5) * 0.025
                    )
                    * _StreakCount * 6.28318
                );

                streak = pow(
                    saturate(streak * 0.5 + 0.5),
                    10
                );

                toonColor +=
                    _HighlightColor.rgb
                    * streak
                    * _StreakStrength;

                // Fresnelによる輪郭
                float fresnel = pow(
                    1.0 - saturate(dot(normalWS, viewDir)),
                    _RimPower
                );

                toonColor +=
                    _RimColor.rgb
                    * fresnel
                    * _RimStrength;

                // Particle Systemの頂点カラーにも対応
                toonColor *= input.color.rgb;

                float alpha = saturate(
                    _Alpha * input.color.a
                );

                return half4(toonColor, alpha);
            }

            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
