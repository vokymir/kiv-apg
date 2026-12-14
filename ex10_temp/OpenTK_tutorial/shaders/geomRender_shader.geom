#version 330

layout(points) in;
layout(triangle_strip, max_vertices = 4) out;

in float[] lifeC;

out float lifeP;
out vec2 uv;

void main(void) {
  float c = 0.12 * lifeC[0] / 100.0;

  // -c, c
  vec4 offset = vec4(-c, c, 0.0, 0.0);
  vec4 vertexPos = offset + gl_in[0].gl_Position;
  lifeP = lifeC[0];
  uv = vec2(0, 0);
  gl_Position = vertexPos;
  EmitVertex();

  // -c, -c
  offset = vec4(-c, -c, 0.0, 0.0);
  vertexPos = offset + gl_in[0].gl_Position;
  lifeP = lifeC[0];
  uv = vec2(0, 1);
  gl_Position = vertexPos;
  EmitVertex();

  // c, c
  offset = vec4(c, c, 0.0, 0.0);
  vertexPos = offset + gl_in[0].gl_Position;
  lifeP = lifeC[0];
  uv = vec2(1, 0);
  gl_Position = vertexPos;
  EmitVertex();

  // c, -c
  offset = vec4(c, -c, 0.0, 0.0);
  vertexPos = offset + gl_in[0].gl_Position;
  lifeP = lifeC[0];
  uv = vec2(1, 1);
  gl_Position = vertexPos;
  EmitVertex();

  EndPrimitive();
}