Shader "Custom/TileShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _NumRows ("Rows", Float) = 1
        _NumCols ("Columns", Float) = 1
        _Row ("Row", Float) = 0
        _Col ("Column", Float) = 0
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

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _NumRows;
            float _NumCols;
            float _Row;
            float _Col;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 tileSize = float2(1.0 / _NumCols, 1.0 / _NumRows);
                float2 offset = float2(_Col * tileSize.x, _Row * tileSize.y);
                float2 uv = i.uv * tileSize + offset;
                fixed4 col = tex2D(_MainTex, uv);
                return col;
            }
            ENDCG
        }
    }
}
