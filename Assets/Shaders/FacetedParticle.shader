Shader "VFX/Faceted Particle"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(appdata_full v)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(v.vertex);
                output.color = v.color;
                output.uv = v.texcoord.xy * 2 - 1;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = abs(input.uv);
                float edge = max(p.x, p.y) + min(p.x, p.y) * 0.45;
                half4 color = input.color;
                color.a *= saturate((1 - edge) / max(fwidth(edge), 0.001) + 0.5);
                color.rgb *= lerp(1.0, 0.77, step(0.77, edge));
                return color;
            }
            ENDCG
        }
    }
}
