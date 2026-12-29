Shader "WarGod/AnimeToon"
{
    Properties
    {
        _Color ("Main Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Float) = 0.0
        _ShadowColor ("Anime Shadow Tint", Color) = (0.60, 0.56, 0.72, 1)
        _ShadowThreshold ("Shadow Threshold", Range(-0.5, 0.8)) = 0.24
        _ShadowFeather ("Shadow Feather", Range(0.001, 0.35)) = 0.028
        _SpecColorToon ("Specular Band Color", Color) = (1,1,1,0)
        _SpecSize ("Specular Band Size", Range(0.001, 0.5)) = 0.055
        _RimColor ("Rim Light Color", Color) = (0.82, 0.90, 1.0, 0.30)
        _RimPower ("Rim Sharpness", Range(1.0, 10.0)) = 4.2
        _VertexAO ("Vertex Color AO Strength", Range(0, 1)) = 0.85
        _FaceMode ("Face Normal Softening", Range(0, 1)) = 0.0
        _EmissionColor ("Emission Color", Color) = (0,0,0,0)
        _OutlineColor ("Ink Outline Color", Color) = (0.05, 0.04, 0.08, 1)
        _OutlineWidth ("Ink Outline Width (px)", Range(0.0, 5.0)) = 1.9
        _Cull ("Cull Mode", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "FORWARD_BASE"
            Tags { "LightMode"="ForwardBase" }
            Cull [_Cull]
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _BumpMap;
            float4 _BumpMap_ST;
            float _BumpScale;

            fixed4 _Color;
            fixed4 _ShadowColor;
            float _ShadowThreshold;
            float _ShadowFeather;
            fixed4 _SpecColorToon;
            float _SpecSize;
            fixed4 _RimColor;
            float _RimPower;
            float _VertexAO;
            float _FaceMode;
            fixed4 _EmissionColor;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 bumpUv : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                float3 worldNormal : TEXCOORD3;
                float3 worldTangent : TEXCOORD4;
                float3 worldBinormal : TEXCOORD5;
                fixed4 vcol : COLOR;
                SHADOW_COORDS(6)
                UNITY_FOG_COORDS(7)
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.bumpUv = TRANSFORM_TEX(v.uv, _BumpMap);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldTangent = UnityObjectToWorldDir(v.tangent.xyz);
                float signT = v.tangent.w * unity_WorldTransformParams.w;
                o.worldBinormal = cross(o.worldNormal, o.worldTangent) * signT;
                o.vcol = v.color;
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 texCol = tex2D(_MainTex, i.uv) * _Color;

                float3 N = normalize(i.worldNormal);
                if (_BumpScale > 0.001)
                {
                    float3 tn = UnpackNormal(tex2D(_BumpMap, i.bumpUv));
                    tn.xy *= _BumpScale;
                    tn.z = sqrt(saturate(1.0 - dot(tn.xy, tn.xy)));
                    float3 T = normalize(i.worldTangent);
                    float3 B = normalize(i.worldBinormal);
                    N = normalize(T * tn.x + B * tn.y + N * tn.z);
                }

                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                float3 V = normalize(_WorldSpaceCameraPos.xyz - i.worldPos);
                float3 H = normalize(L + V);

                float ao = lerp(1.0, i.vcol.r, _VertexAO);
                float ndotl = dot(N, L);
                // Soften facial normal gradient so curved anime face patches stay crisp without harsh cheek bands
                ndotl = lerp(ndotl, ndotl * 0.35 + 0.48, _FaceMode);

                float atten = SHADOW_ATTENUATION(i);
                float shadowAtten = lerp(1.0, atten, 0.72 - _FaceMode * 0.55);
                float litMetric = ndotl * shadowAtten - (1.0 - ao) * 0.92;

                float stepMain = smoothstep(_ShadowThreshold - _ShadowFeather, _ShadowThreshold + _ShadowFeather, litMetric);
                float stepDeep = smoothstep(_ShadowThreshold - 0.38, _ShadowThreshold - 0.24, litMetric);

                half3 deepTint = _ShadowColor.rgb * 0.72;
                half3 toneMult = lerp(deepTint, lerp(_ShadowColor.rgb, half3(1.0, 1.0, 1.0), stepMain), stepDeep);
                // Keep direct AO darkening crisp in sculpted folds & pleats even on lit side
                toneMult *= lerp(1.0, lerp(0.68, 1.0, ao), _VertexAO);

                // Strictly clamp base diffuse lighting below HDR Bloom threshold (<= 0.90) so skin & white cloth never wash out!
                half3 ambient = ShadeSH9(half4(N, 1.0));
                half3 rawLight = ambient * 0.36 + _LightColor0.rgb * 0.64;
                half3 lightCol = clamp(rawLight, half3(0.42, 0.42, 0.48), half3(0.90, 0.90, 0.92));

                half3 col = texCol.rgb * toneMult * lightCol;

                // Crisp anime hair / metal specular highlight band (kept below bloom blow-out)
                if (_SpecColorToon.a > 0.001 && _FaceMode < 0.5)
                {
                    float ndoth = saturate(dot(N, H));
                    float specMask = smoothstep(1.0 - _SpecSize, 1.0 - _SpecSize * 0.60, ndoth) * stepMain * ao;
                    col += _SpecColorToon.rgb * (_SpecColorToon.a * specMask * 0.55);
                }

                // Graphic backlight anime rim separating dark uniforms cleanly from night ruins
                if (_RimColor.a > 0.001 && _FaceMode < 0.5)
                {
                    float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower * 0.45);
                    float rimMask = smoothstep(0.64, 0.78, fresnel) * lerp(0.35, 1.0, stepMain);
                    col += _RimColor.rgb * (_RimColor.a * rimMask * 0.52);
                }

                col = min(col, half3(0.94, 0.94, 0.96));
                col += _EmissionColor.rgb;
                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }

        Pass
        {
            Name "FORWARD_ADD"
            Tags { "LightMode"="ForwardAdd" }
            Blend One One
            ZWrite Off
            Cull [_Cull]

            CGPROGRAM
            #pragma vertex vertAdd
            #pragma fragment fragAdd
            #pragma multi_compile_fwdadd
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _VertexAO;
            float _FaceMode;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 worldNormal : TEXCOORD2;
                fixed4 vcol : COLOR;
                UNITY_FOG_COORDS(3)
            };

            v2f vertAdd(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.vcol = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 fragAdd(v2f i) : SV_Target
            {
                // Ignore secondary directional fill lights (_WorldSpaceLightPos0.w == 0) so toon characters never double-expose!
                if (_WorldSpaceLightPos0.w < 0.5) return fixed4(0, 0, 0, 0);

                fixed4 texCol = tex2D(_MainTex, i.uv) * _Color;
                float3 N = normalize(i.worldNormal);
                float3 L = normalize(_WorldSpaceLightPos0.xyz - i.worldPos);

                UNITY_LIGHT_ATTENUATION(atten, i, i.worldPos);
                float ao = lerp(1.0, i.vcol.r, _VertexAO);
                float ndotl = dot(N, L);
                ndotl = lerp(ndotl, ndotl * 0.35 + 0.50, _FaceMode);
                float cel = smoothstep(0.05, 0.14, ndotl * ao);

                half3 col = texCol.rgb * min(_LightColor0.rgb, half3(1.2, 1.2, 1.2)) * (cel * atten * 0.28);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0,0,0,0));
                return fixed4(col, 1.0);
            }
            ENDCG
        }

        Pass
        {
            Name "OUTLINE"
            Cull Front
            ZWrite On
            Offset 1, 1

            CGPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _WarGodOutlineReduce;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                UNITY_FOG_COORDS(0)
            };

            v2f vertOutline(appdata v)
            {
                v2f o;
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_SETUP_INSTANCE_ID(v);
                float effOutlineWidth = _OutlineWidth * clamp(1.0 - _WarGodOutlineReduce, 0.0, 1.30);
                if (effOutlineWidth <= 0.001)
                {
                    o.pos = float4(0, 0, 0, 0);
                    return o;
                }

                float4 clipPos = UnityObjectToClipPos(v.vertex);
                float3 worldNorm = UnityObjectToWorldNormal(v.normal);
                float3 viewNorm = normalize(mul((float3x3)UNITY_MATRIX_V, worldNorm) + float3(0, 0, 1e-5));
                float2 xy = viewNorm.xy;
                float xyLen = length(xy);
                float2 ndcDir = xyLen > 1e-4 ? (xy / xyLen) : float2(0, 0);

                // Exact screen-pixel thickness in clip space (1.6-2.4px close/mid, gently tapering far away)
                float pxWidth = effOutlineWidth * lerp(1.28, 0.72, saturate((clipPos.w - 3.5) / 22.0));
                float2 pxToClip = (2.0 / max(_ScreenParams.xy, float2(1.0, 1.0))) * clipPos.w;
                clipPos.xy += ndcDir * (pxWidth * pxToClip * saturate(xyLen * 2.4));
                o.pos = clipPos;

                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 fragOutline(v2f i) : SV_Target
            {
                fixed3 col = _OutlineColor.rgb;
                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    Fallback "Diffuse"
}
