Shader "Custom/Distorted/Additive" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Distort ("Distort", Vector) = (0,0,0,0)
 _MainColor ("Color (RGBC)", Color) = (1,1,1,0)
}
SubShader { 
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  Fog { Mode Off }
  Blend One One
Program "vp" {
SubProgram "opengl " {
Bind "vertex" Vertex
Bind "texcoord" TexCoord0
Vector 5 [_Distort]
Vector 6 [_MainTex_ST]
"!!ARBvp1.0
# 9 ALU
PARAM c[7] = { program.local[0],
		state.matrix.mvp,
		program.local[5..6] };
TEMP R0;
DP4 R0.x, vertex.position, c[3];
MUL R0.w, R0.x, R0.x;
DP4 R0.z, vertex.position, c[1];
DP4 R0.y, vertex.position, c[2];
MAD result.position.y, R0.w, c[5], R0;
MAD result.position.x, R0.w, c[5], R0.z;
MAD result.texcoord[0].xy, vertex.texcoord[0], c[6], c[6].zwzw;
DP4 result.position.w, vertex.position, c[4];
MOV result.position.z, R0.x;
END
# 9 instructions, 1 R-regs
"
}
SubProgram "d3d9 " {
Bind "vertex" Vertex
Bind "texcoord" TexCoord0
Matrix 0 [glstate_matrix_mvp]
Vector 4 [_Distort]
Vector 5 [_MainTex_ST]
"vs_2_0
; 9 ALU
dcl_position0 v0
dcl_texcoord0 v1
dp4 r0.x, v0, c2
mul r0.w, r0.x, r0.x
dp4 r0.z, v0, c0
dp4 r0.y, v0, c1
mad oPos.y, r0.w, c4, r0
mad oPos.x, r0.w, c4, r0.z
mad oT0.xy, v1, c5, c5.zwzw
dp4 oPos.w, v0, c3
mov oPos.z, r0.x
"
}
}
Program "fp" {
SubProgram "opengl " {
Vector 0 [_MainColor]
SetTexture 0 [_MainTex] 2D
"!!ARBfp1.0
# 2 ALU, 1 TEX
PARAM c[1] = { program.local[0] };
TEMP R0;
TEX R0, fragment.texcoord[0], texture[0], 2D;
MUL result.color, R0, c[0];
END
# 2 instructions, 1 R-regs
"
}
SubProgram "d3d9 " {
Vector 0 [_MainColor]
SetTexture 0 [_MainTex] 2D
"ps_2_0
; 2 ALU, 1 TEX
dcl_2d s0
dcl t0.xy
texld r0, t0, s0
mul r0, r0, c0
mov_pp oC0, r0
"
}
}
 }
}
}