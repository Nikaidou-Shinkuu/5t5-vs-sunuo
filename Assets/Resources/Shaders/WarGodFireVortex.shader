Shader "WarGod/FireVortex"
{
    Properties
    {
        _Fade ("Fade", Range(0, 1)) = 1.0
        _TimeOffset ("Time Offset", Float) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Fade;
            float _TimeOffset;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float camDist : TEXCOORD1;
            };

            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453123);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float s = 0.0;
                float a = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    s += a * vnoise(p);
                    p = p * 2.04 + float2(1.7, 9.2);
                    a *= 0.5;
                }
                return s;
            }

            v2f vert(appdata v)
            {
                v2f o;
                float t = _Time.y + _TimeOffset;
                float3 pos = v.vertex.xyz;
                float twist = t * 3.6 + v.uv.y * 5.2;
                float swell = 1.0 + sin(twist) * 0.12 * v.uv.y;
                pos.x *= swell;
                pos.z *= swell;
                pos.x += sin(t * 6.0 + v.uv.y * 8.0) * 0.08 * v.uv.y;
                float3 mv = UnityObjectToViewPos(pos);
                o.camDist = -mv.z;
                o.pos = UnityObjectToClipPos(float4(pos, 1.0));
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y + _TimeOffset;
                float n1 = fbm(float2(i.uv.x * 6.0 + t * 1.4, i.uv.y * 3.2 - t * 3.2));
                float n2 = fbm(float2(i.uv.x * 10.0 - t * 2.1, i.uv.y * 5.5 - t * 4.5));
                float flame = clamp((n1 * 0.65 + n2 * 0.55) * (1.15 - i.uv.y * 0.85), 0.0, 1.15);
                float mask = smoothstep(0.16, 0.72, flame) * smoothstep(0.0, 0.12, i.uv.y) * smoothstep(1.0, 0.62, i.uv.y);
                float nearFade = smoothstep(1.3, 4.4, i.camDist);
                float3 col = lerp(float3(0.85, 0.08, 0.02), float3(1.0, 0.42, 0.06), smoothstep(0.2, 0.6, flame));
                col = lerp(col, float3(1.0, 0.90, 0.48), smoothstep(0.68, 1.05, flame));
                float alpha = mask * _Fade * nearFade;
                return fixed4(col * 1.18 * alpha, alpha);
            }
            ENDCG
        }
    }
}
