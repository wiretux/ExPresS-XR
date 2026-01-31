Shader "Particles/sliderCircle"
{
    Properties
    {
        _Color("Color", Color) = (0, 0, 0, 0)
        _Width("Width", Float) = 0.05
        [Toggle(Reverse_Fill_Direction)] _ReverseFillDirection("Reverse Fill Direction", Integer) = 0
        _Rotation("Rotation", Range(0, 360)) = 0
        _Progress("Progress", Range(0, 100)) = 20
        _Percentage("Percentage", Range(0, 100)) = 100
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            Cull Off // Particles are often viewed from all sides
            ZWrite Off // Don't write to Z-buffer for transparent objects

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #define PI 3.14159265359

            float4 _Color;
            float _Width;
            float _Rotation;
            float _Progress;
            float _Percentage;
            bool _ReverseFillDirection;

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
                //Don't show anything if percentage is 0
                if (!_Progress) return 0;

                //Create inital circle
                float unsmoth_circle = abs(length(i.uv) - 1+_Width);
                float circle = clamp(1 - (unsmoth_circle - _Width) / fwidth(unsmoth_circle), 0, 1);

                //Calculate shape to remove
                //Apply rotation
                float radRotation = (_Rotation +  1.8 * (100 - _Percentage) ) * (PI/180);
                float s = sin(radRotation);
                float c = cos(radRotation);
                float2 roatedUV = float2(i.uv.x * c - i.uv.y * s, i.uv.x * s + i.uv.y * c);

                //Calculate shape to remove with percentage
                float2 rotatedUVTan = atan2(roatedUV.x, roatedUV.y);


                float applyDirection = _ReverseFillDirection-(_Progress * _Percentage * 0.01 * 0.01 * (_ReverseFillDirection * 2 - 1));
                float applyPercentage = applyDirection * 2 * PI;

                float unsmothRemoveMask = (!_ReverseFillDirection * 2 - 1) * (float4(rotatedUVTan.x, rotatedUVTan.y, 0, 1) + PI - applyPercentage);
                float removeMask = clamp(unsmothRemoveMask / fwidth(unsmothRemoveMask), 0, 1);

                //Remove the removeMask from circle and get only the partial circle
                float circlePart = clamp(circle-removeMask, 0, 1);

                //Apply Color
                float4 result = circlePart * _Color;

                //Fix split rgb and alpha
                return float4(result.rgb, result.a);
            }
            ENDHLSL
        }
    }
}