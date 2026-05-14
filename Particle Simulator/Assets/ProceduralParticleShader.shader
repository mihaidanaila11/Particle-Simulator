Shader "Custom/ProceduralParticleShader"
{
    Properties
    {
        _SlowColor ("Slow Color", Color) = (0, 1, 1, 1)
        _FastColor ("Fast Color", Color) = (1, 0, 0, 1)
        _MaxSpeed ("Max Speed", Float) = 5.0
        _ParticleSize ("Particle Size", Float) = 0.2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 5.0

            #include "UnityCG.cginc"

            struct Particle
            {
                float3 position;
                float3 velocity;
                float3 acceleration;
            };

            StructuredBuffer<Particle> particleBuffer;

            float4 _SlowColor;
            float4 _FastColor;
            float _MaxSpeed;
            float _ParticleSize;

            
            struct appdata
            {
                float4 vertex : POSITION;
                uint instanceID : SV_InstanceID; 
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                
                Particle p = particleBuffer[v.instanceID];
            
                float4 worldPos = float4(p.position + v.vertex.xyz * _ParticleSize, 1.0);

                o.pos = mul(UNITY_MATRIX_VP, worldPos);

                float speed = length(p.velocity);
                float t = saturate(speed / _MaxSpeed);
                o.color = lerp(_SlowColor, _FastColor, t);

                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
    }
}