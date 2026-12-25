Shader "WarGod/UnlimitedVoid"
{
    Properties
    {
        _Alpha ("Alpha", Range(0,1)) = 1.0
        _Intensity ("Intensity", Float) = 1.4
        _CoreColor ("Core Color", Color) = (0.01, 0.01, 0.04, 1.0)
        _StreamColor ("Stream Color", Color) = (0.72, 0.91, 1.0, 1.0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent-20" "RenderType"="Transparent" }
        Cull Front
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Alpha;
            float _Intensity;
            float4 _CoreColor;
            float4 _StreamColor;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 localDir : TEXCOORD0;
            };

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.localDir = normalize(v.vertex.xyz);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.localDir);
                float lon = atan2(d.x, d.z) * 0.1591549 + 0.5;
                float lat = acos(clamp(d.y, -1.0, 1.0)) * 0.3183099;

                float t = _Time.y;

                // Infinite white/cyan information streams pouring vertically across the void dome
                float streak1 = pow(abs(sin(lon * 92.0 + sin(lat * 18.0 - t * 2.2) * 1.3)), 18.0);
                float streak2 = pow(abs(sin(lon * 54.0 - lat * 12.0 + t * 3.1)), 22.0);
                float pulse = 0.55 + 0.45 * sin(lat * 10.0 - t * 4.5 + lon * 8.0);

                // Subtle deep indigo cosmic nebula waves
                float neb = 0.5 + 0.5 * sin(d.x * 5.0 + t * 0.6) * cos(d.z * 6.0 - t * 0.5) * sin(d.y * 4.0 + t * 0.4);
                float3 col = _CoreColor.rgb + float3(0.05, 0.06, 0.18) * pow(neb, 2.0);

                // Twinkling distant stars
                float2 starGrid = float2(floor(lon * 160.0), floor(lat * 90.0));
                float rnd = hash21(starGrid);
                float twinkle = step(0.986, rnd) * (0.4 + 0.6 * sin(t * (2.5 + rnd * 6.0) + rnd * 40.0));

                float stream = (streak1 * 0.72 + streak2 * 0.55) * pulse * (0.3 + 0.7 * sin(lat * 3.14159));
                col += _StreamColor.rgb * (stream * 1.35 + twinkle * 1.6) * _Intensity;

                // Subtle bright horizon ring where information rushes outward
                float hor = exp(-pow((lat - 0.52) * 9.0, 2.0)) * 0.32;
                col += float3(0.45, 0.68, 1.0) * hor * _Intensity;

                return fixed4(col, saturate(_Alpha));
            }
            ENDCG
        }
    }
}
