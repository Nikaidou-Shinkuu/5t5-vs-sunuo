#version 330
in vec3 worldPos;
in vec3 N;
in vec4 paint;
uniform float clockTime;
uniform vec3 eye;
uniform vec3 mist;
uniform vec3 edgeColor;
uniform float objectKind;
uniform float struck;
uniform float shrine;
uniform float winter;
out vec4 finalColor;
float hash(vec2 p) {
    vec3 p3=fract(vec3(p.xyx)*0.1031);
    p3+=dot(p3,p3.yzx+33.33);
    return fract((p3.x+p3.y)*p3.z);
}
float noise(vec2 p) {
    vec2 i=floor(p), f=fract(p); f=f*f*(3.-2.*f);
    return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
}
void main() {
    vec3 normal=normalize(N), v=normalize(eye-worldPos);
    vec3 albedo=paint.rgb;
    vec3 light=normalize(vec3(-.47,.8,.40));
    float lit=dot(normal,light);
    float gloss=pow(max(0.,dot(reflect(-light,normal),v)),22.);
    float rim=pow(1.-abs(dot(normal,v)),3.);
    float d=length(eye-worldPos);
    float glow=paint.a;
    vec3 c;
    if(objectKind<0.5) {
        c=albedo*(.63+.34*lit+.22*max(0.,normal.y));
        c+=mist*.12*max(0.,normal.y+.12);
        if(winter>.5)c+=vec3(.079,.11,.17);
        if(winter<.5&&d>32.&&glow<.1&&abs(normal.y)<.2){
            float edge=fract(worldPos.y*.99);
            c+=vec3(.019,.023,.04)*smoothstep(.93,.997,edge);
            float tower=hash(floor(worldPos.xz*.067));
            c+=vec3(.024,.031,.050)*tower;
        }
        c=mix(c,albedo*(.87+.14*sin(clockTime*1.3+worldPos.y))+vec3(.04,.05,.08),glow);
        c=mix(c,mist,clamp(.006*(d-20.)+max(0.,.08-.006*worldPos.y),0.,.85));
    } else if(objectKind<1.5) {
        // Paving stones, drainage seams, water and a broken band of reflected city lights.
        vec2 st=worldPos.xz, tile=(st+0.53)/2.;
        tile.x+=0.5*mod(floor(tile.y),2.);
        vec2 line=abs(fract(tile)-.5);
        float border=smoothstep(.487,.498,max(line.x,line.y));
        float grain=hash(floor(st*92.));
        float cloud=noise(st*.24)+.36*noise(st*1.7)+.09*noise(st*7.);
        float wet=smoothstep(.43,.84,cloud);
        float glint=noise(vec2(st.x*1.8,st.y*.27)+noise(st*3.)*.11);
        float ripple=noise(st*vec2(3,17)+vec2(0,clockTime*.24));
        float sheen=pow(1.-clamp(v.y,0.,1.),2.2);
        c=vec3(.09,.11,.16)+vec3(.075,.095,.12)*(noise(st*1.9)+hash(floor(tile))*.45);
        c+=vec3(.015,.018,.027)*grain;
        c+=mist*.24*cloud;
        c+=sheen*wet*(.42*mist+mix(vec3(.07,.39,.6),edgeColor,step(.54,glint))*
            pow(max(glint,0.),3.)*(.35+1.1*ripple));
        c+=edgeColor*gloss*.3;
        c*=1.-border*.38;
        float r=length(st);
        float ring=1.-smoothstep(.015,.045,abs(r-29.75));
        c+=vec3(.12,.65,.82)*ring;
        if(winter>.5) {
            vec3 snow=mix(vec3(.31,.41,.57),vec3(.76,.81,.92),clamp(cloud*.95+grain*.085,0.,1.));
            c=mix(c*.68,snow,smoothstep(-.47,.41,cloud-.29+grain*.05));
            c+=vec3(.18,.21,.33)*step(.996,grain)*(.51+.49*sin(211.*grain+clockTime*1.42));
            c+=ring*vec3(.48,.35,.18);
        }
        c+=shrine*vec3(.31,.023,.018)*(.46+.42*sin(2.*r-clockTime*7.));
        c=mix(c,mist,clamp(.014*(d-20.),0.,.68));
    } else {
        // Strong graphic separation between the lit, half-tone and shadow sides.
        float band=.46+.26*smoothstep(-.22,-.18,lit)+.36*smoothstep(.32,.39,lit);
        c=albedo*band;
        c+=vec3(.047,.064,.094)*(.36+.5*normal.y+.21*lit);
        c+=vec3(.15,.18,.23)*gloss;
        c+=vec3(.13,.3,.49)*rim*(.55+.48*normal.x);
        c+=edgeColor*(pow(max(0.,dot(normal,normalize(vec3(.65,.28,-.9)))),3.)*.26+.37*rim);
        c=mix(c,albedo*1.28+edgeColor*.115,glow);
        c=min(c,vec3(.76))+max(vec3(0),c-.76)*.45;
        c+=struck*vec3(.52,.35,.27);
        c=mix(c,mist,clamp(.007*(d-12.),0.,.42));
    }
    finalColor=vec4(c,1.);
}
