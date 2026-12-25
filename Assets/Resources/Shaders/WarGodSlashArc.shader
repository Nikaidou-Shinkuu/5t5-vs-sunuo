Shader "WarGod/SlashArc"
{
    Properties
    {
        _Color ("Edge Color", Color) = (1, 0.82, 0.35, 1)
        _CoreColor ("Core Color", Color) = (1, 0.98, 0.9, 1)
        _Progress ("Progress", Range(0, 1)) = 0.0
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

            fixed4 _Color;
            fixed4 _CoreColor;
            float _Progress;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv - 0.5;
                float r = length(p) * 2.0;
                float ang = atan2(p.y, p.x);
                float arcSpan = 2.15;
                float angMask = smoothstep(arcSpan * 0.5, arcSpan * 0.12, abs(ang));
                float thick = lerp(0.32, 0.08, _Progress);
                float edge = smoothstep(0.95, 0.95 - thick * 0.35, r) * smoothstep(0.95 - thick, 0.95 - thick * 0.45, r);
                float core = smoothstep(0.94, 0.88, r) * smoothstep(0.80, 0.89, r);
                float fade = (1.0 - _Progress) * (1.0 - _Progress * 0.4);
                float3 col = lerp(_Color.rgb, _CoreColor.rgb, core * 0.85) * 1.45;
                float alpha = clamp((edge * 0.85 + core) * angMask * fade, 0.0, 1.0);
                if (alpha < 0.01) discard;
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
}
