Shader "Custom/ShadowCatcherURP"
{
    Properties
    {
        _ShadowColor ("Shadow Color", Color) = (0, 0, 0, 0.5)
        _EdgeSoftness ("Edge Softness", Range(0.001, 0.5)) = 0.15
    }
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Transparent" 
            "RenderPipeline"="UniversalPipeline" 
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0; // Added UV input
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float2 uv          : TEXCOORD1; // Pass UVs to fragment shader
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ShadowColor;
                half _EdgeSoftness;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                // shadowAttenuation is 1 when lit, 0 when in shadow
                half shadow = 1.0 - mainLight.shadowAttenuation;

                // Calculate distance to the nearest UV boundary (0.0 at edges, 0.5 at exact center)
                float2 distToEdge2D = min(IN.uv, 1.0 - IN.uv);
                float distToEdge = min(distToEdge2D.x, distToEdge2D.y);

                // Smoothly fade the shadow out near the boundaries
                half edgeFade = smoothstep(0.0, _EdgeSoftness, distToEdge);

                return half4(_ShadowColor.rgb, shadow * _ShadowColor.a * edgeFade);
            }
            ENDHLSL
        }
    }
}