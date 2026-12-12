Shader "Custom/ToonLit"
{
    Properties
    {
        // Base
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)

        // Surface
        _Metallic("Metallic", Range(0,1)) = 0
        _Smoothness("Smoothness", Range(0,1)) = 0.5

        // Normal
        [Toggle(_NORMALMAP)]
        _NormalMapEnabled("Enable Normal Map", Float) = 0

        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Scale", Range(0,2)) = 1

        // Emission
        [Toggle(_EMISSION)]
        _EmissionEnabled("Emission", Float) = 0

        [HDR] _EmissionColor("Emission Color", Color) = (0,0,0,1)
        _EmissionMap("Emission Map", 2D) = "white" {}

        // Alpha
        [Toggle(_ALPHATEST_ON)]
        _AlphaClip("Alpha Clipping", Float) = 0

        _Cutoff("Alpha Cutoff", Range(0,1)) = 0.5

        // Toon
        _ToonThreshold("Toon Threshold", Range(0,1)) = 0.5
        _ToonSmoothness("Toon Smoothness", Range(0.001,0.5)) = 0.05
        _ToonSpecularThreshold("Specular Threshold", Range(0,1)) = 0.5

        // Rendering
        [Enum(UnityEngine.Rendering.CullMode)]
        _Cull("Cull", Float) = 2

        [Toggle]
        _ZWrite("ZWrite", Float) = 1


        ///----------追記リム-------
        // Toon Shadow
        [HDR] _ShadowColor("Shadow Color", Color) = (0.35,0.4,0.6,1)
        [HDR] _MidColor("Mid Color", Color) = (0.75,0.85,1,1)
        [HDR] _HighlightColor("Highlight Color", Color) = (1,1,1,1)
        
        _ToonHighlightThreshold("Highlight Threshold", Range(0,1)) = 0.8
        

        // Rim Light
        [HDR] _RimColor("Rim Color", Color) = (0.2,0.8,1,1)
        _RimPower("Rim Power", Range(0.1,10)) = 3
        _RimIntensity("Rim Intensity", Range(0,5)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        LOD 300

        Pass
        {
            Name "ToonForward"

            Tags
            {
                "LightMode" = "UniversalForward"
            }

            Cull [_Cull]
            ZWrite [_ZWrite]

            HLSLPROGRAM

            #pragma target 3.5

            #pragma vertex ToonVertex
            #pragma fragment ToonFragment

            // Material Keywords
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _EMISSION
            #pragma shader_feature_local_fragment _ALPHATEST_ON

            // Main Light
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN

            // Additional Lights
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS

            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS

            // Shadows
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            // Fog
            #pragma multi_compile_fog

            #include "./Includes/ToonLitInput.hlsl"
            #include "./Includes/ToonLitForwardPass.hlsl"

            ENDHLSL
        }

        // Shadow
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"

        // Depth
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}