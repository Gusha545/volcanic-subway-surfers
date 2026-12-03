Shader "Custom/Distorted/Projector Multiply" {
Properties {
 _ShadowTex ("Cookie", 2D) = "gray" { TexGen ObjectLinear }
 _Falloff ("Falloff distance", Float) = 0.01
}
SubShader { 
 Tags { "RenderType"="Transparent-1" }
 Pass {
  Tags { "RenderType"="Transparent-1" }
  ZWrite Off
  Fog {
   Color (1,1,1,1)
  }
  Blend DstColor Zero
  AlphaTest Greater 0
  ColorMask RGB
  Offset -1, -1
Program "vp" {
SubProgram "opengl " {
Bind "vertex" Vertex
Matrix 5 [_Projector]
Vector 9 [_Distort]
Float 10 [_Falloff]
"!!ARBvp1.0
# 18 ALU
PARAM c[11] = { { 0, 1 },
		state.matrix.mvp,
		program.local[5..10] };
TEMP R0;
TEMP R1;
DP4 R0.x, vertex.position, c[7];
MUL R0.y, R0.x, c[10].x;
MIN R0.y, R0, c[0];
MAX R0.z, R0.y, c[0].x;
SLT R0.y, R0.x, c[0].x;
ADD result.color, R0.y, R0.z;
DP4 R0.y, vertex.position, c[3];
MUL R1.x, R0.y, R0.y;
DP4 R0.w, vertex.position, c[1];
DP4 R0.z, vertex.position, c[2];
MAD result.position.y, R1.x, c[9], R0.z;
MAD result.position.x, R1, c[9], R0.w;
DP4 result.position.w, vertex.position, c[4];
MOV result.position.z, R0.y;
DP4 result.texcoord[0].w, vertex.position, c[8];
MOV result.texcoord[0].z, R0.x;
DP4 result.texcoord[0].y, vertex.position, c[6];
DP4 result.texcoord[0].x, vertex.position, c[5];
END
# 18 instructions, 2 R-regs
"
}
SubProgram "d3d9 " {
Bind "vertex" Vertex
Matrix 0 [glstate_matrix_mvp]
Matrix 4 [_Projector]
Vector 8 [_Distort]
Float 9 [_Falloff]
"vs_2_0
; 18 ALU
def c10, 0.00000000, 1.00000000, 0, 0
dcl_position0 v0
dp4 r0.x, v0, c6
mul r0.y, r0.x, c9.x
min r0.y, r0, c10
max r0.z, r0.y, c10.x
slt r0.y, r0.x, c10.x
add oD0, r0.y, r0.z
dp4 r0.y, v0, c2
mul r1.x, r0.y, r0.y
dp4 r0.w, v0, c0
dp4 r0.z, v0, c1
mad oPos.y, r1.x, c8, r0.z
mad oPos.x, r1, c8, r0.w
dp4 oPos.w, v0, c3
mov oPos.z, r0.y
dp4 oT0.w, v0, c7
mov oT0.z, r0.x
dp4 oT0.y, v0, c5
dp4 oT0.x, v0, c4
"
}
}
Program "fp" {
SubProgram "opengl " {
SetTexture 0 [_ShadowTex] 2D
"!!ARBfp1.0
# 3 ALU, 1 TEX
PARAM c[1] = { { 1 } };
TEMP R0;
TEMP R1;
TXP R0, fragment.texcoord[0], texture[0], 2D;
ADD R1, -R0, c[0].x;
MAD result.color, fragment.color.primary.x, R1, R0;
END
# 3 instructions, 2 R-regs
"
}
SubProgram "d3d9 " {
SetTexture 0 [_ShadowTex] 2D
"ps_2_0
; 3 ALU, 1 TEX
dcl_2d s0
def c0, 1.00000000, 0, 0, 0
dcl t0
dcl v0.x
texldp r0, t0, s0
add_pp r1, -r0, c0.x
mad_pp r0, v0.x, r1, r0
mov_pp oC0, r0
"
}
}
 }
}
}