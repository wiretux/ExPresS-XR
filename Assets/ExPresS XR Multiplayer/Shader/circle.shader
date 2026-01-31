Shader "Particles/CircleParticle"
{
    Properties
    {
        _Color("Main Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" } // Ensure proper rendering order
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha // For regular transparent particles

            Cull Off // Particles are often viewed from all sides
            ZWrite Off // Don't write to Z-buffer for transparent objects

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float4 _Color;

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

            v2f vert (appdata v)
            {
                v2f o;
                o.uv = (v.uv - 0.5)*2;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float dist = distance(i.uv, float2(0,0));

                float4 finalColor = float4(0,0,0,0);

                if (dist <= 1)
                {
                    finalColor = _Color;
                }
                
                return finalColor;
            }
            ENDHLSL
        }
    }
}