Shader "WarGod/GpuFlame"
{
    Properties
    {
        _OuterColor ("Outer Color", Color) = (1, 0.3, 0.08, 1)
        _InnerColor ("Inner Color", Color) = (1, 0.92, 0.55, 1)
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

            fixed4 _OuterColor;
            fixed4 _InnerColor;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float vnoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }

            v2f vert(appdata v)
            {
                v2f o;
                float t = _Time.y;
                float3 pos = v.vertex.xyz;
                float sway = v.uv.y * v.uv.y;
                pos.x += sin(t * 8.5 + pos.y * 2.4) * 0.14 * sway;
                pos.z += cos(t * 7.2 + pos.y * 2.1) * 0.14 * sway;
                pos.y += sin(t * 11.0 + pos.x * 3.0) * 0.08 * sway;
                o.pos = UnityObjectToClipPos(float4(pos, 1.0));
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y;
                float n = vnoise(float2(i.uv.x * 5.0, i.uv.y * 3.5 - t * 3.6)) * 0.65
                        + vnoise(float2(i.uv.x * 11.0, i.uv.y * 7.0 - t * 5.1)) * 0.35;
                float shape = (1.0 - i.uv.y * 0.82) * (0.65 + 0.65 * n);
                float alpha = clamp(smoothstep(0.18, 0.62, shape) * smoothstep(1.0, 0.72, i.uv.y), 0.0, 0.95);
                float3 col = lerp(_OuterColor.rgb, _InnerColor.rgb, smoothstep(0.35, 0.92, shape));
                return fixed4(col * 1.38, alpha);
            }
            ENDCG
        }
    }
}
