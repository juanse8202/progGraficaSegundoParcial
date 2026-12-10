Shader "FICCT/EspejoPlanar"
{
    Properties { _BaseMap("Reflejo",2D)="gray"{} }
    SubShader
    {
        Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
            struct Attributes{float4 positionOS:POSITION;};
            struct Varyings{float4 positionCS:SV_POSITION;float4 screenPos:TEXCOORD0;};
            Varyings Vert(Attributes v)
            {
                Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);
                float4 q=o.positionCS*.5;
                q.xy=float2(q.x,q.y*_ProjectionParams.x)+q.w;q.zw=o.positionCS.zw;
                o.screenPos=q;return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 uv=i.screenPos.xy/i.screenPos.w;
                return half4(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb,1);
            }
            ENDHLSL
        }
    }
}
