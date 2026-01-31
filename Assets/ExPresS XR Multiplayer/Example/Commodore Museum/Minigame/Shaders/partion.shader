Shader "Unlit/partion"
{
    Properties
    {
        _LineWidth("LineWidth", Float)=0.02
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            int _ColorBufferSize;

            float _LineWidth;

            StructuredBuffer<float4> _ColorBuffer;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 pos : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.pos = v.vertex.xy;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                if(_ColorBufferSize<1){
                    return fixed4(0,0,0,0);
                }

                float angle = atan2(i.pos.y,i.pos.x);
                angle = (angle < 0) ? angle + 2 * UNITY_PI : angle;
                float step = 2 * UNITY_PI / _ColorBufferSize;
                int index = (int)floor(angle / step);
                float b = angle * 0.5f * _ColorBufferSize;
                float c =abs(sin(b) * length(i.pos));
                if(c<_LineWidth){
                    return fixed4(0,0,0,1);
                }
                return _ColorBuffer[index];
            }
            ENDCG
        }
    }
}
