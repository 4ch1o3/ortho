Shader "Custom/WorldNormal3ShadeSingleColor_WorldSpace"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (1,1,1,1)
        _MainTex("Base Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            Name "WorldNormal3ShadeSingleColor_WorldSpace"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _BaseColor;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);

                // ✅ 월드 기준 노멀 계산
                float3 worldNormal = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                o.worldNormal = worldNormal;

                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 baseColor = tex2D(_MainTex, i.uv) * _BaseColor;
                float3 n = normalize(i.worldNormal);
                float3 an = abs(n);

            // ✅ 수정된 부분
            // 가장 지배적인 축을 기준으로 3단계 명암을 직접 할당합니다.
                float shade;// 1. X축이 가장 지배적인 경우 (X > Y 이고 X > Z)
                if (an.x > an.y && an.x > an.z)
                {
                shade = 0.5; // X: 중간 밝기
                }
            // 2. (X가 아니고) Y가 Z보다 지배적인 경우 (즉, Y가 가장 지배적)
                else if (an.y > an.z)
                {
                shade = 0.9;
                }
            // 3. (X도 Y도 아닌 경우) (즉, Z가 가장 지배적)
                else
                {
                shade = 0.2; // Z: 가장 어두움
                }


                float3 finalColor = baseColor.rgb * shade;

                return float4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}
