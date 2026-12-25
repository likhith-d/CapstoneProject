Shader "Hidden/Review2/NPR"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float _Review2BandCount;
            float _Review2EdgeThreshold;
            float _Review2NormalWeight;
            float _Review2DistanceAttenuation;
            float _Review2NearDepth;
            float _Review2FarDepth;
            float _Review2LensWarp;

            float2 WarpUV(float2 uv)
            {
                float2 p = uv * 2.0 - 1.0;
                float r2 = dot(p, p);
                p *= 1.0 + _Review2LensWarp * r2;
                return p * 0.5 + 0.5;
            }

            half3 Quantize(half3 c)
            {
                float b = max(2.0, _Review2BandCount);
                return floor(c * b + 0.0001) / b;
            }

            float Depth01(float2 uv)
            {
                float raw = SampleSceneDepth(uv);
                return Linear01Depth(raw, _ZBufferParams);
            }

            float EdgeResponse(float2 uv)
            {
                float2 texel = _ScreenParams.zw - 1.0;
                float d = Depth01(uv);
                float dl = Depth01(uv + float2(-texel.x, 0));
                float dr = Depth01(uv + float2( texel.x, 0));
                float du = Depth01(uv + float2(0,  texel.y));
                float dd = Depth01(uv + float2(0, -texel.y));
                float depthEdge = max(max(abs(d-dl), abs(d-dr)), max(abs(d-du), abs(d-dd)));

                half3 n = SampleSceneNormals(uv);
                half3 nl = SampleSceneNormals(uv + float2(-texel.x,0));
                half3 nr = SampleSceneNormals(uv + float2( texel.x,0));
                half3 nu = SampleSceneNormals(uv + float2(0, texel.y));
                half3 nd = SampleSceneNormals(uv + float2(0,-texel.y));
                float normalEdge = max(max(1-dot(n,nl), 1-dot(n,nr)), max(1-dot(n,nu), 1-dot(n,nd)));

                half3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
                half3 cl = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2(-texel.x,0)).rgb;
                half3 cr = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2( texel.x,0)).rgb;
                half3 cu = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2(0, texel.y)).rgb;
                half3 cd = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2(0,-texel.y)).rgb;
                float colorEdge = max(max(length(c-cl), length(c-cr)), max(length(c-cu), length(c-cd)));

                // Gaussian splat renderers can be transparent and may not populate a conventional
                // depth buffer for every splat. The color term therefore acts as a visual fallback.
                float response = depthEdge * 12.0 + normalEdge * _Review2NormalWeight + colorEdge * 2.5;
                return smoothstep(_Review2EdgeThreshold, _Review2EdgeThreshold + 0.06, response);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = WarpUV(input.texcoord);
                uv = saturate(uv);

                half4 src = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                half3 toon = Quantize(src.rgb);

                float depth = Depth01(uv);
                float denom = max(0.0001, _Review2FarDepth - _Review2NearDepth);
                float t = saturate((depth - _Review2NearDepth) / denom);
                float distanceFactor = 1.0 - t;
                float attenuated = lerp(1.0, distanceFactor, saturate(_Review2DistanceAttenuation));
                float edge = EdgeResponse(uv) * attenuated;

                half3 ink = half3(0.035, 0.035, 0.035);
                half3 result = lerp(toon, ink, edge);
                return half4(result, src.a);
            }
            ENDHLSL
        }
    }
}
