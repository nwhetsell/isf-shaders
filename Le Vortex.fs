/*{
    "CATEGORIES": [
        "Generator"
    ],
    "CREDIT": "Leon Denise <https://www.shadertoy.com/user/leon>",
    "DESCRIPTION": "Tribute to Marc-Antoine Mathieu, converted from <https://www.shadertoy.com/view/XlfBR7>",
    "INPUTS": [
        {
            "NAME": "donut",
            "LABEL": "Outer radius",
            "TYPE": "float",
            "DEFAULT": 30,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "cell",
            "LABEL": "Room length",
            "TYPE": "float",
            "DEFAULT": 4,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "height",
            "LABEL": "Room depth",
            "TYPE": "float",
            "DEFAULT": 2,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "thin",
            "LABEL": "Wall thickness",
            "TYPE": "float",
            "DEFAULT": 0.04,
            "MAX": 1,
            "MIN": 0
        },
        {
            "NAME": "radius",
            "LABEL": "Inner radius",
            "TYPE": "float",
            "DEFAULT": 15,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "speed",
            "LABEL": "Speed",
            "TYPE": "float",
            "DEFAULT": 1,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "cameraX",
            "LABEL": "Camera x",
            "TYPE": "float",
            "DEFAULT": 0,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "cameraY",
            "LABEL": "Camera y",
            "TYPE": "float",
            "DEFAULT": 0,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "cameraZ",
            "LABEL": "Camera z",
            "TYPE": "float",
            "DEFAULT": -20,
            "MAX": 100,
            "MIN": -100
        },
        {
            "NAME": "fieldOfView",
            "LABEL": "Camera field of view",
            "TYPE": "float",
            "DEFAULT": 75.1371840577,
            "MAX": 180,
            "MIN": 0
        },
        {
            "NAME": "yAxisRotation",
            "LABEL": "y-axis rotation",
            "TYPE": "float",
            "DEFAULT": 22.5,
            "MAX": 180,
            "MIN": -180
        },
        {
            "NAME": "xAxisRotation",
            "LABEL": "x-axis rotation",
            "TYPE": "float",
            "DEFAULT": 30,
            "MAX": 180,
            "MIN": -180
        },
        {
            "NAME": "boxHeight",
            "LABEL": "Box height",
            "TYPE": "float",
            "DEFAULT": 0.1,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "boxToroidalSeparation",
            "LABEL": "Box toroidal separation",
            "TYPE": "float",
            "DEFAULT": 0.43,
            "MAX": 1,
            "MIN": 0
        },
        {
            "NAME": "boxPoloidalSeparation",
            "LABEL": "Box poloidal separation",
            "TYPE": "float",
            "DEFAULT": 0.2,
            "MAX": 1,
            "MIN": 0
        },
        {
            "NAME": "boxProportion",
            "LABEL": "Box proportion",
            "TYPE": "float",
            "DEFAULT": 0.2,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "windowGrilleThickness",
            "LABEL": "Window grille thickness",
            "TYPE": "float",
            "DEFAULT": 0.008,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "windowGrilleDepth",
            "LABEL": "Window grille depth",
            "TYPE": "float",
            "DEFAULT": 0.04,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "windowFrameArea",
            "LABEL": "Window frame area",
            "TYPE": "float",
            "DEFAULT": 0.08,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "windowFrameDepth",
            "LABEL": "Window frame depth",
            "TYPE": "float",
            "DEFAULT": 0.006,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "lightRadius",
            "LABEL": "Light distance",
            "TYPE": "float",
            "DEFAULT": 108.1665382639,
            "MIN": 0,
            "MAX": 200
        },
        {
            "NAME": "lightPhi",
            "LABEL": "Light phi (degrees)",
            "TYPE": "float",
            "DEFAULT": 95.3045714391,
            "MIN": 0,
            "MAX": 180
        },
        {
            "NAME": "lightTheta",
            "LABEL": "Light theta (degrees)",
            "TYPE": "float",
            "DEFAULT": 68.1985905136,
            "MIN": 0,
            "MAX": 360
        },
        {
            "NAME": "backgroundColor",
            "LABEL": "Background color",
            "TYPE": "color",
            "DEFAULT": [0, 0, 0, 0]
        }
    ],
    "ISFVSN": "2"
}*/
// This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
// Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.
#define FLT_MAX 3.402823466e+38
#define SQRT1_2 0.7071067811865475244008443621048
#define RANDOM_SINLESS 
#define RANDOM_SCALE vec4(443.897, 441.423, .0973, .1099)
#define FNC_RANDOM 
float random(in float x) {
    x = fract(x * RANDOM_SCALE.x);
    x *= x + 33.33;
    x *= x + x;
    return fract(x);
}
float random(in vec2 st) {
    vec3 p3 = fract(vec3(st.xyx) * RANDOM_SCALE.xyz);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}
float random(in vec3 pos) {
    pos = fract(pos * RANDOM_SCALE.xyz);
    pos += dot(pos, pos.zyx + 31.32);
    return fract((pos.x + pos.y) * pos.z);
}
float random(in vec4 pos) {
    pos = fract(pos * RANDOM_SCALE);
    pos += dot(pos, pos.wzxy + 33.33);
    return fract((pos.x + pos.y) * (pos.z + pos.w));
}
vec2 random2(float p) {
    vec3 p3 = fract(vec3(p) * RANDOM_SCALE.xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xx + p3.yz) * p3.zy);
}
vec2 random2(vec2 p) {
    vec3 p3 = fract(p.xyx * RANDOM_SCALE.xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xx + p3.yz) * p3.zy);
}
vec2 random2(vec3 p3) {
    p3 = fract(p3 * RANDOM_SCALE.xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xx + p3.yz) * p3.zy);
}
vec3 random3(float p) {
    vec3 p3 = fract(vec3(p) * RANDOM_SCALE.xyz);
    p3 += dot(p3, p3.yzx + 19.19);
    return fract((p3.xxy + p3.yzz) * p3.zyx);
}
vec3 random3(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * RANDOM_SCALE.xyz);
    p3 += dot(p3, p3.yxz + 19.19);
    return fract((p3.xxy + p3.yzz) * p3.zyx);
}
vec3 random3(vec3 p) {
    p = fract(p * RANDOM_SCALE.xyz);
    p += dot(p, p.yxz + 19.19);
    return fract((p.xxy + p.yzz) * p.zyx);
}
vec4 random4(float p) {
    vec4 p4 = fract(p * RANDOM_SCALE);
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
vec4 random4(vec2 p) {
    vec4 p4 = fract(p.xyxy * RANDOM_SCALE);
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
vec4 random4(vec3 p) {
    vec4 p4 = fract(p.xyzx * RANDOM_SCALE);
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
vec4 random4(vec4 p4) {
    p4 = fract(p4 * RANDOM_SCALE);
    p4 += dot(p4, p4.wzxy + 19.19);
    return fract((p4.xxyz + p4.yzzw) * p4.zywx);
}
#define RAYMARCH_CAMERA_FOV fieldOfView
#define RAYMARCH_SAMPLES 251
#define RAYMARCH_MIN_DIST 0.
#define RAYMARCH_MAX_DIST FLT_MAX
#define RAYMARCH_MIN_HIT_DIST 0.001
float raymarchDither;
#define GAMMA 2.2
#define FNC_GAMMA2LINEAR 
float gamma2linear(const in float v) {
    return pow(v, GAMMA);
}
vec3 gamma2linear(const in vec3 v) {
    return pow(v, vec3(GAMMA));
}
vec4 gamma2linear(const in vec4 v) {
    return vec4(gamma2linear(v.rgb), v.a);
}
#define SAMPLER_FNC(TEX,UV) texture(TEX, UV)
#define SAMPLER_TYPE sampler2D
#define FNC_MATERIAL_ALBEDO 
vec4 materialAlbedo() {
    vec4 albedo = vec4(0.5, 0.5, 0.5, 1.0);
    return albedo;
}
#define FNC_MATERIAL_SPECULAR 
vec3 materialSpecular() {
    vec3 spec = vec3(0.04);
    return spec;
}
#define FNC_MATERIAL_EMISSIVE 
vec3 materialEmissive() {
    vec3 emission = vec3(0.0);
    return emission;
}
#define FNC_MATERIAL_OCCLUSION 
float materialOcclusion() {
    float occlusion = 1.0;
    return occlusion;
}

#define FNC_MATERIAL_NORMAL 
vec3 materialNormal() {
    vec3 normal = vec3(0.0, 0.0, 1.0);
    return normal;
}

#define FNC_SATURATE 
#define saturate(V) clamp(V, 0.0, 1.0)
#define TOMETALLIC_MIN_REFLECTANCE 0.04
#define FNC_TOMETALLIC 
float toMetallic(const in vec3 diffuse, const in vec3 specular, const in float maxSpecular) {
    float perceivedDiffuse = sqrt(0.299 * diffuse.r * diffuse.r + 0.587 * diffuse.g * diffuse.g + 0.114 * diffuse.b * diffuse.b);
    float perceivedSpecular = sqrt(0.299 * specular.r * specular.r + 0.587 * specular.g * specular.g + 0.114 * specular.b * specular.b);
    if (perceivedSpecular < TOMETALLIC_MIN_REFLECTANCE) {
        return 0.0;
    }
    float a = TOMETALLIC_MIN_REFLECTANCE;
    float b = perceivedDiffuse * (1.0 - maxSpecular) / (1.0 - TOMETALLIC_MIN_REFLECTANCE) + perceivedSpecular - 2.0 * TOMETALLIC_MIN_REFLECTANCE;
    float c = TOMETALLIC_MIN_REFLECTANCE - perceivedSpecular;
    float D = max(b * b - 4.0 * a * c, 0.0);
    return saturate((-b + sqrt(D)) / (2.0 * a));
}
float toMetallic(const in vec3 diffuse, const in vec3 specular) {
    float maxSpecula = max(max(specular.r, specular.g), specular.b);
    return toMetallic(diffuse, specular, maxSpecula);
}
#define FNC_MATERIAL_METALLIC 
float materialMetallic() {
    float metallic = 0.0;
    vec3 diffuse = materialAlbedo().rgb;
    vec3 specular = materialSpecular();
    metallic = toMetallic(diffuse, specular);
    return metallic;
}
#define FNC_MATERIAL_ROUGHNESS 
float materialRoughness() {
    float roughness = 0.05;
    return roughness;
}

#define FNC_TOSHININESS 
float toShininess(const in float roughness, const in float metallic) {
    float s = .95 - roughness * 0.5;
    s *= s;
    s *= s;
    return s * (80.0 + 160.0 * (1.0-metallic));
}
#define FNC_MATERIAL_SHININESS 
float materialShininess() {
    float shininess = 15.0;
    return shininess;
}
#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define STR_MATERIAL 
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
#define STR_MEDIUM 
struct Medium {
    vec3 scattering;
    vec3 absorption;
    float sdf;
};
#define RAYMARCH_MAP_FNC raymarchMap
#define RAYMARCH_VOLUME_MAP_FNC raymarchVolumeMap
#define FNC_RAYMARCH_MAP 
Material RAYMARCH_MAP_FNC( in vec3 pos );
Medium RAYMARCH_VOLUME_MAP_FNC( in vec3 pos );




#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define IOR_AIR 1.000293
#define IOR_ICE 1.31
#define IOR_WATER 1.333
#define IOR_WATER_RGB vec3(1.337, 1.333, 1.331)
#define IOR_GLYCERING 1.473
#define IOR_OIL 1.515
#define IOR_OIL_RGB vec3(1.530, 1.520, 1.516)
#define IOR_GLASS 1.5168
#define IOR_GLASS_RGB vec3(1.524, 1.517, 1.515)
#define IOR_GLASS_FLINT 1.69
#define IOR_GLASS_FLINT_RGB vec3(1.639, 1.627, 1.622)
#define IOR_SAPPHIRE 1.77
#define IOR_DIAMONG 2.42
#define SURFACE_POSITION vec3(0.0, 0.0, 0.0)
#define FNC_MATERIAL_NEW 
void materialNew(out Material _mat) {
    _mat.position = (SURFACE_POSITION).xyz;
    _mat.normal = materialNormal();
    _mat.sdf = RAYMARCH_MAX_DIST;
    _mat.valid = true;
    _mat.albedo = materialAlbedo();
    _mat.emissive = materialEmissive();
    _mat.roughness = materialRoughness();
    _mat.metallic = materialMetallic();
    _mat.reflectance = 0.5;
    _mat.ior = vec3(IOR_GLASS_RGB);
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
#define FNC_RAYMARCH_CAST 
Material raymarchCast( in vec3 ro, in vec3 rd ) {
    float tmin = RAYMARCH_MIN_DIST;
    float tmax = RAYMARCH_MAX_DIST;
    float t = tmin;
    Material m = materialNew();
    m.valid = false;
    for (int i = 0; i < RAYMARCH_SAMPLES; i++) {
        Material res = RAYMARCH_MAP_FNC(ro + rd * t);
        m = res;
        float dist = res.sdf;
        if (dist < RAYMARCH_MIN_HIT_DIST || t > tmax) {
            m.albedo.r = 1. - float(i) / float(RAYMARCH_SAMPLES - 1);
            m.valid = true;
            break;
        }
        res.sdf *= 0.5 + 0.1 * raymarchDither;
        t += res.sdf;
    }
    m.sdf = t;
    return m;
}
#define RAYMARCH_SOFTSHADOW_ITERATIONS 16
#define RAYMARCH_SHADOW_MIN_DIST RAYMARCH_MIN_HIT_DIST * 50.
#define RAYMARCH_SHADOW_SOLID_ANGLE 0.25



#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define RAYMARCH_SHADOW_MAX_DIST RAYMARCH_MAX_DIST
#define FNC_RAYMARCH_SOFTSHADOW 
float raymarchSoftShadow(vec3 ro, vec3 rd) {
    const float mint = RAYMARCH_SHADOW_MIN_DIST;
    const float maxt = RAYMARCH_SHADOW_MAX_DIST;
    const float w = RAYMARCH_SHADOW_SOLID_ANGLE;
    float res = 1.0;
    float t = mint;
    for (int i = 0; i < RAYMARCH_SOFTSHADOW_ITERATIONS; i++) {
        if (t >= maxt)
            break;
        float h = RAYMARCH_MAP_FNC(ro + t * rd).sdf;
        if (h < RAYMARCH_MIN_HIT_DIST)
            return 0.;
        res = min(res, h / (w * t));
        t += h;
        if (res < -1.0 || t > maxt)
            break;
    }
    res = max(res, -1.0);
    return res;
}
#define EIGHTH_PI 0.39269908169
#define QTR_PI 0.78539816339
#define HALF_PI 1.5707963267948966192313216916398
#define PI 3.1415926535897932384626433832795
#define TWO_PI 6.2831853071795864769252867665590
#define TAU 6.2831853071795864769252867665590
#define INV_PI 0.31830988618379067153776752674503
#define INV_SQRT_TAU 0.39894228040143267793994605993439
#define SQRT_HALF_PI 1.25331413732
#define PHI 1.618033988749894848204586834
#define EPSILON 0.0000001
#define GOLDEN_RATIO 1.6180339887
#define GOLDEN_RATIO_CONJUGATE 0.61803398875
#define GOLDEN_ANGLE 2.39996323
#define DEG2RAD (PI / 180.0)
#define RAD2DEG (180.0 / PI)
#define FNC_ROTATE2D 
mat2 rotate2d(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat2(c, s, -s, c);
}
#define FNC_ROTATE3DX 
mat3 rotate3dX(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(1.0,0.0,0.0),
                vec3(0.0,c,s),
                vec3(0.0,-s,c));
}
#define FNC_ROTATE3DY 
mat3 rotate3dY(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(c,0.,-s),
                vec3(0.,1.,0.),
                vec3(s,0.,c));
}
#define FNC_BOXSDF 
float boxSDF( vec3 p ) {
    vec3 d = abs(p);
    return min(max(d.x,max(d.y,d.z)),0.0) + length(max(d,0.0));
}
float boxSDF( vec3 p, vec3 b ) {
    vec3 d = abs(p) - b;
    return min(max(d.x,max(d.y,d.z)),0.0) + length(max(d,0.0));
}



#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define FNC_OPINTERSECTION 
float opIntersection( float d1, float d2 ) { return max(d1,d2); }
Material opIntersection(Material d1, Material d2) {
    if (d1.sdf > d2.sdf){
        return d1;
    } else {
        return d2;
    }
}
float opIntersection( float d1, float d2, float k ) {
    float h = saturate( 0.5 - 0.5*(d2-d1)/k );
    return mix( d2, d1, h ) + k*h*(1.0-h);
}
#define FNC_OPSUBSTRACTION 
float opSubtraction( float d1, float d2 ) { return max(-d1, d2); }
vec4 opSubtraction( vec4 d1, vec4 d2 ) { return (-d1.a > d2.a) ? -d1 : d2; }
float opSubtraction( float d1, float d2, float k ) {
    float h = clamp( 0.5 - 0.5*(d2+d1)/k, 0.0, 1.0 );
    return mix( d2, -d1, h ) + k*h*(1.0-h);
}
vec4 opSubtraction( vec4 d1, vec4 d2, float k ) {
    float h = clamp( 0.5 - 0.5*(d2.a+d1.a)/k, 0.0, 1.0 );
    vec4 result = mix( d2, -d1, h );
    result.a += k*h*(1.0-h);
    return result;
}



#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define FNC_OPUNION 
float opUnion( float d1, float d2 ) { return min(d1, d2); }
Material opUnion( Material d1, Material d2 ) {
    if (d1.sdf < d2.sdf) {
        return d1;
    } else {
        return d2;
    }
}
float opUnion( float d1, float d2, float k ) {
    float h = saturate( 0.5 + 0.5*(d2-d1)/k );
    return mix( d2, d1, h ) - k*h*(1.0-h);
}
vec4 opUnion( vec4 d1, vec4 d2, float k ) {
    float h = saturate( 0.5 + 0.5*(d2.a - d1.a)/k );
    vec4 result = mix(d2, d1, h);
    result.a -= k * h * (1.0 - h);
    return result;
}
#define FNC_SPHERESDF 
float sphereSDF(vec3 p) { return length(p); }
float sphereSDF(vec3 p, float s) { return sphereSDF(p) - s; }
#define FNC_ASPECT 
vec2 aspect(vec2 st, vec2 s) {
    st.x = st.x * (s.x / s.y);
    return st;
}
#define FNC_CART2POLAR 
vec2 cart2polar(in vec2 st) {
    return vec2(atan(st.y, st.x), length(st));
}
vec3 cart2polar( in vec3 st ) {
    float r = length(st);
    float phi = acos(st.z/r);
    float theta = atan(st.y, st.x);
    return vec3(r, phi, theta);
}
#define FNC_CENTER 
float center(float x) { return x * 2.0 - 1.0; }
vec2 center(vec2 v) { return v * 2.0 - 1.0; }
vec3 center(vec3 v) { return v * 2.0 - 1.0; }
#define FNC_POLAR2CART 
vec2 polar2cart(in vec2 polar) {
    return vec2(cos(polar.x), sin(polar.x)) * polar.y;
}
vec3 polar2cart( in float r, in float phi, in float theta) {
    float x = r * cos(theta) * sin(phi);
    float y = r * sin(theta) * sin(phi);
    float z = r * cos(phi);
    return vec3(x, y, z);
}

#define FNC_OPREPEAT_ADDITIONS 
float opRepeat( in float p, in float s ) {
    return mod(p+s*0.5,s)-s*0.5;
}
vec2 opRepeat( in vec2 p, in vec2 s ) {
    return mod(p+s*0.5,s)-s*0.5;
}
float windowGrille(vec3 pos, float height, float width, vec2 indexes)
{
    float randomness = random(indexes);
    vec3 p = pos;
    p.xy = opRepeat(p.xy, vec2(height * (0.6 + randomness * 0.4), width * (0.3 + randomness * 0.7)));
    float scene = boxSDF(p, vec3(windowGrilleThickness, width, windowGrilleDepth) * 2.);
    scene = opUnion(scene, boxSDF(p, vec3(height, windowGrilleThickness, windowGrilleDepth) * 2.));
    scene = opIntersection(scene, boxSDF(pos, vec3(height, width, windowGrilleDepth)));
    return scene;
}
float window(vec3 pos, float height, float width, vec2 indexes)
{
    float frame = boxSDF(pos, vec3(height, width, windowFrameDepth));
    frame = opSubtraction(boxSDF(pos, vec3(height - windowFrameArea, width - windowFrameArea, windowFrameDepth * 2.)), frame);
    float scene = windowGrille(pos, height, width, indexes);
    scene = opUnion(scene, frame);
    return scene;
}
float boxes(vec3 pos, vec2 indexes)
{
    float randomness1 = random(indexes);
    vec2 separation = vec2(
        cell * boxToroidalSeparation * (0.3 + randomness1),
        cell * boxPoloidalSeparation * (0.5 + randomness1)
    );
    float randomness2 = random(vec2(floor(pos.y / separation.x), floor(pos.z / separation.y)));
    vec3 p = pos;
    p.y = opRepeat(p.y - separation.x * 0.5, separation.x);
    p.z = opRepeat(p.z - separation.y * 0.5, separation.y);
    float randomizedHeight = boxHeight + 0.8 * randomness1 + randomness2;
    float scene = boxSDF(p, vec3(randomizedHeight, 0.1 + 0.2 * vec2(randomness1, randomness2)));
    scene = opIntersection(scene, boxSDF(pos, vec3(randomizedHeight, 0, 0) + cell * boxProportion));
    return scene;
}
float getCellIndexX(inout vec3 p)
{
    p.xz = cart2polar(p.xz);
    float angleIncrement = 1. / radius;
    float angle = p.x + angleIncrement;
    float x = floor(angle / (2. * angleIncrement));
    x = mix(x, abs(x), step(HALF_PI * radius, abs(x)));
    angle = mod(angle, 2. * angleIncrement) - angleIncrement;
    p.xz = polar2cart(vec2(angle, p.z));
    p.x -= radius;
    return x;
}
float cellSize = cell + thin;
float getCellIndexY(inout vec3 p)
{
    p.y += TIME * speed;
    float y = floor(p.y / cellSize);
    p.y = opRepeat(p.y - cellSize * 0.5, cellSize);
    return y;
}
vec2 getCellIndexes(inout vec3 p)
{
    return vec2(getCellIndexX(p), getCellIndexY(p));
}
Material raymarchMap(vec3 pos)
{
    vec3 cameraOffset = vec3(-4, 0, 0);
    vec3 pDonut = pos + cameraOffset;
    pDonut.xy += vec2(donut, radius);
    pDonut.xz = cart2polar(pDonut.xz);
    pDonut.x *= donut;
    pDonut.z -= donut;
    pDonut.zy *= rotate2d(-TIME * 0.05 * speed);
    pDonut.xyz = pDonut.zxy;
    vec3 p = pDonut;
    float scene = opUnion(1000., sphereSDF(vec3(p.x, 0, p.z), radius - height));
    p = pDonut;
    getCellIndexY(p);
    scene = opUnion(scene, opIntersection(abs(p.y) - thin, sphereSDF(vec3(p.x, 0, p.z), radius)));
    getCellIndexX(p);
    scene = opUnion(scene, opIntersection(abs(p.z) - thin, p.x));
    p = pDonut;
    p.xz *= rotate2d(-1. / radius);
    vec2 indexes = getCellIndexes(p);
    float windowHeight = 0.75;
    p.x += windowHeight * 1.5;
    float windowWidth = 0.5;
    scene = opSubtraction(boxSDF(p, vec3(windowHeight, thin + 0.06, windowWidth)), scene);
    scene = opUnion(scene, window(p.xzy, windowHeight, windowWidth, indexes));
    p = pDonut;
    p.y += cell * 0.5;
    indexes = getCellIndexes(p);
    windowHeight = 0.75;
    p.x += windowHeight * 1.25;
    windowWidth = 1.5;
    scene = opSubtraction(boxSDF(p, vec3(windowHeight, windowWidth, thin + 0.06)), scene);
    scene = opUnion(scene, window(p, windowHeight, windowWidth, indexes));
    p = pDonut;
    p.xz *= rotate2d(-1. / radius);
    p.y += cell * 0.5;
    indexes = getCellIndexes(p);
    p.x += height;
    scene = opUnion(scene, boxes(p, indexes));
    Material mat = materialNew();
    mat.position = pos;
    mat.sdf = scene;
    mat.albedo = vec4(0);
    mat.valid = false;
    return mat;
}
void main()
{
    vec2 uv = 0.5 * aspect(center(gl_FragCoord.xy / RENDERSIZE), RENDERSIZE);
    mat3 rotationMatrix = rotate3dY(yAxisRotation * DEG2RAD) * rotate3dX(-xAxisRotation * DEG2RAD);
    vec3 rayOrigin = vec3(cameraX, cameraY, cameraZ) * rotationMatrix;
    float fov = 1.0 / tan(RAYMARCH_CAMERA_FOV * DEG2RAD * 0.5);
    vec3 rayDirection = normalize(vec3(uv, fov)) * rotationMatrix;
    raymarchDither = random(uv + fract(TIME));
    Material res = raymarchCast(rayOrigin, rayDirection);
    if (res.valid) {
        vec3 light = polar2cart(lightRadius, lightPhi * DEG2RAD, lightTheta * DEG2RAD);
        float shadow = raymarchSoftShadow(res.position, normalize(light - res.position));
        gl_FragColor.rgb = vec3(sqrt(smoothstep(0., 0.5, res.albedo.r * shadow)));
        gl_FragColor.a = 1.;
    } else {
        gl_FragColor = backgroundColor;
    }
}
