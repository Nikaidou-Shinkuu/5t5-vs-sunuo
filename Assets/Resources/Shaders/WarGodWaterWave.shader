Shader "WarGod/WaterWave"
{
    Properties
    {
        _Fade ("Fade", Range(0, 1)) = 1.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Fade;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float crest : TEXCOORD1;
                float camDist : TEXCOORD2;
            };

            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }
            float fbm(float2 p)
            {
                float s = 0.0, a = 0.5;
                for (int i = 0; i < 4; i++) { s += a * vnoise(p); p *= 2.03; a *= 0.5; }
                return s;
            }

            v2f vert(appdata v)
            {
                v2f o;
                float t = _Time.y;
                float3 pos = v.vertex.xyz;
                float surge = sin(v.uv.x * 11.0 - t * 9.5) * 0.24 + cos(v.uv.y * 7.0 + t * 7.0) * 0.16;
                pos.y += surge * smoothstep(0.0, 0.8, v.uv.y);
                pos.z += sin(v.uv.x * 6.0 + t * 11.0) * 0.22;
                o.crest = clamp(v.uv.y + surge * 0.6, 0.0, 1.0);
                float3 mv = UnityObjectToViewPos(pos);
                o.camDist = -mv.z;
                o.pos = UnityObjectToClipPos(float4(pos, 1.0));
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y;
                float flow = fbm(float2(i.uv.x * 7.0, i.uv.y * 5.0 - t * 3.8));
                float3 mudGold = float3(0.82, 0.58, 0.20);
                float3 aqua = float3(0.16, 0.72, 0.96);
                float3 foam = float3(0.92, 0.96, 1.0);
                float3 col = lerp(mudGold, aqua, smoothstep(0.15, 0.65, flow));
                col = lerp(col, foam, smoothstep(0.62, 0.95, i.crest * 0.78 + flow * 0.45));
                float nearFade = smoothstep(1.3, 4.4, i.camDist);
                float alpha = smoothstep(0.0, 0.15, i.uv.y) * smoothstep(1.0, 0.82, i.uv.y) * 0.82 * _Fade * nearFade;
                return fixed4(col * 1.08, alpha);
            }
            ENDCG
        }
    }
}
