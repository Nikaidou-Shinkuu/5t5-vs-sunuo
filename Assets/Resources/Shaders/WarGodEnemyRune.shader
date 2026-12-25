Shader "WarGod/EnemyRune"
{
    Properties
    {
        _Color ("Primary Color", Color) = (1, 0.18, 0.24, 1)
        _CoreColor ("Core Color", Color) = (1, 0.85, 0.55, 1)
        _Progress ("Charge Progress", Range(0, 1)) = 0.0
        _Alpha ("Opacity", Range(0, 1)) = 1.0
        _Style ("Style 0=Blood 1=Frost 2=Holy 3=Toxic", Float) = 0.0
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
            float _Alpha;
            float _Style;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float segLine(float2 p, float angle, float halfWidth)
            {
                float c = cos(angle), s = sin(angle);
                float2 q = float2(p.x * c - p.y * s, p.x * s + p.y * c);
                return smoothstep(halfWidth, halfWidth * 0.25, abs(q.y));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv - 0.5;
                float d = length(p) * 2.0;
                if (d > 1.0) discard;

                float ang = atan2(p.y, p.x + 1e-5);
                float t = _Time.y;
                float prog = clamp(_Progress, 0.0, 1.0);

                // Pulsing crisp outer ring + dual counter-rotating rune tick bands
                float outerRim = smoothstep(0.99, 0.94, d) * smoothstep(0.86, 0.93, d);
                float ticksA = smoothstep(0.90, 0.86, d) * smoothstep(0.76, 0.81, d)
                    * smoothstep(0.15, 0.72, sin(ang * 16.0 + t * 4.5));
                float ticksB = smoothstep(0.72, 0.68, d) * smoothstep(0.60, 0.64, d)
                    * smoothstep(0.25, 0.78, sin(ang * 8.0 - t * 3.2));
                float innerRing = smoothstep(0.60, 0.57, d) * smoothstep(0.52, 0.55, d);

                float sigil = 0.0;
                if (_Style < 0.5)
                {
                    // Blood / Melee / Boss: occult 6-pointed hexagram
                    float aRot = t * 0.65;
                    float triA = segLine(p, aRot, 0.018);
                    float triB = segLine(p, aRot + 1.0471975, 0.018);
                    float triC = segLine(p, aRot + 2.0943951, 0.018);
                    float hexMask = smoothstep(0.78, 0.68, d) * smoothstep(0.18, 0.28, d);
                    float starRing = smoothstep(0.05, 0.01, abs(d - (0.48 + 0.09 * cos(ang * 6.0 + aRot * 3.0))));
                    sigil = clamp((max(max(triA, triB), triC) * 0.55 + starRing * 0.95) * hexMask, 0.0, 1.0);
                }
                else if (_Style < 1.5)
                {
                    // Frost: 6-spoke crystalline snowflake & sharp hexagon edge
                    float aRot = t * 0.35;
                    float spoke = pow(max(0.0, abs(cos((ang + aRot) * 3.0))), 10.0) * smoothstep(0.90, 0.22, d);
                    float hexDist = d / max(0.5, cos(frac((ang + aRot + 0.5236) / 1.0472) * 1.0472 - 0.5236));
                    float hexRim = smoothstep(0.05, 0.01, abs(hexDist - 0.72));
                    float branch = smoothstep(0.06, 0.01, abs(d - 0.52)) * smoothstep(0.3, 0.85, cos((ang + aRot) * 6.0));
                    sigil = clamp(spoke * 0.9 + hexRim * 0.85 + branch * 0.7, 0.0, 1.0);
                }
                else if (_Style < 2.5)
                {
                    // Holy / Arcane: 8-ray radiant sunburst
                    float aRot = t * 0.9;
                    float rays = pow(max(0.0, abs(cos((ang - aRot) * 4.0))), 8.0) * smoothstep(0.94, 0.12, d);
                    float halo = smoothstep(0.05, 0.01, abs(d - 0.42)) + smoothstep(0.04, 0.01, abs(d - 0.68)) * 0.7;
                    sigil = clamp(rays * 0.85 + halo, 0.0, 1.0);
                }
                else
                {
                    // Toxic / Plague: pulsing organic acid rings & bubbling spots
                    float w1 = sin(ang * 5.0 + t * 3.0) * 0.05;
                    float acidRing = smoothstep(0.06, 0.01, abs(d - (0.62 + w1)));
                    float bubbleA = smoothstep(0.20, 0.06, length(p - float2(cos(t * 1.1) * 0.22, sin(t * 1.1) * 0.22)));
                    float bubbleB = smoothstep(0.16, 0.05, length(p - float2(cos(t * 1.4 + 2.4) * 0.18, sin(t * 1.4 + 2.4) * 0.18)));
                    float bubbleC = smoothstep(0.14, 0.04, length(p - float2(cos(t * 0.9 + 4.3) * 0.26, sin(t * 0.9 + 4.3) * 0.26)));
                    sigil = clamp(acidRing * 0.8 + (bubbleA + bubbleB + bubbleC) * 0.65, 0.0, 1.0);
                }

                // Expanding charge fill & sharp timing wavefront
                float fill = smoothstep(prog + 0.02, prog - 0.04, d) * (0.14 + 0.36 * prog);
                float waveFront = smoothstep(0.07, 0.008, abs(d - prog)) * step(0.02, prog);
                float pulse = 0.85 + 0.15 * sin(t * (6.0 + prog * 14.0));

                float structure = (outerRim * 1.15 + ticksA * 0.75 + ticksB * 0.65 + innerRing * 0.7 + sigil * 0.9) * pulse;
                float hotMask = clamp(waveFront * 1.2 + outerRim * 0.45 + sigil * 0.35, 0.0, 1.0);
                float3 col = lerp(_Color.rgb, _CoreColor.rgb, hotMask * (0.38 + 0.48 * prog));
                float alpha = clamp((structure + fill + waveFront * 1.1) * _Alpha, 0.0, 1.0);
                if (alpha < 0.01) discard;
                return fixed4(col * (1.25 + 0.55 * prog), alpha);
            }
            ENDCG
        }
    }
}
