Shader "GUI/Reveal _Alpha" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,0.5)
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
 _Mask ("Mix Mask (A)", 2D) = "white" {}
}
SubShader { 
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  Material {
   Diffuse [_Color]
  }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
  SetTexture [_MainTex] { ConstantColor [_Color] combine texture * constant, texture alpha * constant alpha }
  SetTexture [_Mask] { combine previous, texture alpha }
  SetTexture [_MainTex] { combine previous * texture }
 }
}
Fallback " VertexLit"
}