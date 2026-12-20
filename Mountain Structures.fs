/*{
    "CATEGORIES": [
        "Generator"
    ],
    "CREDIT": "Poisson <https://www.shadertoy.com/user/Poisson>",
    "DESCRIPTION": "Path-traced Menger sponge, converted from <https://www.shadertoy.com/view/ctsSzH>",
    "INPUTS": [
        {
            "NAME": "inputImage",
            "TYPE": "image"
        },
        {
            "NAME": "scale",
            "LABEL": "Scale",
            "TYPE": "float",
            "DEFAULT": 0.6,
            "MAX": 50,
            "MIN": -50
        },
        {
            "NAME": "xRotation",
            "LABEL": "x-axis rotation",
            "TYPE": "float",
            "DEFAULT": 114.5915590262,
            "MAX": 360,
            "MIN": 0
        },
        {
            "NAME": "yRotation",
            "LABEL": "y-axis rotation",
            "TYPE": "float",
            "DEFAULT": 57.2957795131,
            "MAX": 360,
            "MIN": 0
        },
        {
            "NAME": "maxDistance",
            "LABEL": "Maximum distance",
            "TYPE": "float",
            "DEFAULT": 12,
            "MAX": 50,
            "MIN": 12
        },
        {
            "NAME": "feedback",
            "LABEL": "Feedback amount",
            "TYPE": "float",
            "DEFAULT": 1,
            "MAX": 1,
            "MIN": 0
        },
        {
            "NAME": "cameraX",
            "LABEL": "Camera x-coordinate",
            "TYPE": "float",
            "DEFAULT": -1,
            "MAX": 5,
            "MIN": -5
        },
        {
            "NAME": "cameraY",
            "LABEL": "Camera y-coordinate",
            "TYPE": "float",
            "DEFAULT": 0.9,
            "MAX": 5,
            "MIN": -5
        },
        {
            "NAME": "cameraZ",
            "LABEL": "Camera z-coordinate",
            "TYPE": "float",
            "DEFAULT": 1.6,
            "MAX": 5,
            "MIN": -5
        },
        {
            "NAME": "fogDensity",
            "LABEL": "Fog density",
            "TYPE": "float",
            "DEFAULT": 0.001,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "mainColor",
            "LABEL": "Main color",
            "TYPE": "color",
            "DEFAULT": [0.72, 0.81, 0.9, 1]
        },
        {
            "NAME": "backgroundColor",
            "LABEL": "Background color",
            "TYPE": "color",
            "DEFAULT": [0.6, 0.8, 1, 1]
        },
        {
            "NAME": "lightRadius",
            "LABEL": "Light distance",
            "TYPE": "float",
            "DEFAULT": 2.4494897428,
            "MIN": 0,
            "MAX": 200
        },
        {
            "NAME": "lightPhi",
            "LABEL": "Light phi (degrees)",
            "TYPE": "float",
            "DEFAULT": 65.9051574479,
            "MIN": 0,
            "MAX": 180
        },
        {
            "NAME": "lightTheta",
            "LABEL": "Light theta (degrees)",
            "TYPE": "float",
            "DEFAULT": 26.5650511771,
            "MIN": 0,
            "MAX": 360
        },
        {
            "NAME": "lightDirectionRandomization",
            "LABEL": "Light direction randomization",
            "TYPE": "float",
            "DEFAULT": 0.1,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "darkenAmount",
            "LABEL": "Darken amount",
            "TYPE": "float",
            "DEFAULT": 1.1,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "enableBloom",
            "LABEL": "Enable bloom",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "NAME": "bloomSpread",
            "LABEL": "Bloom spread",
            "TYPE": "float",
            "DEFAULT": 4,
            "MAX": 100,
            "MIN": 0
        }
    ],
    "ISFVSN": "2",
    "PASSES": [
        {
            "TARGET": "lastData",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {

        }
    ]
}*/
// This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
// Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.
#define FNC_BLENDDARKEN 
float blendDarken(in float base, in float blend) { return min(blend,base); }
vec3 blendDarken(in vec3 base, in vec3 blend) {
    return vec3(blendDarken(base.r, blend.r),
                blendDarken(base.g, blend.g),
                blendDarken(base.b, blend.b));
}
vec3 blendDarken(in vec3 base, in vec3 blend, in float opacity) { return (blendDarken(base, blend) * opacity + base * (1. - opacity)); }
#define GAMMA 0.4545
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
#define FNC_SATURATE 
#define saturate(V) clamp(V, 0.0, 1.0)
#define FNC_TONEMAPACES 
vec3 tonemapACES(vec3 v) {
    const float a = 2.51;
    const float b = 0.03;
    const float c = 2.43;
    const float d = 0.59;
    const float e = 0.14;
    return saturate((v*(a*v+b))/(v*(c*v+d)+e));
}
vec4 tonemapACES(in vec4 v) {
    return vec4(tonemapACES(v.rgb), v.a);
}
#define RANDOM_HIGHER_RANGE 
#define RANDOM_SINLESS 
#define RANDOM_SCALE vec4(.1031, .1030, .0973, .1099)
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
#define RAYMARCH_BACKGROUND vec3(0)
#define RAYMARCH_SAMPLES 256
#define RAYMARCH_MIN_DIST 0.
#define RAYMARCH_MAX_DIST maxDistance
#define RAYMARCH_MIN_HIT_DIST 0.001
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
        float dist = res.sdf;
        if (dist < RAYMARCH_MIN_HIT_DIST || t > tmax) {
            m.valid = true;
            break;
        }
        m = res;
        t += res.sdf;
    }
    if ( t > tmax )
        m.valid = false;
    m.sdf = t;
    return m;
}
#define FOG_DENSITY fogDensity
#define FOG_COLOR_COOL backgroundColor.rgb
#define FOG_FALLOFF 0.0
#define FOG_COLOR_WARM vec3(1.0, 0.9, 0.7)
#define FNC_RAYMARCH_FOG 
vec3 raymarchFog(in vec3 col,
                in float t) {
    float fogAmount = 1.0 - exp(-t * FOG_DENSITY);
    return mix(col, FOG_COLOR_COOL, fogAmount);
}
vec3 raymarchColorFog(in vec3 col,
                      in float t,
                      in vec3 rd,
                      in vec3 lig) {
    float fogAmount = 1.0 - exp(-t * FOG_DENSITY);
    float sunAmount = max(dot(rd, lig), 0.0);
    vec3 fogColor = mix(FOG_COLOR_COOL, FOG_COLOR_WARM, pow(sunAmount, 8.0));
    return mix(col, fogColor, fogAmount);
}
vec3 raymarchHeightFog( in vec3 col,
                        in float t,
                        in vec3 ro,
                        in vec3 rd) {
    float fogAmount = (FOG_DENSITY / FOG_FALLOFF) * exp(-ro.y * FOG_FALLOFF) * (1.0 - exp(-t * rd.y * FOG_FALLOFF)) / rd.y;
    return mix(col, FOG_COLOR_COOL, saturate(fogAmount));
}
vec3 raymarchFog(in vec3 col, in float t, in vec3 ro, in vec3 rd){
    if (FOG_DENSITY > 0.0 && FOG_FALLOFF > 0.0) {
        return raymarchHeightFog(col, t, ro, rd);
    }
    else if (FOG_DENSITY > 0.0) {
            return raymarchFog(col, t);
    }
    else {
        return col;
    }
}



#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define RAYMARCH_NORMAL_OFFSET 0.0001
#define FNC_RAYMARCH_NORMAL 
vec3 raymarchNormal(vec3 pos, vec2 pixel) {
   vec2 offset = vec2(1.0, -1.0) * pixel;
   return normalize( offset.xyy * RAYMARCH_MAP_FNC( pos + offset.xyy ).sdf +
                     offset.yyx * RAYMARCH_MAP_FNC( pos + offset.yyx ).sdf +
                     offset.yxy * RAYMARCH_MAP_FNC( pos + offset.yxy ).sdf +
                     offset.xxx * RAYMARCH_MAP_FNC( pos + offset.xxx ).sdf );
}
vec3 raymarchNormal(vec3 pos, float e) {
   vec2 offset = vec2(1.0, -1.0) * e;
   return normalize( offset.xyy * RAYMARCH_MAP_FNC( pos + offset.xyy ).sdf +
                     offset.yyx * RAYMARCH_MAP_FNC( pos + offset.yyx ).sdf +
                     offset.yxy * RAYMARCH_MAP_FNC( pos + offset.yxy ).sdf +
                     offset.xxx * RAYMARCH_MAP_FNC( pos + offset.xxx ).sdf );
}
vec3 raymarchNormal( in vec3 pos ) {
   return raymarchNormal(pos, RAYMARCH_NORMAL_OFFSET);
}
#define RAYMARCH_SHADOW_MIN_DIST 0.
#define RAYMARCH_SHADOW_MAX_DIST 4.
#define RAYMARCH_SHADOW_SOLID_ANGLE 0.



#define RENDER_RAYMARCHING 
#define SHADING_MODEL_CLEAR_COAT 
#define RAYMARCH_SOFTSHADOW_ITERATIONS 64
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
        t += clamp(h, RAYMARCH_SHADOW_MIN_DIST, RAYMARCH_SHADOW_MAX_DIST);
        if (h < RAYMARCH_MIN_HIT_DIST) {
            res = 0.;
            break;
        }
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
#define FNC_CUBIC 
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
#define FNC_POW3 
float pow3(const in float v) { return v * v * v; }
vec2 pow3(const in vec2 v) { return v * v * v; }
vec3 pow3(const in vec3 v) { return v * v * v; }
vec4 pow3(const in vec4 v) { return v * v * v; }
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
#define FNC_ASPECT 
vec2 aspect(vec2 st, vec2 s) {
    st.x = st.x * (s.x / s.y);
    return st;
}
#define FNC_CENTER 
float center(float x) { return x * 2.0 - 1.0; }
vec2 center(vec2 v) { return v * 2.0 - 1.0; }
vec3 center(vec3 v) { return v * 2.0 - 1.0; }
#define LOOK_AT_RIGHT_HANDED 
#define FNC_LOOKAT 
mat3 lookAt(vec3 forward, vec3 up) {
    vec3 zaxis = normalize(forward);
    vec3 xaxis = normalize(cross(zaxis, up));
    vec3 yaxis = cross(xaxis, zaxis);
    return mat3(xaxis, yaxis, zaxis);
}
mat3 lookAt(vec3 eye, vec3 target, vec3 up) {
    vec3 forward = normalize(target - eye);
    return lookAt(forward, up);
}
mat3 lookAt(vec3 eye, vec3 target, float roll) {
    vec3 up = vec3(sin(roll), cos(roll), 0.0);
    return lookAt(eye, target, up);
}
mat3 lookAt(vec3 forward) {
    return lookAt(forward, vec3(0.0, 1.0, 0.0));
}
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
#define BLOOM_QUALITY 8
#define FNC_BLOOM 
vec3 bloom(sampler2D tex, float bloomSpread, float lod)
{
    vec2 pos = gl_FragCoord.xy / RENDERSIZE;
    vec4 bloom = vec4(0);
    for (int y = -BLOOM_QUALITY; y <= BLOOM_QUALITY; y++)
    for (int x = -BLOOM_QUALITY; x <= BLOOM_QUALITY; x++) {
        bloom += textureLod(tex, pos + (vec2(x, y) / RENDERSIZE) * bloomSpread, lod);
    }
    return (bloom / bloom.a).rgb;
}
#define MENGERSPONGE_TRANSFORM(fi,st) rotate3dY(-fi * yRotation * DEG2RAD) * rotate3dX(fi * xRotation * DEG2RAD) * st;
#define FNC_RECTSDF 
float rectSDF(vec2 p, vec2 b, float r) {
    vec2 d = abs(p - 0.5) * 4.2 - b + vec2(r);
    return min(max(d.x, d.y), 0.0) + length(max(d, 0.0)) - r;
}
float rectSDF(vec2 p, float b, float r) {
    return rectSDF(p, vec2(b), r);
}
float rectSDF(in vec2 st, in vec2 s) {
        st = st * 2.0 - 1.0;
    return max( abs(st.x / s.x),
                abs(st.y / s.y) );
}
float rectSDF(in vec2 st, in float s) {
    return rectSDF(st, vec2(s) );
}
float rectSDF(in vec2 st) {
    return rectSDF(st, vec2(1.0));
}
#define FNC_CROSSSDF 
float crossSDF(in vec2 st, in float s) {
    vec2 size = vec2(.25, s);
    return min(rectSDF(st.xy, size.xy),
               rectSDF(st.xy, size.yx));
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
#define FNC_CUBESDF 
float cubeSDF(vec3 p, float s) { return boxSDF(p, vec3(s)); }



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
#define FNC_OPREPEAT 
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
#define FNC_MMIN 
float mmin(const float v) { return v; }
float mmin(in float a, in float b) { return min(a, b); }
float mmin(in float a, in float b, in float c) { return min(a, min(b, c)); }
float mmin(in float a, in float b, in float c, in float d) { return min(min(a,b), min(c, d)); }
float mmin(const vec2 v) { return min(v.x, v.y); }
float mmin(const vec3 v) { return mmin(v.x, v.y, v.z); }
float mmin(const vec4 v) { return mmin(v.x, v.y, v.z, v.w); }

#define FNC_CROSSSDF_ADDITIONS 
float crossSDF(vec3 st) {
    vec3 d = abs(st);
    return mmin(max(d.x, d.y), max(d.y, d.z), max(d.x, d.z)) - 1.;
}
#define MENGERSPONGE_ITERATIONS 6
#define FNC_MENGERSPONGESDF 
float mengerSpongeSDF( in vec3 st, in float scale, in float initialDistance ) {
    float dist = initialDistance;
    for (int i = 0; i < MENGERSPONGE_ITERATIONS; i++) {
        st = MENGERSPONGE_TRANSFORM(float(i), st);
        vec3 r = opRepeat(st, vec3(2. / scale)) * scale;
        scale *= 3.;
        dist = opIntersection(dist, -crossSDF(r * 3.) / scale);
    }
    return dist;
}
float mengerSpongeSDF( in vec3 st, in float scale ) {
    return mengerSpongeSDF(st, scale, cubeSDF(st, 1.));
}
float mengerSpongeSDF( in vec3 st ) {
    return mengerSpongeSDF(st, 1.);
}
float seed;
vec2 random2(void)
{
    return random2(seed += 0.1);
}
vec3 random3(void)
{
    return random3(seed += 0.1);
}
vec3 randomUnitVector(void)
{
    return normalize(center(random3()));
}
Material raymarchMap(vec3 pos)
{
    Material mat = materialNew();
    mat.position = pos;
    mat.sdf = min(mengerSpongeSDF(pos, scale, pos.y), RAYMARCH_MAX_DIST);
    return mat;
}
vec3 render(vec3 rayOrigin, vec3 rayDirection)
{
    vec3 lightDirection = normalize(polar2cart(lightRadius, lightPhi * DEG2RAD, lightTheta * DEG2RAD) + lightDirectionRandomization * randomUnitVector());
    Material res = raymarchCast(rayOrigin, rayDirection);
    float dist = res.sdf;
    vec3 color;
    if (res.valid) {
        color = vec3(0);
        vec3 emit = vec3(1);
        vec3 ro = rayOrigin;
        vec3 rd = rayDirection;
        for (int i = 0; i < 5; i++) {
            float t = res.sdf;
            vec3 p = ro + rd * t;
            vec3 n = raymarchNormal(p);
            ro = p + n * 0.002;
            rd = normalize(n + randomUnitVector());
            emit *= mainColor.rgb;
            float dif = saturate(dot(n, lightDirection));
            dif *= raymarchSoftShadow(ro, lightDirection);
            color += emit * dif;
            res = raymarchCast(ro, rd);
            if (!res.valid)
                break;
        }
    } else {
        color = backgroundColor.rgb;
    }
    color = raymarchColorFog(color, pow3(dist), rayDirection, lightDirection);
    return color;
}
void main()
{
    if (PASSINDEX == 0)
    {
        seed = TIME + dot(sin(gl_FragCoord.xy), vec2(453.712, 983.234));
        vec2 antiAliasingOffset = random2() - 0.5;
        vec2 pos = 0.5 * aspect(center((gl_FragCoord.xy + antiAliasingOffset) / RENDERSIZE), RENDERSIZE);
        vec3 rayOrigin = vec3(cameraX, cameraY, cameraZ);
        mat3 lookAtMatrix = lookAt(rayOrigin, vec3(0), vec3(0, 1, 0));
        vec3 rayDirection = lookAtMatrix * normalize(vec3(pos, 1.5));
        float focalDistance = raymarchCast(rayOrigin, lookAtMatrix[2]).sdf;
        vec3 focalPlane = rayOrigin + rayDirection * focalDistance;
        rayOrigin += randomUnitVector() * 0.05;
        rayDirection = normalize(focalPlane - rayOrigin);
        gl_FragColor = vec4(render(rayOrigin, rayDirection), 1);
        if (FRAMEINDEX > 0)
            gl_FragColor += IMG_THIS_PIXEL(lastData) * feedback;
    }
    else
    {
        vec4 data = IMG_THIS_PIXEL(lastData);
        vec3 color = data.rgb / data.a;
        color = gamma2linear(color);
        color = blendDarken(vec3(1), color, darkenAmount);
        if (enableBloom)
            color += 0.4 * bloom(lastData, bloomSpread, 4.);
        color = cubic(saturate(color));
        color = tonemapACES(color);
        gl_FragColor = vec4(color, 1);
    }
}
