Shader "Adventkranz/Oberflaeche"
{
    Properties
    {
        _Color ("Farbe", Color) = (1, 1, 1, 1)
        _Glow ("Eigenleuchten", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            half _Glow;

            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 normal : TEXCOORD0;
            };

            Varyings Vert(appdata_base input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.normal = UnityObjectToWorldNormal(input.normal);
                return output;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                half3 light = normalize(half3(-0.45, 0.8, -0.5));
                half diffuse = max(0, dot(normalize(input.normal), light));
                half brightness = lerp(0.39 + 0.61 * diffuse, 1, _Glow);
                return fixed4(_Color.rgb * brightness, 1);
            }
            ENDCG
        }
    }
}
