Shader "Custom/HexShader"
{
    Properties
    {
        _ImageToReveal ("Image to Reveal", 2D) = "white" { }
        _HexagonMask ("Hexagon Mask", 2D) = "white" { }
        _Alpha ("Alpha", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="UI" }

        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // Textures
            sampler2D _ImageToReveal;
            sampler2D _HexagonMask;
            float _Alpha;

            // Input structure
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv_ImageToReveal : TEXCOORD0;
                float2 uv_HexagonMask : TEXCOORD1;
                float4 screenPos : TEXCOORD2; // Screen position for calculating normalized UVs
                float4 vertex : SV_POSITION;
            };

            // Vertex shader
            v2f vert(appdata v)
            {
                v2f o;
                o.uv_ImageToReveal = v.uv;
                o.uv_HexagonMask = v.uv;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.vertex); // Capture screen space position
                return o;
            }

            // Fragment shader
            half4 frag(v2f i) : SV_Target
            {
                // Calculate the normalized UV coordinates based on screen position
                float2 normalizedUV = i.screenPos.xy / i.screenPos.w;

                // Sample the image texture using normalized screen UV coordinates (nearest sampling to avoid blur)
                half4 imageColor = tex2D(_ImageToReveal, normalizedUV);

                // Sample the hexagon mask, apply point filtering to avoid blurry edges
                half mask = tex2D(_HexagonMask, i.uv_HexagonMask).a;

                // Optionally, soften the mask to prevent harsh edges (e.g., using smoothstep)
                mask = smoothstep(0.1, 0.3, mask); // Adjust the values as needed

                // Apply size-based transparency
                float finalAlpha = mask * _Alpha;

                // Apply the mask to reveal the image inside the hexagon
                return half4(imageColor.rgb, imageColor.a * finalAlpha);
            }
            ENDCG
        }
    }

    Fallback "Diffuse"
}