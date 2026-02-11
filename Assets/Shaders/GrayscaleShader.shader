Shader "Custom/Grayscale"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _GrayscaleAmount ("Grayscale Amount", Range(0, 1)) = 1.0
        _Brightness ("Brightness", Range(0, 2)) = 1.0
        _Contrast ("Contrast", Range(0, 2)) = 1.0
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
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
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _GrayscaleAmount;
            float _Brightness;
            float _Contrast;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Получаем исходный цвет из текстуры
                fixed4 originalColor = tex2D(_MainTex, i.uv);
                
                // Вычисляем яркость по стандартной формуле
                // Коэффициенты 0.299, 0.587, 0.114 - стандартные веса для восприятия яркости человеческим глазом
                float luminance = dot(originalColor.rgb, float3(0.299, 0.587, 0.114));
                
                // Создаем черно-белый цвет
                fixed3 grayscaleColor = fixed3(luminance, luminance, luminance);
                
                // Применяем контраст и яркость
                grayscaleColor = (grayscaleColor - 0.5) * _Contrast + 0.5;
                grayscaleColor *= _Brightness;
                
                // Интерполируем между оригинальным и черно-белым цветом
                fixed3 finalColor = lerp(originalColor.rgb, grayscaleColor, _GrayscaleAmount);
                
                // Создаем итоговый цвет с сохранением альфа-канала
                fixed4 result = fixed4(finalColor, originalColor.a);
                
                // Применяем туман, если включен
                UNITY_APPLY_FOG(i.fogCoord, result);
                
                return result;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}