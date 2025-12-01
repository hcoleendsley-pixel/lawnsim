Shader "Custom/RealisticGrass"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.2, 0.7, 0.3, 1)
        _TipColor ("Tip Color", Color) = (0.4, 0.8, 0.4, 1)
        _BaseMap ("Albedo Texture", 2D) = "white" {}
        _NormalMap ("Normal Map", 2D) = "bump" {}
        
        [Header(Wind)]
        _WindSpeed ("Wind Speed", Range(0, 2)) = 1
        _WindStrength ("Wind Strength", Range(0, 1)) = 0.3
        _WindScale ("Wind Scale", Range(0, 10)) = 5
        
        [Header(Lighting)]
        _Smoothness ("Smoothness", Range(0, 1)) = 0.2
        _Subsurface ("Subsurface", Range(0, 1)) = 0.5
        _SubsurfaceColor ("Subsurface Color", Color) = (0.4, 0.9, 0.4, 1)
        
        [Header(AO)]
        _AOStrength ("AO Strength", Range(0, 1)) = 0.5
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }
        
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            
            Cull Off  // Render both sides of grass blades
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float3 viewDirWS : TEXCOORD3;
                float heightFactor : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            
            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _TipColor;
                float4 _SubsurfaceColor;
                float4 _BaseMap_ST;
                float _WindSpeed;
                float _WindStrength;
                float _WindScale;
                float _Smoothness;
                float _Subsurface;
                float _AOStrength;
            CBUFFER_END
            
            // Simple 2D noise function for wind
            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }
            
            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                
                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));
                
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                
                // Get world position
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                
                // Wind animation (only affect upper part of grass)
                output.heightFactor = input.uv.y; // 0 at bottom, 1 at top
                
                float windTime = _Time.y * _WindSpeed;
                float2 windUV = positionWS.xz * _WindScale + windTime;
                float windNoise = noise(windUV);
                float windNoise2 = noise(windUV * 2.0 + 1.5);
                
                // Combine two octaves of noise for more natural movement
                float windEffect = (windNoise + windNoise2 * 0.5) * _WindStrength;
                
                // Apply wind only to upper parts of grass
                float windInfluence = output.heightFactor * output.heightFactor; // Quadratic falloff
                positionWS.x += sin(windTime + windNoise * 3.0) * windEffect * windInfluence;
                positionWS.z += cos(windTime * 0.8 + windNoise2 * 2.5) * windEffect * windInfluence * 0.7;
                
                output.positionWS = positionWS;
                output.positionCS = TransformWorldToHClip(positionWS);
                
                // Transform normal
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                
                // View direction
                output.viewDirWS = GetWorldSpaceViewDir(positionWS);
                
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                
                // Sample textures
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 normal = input.normalWS;
                
                // Gradient color from base to tip
                half3 grassColor = lerp(_BaseColor.rgb, _TipColor.rgb, input.heightFactor);
                grassColor *= albedo.rgb;
                
                // Ambient Occlusion (darker at base)
                half ao = lerp(1.0 - _AOStrength, 1.0, input.heightFactor);
                grassColor *= ao;
                
                // Lighting
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                
                half3 viewDir = normalize(input.viewDirWS);
                half3 lightDir = normalize(mainLight.direction);
                half NdotL = saturate(dot(normal, lightDir));
                
                // Subsurface scattering approximation (light passing through grass)
                half subsurface = saturate(dot(viewDir, -lightDir));
                subsurface = pow(subsurface, 4) * _Subsurface;
                half3 subsurfaceLight = _SubsurfaceColor.rgb * subsurface * mainLight.color;
                
                // Diffuse lighting
                half3 diffuse = grassColor * mainLight.color * NdotL;
                
                // Combine lighting
                half3 lighting = diffuse + subsurfaceLight;
                lighting *= mainLight.shadowAttenuation;
                
                // Ambient
                half3 ambient = grassColor * half3(0.3, 0.4, 0.3); // Slightly greenish ambient
                
                half3 finalColor = lighting + ambient;
                
                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
        
        // Shadow caster pass
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off
            
            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            float4 GetShadowPositionHClip(Attributes input)
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _MainLightPosition.xyz));
                
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                
                return positionCS;
            }
            
            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                
                output.positionCS = GetShadowPositionHClip(input);
                return output;
            }
            
            half4 ShadowPassFragment(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
    
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
