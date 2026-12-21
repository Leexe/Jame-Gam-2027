Shader "Fullscreen/HurtFullscreen"
{
    Properties
    {
        _NoiseTex("Noise Texture", 2D) = "gray" {}
        _NoiseStrength("Noise Strength", Range(0,1)) = 0.3
        _NoiseSpeed("Noise Speed", Vector) = (0.1, 0.05, 0, 0)
        _WarpStrength("Warp Strength", Range(0,1)) = 0.25
        _WarpSpeed("Warp Speed", Vector) = (0.1, 0.1, 0, 0)
        _VignetteDistortion("Vignette Distortion", Range(0,1)) = 0.05
        _Softness("Softness", Range(0, 1)) = 0.25
        _Size("Size", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "PreviewType" = "Plane"
        }

        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float _Size;
            float _Softness;
            float4 _NoiseSpeed;
            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);
            float4 _NoiseTex_ST;
            float _NoiseStrength;
            float _VignetteDistortion;
            float _WarpStrength;
            float4 _WarpSpeed;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                // Sample Noise w/ Domain Warping
                float2 baseUV = TRANSFORM_TEX(i.uv, _NoiseTex);
                float warpX = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, baseUV + _Time.y * _WarpSpeed.xy * float2(0.05, -0.07)).r - 0.5;
                float warpY = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, baseUV + float2(0.37, 0.19) + _Time.y * _WarpSpeed.xy * float2(-0.09, 0.03)).r - 0.5;
                float2 noiseUV = baseUV + _Time.y * _NoiseSpeed.xy + float2(warpX, warpY) * _WarpStrength;
                float noise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, noiseUV).r;

                // Create Vignette Mask
                float vig = i.uv.x * i.uv.y * (1 - i.uv.x) * (1 - i.uv.y);
                float vigDistorted = vig + (noise - 0.5) * _NoiseStrength * _VignetteDistortion * saturate(vig * 16.0);
                float mask = 1 - pow(saturate(vigDistorted * _Size), _Softness);

                // Add Noise to Mask
                mask = saturate(mask * (1 + (noise - 0.5) * _NoiseStrength));

                float4 col = i.color;
                col.a *= mask;
                return col;
            }
            ENDHLSL
        }
    }
}
