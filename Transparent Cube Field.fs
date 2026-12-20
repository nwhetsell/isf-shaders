/*{
    "CATEGORIES": [
        "Generator"
    ],
    "CREDIT": "Shane <https://www.shadertoy.com/user/Shane>",
    "DESCRIPTION": "Transparent cube field, converted from <https://www.shadertoy.com/view/ll2SRy>",
    "INPUTS": [
        {
            "NAME": "sdfSize",
            "LABEL": "Size",
            "TYPE": "float",
            "DEFAULT": 0.21,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "sdfSeparation",
            "LABEL": "Separation",
            "TYPE": "float",
            "DEFAULT": 1,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "offsetFactor",
            "LABEL": "Offset factor",
            "TYPE": "float",
            "DEFAULT": 0.2,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "roundness",
            "LABEL": "Roundness",
            "TYPE": "float",
            "DEFAULT": 0.05,
            "MIN": -10,
            "MAX": 10
        },
        {
            "NAME": "cameraVelocityZ",
            "LABEL": "Camera velocity z",
            "TYPE": "float",
            "DEFAULT": 3,
            "MIN": -5,
            "MAX": 5
        },
        {
            "NAME": "rotationSpeedY",
            "LABEL": "Rotation speed y",
            "TYPE": "float",
            "DEFAULT": -0.375,
            "MIN": -1,
            "MAX": 1
        },
        {
            "NAME": "rotationSpeedZ",
            "LABEL": "Rotation speed z",
            "TYPE": "float",
            "DEFAULT": 0.375,
            "MIN": -1,
            "MAX": 1
        },
        {
            "NAME": "brightness",
            "LABEL": "Brightness",
            "TYPE": "float",
            "DEFAULT": 0.2,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "fisheyeAmount",
            "LABEL": "Fisheye amount",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0,
            "MAX": 5
        },
        {
            "NAME": "distanceThreshold",
            "LABEL": "Distance threshold",
            "TYPE": "float",
            "DEFAULT": 0.035,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "rayIncrementFactor",
            "LABEL": "Ray increment factor",
            "TYPE": "float",
            "DEFAULT": 0.7,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "rayIncrementOffset",
            "LABEL": "Ray increment offset",
            "TYPE": "float",
            "DEFAULT": 1.2,
            "MIN": 0,
            "MAX": 2
        },
        {
            "NAME": "colorize",
            "LABEL": "Colorize",
            "TYPE": "bool",
            "DEFAULT": true
        }
    ],
    "ISFVSN": "2"
}*/
// This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
// Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.
float random(in float x) {
    return fract(sin(x) * 43758.5453);
}
float random(in vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453);
}
float random(in vec3 pos) {
    return fract(sin(dot(pos.xyz, vec3(70.9898, 78.233, 32.4355))) * 43758.5453123);
}
float random(in vec4 pos) {
    float dot_product = dot(pos, vec4(12.9898,78.233,45.164,94.673));
    return fract(sin(dot_product) * 43758.5453);
}
vec2 random2(float p) {
    vec3 p3 = fract(vec3(p) * vec4(443.897, 441.423, .0973, .1099).xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xx + p3.yz) * p3.zy);
}
vec2 random2(vec2 p) {
    vec3 p3 = fract(p.xyx * vec4(443.897, 441.423, .0973, .1099).xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xx + p3.yz) * p3.zy);
}
vec2 random2(vec3 p3) {
    p3 = fract(p3 * vec4(443.897, 441.423, .0973, .1099).xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xx + p3.yz) * p3.zy);
}
vec3 random3(float p) {
    vec3 p3 = fract(vec3(p) * vec4(443.897, 441.423, .0973, .1099).xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xxy + p3.yzz) * p3.zyx);
}
vec3 random3(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec4(443.897, 441.423, .0973, .1099).xyz);
    p3 += dot(p3, p3.yxz + 19.19);
    return fract((p3.xxy + p3.yzz) * p3.zyx);
}
vec3 random3(vec3 p) {
    p = fract(p * vec4(443.897, 441.423, .0973, .1099).xyz);
    p += dot(p, p.yxz + 19.19);
    return fract((p.xxy + p.yzz) * p.zyx);
}
vec4 random4(float p) {
    vec4 p4 = fract(p * vec4(443.897, 441.423, .0973, .1099));
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
vec4 random4(vec2 p) {
    vec4 p4 = fract(p.xyxy * vec4(443.897, 441.423, .0973, .1099));
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
vec4 random4(vec3 p) {
    vec4 p4 = fract(p.xyzx * vec4(443.897, 441.423, .0973, .1099));
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
vec4 random4(vec4 p4) {
    p4 = fract(p4 * vec4(443.897, 441.423, .0973, .1099));
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
float gamma2linear(const in float v) {
    return pow(v, 2.2);
}
vec3 gamma2linear(const in vec3 v) {
    return pow(v, vec3(2.2));
}
vec4 gamma2linear(const in vec4 v) {
    return vec4(gamma2linear(v.rgb), v.a);
}
vec4 materialAlbedo() {
    vec4 albedo = vec4(0.5, 0.5, 0.5, 1.0);
    return albedo;
}
vec3 materialSpecular() {
    vec3 spec = vec3(0.04);
    return spec;
}
vec3 materialEmissive() {
    vec3 emission = vec3(0.0);
    return emission;
}
float materialOcclusion() {
    float occlusion = 1.0;
    return occlusion;
}
vec3 materialNormal() {
    vec3 normal = vec3(0.0, 0.0, 1.0);
    return normal;
}
float toMetallic(const in vec3 diffuse, const in vec3 specular, const in float maxSpecular) {
    float perceivedDiffuse = sqrt(0.299 * diffuse.r * diffuse.r + 0.587 * diffuse.g * diffuse.g + 0.114 * diffuse.b * diffuse.b);
    float perceivedSpecular = sqrt(0.299 * specular.r * specular.r + 0.587 * specular.g * specular.g + 0.114 * specular.b * specular.b);
    if (perceivedSpecular < 0.04) {
        return 0.0;
    }
    float a = 0.04;
    float b = perceivedDiffuse * (1.0 - maxSpecular) / (1.0 - 0.04) + perceivedSpecular - 2.0 * 0.04;
    float c = 0.04 - perceivedSpecular;
    float D = max(b * b - 4.0 * a * c, 0.0);
    return clamp((-b + sqrt(D)) / (2.0 * a), 0.0, 1.0);
}
float toMetallic(const in vec3 diffuse, const in vec3 specular) {
    float maxSpecula = max(max(specular.r, specular.g), specular.b);
    return toMetallic(diffuse, specular, maxSpecula);
}
float materialMetallic() {
    float metallic = 0.0;
    vec3 diffuse = materialAlbedo().rgb;
    vec3 specular = materialSpecular();
    metallic = toMetallic(diffuse, specular);
    return metallic;
}
float materialRoughness() {
    float roughness = 0.05;
    return roughness;
}
float toShininess(const in float roughness, const in float metallic) {
    float s = .95 - roughness * 0.5;
    s *= s;
    s *= s;
    return s * (80.0 + 160.0 * (1.0-metallic));
}
float materialShininess() {
    float shininess = 15.0;
    return shininess;
}




struct Material {
    vec4 albedo;
    vec3 emissive;
    vec3 position;
    vec3 normal;
    float sdf;
    bool valid;
    vec3 ior;
    float roughness;
    float metallic;
    float reflectance;
    float ambientOcclusion;
    float clearCoat;
    float clearCoatRoughness;
};
void materialNew(out Material _mat) {
    _mat.position = (vec3(0.0, 0.0, 0.0)).xyz;
    _mat.normal = materialNormal();
    _mat.sdf = 20.0;
    _mat.valid = true;
    _mat.albedo = materialAlbedo();
    _mat.emissive = materialEmissive();
    _mat.roughness = materialRoughness();
    _mat.metallic = materialMetallic();
    _mat.reflectance = 0.5;
    _mat.ior = vec3(vec3(1.524, 1.517, 1.515));
    _mat.ambientOcclusion = materialOcclusion();
    _mat.clearCoat = 0.0;
    _mat.clearCoatRoughness = 0.01;
}
Material materialNew() {
    Material mat;
    materialNew(mat);
    return mat;
}
Material materialNew(vec3 albedo, float sdf) {
    Material mat = materialNew();
    mat.albedo.rgb = albedo;
    mat.sdf = sdf;
    return mat;
}
Material materialNew(vec3 albedo, float roughness, float metallic, float sdf) {
    Material mat = materialNew();
    mat.albedo.rgb = albedo;
    mat.metallic = metallic;
    mat.roughness = roughness;
    mat.sdf = sdf;
    return mat;
}
float raymarchIncrement(Material res) {
    return max(abs(res.sdf) * rayIncrementFactor, distanceThreshold * (1. - rayIncrementFactor + rayIncrementOffset));
}



struct Medium {
    vec3 scattering;
    vec3 absorption;
    float sdf;
};
Material raymarchMap( in vec3 pos );
Medium raymarchVolumeMap( in vec3 pos );




Material raymarchCast( in vec3 ro, in vec3 rd ) {
    float tmin = 0.;
    float tmax = 10.;
    float t = tmin;
    Material m = materialNew();
    m.valid = false;
    for (int i = 0; i < 256; i++) {
        Material res = raymarchMap(ro + rd * t);
        float dist = abs(res.sdf);
        if (dist < 0. || t > tmax)
            break;
        m = res;
        t += raymarchIncrement(res);
    }
    m.sdf = t;
    return m;
}
float cubic(const in float v) { return v*v*(3.0-2.0*v); }
vec2 cubic(const in vec2 v) { return v*v*(3.0-2.0*v); }
vec3 cubic(const in vec3 v) { return v*v*(3.0-2.0*v); }
vec4 cubic(const in vec4 v) { return v*v*(3.0-2.0*v); }
float cubic(const in float v, in float slope0, in float slope1) {
    float a = slope0 + slope1 - 2.;
    float b = -2. * slope0 - slope1 + 3.;
    float c = slope0;
    float v2 = v * v;
    float v3 = v * v2;
    return a * v3 + b * v2 + c * v;
}
vec2 cubic(const in vec2 v, in float slope0, in float slope1) {
    float a = slope0 + slope1 - 2.;
    float b = -2. * slope0 - slope1 + 3.;
    float c = slope0;
    vec2 v2 = v * v;
    vec2 v3 = v * v2;
    return a * v3 + b * v2 + c * v;
}
vec3 cubic(const in vec3 v, in float slope0, in float slope1) {
    float a = slope0 + slope1 - 2.;
    float b = -2. * slope0 - slope1 + 3.;
    float c = slope0;
    vec3 v2 = v * v;
    vec3 v3 = v * v2;
    return a * v3 + b * v2 + c * v;
}
vec4 cubic(const in vec4 v, in float slope0, in float slope1) {
    float a = slope0 + slope1 - 2.;
    float b = -2. * slope0 - slope1 + 3.;
    float c = slope0;
    vec4 v2 = v * v;
    vec4 v3 = v * v2;
    return a * v3 + b * v2 + c * v;
}
mat3 rotate3dY(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(c,0.,-s),
                vec3(0.,1.,0.),
                vec3(s,0.,c));
}
mat3 rotate3dZ(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(c,s,0.),
                vec3(-s,c,0.),
                vec3(0.,0.,1.));
}
float boxSDF( vec3 p ) {
    vec3 d = abs(p);
    return min(max(d.x,max(d.y,d.z)),0.0) + length(max(d,0.0));
}
float boxSDF( vec3 p, vec3 b ) {
    vec3 d = abs(p) - b;
    return min(max(d.x,max(d.y,d.z)),0.0) + length(max(d,0.0));
}
float cubeSDF(vec3 p, float s) { return boxSDF(p, vec3(s)); }
vec2 opRepeat( in vec2 p, in float s ) {
    return mod(p+s*0.5,s)-s*0.5;
}
vec3 opRepeat( in vec3 p, in vec3 c ) {
    return mod(p+0.5*c,c)-0.5*c;
}
vec2 opRepeat( in vec2 p, in vec2 lima, in vec2 limb, in float s ) {
    return p-s*clamp(floor(p/s),lima,limb);
}
vec3 opRepeat( in vec3 p, in vec3 lima, in vec3 limb, in float s ) {
    return p-s*clamp(floor(p/s),lima,limb);
}
float opRound( in float d, in float h ) {
    return d - h;
}
vec2 aspect(vec2 st, vec2 s) {
    st.x = st.x * (s.x / s.y);
    return st;
}
float center(float x) { return x * 2.0 - 1.0; }
vec2 center(vec2 v) { return v * 2.0 - 1.0; }
vec3 center(vec3 v) { return v * 2.0 - 1.0; }
float t = 0.;
vec3 color = vec3(0);
Material raymarchMap(vec3 p)
{
    vec3 offset = random3(floor(p)) * offsetFactor;
    p -= 0.5 * sdfSeparation;
    p = opRepeat(p + offset, vec3(sdfSeparation));
    Material mat = materialNew();
    mat.sdf = opRound(cubeSDF(p, sdfSize) * 0.95, (sdfSize - dot(p, p)) * roundness);
    float normalizedDistance = 1. - abs(mat.sdf) / distanceThreshold * 15./16.;
    if (normalizedDistance > 0.) {
        color += cubic(normalizedDistance) / (1. + t*t * 0.25) * brightness;
    }
    t += raymarchIncrement(mat);
    return mat;
}
void main()
{
    vec2 uv = 0.5 * aspect(center(gl_FragCoord.xy / RENDERSIZE), RENDERSIZE);
    vec3 ro = vec3(0, 0, TIME * cameraVelocityZ);
    vec3 rd = normalize(vec3(uv, (1. - dot(uv, uv) * fisheyeAmount) * 0.5));
    rd = rotate3dZ(TIME * rotationSpeedZ) * rotate3dY(TIME * rotationSpeedY) * rd;
    rd *= 0.985 + random3(rd) * 0.03;
    raymarchCast(ro, rd);
    color = max(color, 0.);
    if (colorize) {
        color = mix(
            color,
            pow(color.r * vec3(1.5, 1, 1), vec3(1, 2.5, 12)),
            dot(sin(rd.yzx * 8. + sin(rd.zxy * 8.)), vec3(1./6.)) + 0.4
        );
        color = mix(
            color,
            vec3(color.r*color.r * 0.85, color.r, color.r*color.r * 0.3),
            dot(sin(rd.yzx * 4. + sin(rd.zxy * 4.)), vec3(1./6.)) + 0.25
        );
    }
    gl_FragColor = vec4(max(color, 0.), 1);
}
