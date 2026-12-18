Shader "Custom/Cave Light Gradient"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _EdgeColor ("Darkness Tint and Opacity", Color) = (0, 0, 0, 0.9)
        _EdgeWidthPixels ("Edge Fade Width (Texture Pixels)", Range(1, 32)) = 10
        _AlphaCutoff ("Sprite Alpha Cutoff", Range(0, 1)) = 0.1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _EdgeColor;
            float _EdgeWidthPixels;
            float _AlphaCutoff;
            float _HeroLightCutoutEnabled;
            float4 _HeroLightWorldCenter;
            float4 _HeroLightWorldAxisX;
            float4 _HeroLightWorldAxisY;

            struct Attributes
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 worldPosition : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.color = input.color * _Color;
                output.uv = input.uv;
                output.worldPosition = mul(unity_ObjectToWorld, input.vertex).xyz;
                return output;
            }

            fixed SampleSpriteAlpha(float2 uv)
            {
                return tex2Dlod(_MainTex, float4(uv, 0, 0)).a;
            }

            float DistanceToTransparentEdge(float2 uv, float2 direction)
            {
                float2 texelStep = direction * _MainTex_TexelSize.xy;

                [loop]
                for (int sampleIndex = 1; sampleIndex <= 32; sampleIndex++)
                {
                    if (sampleIndex > _EdgeWidthPixels)
                        break;

                    if (SampleSpriteAlpha(uv + texelStep * sampleIndex) <= _AlphaCutoff)
                        return max(0, sampleIndex - 0.5);
                }

                return _EdgeWidthPixels;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                if (_HeroLightCutoutEnabled > 0.5)
                {
                    float2 axisX = _HeroLightWorldAxisX.xy;
                    float2 axisY = _HeroLightWorldAxisY.xy;
                    float determinant = axisX.x * axisY.y - axisX.y * axisY.x;

                    if (abs(determinant) > 0.00001)
                    {
                        float2 delta = input.worldPosition.xy - _HeroLightWorldCenter.xy;
                        float2 lightCoordinates = float2(
                            (delta.x * axisY.y - delta.y * axisY.x) / determinant,
                            (axisX.x * delta.y - axisX.y * delta.x) / determinant);

                        if (dot(lightCoordinates, lightCoordinates) <= 1)
                            return fixed4(0, 0, 0, 0);
                    }
                }

                fixed4 sprite = tex2D(_MainTex, input.uv);
                if (sprite.a <= 0.001)
                    return fixed4(0, 0, 0, 0);

                float edgeDistance = _EdgeWidthPixels;
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(1, 0)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(-1, 0)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(0, 1)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(0, -1)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(0.7071, 0.7071)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(-0.7071, 0.7071)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(0.7071, -0.7071)));
                edgeDistance = min(edgeDistance, DistanceToTransparentEdge(input.uv, float2(-0.7071, -0.7071)));

                fixed edgeFade = smoothstep(0, _EdgeWidthPixels, edgeDistance);
                fixed3 edgeColor = _EdgeColor.rgb * input.color.rgb;
                fixed alpha = sprite.a * input.color.a * _EdgeColor.a * (1 - edgeFade);
                return fixed4(edgeColor, alpha);
            }
            ENDCG
        }
    }
}
