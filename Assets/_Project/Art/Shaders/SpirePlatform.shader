// Carved stone slab: keeps the platform's own colour, adds worn stone, a bright rim and darker sides.
// Distances are in metres on every platform, whatever its scale. _Cracks marks the ledges that fall.
Shader "Echoes/Spire Platform"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.8, 0.8, 0.8, 1)
        _RimWidth ("Rim Width (m)", Range(0, 0.4)) = 0.1
        _RimGlow ("Rim Glow", Range(0, 2)) = 0.55
        _Stone ("Stone Detail", Range(0, 1)) = 0.6
        _Cracks ("Cracks", Range(0, 1)) = 0
        _Smoothness ("Smoothness", Range(0, 1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "RenderType" = "Opaque" "DisableBatching" = "True" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _RimWidth, _RimGlow, _Stone, _Cracks, _Smoothness;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 metres : TEXCOORD2; float3 halfSize : TEXCOORD3; float3 normalOS : TEXCOORD4; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                float3 size = float3(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m01_m11_m21), length(UNITY_MATRIX_M._m02_m12_m22));
                o.metres = v.positionOS.xyz * size;
                o.halfSize = size * 0.5;
                o.normalOS = v.normalOS;
                return o;
            }

            float2 hash2 (float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(float2(p.x * p.y, p.x + p.y * 7.13)); }
            float noise (float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash2(i).x, hash2(i + float2(1, 0)).x, f.x), lerp(hash2(i + float2(0, 1)).x, hash2(i + 1).x, f.x), f.y);
            }
            float crack (float2 p) // thin lines between random cells
            {
                p += (noise(p * 3) - 0.5) * 0.35;
                float2 c = floor(p), f = frac(p); float a = 8, b = 8;
                for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
                {
                    float2 g = float2(x, y); float d = length(g + hash2(c + g) - f);
                    if (d < a) { b = a; a = d; } else b = min(b, d);
                }
                return 1 - smoothstep(0.02, 0.09, b - a);
            }

            half4 frag (Varyings i) : SV_Target
            {
                float3 an = abs(i.normalOS);
                float2 uv = an.y > 0.5 ? i.metres.xz : (an.x > 0.5 ? i.metres.zy : i.metres.xy);
                float3 gap = i.halfSize - abs(i.metres);
                float2 e = an.y > 0.5 ? gap.xz : (an.x > 0.5 ? gap.zy : gap.xy);
                float top = step(0.5, i.normalOS.y);

                float n = noise(uv * 2.2) * 0.5 + noise(uv * 6.1) * 0.3 + noise(uv * 17) * 0.2;
                float3 col = _BaseColor.rgb * lerp(1, 0.62 + 0.72 * n, _Stone);

                // slab joints about every metre and a half, only on top
                float2 cells = max(1, round(i.halfSize.xz * 2 / 1.5));
                float2 q = frac((i.metres.xz / (i.halfSize.xz * 2) + 0.5) * cells);
                float2 toJoint = min(q, 1 - q) * i.halfSize.xz * 2 / cells;
                float joint = (1 - smoothstep(0.015, 0.045, min(toJoint.x, toJoint.y))) * top;
                col *= 1 - 0.45 * joint * _Stone;

                float cr = crack(uv * 1.1) * _Cracks;
                col = lerp(col, float3(0.06, 0.045, 0.04), cr * 0.9);
                col *= lerp(0.62, 1, top);

                float edge = min(e.x, e.y);
                float rim = (1 - smoothstep(_RimWidth * 0.75, _RimWidth, top > 0.5 ? edge : e.y + 0.02)) * step(-0.5, i.normalOS.y);
                rim *= top > 0.5 ? 1 : step(0, i.metres.y);
                float groove = top * smoothstep(_RimWidth, _RimWidth + 0.01, edge) * (1 - smoothstep(_RimWidth + 0.02, _RimWidth + 0.06, edge));
                col *= 1 - 0.5 * groove;
                float3 rimCol = lerp(_BaseColor.rgb, 1, 0.3);
                col = lerp(col, rimCol, rim * 0.8 * (1 - cr));

                InputData inp = (InputData)0;
                inp.positionWS = i.positionWS; inp.positionCS = i.positionCS;
                inp.normalWS = normalize(i.normalWS);
                inp.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                inp.shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                inp.bakedGI = SampleSH(inp.normalWS);
                inp.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                inp.shadowMask = 1;
                SurfaceData s = (SurfaceData)0;
                s.albedo = saturate(col); s.alpha = 1; s.occlusion = 1; s.normalTS = half3(0, 0, 1);
                s.smoothness = _Smoothness * (0.6 + 0.8 * n);
                s.emission = rimCol * rim * _RimGlow * (1 - cr);
                return UniversalFragmentPBR(inp, s);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
