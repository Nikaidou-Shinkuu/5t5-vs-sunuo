Shader "WarGod/SteamDome"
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
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 nView : TEXCOORD1;
                float3 vDir : TEXCOORD2;
                float camDist : TEXCOORD3;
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
                float3 mv = UnityObjectToViewPos(v.vertex);
                o.camDist = -mv.z;
                o.nView = normalize(COMPUTE_VIEW_NORMAL);
                o.vDir = normalize(-mv);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y;
                float fres = pow(1.0 - max(0.0, dot(normalize(i.nView), normalize(i.vDir))), 2.2);
                float n = vnoise(i.uv * 10.0 + float2(t * 1.4, -t * 2.2)) * 0.65 + vnoise(i.uv * 20.0 - float2(t * 1.8, t * 2.6)) * 0.35;
                float nearFade = smoothstep(1.3, 4.4, i.camDist);
                float3 col = lerp(float3(0.45, 0.85, 1.0), float3(1.0, 0.72, 0.35), smoothstep(0.3, 0.7, n));
                col = lerp(col, float3(1.0, 0.98, 0.94), fres);
                float alpha = clamp((fres * 0.95 + n * 0.25) * _Fade * nearFade, 0.0, 0.88);
                return fixed4(col * 1.22, alpha);
            }
            ENDCG
        }
    }
}
