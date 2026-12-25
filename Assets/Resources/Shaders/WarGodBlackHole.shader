Shader "WarGod/BlackHole"
{
    Properties
    {
        _Alpha ("Alpha", Range(0,1)) = 1.0
        _SpinSpeed ("Spin Speed", Float) = 1.8
        _RingColor ("Ring Color", Color) = (0.83, 0.95, 1.0, 1.0)
        _OuterColor ("Outer Color", Color) = (0.35, 0.47, 1.0, 1.0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+50" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Alpha;
            float _SpinSpeed;
            float4 _RingColor;
            float4 _OuterColor;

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

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = (i.uv - 0.5) * 2.0;
                float r = length(p);
                float a = atan2(p.y, p.x);
                float t = _Time.y * _SpinSpeed;

                // Pure pitch-black opaque center singularity (r < 0.23)
                float holeMask = smoothstep(0.245, 0.215, r);

                // Razor-sharp blazing white-blue photon ring (r ~ 0.23..0.29)
                float photonRing = exp(-pow((r - 0.255) * 34.0, 2.0)) * 2.4;

                // Turbulent relativistic accretion halo spiraling into the event horizon
                float swirl1 = 0.5 + 0.5 * sin(a * 6.0 - t * 2.4 + 4.5 / (r + 0.12));
                float swirl2 = 0.5 + 0.5 * cos(a * 11.0 + t * 1.9 - 7.0 / (r + 0.16));
                float haloFalloff = exp(-max(0.0, r - 0.24) * 5.2) * smoothstep(1.0, 0.65, r);
                float disk = (0.45 + 0.55 * (swirl1 * 0.65 + swirl2 * 0.35)) * haloFalloff;

                // Subtle asymmetric Doppler brightening like Gargantua / Unlimited Void eye
                float doppler = 0.78 + 0.32 * sin(a + 0.6);

                float3 col = float3(0.0, 0.0, 0.0);
                float3 glow = _OuterColor.rgb * disk * 1.45 * doppler + _RingColor.rgb * (photonRing + pow(haloFalloff, 2.5) * 0.55);

                col = lerp(glow, float3(0.0, 0.0, 0.0), holeMask);
                float alpha = saturate(max(holeMask, saturate(photonRing * 0.9 + haloFalloff * 0.92))) * _Alpha;
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
}
