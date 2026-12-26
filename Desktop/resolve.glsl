#version 330
in vec2 fragTexCoord;
uniform sampler2D texture0;
uniform float clockTime;
uniform vec3 viewport;
uniform float impact;
uniform float title;
out vec4 finalColor;
void main(){
    vec2 uv=fragTexCoord;
    vec2 p=uv-.5;
    vec2 size=1./viewport.xy;
    vec3 c=texture(texture0,uv).rgb;
    vec3 halo=vec3(0.);
    for(int i=0;i<8;i++) {
        float a=float(i)*.785398;
        vec2 delta=vec2(cos(a),sin(a))*size;
        vec3 nearTap=texture(texture0,uv+delta*2.4).rgb;
        vec3 farTap=texture(texture0,uv+delta*7.8).rgb;
        halo+=max(nearTap-.63,0.)*.065+max(farTap-.64,0.)*.042;
    }
    c+=halo;
    c.r=mix(c.r,texture(texture0,uv+p*.021).r,impact);
    c.b=mix(c.b,texture(texture0,uv-p*.021).b,impact);
    float shade=dot(p,p);
    c*=1.09-shade*(.94+.32*title);
    float grain=fract(52.982*fract(dot(gl_FragCoord.xy,vec2(.06711056,.00583715))+floor(clockTime*18.)*.005));
    c+=vec3(.016*(grain-.5));
    finalColor=vec4(c,1.);
}
