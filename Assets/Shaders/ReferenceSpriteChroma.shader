Shader "RogueAction2D/ReferenceSpriteChroma"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _PaperColor ("Paper Fill", Color) = (0.08,0.09,0.12,1)
        _ForkMaskRect ("Fork Mask Rect", Vector) = (0.69,0.25,0.98,0.66)
        _ForkMaskSoftness ("Fork Mask Softness", Range(0.001, 0.1)) = 0.02
        _ForkMaskStrength ("Fork Mask Strength", Range(0, 1)) = 0
        _LumaThreshold ("Background Luma", Range(0, 1)) = 0.78
        _LumaSoftness ("Luma Softness", Range(0.001, 0.5)) = 0.16
        _SaturationThreshold ("Foreground Saturation", Range(0, 1)) = 0.09
        _SaturationSoftness ("Saturation Softness", Range(0.001, 0.5)) = 0.08
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _PaperColor;
            float4 _ForkMaskRect;
            float _ForkMaskSoftness;
            float _ForkMaskStrength;
            float _LumaThreshold;
            float _LumaSoftness;
            float _SaturationThreshold;
            float _SaturationSoftness;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = TRANSFORM_TEX(IN.texcoord, _MainTex);
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, IN.texcoord) * IN.color;
                float luminance = dot(color.rgb, float3(0.299, 0.587, 0.114));
                float maxChannel = max(color.r, max(color.g, color.b));
                float minChannel = min(color.r, min(color.g, color.b));
                float saturation = maxChannel - minChannel;

                float darkKeep = 1.0 - smoothstep(_LumaThreshold - 0.36, _LumaThreshold - 0.02, luminance);
                float satKeep = smoothstep(_SaturationThreshold - _SaturationSoftness, _SaturationThreshold + _SaturationSoftness, saturation);
                float paperMask = smoothstep(0.86, 0.985, luminance) * (1.0 - smoothstep(0.02, 0.12, saturation));
                float forkMaskX = smoothstep(_ForkMaskRect.x - _ForkMaskSoftness, _ForkMaskRect.x + _ForkMaskSoftness, IN.texcoord.x)
                    * (1.0 - smoothstep(_ForkMaskRect.z - _ForkMaskSoftness, _ForkMaskRect.z + _ForkMaskSoftness, IN.texcoord.x));
                float forkMaskY = smoothstep(_ForkMaskRect.y - _ForkMaskSoftness, _ForkMaskRect.y + _ForkMaskSoftness, IN.texcoord.y)
                    * (1.0 - smoothstep(_ForkMaskRect.w - _ForkMaskSoftness, _ForkMaskRect.w + _ForkMaskSoftness, IN.texcoord.y));
                float forkMask = saturate(forkMaskX * forkMaskY);
                paperMask = saturate(max(paperMask, forkMask * _ForkMaskStrength));
                float keepMask = saturate(max(darkKeep, satKeep) - (paperMask * 0.92));
                float edgeBlend = saturate(max(keepMask, paperMask * 0.14));

                color.rgb = lerp(_PaperColor.rgb, color.rgb, edgeBlend);
                color.a *= saturate(keepMask * 1.25);
                return color;
            }
            ENDCG
        }
    }
}
