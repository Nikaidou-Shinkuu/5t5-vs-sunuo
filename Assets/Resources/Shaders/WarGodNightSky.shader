Shader "WarGod/NightSky"
{
    Properties
    {
        _ZenithColor ("Zenith Color", Color) = (0.02, 0.035, 0.095, 1)
        _HorizonColor ("Horizon Color", Color) = (0.09, 0.08, 0.16, 1)
        _GroundColor ("Ground Color", Color) = (0.02, 0.02, 0.04, 1)
        _MoonDir ("Moon Direction", Vector) = (0.14, 0.42, -0.89, 0)
        _MoonHaloColor ("Moon Halo Color", Color) = (0.78, 0.86, 1.0, 1)
        _StarIntensity ("Star Intensity", Range(0, 2)) = 1.15
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _ZenithColor;
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            float4 _MoonDir;
            fixed4 _MoonHaloColor;
            float _StarIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            float hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float s = 0.0;
                float a = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    s += a * vnoise(p);
                    p = p * 2.03 + float2(3.1, 7.4);
                    a *= 0.5;
                }
                return s;
            }

            float starLayer(float3 dir, float scale, float threshold)
            {
                float3 cell = floor(dir * scale);
                float h = hash31(cell);
                if (h < threshold) return 0.0;
                float3 local = frac(dir * scale) - 0.5;
                float3 jitter = float3(
                    hash31(cell + 17.1) - 0.5,
                    hash31(cell + 31.7) - 0.5,
                    hash31(cell + 53.3) - 0.5
                ) * 0.55;
                float d = length(local - jitter);
                float tw = 0.72 + 0.28 * sin(_Time.y * (1.8 + h * 3.5) + h * 62.83);
                float spark = smoothstep(0.16, 0.02, d) * tw;
                return spark * (0.55 + 0.45 * frac(h * 19.3));
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float h = d.y;

                // Vertical night gradient
                float upT = pow(saturate(h), 0.58);
                float3 col = lerp(_HorizonColor.rgb, _ZenithColor.rgb, upT);
                if (h < 0.0)
                {
                    float dnT = saturate(-h * 3.2);
                    col = lerp(_HorizonColor.rgb, _GroundColor.rgb, dnT);
                }

                // Subtle moon atmospheric scatter & tight corona
                float3 mDir = normalize(_MoonDir.xyz);
                float mDot = max(0.0, dot(d, mDir));
                float wideGlow = pow(mDot, 12.0) * 0.28;
                float tightHalo = pow(mDot, 96.0) * 0.72;
                col += _MoonHaloColor.rgb * (wideGlow + tightHalo) * smoothstep(-0.15, 0.08, h);

                // Multi-layer twinkling stars above horizon
                float starFade = smoothstep(0.02, 0.24, h) * _StarIntensity;
                if (starFade > 0.001)
                {
                    float s1 = starLayer(d, 72.0, 0.968);
                    float s2 = starLayer(d + float3(0.37, 0.19, 0.53), 125.0, 0.978) * 0.75;
                    float s3 = starLayer(d + float3(0.71, 0.43, 0.11), 36.0, 0.992) * 1.35;
                    float tintSel = hash31(floor(d * 72.0) + 9.2);
                    float3 starTint = lerp(float3(0.78, 0.88, 1.0), float3(1.0, 0.92, 0.76), tintSel);
                    // Suppress stars right behind the bright Moon glow
                    float moonMask = 1.0 - smoothstep(0.95, 0.992, mDot);
                    col += starTint * (s1 + s2 + s3) * starFade * moonMask;
                }

                // Soft moonlit wispy night clouds
                if (h > 0.01)
                {
                    float2 cuv = d.xz / max(0.18, h) * 0.42 + float2(_Time.y * 0.008, -_Time.y * 0.004);
                    float c = fbm(cuv);
                    float cloudMask = smoothstep(0.48, 0.82, c) * smoothstep(0.01, 0.22, h) * smoothstep(0.98, 0.45, h);
                    float3 cloudLit = lerp(_HorizonColor.rgb * 1.35, _MoonHaloColor.rgb * 0.62, pow(mDot, 4.0) * 0.85 + 0.15);
                    col = lerp(col, cloudLit, cloudMask * 0.34);
                }

                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
