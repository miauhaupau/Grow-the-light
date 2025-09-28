Shader "Custom/PlayerVisibilityCircle"
{
    Properties
    {
        _CircleRadius ("Circle Radius", Range(0,1)) = 0.5
        _CircleSoftness ("Edge Softness", Range(0,0.2)) = 0.05
        _CircleColor ("Overlay Color", Color) = (0,0,0,1)
        _DarknessFactor ("Darkness Factor", Range(0,1)) = 0.8
        _GrainStrength ("Grain Strength", Range(0,0.2)) = 0.05
        _TimeScale ("Grain Speed", Range(0,5)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZTest Always
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata 
            { 
                float4 vertex : POSITION; 
                float2 uv : TEXCOORD0; 
            };

            struct v2f 
            { 
                float2 uv : TEXCOORD0; 
                float4 vertex : SV_POSITION; 
            };

            float _CircleRadius;
            float _CircleSoftness;
            float4 _CircleColor;
            float2 _ScreenCenter;
            float _DarknessFactor;
            float _GrainStrength;
            float _TimeScale;

            float rand(float2 co)
            {
                return frac(sin(dot(co.xy ,float2(12.9898,78.233))) * 43758.5453);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 screenUV = i.uv;
                float dist = distance(screenUV, _ScreenCenter);

                // Darkness mask: 0 inside, 1 outside
                float mask = smoothstep(_CircleRadius, _CircleRadius + _CircleSoftness, dist);

                // Grain only inside the circle
                if (dist < _CircleRadius && _CircleRadius > 0.001)
                {
                    float noise = rand(screenUV * 200.0 + _Time.y * _TimeScale);
                    float grain = (noise - 0.5) * _GrainStrength;
                    mask = saturate(mask - grain);
                }

                // Gradually fade everything as radius shrinks
                float radiusFade = 1.0 - saturate(_CircleRadius);
                mask = saturate(max(mask, radiusFade));

                float alpha = mask * _DarknessFactor * _CircleColor.a;
                return fixed4(_CircleColor.rgb, alpha);
            }
            ENDCG
        }
    }
}
