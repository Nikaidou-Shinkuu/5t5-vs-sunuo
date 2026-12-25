Shader "WarGod/Dissolve"
{
    Properties
    {
        _Color ("Base Color", Color) = (0.45, 0.25, 0.28, 1)
        _EdgeColor ("Ember Edge Color", Color) = (1, 0.26, 0.12, 1)
        _Dissolve ("Dissolve", Range(0, 1)) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            fixed4 _EdgeColor;
            float _Dissolve;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            float hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float vnoise3(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float n000 = hash31(i + float3(0, 0, 0));
                float n100 = hash31(i + float3(1, 0, 0));
                float n010 = hash31(i + float3(0, 1, 0));
                float n110 = hash31(i + float3(1, 1, 0));
                float n001 = hash31(i + float3(0, 0, 1));
                float n101 = hash31(i + float3(1, 0, 1));
                float n011 = hash31(i + float3(0, 1, 1));
                float n111 = hash31(i + float3(1, 1, 1));
                float nx00 = lerp(n000, n100, f.x);
                float nx10 = lerp(n010, n110, f.x);
                float nx01 = lerp(n001, n101, f.x);
                float nx11 = lerp(n011, n111, f.x);
                return lerp(lerp(nx00, nx10, f.y), lerp(nx01, nx11, f.y), f.z);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float n = vnoise3(i.worldPos * 3.4) * 0.72 + vnoise3(float3(i.uv * 6.0, i.worldPos.y * 2.0)) * 0.28;
                float cut = clamp(_Dissolve, 0.0, 1.0);
                clip(n - cut);

                float edge = 1.0 - smoothstep(cut, cut + 0.12, n);
                float3 nrm = normalize(i.worldNormal);
                float ndl = saturate(dot(nrm, normalize(float3(0.35, 0.85, -0.45)))) * 0.65 + 0.35;
                float3 baseCol = _Color.rgb * ndl * (1.0 - cut * 0.45);
                float3 col = lerp(baseCol, _EdgeColor.rgb * 2.1, edge * step(0.01, cut));
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
}
