// Rising water: moving ripples, troughs darker than crests, foam along the tower walls, sky reflection.
Shader "Echoes/Spire Water"
{
    Properties
    {
        _CrestColor ("Crest", Color) = (0.07, 0.42, 0.52, 0.9)
        _DeepColor ("Trough", Color) = (0.015, 0.14, 0.27, 0.95)
        _FoamColor ("Foam", Color) = (0.85, 0.96, 0.98, 1)
        _WallDistance ("Centre to Wall (m)", Float) = 24.5
        _FoamWidth ("Foam Width (m)", Float) = 1.4
        _WaveScale ("Wave Scale", Float) = 0.55
        _WaveSpeed ("Wave Speed", Float) = 0.7
        _WaveStrength ("Wave Strength", Range(0, 1)) = 0.32
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CrestColor, _DeepColor, _FoamColor;
                float _WallDistance, _FoamWidth, _WaveScale, _WaveSpeed, _WaveStrength;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            float hash (float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise (float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * f * (f * (f * 6 - 15) + 10);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y);
            }
            float waves (float2 p, float t)
            {
                float h = noise(p + float2(t, t * 0.4)) * 0.55;
                p = mul(float2x2(0.8, -0.6, 0.6, 0.8), p) * 2.1;
                h += noise(p - float2(t * 0.9, t * 0.3)) * 0.3;
                p = mul(float2x2(0.8, -0.6, 0.6, 0.8), p) * 2.3;
                return h + noise(p + float2(-t * 0.6, t * 1.3)) * 0.15;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y * _WaveSpeed;
                float3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float dist = distance(_WorldSpaceCameraPos, i.positionWS);

                // ripples from the slope of the wave height, calmer far away
                float2 p = i.positionWS.xz * _WaveScale;
                float h = waves(p, t);
                float2 slope = float2(waves(p + float2(0.05, 0), t) - h, waves(p + float2(0, 0.05), t) - h) / 0.05;
                float top = saturate(i.normalWS.y);
                slope *= _WaveStrength * top / (1 + dist * 0.03);
                float3 n = normalize(float3(-slope.x, 1, -slope.y));
                n = normalize(lerp(i.normalWS, n, top));

                half4 c = lerp(_DeepColor, _CrestColor, smoothstep(0.25, 0.8, h));

                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float shade = lerp(0.55, 1, sun.shadowAttenuation);
                c.rgb *= shade;

                float fresnel = 0.03 + 0.6 * pow(1 - saturate(dot(n, view)), 4);
                float3 sky = GlossyEnvironmentReflection(reflect(-view, n), 0.15, 1);
                c.rgb = lerp(c.rgb, sky, fresnel);
                float glint = pow(saturate(dot(n, normalize(sun.direction + view))), 220);
                c.rgb += sun.color * glint * sun.shadowAttenuation * 1.2;

                // foam along the four walls, broken up by the waves
                float2 toWall = _WallDistance - abs(i.positionWS.xz);
                float edge = 1 - saturate(min(toWall.x, toWall.y) / _FoamWidth);
                float foam = smoothstep(0.45, 0.75, edge * 0.75 + waves(p * 3.5, t * 1.4) * 0.55) * edge * top;
                c.rgb = lerp(c.rgb, _FoamColor.rgb * shade, saturate(foam * 1.3));
                c.a = saturate(max(max(c.a, fresnel), foam));
                return c;
            }
            ENDHLSL
        }
    }
}
