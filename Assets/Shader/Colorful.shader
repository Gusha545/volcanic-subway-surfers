Shader "Custom/Colorful"
{
    Properties
    {
        _Speed("Color Change Speed", Range(0, 10)) = 1
    }

    SubShader
    {
        Tags {"RenderType"="Opaque"}
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float _Speed;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed3 HSVtoRGB(float h, float s, float v)
            {
                h = fmod(h, 1.0); // 确保h值始终在0-1之间循环
                if (h < 0) h += 1.0;
                
                int i = floor(h * 6.0);
                float f = h * 6.0 - i;
                float p = v * (1.0 - s);
                float q = v * (1.0 - f * s);
                float t = v * (1.0 - (1.0 - f) * s);

                fixed3 result;
                switch(i % 6)
                {
                    case 0: result = fixed3(v, t, p); break;
                    case 1: result = fixed3(q, v, p); break;
                    case 2: result = fixed3(p, v, t); break;
                    case 3: result = fixed3(p, q, v); break;
                    case 4: result = fixed3(t, p, v); break;
                    case 5: default: result = fixed3(v, p, q); break;
                }

                return result;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 根据时间计算颜色在彩虹色谱中的位置
                float t = _Time.y * _Speed;
                float hue = fmod(t, 1.0); // 循环周期为1，对应完整的色彩轮

                // 将Hue转换为RGB颜色
                fixed3 color = HSVtoRGB(hue, 1, 1);

                return fixed4(color, 1);
            }
            ENDCG
        }
    }
}