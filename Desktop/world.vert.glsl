#version 330
in vec3 vertexPosition;
in vec3 vertexNormal;
in vec4 vertexColor;
uniform mat4 mvp;
uniform mat4 matModel;
uniform mat4 matNormal;
out vec3 worldPos;
out vec3 N;
out vec4 paint;

void main() {
    worldPos = (matModel * vec4(vertexPosition,1.0)).xyz;
    N = normalize((matNormal * vec4(vertexNormal,0)).xyz);
    paint = vertexColor;
    gl_Position = mvp * vec4(vertexPosition,1.0);
}
