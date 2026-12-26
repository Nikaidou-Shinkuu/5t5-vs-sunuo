#version 330
uniform float clockTime;
uniform vec3 viewport;
uniform vec3 mist;
uniform vec3 moon;
uniform vec3 accent;
uniform float title;
out vec4 finalColor;
float hash(vec2 p){
    vec3 p3=fract(vec3(p.xyx)*.1031);
    p3+=dot(p3,p3.yzx+33.33);
    return fract((p3.x+p3.y)*p3.z);
}
float noise(vec2 p) {
    vec2 i=floor(p), f=fract(p); f=f*f*(3.-2.*f);
    return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
}
float fbm(vec2 p) {
    return noise(p)*.49+noise(p*2.04)*.26+noise(p*4.24)*.14+noise(p*9.13)*.07+noise(p*19.)*.04;
}
float line(float d,float thickness) {return 1.-smoothstep(thickness,thickness+.002,abs(d));}
void main(){
    vec2 st=gl_FragCoord.xy/viewport.xy;
    float aspect=viewport.x/viewport.y;
    vec2 uv=(st-moon.xy)*vec2(aspect,1.);
    float rad=length(uv);
    vec2 air=vec2(st.x*aspect+viewport.z,st.y);
    float clouds=fbm(air*vec2(1.8,7.)+vec2(clockTime*.007,0.));
    float haze=fbm(air*vec2(3.,23.)-vec2(clockTime*.012,0.)+clouds*.5);
    vec3 c=mix(mist*1.45,vec3(.014,.023,.075),smoothstep(.30,1.04,st.y));
    c+=mist*(.32*clouds+.18*haze);
    vec2 stars=air*288.;
    float speck=step(.993,hash(floor(stars)))*(1.-smoothstep(.01,.32,length(fract(stars)-.5)));
    c+=vec3(.83,.90,1.)*speck*smoothstep(.43,.96,st.y);
    if(moon.z>0.){
        float radius=moon.z, moonDist=rad-radius;
        vec3 glow=accent*(.43*exp(-abs(moonDist)*12.)+.12*exp(-rad*2.));
        c+=glow;
        vec3 surface=mix(accent,vec3(1.,.91,.64),clamp(.34+uv.y/radius*.52,0.,1.));
        surface*=.92+.15*fbm(uv*26.+clouds*.4);
        float disc=1.-smoothstep(-.002,.002,moonDist);
        c=mix(c,surface,disc);
        if(title>.5){
            c+=accent*(.5*line(moonDist-.018,.0004)+.35*line(moonDist-.05,.0008));
            float a=atan(uv.y,uv.x);
            c+=accent*step(.94,fract(a*20.37))*step(.048,moonDist)*step(moonDist,.056)*.78;
        }
        c=mix(c,vec3(.085,.065,.12)+mist*.45+glow*.6,
            smoothstep(.52,.78,haze*.63+clouds*.38)*.83);
    }
    c+=accent*.18*smoothstep(.08,.49,st.y)*(1.-smoothstep(.4,.57,st.y));
    finalColor=vec4(c,1.);
}
