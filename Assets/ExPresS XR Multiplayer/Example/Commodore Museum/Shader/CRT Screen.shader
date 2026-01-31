Shader "Unlit/screen"
{
    Properties
    {
        //_MainTex ("Texture", 2D) = "white" {}
        _MyTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MyTex;
            float4 _MyTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MyTex);

                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                //remap the uv because the screen area is smaller
                // 42.0/256.0
                float cut = 0.164;
                float y_remap = (i.uv.y - cut) / (1-2*cut);
                float2 tex_cord = float2(i.uv.x, y_remap);

                //CRT Filter                
                float2 pixel_size = 1.0 / float2(320,200);

                float offset = 1.5 * pixel_size.x;
                // chromatic aberration
                float channel_r = tex2Dlod(_MyTex, float4(tex_cord + float2(offset, 0.0), 0, 0.15)).r;
                float channel_g = tex2Dlod(_MyTex, float4(tex_cord, 0, 0.15)).g;
                float channel_b = tex2Dlod(_MyTex, float4(tex_cord + float2(-offset, 0.0), 0, 0.15)).b;
                float4 aberrate = float4(channel_r, channel_g, channel_b, 1.0);

                // scanline flicker
                float flicker_speed = 10.0;
                float flicker_intensity = 0.02;
                float mix_value = sin((y_remap - (_Time.x * flicker_speed)) * 10.0) * flicker_intensity;
                float4 flicker = lerp(aberrate, float4(0, 0, 0, 1), mix_value);

                // scanlines
                float scanlines = sin(y_remap * 10.0) * 0.025;
                float4 final = lerp(flicker, float4(0, 0, 0, 1), scanlines);

                // sample the texture
                //fixed4 col = tex2D(_MyTex, tex_cord);
                fixed4 col = final;
                

                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
