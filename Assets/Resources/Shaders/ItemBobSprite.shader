// Makes items which lay on the ground bob up and down over time
Shader "Unlit/ItemBobSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _BobHeight ("Bob Height (world units)", Float) = 0.12
        _BobPeriod ("Bob Period (seconds)", Float) = 1.2
        [PerRendererData] _BobStartTime ("Bob Start Time", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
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

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _BobHeight;
            float _BobPeriod;
            float _BobStartTime;

            v2f vert(appdata v)
            {
                v2f o;

                float4 worldPosition = mul(unity_ObjectToWorld, v.vertex);

                // Starts at 0 when the item lands, rises to _BobHeight and comes back.
                // The offset is never negative, so the item does not sink into the ground.
                float elapsed = max(0.0, _Time.y - _BobStartTime);
                float phase = elapsed * UNITY_TWO_PI / max(_BobPeriod, 0.01);
                worldPosition.y += (1.0 - cos(phase)) * 0.5 * _BobHeight;

                o.vertex = mul(UNITY_MATRIX_VP, worldPosition);
                o.uv = v.uv;
                o.color = v.color * _Color;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return tex2D(_MainTex, i.uv) * i.color;
            }
            ENDCG
        }
    }
}
