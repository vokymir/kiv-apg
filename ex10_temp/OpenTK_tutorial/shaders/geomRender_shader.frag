#version 330
in float lifeP;
in vec2 uv;

uniform sampler2D texture0;
out vec4 FragColor;

void main() {
    vec4 color = texture(texture0, uv);
    if (color.w < 0.1)
        discard;

    color -= vec4(lifeP/100.0, lifeP/100.0, 0, 0);
    FragColor = color;
}