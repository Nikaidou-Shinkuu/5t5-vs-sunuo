Shader "WarGod/ShockRing"
{
    Properties
    {
        _Color ("Outer Color", Color) = (1, 0.5, 0.15, 1)
        _InnerColor ("Inner Color", Color) = (1, 0.96, 0.85, 1)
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
            fixed4 _InnerColor;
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
                float d = length(p) * 2.0;
                if (d > 1.0) discard;
                float ang = atan2(p.y, p.x);
                float wave = 0.5 + 0.5 * sin(ang * 12.0 + _Time.y * 8.0);
                float ring = smoothstep(0.98, 0.86, d) * smoothstep(0.58 + _Progress * 0.2, 0.88, d);
                float inner = smoothstep(0.95, 0.90, d) * smoothstep(0.84, 0.90, d);
                float fade = 1.0 - _Progress;
                float3 col = lerp(_Color.rgb * (0.9 + wave * 0.35), _InnerColor.rgb, inner);
                float alpha = clamp((ring * 0.78 + inner * 1.1) * fade, 0.0, 1.0);
                if (alpha < 0.01) discard;
                return fixed4(col * 1.4, alpha);
            }
            ENDCG
        }
    }
}
