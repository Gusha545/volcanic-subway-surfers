Shader "Custom/Distorted/Additive (falloff)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Distort ("Distort", Vector) = (0,0,0,0)
 _MainColor ("Color (RGBC)", Color) = (1,1,1,0)
 _Falloff ("Falloff Distance", Float) = 200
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
Float 7 [_Falloff]
"!!ARBvp1.0
# 13 ALU
PARAM c[8] = { { 0, 1 },
		state.matrix.mvp,
		program.local[5..7] };
TEMP R0;
DP4 R0.x, vertex.position, c[3];
RCP R0.w, c[7].x;
MUL R0.w, R0.x, R0;
DP4 R0.z, vertex.position, c[2];
MUL R0.y, R0.x, R0.x;
MAD result.position.y, R0, c[5], R0.z;
DP4 R0.z, vertex.position, c[1];
MOV result.color.yzw, c[0].x;
MAD result.position.x, R0.y, c[5], R0.z;
MAD result.color.x, -R0.w, R0.w, c[0].y;
MAD result.texcoord[0].xy, vertex.texcoord[0], c[6], c[6].zwzw;
DP4 result.position.w, vertex.position, c[4];
MOV result.position.z, R0.x;
END
# 13 instructions, 1 R-regs
"
}
SubProgram "d3d9 " {
Bind "vertex" Vertex
Bind "texcoord" TexCoord0
Matrix 0 [glstate_matrix_mvp]
Vector 4 [_Distort]
Vector 5 [_MainTex_ST]
Float 6 [_Falloff]
"vs_2_0
; 13 ALU
def c7, 1.00000000, 0.00000000, 0, 0
dcl_position0 v0
dcl_texcoord0 v1
dp4 r0.x, v0, c2
rcp r0.w, c6.x
mul r0.w, r0.x, r0
dp4 r0.z, v0, c1
mul r0.y, r0.x, r0.x
mad oPos.y, r0, c4, r0.z
dp4 r0.z, v0, c0
mov oD0.yzw, c7.y
mad oPos.x, r0.y, c4, r0.z
mad oD0.x, -r0.w, r0.w, c7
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
# 3 ALU, 1 TEX
PARAM c[1] = { program.local[0] };
TEMP R0;
TEX R0, fragment.texcoord[0], texture[0], 2D;
MUL R0, R0, c[0];
MUL result.color, R0, fragment.color.primary.x;
END
# 3 instructions, 1 R-regs
"
}
SubProgram "d3d9 " {
Vector 0 [_MainColor]
SetTexture 0 [_MainTex] 2D
"ps_2_0
; 3 ALU, 1 TEX
dcl_2d s0
dcl v0.x
dcl t0.xy
texld r0, t0, s0
mul r0, r0, c0
mul r0, r0, v0.x
mov_pp oC0, r0
"
}
}
 }
}
}