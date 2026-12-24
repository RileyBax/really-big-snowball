Shader "Custom/Snow Interactive Normals WebGL"
{

    Properties
    {
        [Header(Main)]
        _Noise("Snow Noise", 2D) = "gray" {}
        _NoiseScale("Noise Scale", Range(0,2)) = 0.1
        _NoiseWeight("Noise Weight", Range(0,2)) = 0.1
        [HDR]_ShadowColor("Shadow Color", Color) = (0.5,0.5,0.5,1)

        [Space]
        [Header(Snow)]
        [HDR]_Color("Snow Color", Color) = (0.5,0.5,0.5,1)
        [HDR]_PathColorIn("Snow Path Color In", Color) = (0.5,0.5,0.7,1)
        [HDR]_PathColorOut("Snow Path Color Out", Color) = (0.5,0.5,0.7,1)
        _PathBlending("Snow Path Blending", Range(0,3)) = 0.3
        _PathBlendOffset("Snow Path Blending Offset", Range(-3,3)) = 0.3
        _PathCutoff("Snow Path Cutoff", Range(0,3)) = 0
        _PathSmooth("Snow Path Smooth", Range(0,3)) = 1
        _MainTex("Snow Texture", 2D) = "white" {}
        _SnowHeight("Snow Height", Range(0,2)) = 0.3
        _SnowDepth("Snow Path Depth", Range(-2,2)) = 0.3
        _SnowTextureOpacity("Snow Texture Opacity", Range(0,2)) = 0.3
        _SnowTextureScale("Snow Texture Scale", Range(0,2)) = 0.3

        [Space]
        [Header(Sparkles)]
        _SparkleScale("Sparkle Scale", Range(0,10)) = 10
        _SparkCutoff("Sparkle Cutoff", Range(0,10)) = 0.8
        _SparkleNoise("Sparkle Noise", 2D) = "gray" {}

        [Space]
        [Header(Rim)]
        _RimPower("Rim Power", Range(0,20)) = 20
        [HDR]_RimColor("Rim Color Snow", Color) = (0.5,0.5,0.5,1)

        [Header(Rendering Layer Decal)]
        _RenderingLayer("Rendering Layer", Range(0,10)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_Noise);          SAMPLER(sampler_Noise);
        TEXTURE2D(_MainTex);        SAMPLER(sampler_MainTex);
        TEXTURE2D(_GlobalEffectRT); SAMPLER(sampler_GlobalEffectRT); // set globally by SnowPainter.cs

        CBUFFER_START(UnityPerMaterial)
            float4 _Noise_ST;
            float4 _MainTex_ST;
            float4 _SparkleNoise_ST;
            float4 _ShadowColor;
            float4 _Color;
            float4 _PathColorIn;
            float4 _PathColorOut;
            float4 _RimColor;
            float _NoiseScale;
            float _NoiseWeight;
            float _PathBlending;
            float _PathBlendOffset;
            float _PathCutoff;
            float _PathSmooth;
            float _SnowHeight;
            float _SnowDepth;
            float _SnowTextureOpacity;
            float _SnowTextureScale;
            float _SparkleScale;
            float _SparkCutoff;
            float _RimPower;
            float _RenderingLayer;
        CBUFFER_END

        // Globals from SnowPainter.cs
        float3 _Position;
        float _OrthographicCamSize;

        struct Attributes2
        {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 uv     : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings2
        {
            float4 vertex    : SV_POSITION;
            float2 uv        : TEXCOORD0;
            float3 worldPos  : TEXCOORD1;
            float3 normal    : TEXCOORD2; // world space
            float3 viewDir   : TEXCOORD3;
            float  fogFactor : TEXCOORD4;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        float4 GetEffect(float3 positionWS)
        {
            float2 uv = positionWS.xz - _Position.xz;
            uv /= (_OrthographicCamSize * 2.0);
            uv += 0.5;

            float4 effect = SAMPLE_TEXTURE2D_LOD(_GlobalEffectRT, sampler_GlobalEffectRT, uv, 0);
            effect *= (1.0 - smoothstep(0.9, 0.99, uv.x)) * (1.0 - smoothstep(0.9, 0.99, 1.0 - uv.x));
            effect *= (1.0 - smoothstep(0.9, 0.99, uv.y)) * (1.0 - smoothstep(0.9, 0.99, 1.0 - uv.y));
            return effect;
        }

        float PathShape(float effectG)
        {
            return smoothstep(_PathCutoff, _PathCutoff + max(_PathSmooth, 0.0001), effectG);
        }

        float GetDisplacement(float3 positionWS)
        {
            float4 effect = GetEffect(positionWS);

            float noise = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, positionWS.xz * _NoiseScale, 0).r;
            float baseSnowHeight = saturate(_SnowHeight + noise * _NoiseWeight);

            float pathSnow = saturate(1.0 - PathShape(effect.g) * _SnowDepth);
            return baseSnowHeight * pathSnow;
        }

        Varyings2 SnowVertex(Attributes2 input, bool computeNormal)
        {
            Varyings2 output = (Varyings2)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            float3 worldPosition = TransformObjectToWorld(input.vertex.xyz);
            float3 worldNormal = SafeNormalize(TransformObjectToWorldNormal(input.normal));

            float d = GetDisplacement(worldPosition);
            input.vertex.xyz += SafeNormalize(input.normal) * d;
            worldPosition = TransformObjectToWorld(input.vertex.xyz);

            float3 newWorldNormal = worldNormal;
            if (computeNormal)
            {
                float eps = 0.01;
                float dx = GetDisplacement(worldPosition + float3(eps, 0, 0));
                float dz = GetDisplacement(worldPosition + float3(0, 0, eps));

                float3 tangentX = normalize(float3(eps, 0, 0) + worldNormal * (dx - d));
                float3 tangentZ = normalize(float3(0, 0, eps) + worldNormal * (dz - d));
                newWorldNormal = normalize(cross(tangentZ, tangentX));
            }

            output.normal = newWorldNormal;
            output.viewDir = SafeNormalize(GetCameraPositionWS() - worldPosition);
            output.vertex = TransformObjectToHClip(input.vertex.xyz);
            output.worldPos = worldPosition;
            output.uv = input.uv;
            output.fogFactor = ComputeFogFactor(output.vertex.z);
            return output;
        }

        Varyings2 vert(Attributes2 input)     { return SnowVertex(input, true); }
        Varyings2 vertLite(Attributes2 input) { return SnowVertex(input, false); }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile_instancing
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceData.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"

            half4 frag(Varyings2 IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);

                float4 effect = GetEffect(IN.worldPos);

                float3 snowTexture = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.worldPos.xz * _SnowTextureScale).rgb;
                float3 snowTex = lerp(_Color.rgb, snowTexture * _Color.rgb, _SnowTextureOpacity);

                float pathShape = PathShape(effect.g);
                float blendPath = (effect.g * _PathBlending) + _PathBlendOffset;
                float3 path = lerp(_PathColorOut.rgb, _PathColorIn.rgb, saturate(blendPath));
                float3 mainColors = lerp(snowTex, path, pathShape);

                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = mainColors;
                surfaceData.alpha = 1;
                surfaceData.normalTS = IN.normal;
                surfaceData.smoothness = 0.5;
                surfaceData.occlusion = 1;

                InputData inputData = (InputData)0;
                inputData.positionWS = IN.worldPos;
                inputData.positionCS = IN.vertex;
                inputData.normalWS = normalize(IN.normal);
                inputData.viewDirectionWS = normalize(IN.viewDir);
                inputData.shadowCoord = TransformWorldToShadowCoord(IN.worldPos);
                inputData.fogCoord = IN.fogFactor;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(IN.vertex);

                #if defined(_DBUFFER_MRT1) || defined(_DBUFFER_MRT2) || defined(_DBUFFER_MRT3) || defined(_DBUFFER)
                    ApplyDecalToSurfaceData(inputData.positionCS, surfaceData, inputData);
                #endif

                mainColors = surfaceData.albedo;

                Light mainLight = GetMainLight(inputData.shadowCoord);
                float shadow = mainLight.shadowAttenuation;

                float3 extraLights = 0;
                uint lightsCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightsCount)
                    Light aLight = GetAdditionalLight(lightIndex, IN.worldPos, half4(1, 1, 1, 1));
                    extraLights += aLight.color * (aLight.distanceAttenuation * aLight.shadowAttenuation);
                LIGHT_LOOP_END

                float4 litMainColors = float4(mainColors, 1);
                extraLights *= litMainColors.rgb;

                half rim = 1.0 - saturate(dot(inputData.viewDirectionWS, inputData.normalWS));
                litMainColors += _RimColor * pow(abs(rim), _RimPower);

                half4 extraColors;
                extraColors.rgb = litMainColors.rgb * mainLight.color.rgb * (shadow + unity_AmbientSky.rgb);
                extraColors.a = 1;

                float3 coloredShadows = (shadow + (_ShadowColor.rgb * (1 - shadow)));
                litMainColors.rgb = litMainColors.rgb * mainLight.color * coloredShadows;

                float4 final = litMainColors + extraColors + float4(extraLights, 0);
                final.rgb = MixFog(final.rgb, IN.fogFactor);
                final.a = 1;
                return final;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment DepthNormalsFragment

            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            void DepthNormalsFragment(
                Varyings2 input,
                out half4 outNormalWS : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out float4 outRenderingLayers : SV_Target1
            #endif
            )
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                #if defined(_GBUFFER_NORMALS_OCT)
                    float3 n = normalize(input.normal);
                    float2 oct = PackNormalOctQuadEncode(n);
                    float2 remapped = saturate(oct * 0.5 + 0.5);
                    outNormalWS = half4(PackFloat2To888(remapped), 0.0);
                #else
                    outNormalWS = half4(NormalizeNormalPerPixel(input.normal), 0.0);
                #endif

                #ifdef _WRITE_RENDERING_LAYERS
                    outRenderingLayers = (float4)_RenderingLayer;
                #endif
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vertLite
            #pragma fragment DepthOnlyFragment

            #pragma multi_compile_instancing

            half DepthOnlyFragment(Varyings2 input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return input.vertex.z;
            }
            ENDHLSL
        }

    }
}
