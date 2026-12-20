/*{
    "CATEGORIES": [
        "Generator"
    ],
    "CREDIT": "loicvdb <https://github.com/loicvdb>",
    "DESCRIPTION": "Path tracing with global illumination, converted from <https://www.shadertoy.com/view/Wt3XRX>",
    "INPUTS": [
        {
            "NAME": "cameraRotationSpeed",
            "LABEL": "Camera rotation speed",
            "TYPE": "float",
            "DEFAULT": 0.2,
            "MIN": -1,
            "MAX": 1
        },
        {
            "NAME": "cameraZ",
            "LABEL": "Camera z-coordinate",
            "TYPE": "float",
            "DEFAULT": -10,
            "MAX": 20,
            "MIN": -20
        },
        {
            "NAME": "cameraFocalDistance",
            "LABEL": "Camera focal distance",
            "TYPE": "float",
            "DEFAULT": 7.5,
            "MAX": 80,
            "MIN": 0
        },
        {
            "NAME": "sdfScale",
            "LABEL": "Scale",
            "TYPE": "float",
            "DEFAULT": 2.4844999942,
            "MIN": 0,
            "MAX": 200
        },
        {
            "NAME": "sdfRadius",
            "LABEL": "Radius",
            "TYPE": "float",
            "DEFAULT": 0.0600780218,
            "MIN": 0,
            "MAX": 200
        },
        {
            "NAME": "sdfRotationFactor",
            "LABEL": "Rotation factor",
            "TYPE": "float",
            "DEFAULT": 0.2,
            "MIN": -5,
            "MAX": 5
        },
        {
            "NAME": "spacing",
            "LABEL": "Spacing",
            "TYPE": "float",
            "DEFAULT": 2,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "repetition",
            "LABEL": "Repetitions",
            "TYPE": "float",
            "DEFAULT": 1,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "objectColor",
            "LABEL": "Object color",
            "TYPE": "color",
            "DEFAULT": [1, 1, 1, 1]
        },
        {
            "NAME": "colorBandMix",
            "LABEL": "Color mix",
            "TYPE": "float",
            "DEFAULT": 0,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "colorBandSize",
            "LABEL": "Color band size",
            "TYPE": "float",
            "DEFAULT": 0.1,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "lightColor",
            "LABEL": "Light color",
            "TYPE": "color",
            "DEFAULT": [1, 1, 1, 1]
        },
        {
            "NAME": "lightGain",
            "LABEL": "Light gain",
            "TYPE": "float",
            "DEFAULT": 6,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "lightRadius",
            "LABEL": "Light radius",
            "TYPE": "float",
            "DEFAULT": 0.02,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "lightDistance",
            "LABEL": "Light distance",
            "TYPE": "float",
            "DEFAULT": 1,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "lightPhi",
            "LABEL": "Light phi (degrees)",
            "TYPE": "float",
            "DEFAULT": 180,
            "MIN": 0,
            "MAX": 180
        },
        {
            "NAME": "lightTheta",
            "LABEL": "Light theta (degrees)",
            "TYPE": "float",
            "DEFAULT": 0,
            "MIN": 0,
            "MAX": 360
        },
        {
            "NAME": "anisotropy",
            "LABEL": "Anisotropy",
            "TYPE": "float",
            "DEFAULT": 0.4,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "fogRange",
            "LABEL": "Fog range",
            "TYPE": "float",
            "DEFAULT": 13,
            "MIN": 0,
            "MAX": 20
        },
        {
            "NAME": "fogDensity",
            "LABEL": "Fog density",
            "TYPE": "color",
            "DEFAULT": [0.0025, 0.0045, 0.006, 1]
        },
        {
            "NAME": "depthOfFieldMinimum",
            "LABEL": "Depth of field minimum",
            "TYPE": "float",
            "DEFAULT": 0.3,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "previousPixelDistance",
            "LABEL": "Previous pixel distance",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0,
            "MAX": 10
        },
        {
            "NAME": "previousPixelAcceptance",
            "LABEL": "Previous pixel acceptance",
            "TYPE": "float",
            "DEFAULT": 1.5,
            "MIN": 0,
            "MAX": 10
        }
    ],
    "ISFVSN": "2",
    "PASSES": [
        {
            "TARGET": "bufferA",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {
            "TARGET": "bufferB",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {
            "TARGET": "bufferC",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {
            "TARGET": "bufferD",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {

        }
    ]
}*/
// This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
// Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.
vec3 tonemapACES(vec3 v) {
    const float a = 2.51;
    const float b = 0.03;
    const float c = 2.43;
    const float d = 0.59;
    const float e = 0.14;
    return clamp((v*(a*v+b))/(v*(c*v+d)+e), 0.0, 1.0);
}
vec4 tonemapACES(in vec4 v) {
    return vec4(tonemapACES(v.rgb), v.a);
}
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
float henyeyGreenstein(const in float mu) {
    return max(0.0, (1.0 - 0.76*0.76) / ((4. + 3.1415926535897932384626433832795) * pow(1.0 + 0.76*0.76 - 2.0 * 0.76 * mu, 1.5)));
}
float henyeyGreenstein(float mu, float g) {
    float gg = g * g;
    return (1.0 / (4.0 * 3.1415926535897932384626433832795)) * ((1.0 - gg) / pow(1.0 + gg - 2.0 * g * mu, 1.5));
}
float henyeyGreenstein(float mu, float g, float dual_lobe_weight) {
    return mix(henyeyGreenstein( mu, -g), henyeyGreenstein(mu, g), dual_lobe_weight);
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
struct Medium {
    vec3 scattering;
    vec3 absorption;
    float sdf;
};
Material raymarchMap( in vec3 pos );
Medium raymarchVolumeMap( in vec3 pos );




void materialNew(out Material _mat) {
    _mat.position = (vec3(0.0, 0.0, 0.0)).xyz;
    _mat.normal = materialNormal();
    _mat.sdf = 80.0;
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
vec2 hammersley(uint index, int numSamples) {
    const float tof = 0.5 / float(0x80000000U);
    uint bits = index;
    bits = (bits << 16u) | (bits >> 16u);
    bits = ((bits & 0x55555555u) << 1u) | ((bits & 0xAAAAAAAAu) >> 1u);
    bits = ((bits & 0x33333333u) << 2u) | ((bits & 0xCCCCCCCCu) >> 2u);
    bits = ((bits & 0x0F0F0F0Fu) << 4u) | ((bits & 0xF0F0F0F0u) >> 4u);
    bits = ((bits & 0x00FF00FFu) << 8u) | ((bits & 0xFF00FF00u) >> 8u);
    return vec2(float(index) / float(numSamples), float(bits) * tof);
}
vec3 hemisphereCosSample(vec2 u) {
    float phi = 2.0 * 3.1415926535897932384626433832795 * u.x;
    float cosTheta2 = 1.0 - u.y;
    float cosTheta = sqrt(cosTheta2);
    float sinTheta = sqrt(1.0 - cosTheta2);
    return vec3(cos(phi) * sinTheta, sin(phi) * sinTheta, cosTheta);
}
float lengthSq(in vec2 v) { return dot(v, v); }
float lengthSq(in vec3 v) { return dot(v, v); }
float lengthSq(in vec4 v) { return dot(v, v); }
mat3 rotate3dX(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(1.0,0.0,0.0),
                vec3(0.0,c,s),
                vec3(0.0,-s,c));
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
float sum( float v ) { return v; }
float sum( vec2 v ) { return v.x+v.y; }
float sum( vec3 v ) { return v.x+v.y+v.z; }
float sum( vec4 v ) { return v.x+v.y+v.z+v.w; }
float sphereSDF(vec3 p) { return length(p); }
float sphereSDF(vec3 p, float s) { return sphereSDF(p) - s; }
vec2 aspect(vec2 st, vec2 s) {
    st.x = st.x * (s.x / s.y);
    return st;
}
float center(float x) { return x * 2.0 - 1.0; }
vec2 center(vec2 v) { return v * 2.0 - 1.0; }
vec3 center(vec3 v) { return v * 2.0 - 1.0; }
vec2 polar2cart(in vec2 polar) {
    return vec2(cos(polar.x), sin(polar.x)) * polar.y;
}
vec3 polar2cart( in float r, in float phi, in float theta) {
    float x = r * cos(theta) * sin(phi);
    float y = r * sin(theta) * sin(phi);
    float z = r * cos(phi);
    return vec3(x, y, z);
}
mat3 tbn(vec3 t, vec3 b, vec3 n) {
    return mat3(t, b, n);
}
mat3 tbn(vec3 n, vec3 up) {
    vec3 t = normalize(cross(up, n));
    vec3 b = cross(n, t);
    return tbn(t, b, n);
}
float uncenter(float v) { return v * 0.5 + 0.5; }
vec2 uncenter(vec2 v) { return v * 0.5 + 0.5; }
vec3 uncenter(vec3 v) { return v * 0.5 + 0.5; }



vec3 raymarchNormal(vec3 pos, vec2 pixel) {
   vec2 offset = vec2(1.0, -1.0) * pixel;
   return normalize( offset.xyy * raymarchMap( pos + offset.xyy ).sdf +
                     offset.yyx * raymarchMap( pos + offset.yyx ).sdf +
                     offset.yxy * raymarchMap( pos + offset.yxy ).sdf +
                     offset.xxx * raymarchMap( pos + offset.xxx ).sdf );
}
vec3 raymarchNormal(vec3 pos, float e) {
   vec2 offset = vec2(1.0, -1.0) * e;
   return normalize( offset.xyy * raymarchMap( pos + offset.xyy ).sdf +
                     offset.yyx * raymarchMap( pos + offset.yyx ).sdf +
                     offset.yxy * raymarchMap( pos + offset.yxy ).sdf +
                     offset.xxx * raymarchMap( pos + offset.xxx ).sdf );
}
vec3 raymarchNormal( in vec3 pos ) {
   return raymarchNormal(pos, 0.015);
}
int seed = 1;
const int a = 0x343fd;
const int c = 0x269ec3;
const int randBitMask = 0x7fff;
int rand(void)
{
    seed = seed * a + c;
    return (seed >> 16) & randBitMask;
}
float frand(void)
{
    return float(rand()) / float(randBitMask);
}
void srand(int s)
{
    seed = s;
}
int hash(int n)
{
    n = (n << 13) ^ n;
    return n * (n * n * 15731 + 789221) + 1376312589;
}
struct FocusedCamera {
    vec3 pos;
    vec3 rot;
    mat3 rotationMatrix;
    float focalLength;
    float focalDistance;
    float aperture;
};
void cameraSetRotation(inout FocusedCamera camera, vec3 rot) {
    camera.rot = rot;
    camera.rotationMatrix = rotate3dZ(rot.z) * rotate3dX(rot.x) * rotate3dY(rot.y);
}
FocusedCamera cameraAtTime(float time) {
    float phase = time * cameraRotationSpeed;
    FocusedCamera camera;
    cameraSetRotation(camera, vec3(-cos(phase * 2.) / 6., 1. + phase + sin(phase) / 4., -0.5));
    camera.pos = vec3(0, 0, cameraZ) * camera.rotationMatrix;
    camera.focalLength = 1.;
    camera.focalDistance = cameraFocalDistance;
    camera.aperture = 0.025;
    return camera;
}
vec3 camera_uv2dir(FocusedCamera camera, vec2 uv) {
    return normalize(vec3(uv, camera.focalLength)) * camera.rotationMatrix;
}
vec2 camera_pos2uv(FocusedCamera camera, vec3 pos) {
    vec3 dir = normalize(pos - camera.pos) * inverse(camera.rotationMatrix);
    return dir.xy * camera.focalLength / dir.z;
}
Material raymarchMap(in vec3 pos) {
    vec3 rotationAngles = vec3(-15., 10.5, -6.) * sdfRotationFactor;
    mat3 rotationMatrix = rotate3dZ(rotationAngles.z) * rotate3dX(rotationAngles.x) * rotate3dY(rotationAngles.y);
    vec4 initialPosition = vec4(pos.xyz * rotationMatrix, 1);
    vec4 p = initialPosition;
    for (int i = 0; i < 7; i++) {
        p.xyz = p.xyz - spacing * clamp(p.xyz, -repetition, repetition);
        p.xyz = -p.xyz;
        p /= max(min(lengthSq(p.xyz), repetition), sdfRadius);
        p *= sdfScale;
        if (i < 3)
            p.xyz *= rotationMatrix;
        p += initialPosition;
    }
    p.xyz /= p.w;
    Material mat = materialNew();
    mat.albedo = objectColor;
    mat.emissive = vec3(0);
    if (fract(initialPosition.x) < colorBandSize) {
        mat.albedo.rgb = mix(mat.albedo.rgb, vec3(0.2), colorBandMix);
        mat.emissive = mix(mat.emissive, uncenter(normalize(p.xyz)) * 10., colorBandMix);
    }
    mat.sdf = sphereSDF(
        p.xyz,
        abs(sdfScale - 1.) / p.w + pow(sdfScale, float(1 - 7))
    );
    return mat;
}
float directLightMinDist(in vec3 ro, in vec3 rd) {
    float t = raymarchMap(ro).sdf;
    return t + raymarchMap(ro + rd * t).sdf;
}
Material raymarchCastDirect( in vec3 ro, in vec3 rd ) { float tmin = directLightMinDist(ro, rd); float tmax = 80.0; float t = tmin; Material m = materialNew(); m.valid = false; for (int i = 0; i < 128; i++) { Material res = raymarchMap(ro + rd * t); res.valid = false; float dist = res.sdf; if (dist < 0.015) { m.valid = true; break; } if (t > tmax) break; m = res; t += res.sdf; } m.sdf = t; return m; }
float raymarchShadow(vec3 ro, vec3 rd) {
    const float mint = 0.;
    const float maxt = 80.0;
    float res = 1.0;
    float t = mint;
    for (int i = 0; i < 32; i++) {
        float h = raymarchMap(ro + t * rd).sdf;
        if (h < 0.015) {
            res = 0.;
            break;
        }
        if (t > maxt)
            break;
        res = min(res, asin(h / length(rd * t)));
        t -= h * 2.5;
    }
    return res;
}
vec3 lightDirection;
vec3 directLight(vec3 pos, vec3 normal) {
    float light = -dot(normal, lightDirection);
    if (light < 0.)
        return vec3(0);
    float shadow = raymarchShadow(pos, lightDirection);
    return lightColor.rgb * lightGain * light * clamp(min(shadow, lightRadius) / lightRadius, 0., 1.);
}
Material raymarchCastIndirect( in vec3 ro, in vec3 rd ) { float tmin = 0.; float tmax = 80.0; float t = tmin; Material m = materialNew(); m.valid = false; for (int i = 0; i < 32; i++) { Material res = raymarchMap(ro + rd * t); res.valid = false; float dist = res.sdf; if (dist < 0.015) { m.valid = true; break; } if (t > tmax) break; m = res; t += res.sdf; } m.sdf = t; return m; }
vec3 sampleIndirectLight(vec3 pos) {
    vec3 normal = raymarchNormal(pos);
    vec3 light = vec3(0);
    vec3 absorption = vec3(1);
    for (int i = 0; i < 1; i++) {
        vec3 up = (abs(normal.x) > abs(normal.z)) ? vec3(0, 0, 1) : vec3(1, 0, 0);
        vec3 dir = tbn(normal, up) * hemisphereCosSample(vec2(frand(), 1. - frand()));
        Material res = raymarchCastIndirect(pos, dir);
        if (!res.valid) {
            light += absorption * lightColor.rgb * lightGain * fogDensity.rgb * 8. * 3.1415926535897932384626433832795*3.1415926535897932384626433832795 * henyeyGreenstein(dot(dir, -lightDirection), anisotropy);
            break;
        }
        pos += dir * res.sdf;
        normal = raymarchNormal(pos);
        pos -= (2. * 0.015 - raymarchMap(pos).sdf) * dir;
        light += absorption * (res.emissive + res.albedo.rgb * directLight(pos, normal));
        absorption *= res.albedo.rgb;
    }
    return light;
}
vec2 unaspect(vec2 st, vec2 s) {
    st.x = st.x * (s.y / s.x);
    return st;
}
vec4 previousSample(vec4 data) {
    vec2 previous_uv = camera_pos2uv(cameraAtTime(TIME - TIMEDELTA), data.xyz);
    vec2 previousFragCoord = uncenter(2. * unaspect(previous_uv, RENDERSIZE)) * RENDERSIZE;
    vec2 minFragCoord;
    float minDist = 80.0;
    for (int y = -1; y <= 1; y++)
    for (int x = -1; x <= 1; x++) {
        vec2 fragCoord = previousFragCoord + previousPixelDistance * vec2(x, y);
        if (!(fragCoord.x < 0. && fragCoord.x > RENDERSIZE.x &&
              fragCoord.y < 0. && fragCoord.y > RENDERSIZE.y)) {
            vec4 prevData = IMG_NORM_PIXEL(bufferA, fragCoord / RENDERSIZE);
            float dist = length(prevData - data);
            if (dist < minDist) {
                minFragCoord = fragCoord;
                minDist = dist;
            }
        }
    }
    FocusedCamera camera = cameraAtTime(TIME);
    if (minDist < previousPixelAcceptance / RENDERSIZE.y * length(data.xyz - camera.pos) / camera.focalLength)
        return IMG_NORM_PIXEL(bufferC, minFragCoord / RENDERSIZE);
    return vec4(0);
}
void main()
{
    lightDirection = normalize(polar2cart(lightDistance, lightPhi * (3.1415926535897932384626433832795 / 180.0), lightTheta * (3.1415926535897932384626433832795 / 180.0)));
    if (PASSINDEX == 0)
    {
        gl_FragColor = IMG_THIS_PIXEL(bufferB);
    }
    else if (PASSINDEX == 1)
    {
        vec2 uv = 0.5 * aspect(center(gl_FragCoord.xy / RENDERSIZE), RENDERSIZE);
        FocusedCamera camera = cameraAtTime(TIME);
        vec3 rayOrigin = camera.pos;
        vec3 rayDirection = camera_uv2dir(camera, uv);
        Material res = raymarchCastDirect(rayOrigin, rayDirection);
        if (res.valid) {
            for (int i = 0; i < 3; i++) {
                res.sdf -= 2. * 0.015 - raymarchMap(rayOrigin + rayDirection * res.sdf).sdf;
            }
            gl_FragColor = vec4(rayOrigin + rayDirection * res.sdf, 1);
        } else {
            gl_FragColor = vec4(0);
        }
    }
    else if (PASSINDEX == 2)
    {
        seed = int(sum(gl_FragCoord.xy)) + FRAMEINDEX;
        vec4 data = IMG_THIS_PIXEL(bufferB);
        bool valid = data.w > 0.;
        if (valid) {
            vec3 indirectLight = vec3(0);
            for (float i = 0.; i < 1.; i++) {
                indirectLight += sampleIndirectLight(data.xyz);
            }
            indirectLight /= 1.;
            gl_FragColor = previousSample(data);
            if (gl_FragColor.a <= 150.)
                gl_FragColor.a += 1.;
            indirectLight = clamp(indirectLight, 0., gl_FragColor.a * 0.1);
            gl_FragColor.rgb = mix(gl_FragColor.rgb, indirectLight, 1. / gl_FragColor.a);
        } else {
            gl_FragColor = vec4(lightColor.rgb * lightGain * fogDensity.rgb, 1);
        }
    }
    else if (PASSINDEX == 3)
    {
        FocusedCamera camera = cameraAtTime(TIME);
        vec4 data = IMG_THIS_PIXEL(bufferB);
        vec4 color = IMG_THIS_PIXEL(bufferC);
        color.a = length(camera.pos - data.xyz);
        float fogStepDistance;
        bool valid = data.w > 0.;
        if (valid) {
            Material res = raymarchMap(data.xyz);
            color.rgb = res.emissive + res.albedo.rgb * (color.rgb + directLight(data.xyz, raymarchNormal(data.xyz)));
            fogStepDistance = min(fogRange, color.a);
        } else {
            fogStepDistance = fogRange;
        }
        fogStepDistance /= float(8);
        vec2 uv = 0.5 * aspect(center(gl_FragCoord.xy / RENDERSIZE), RENDERSIZE);
        vec3 dir = camera_uv2dir(camera, uv);
        vec3 fogStepAbsorption = exp(-fogDensity.rgb * fogStepDistance);
        vec3 fogStepColor = (1. - fogStepAbsorption) * 3.1415926535897932384626433832795*3.1415926535897932384626433832795 * henyeyGreenstein(dot(dir, -lightDirection), anisotropy);
        vec3 volumeAbsorption = vec3(1);
        vec3 volumeColor = vec3(0);
        float t = fogStepDistance * random(gl_FragCoord.xy / 1024.);
        for (int i = 0; i < 8; i++) {
            volumeAbsorption *= fogStepAbsorption;
            volumeColor += fogStepColor * volumeAbsorption * directLight(camera.pos + dir * t, -lightDirection);
            t += fogStepDistance;
        }
        color.rgb = color.rgb * volumeAbsorption + volumeColor;
        gl_FragColor = color;
    }
    else
    {
        vec4 color = vec4(0);
        FocusedCamera camera = cameraAtTime(TIME);
        float scaledAperture = RENDERSIZE.y * camera.aperture;
        float rd = scaledAperture * depthOfFieldMinimum;
        int ird = int(ceil(rd - 0.5));
        for (int y = -ird; y <= ird; y++) {
            int ln = int(ceil(sqrt(rd*rd - float(y*y)) - 0.5));
            for (int x = -ln; x <= ln; x++) {
                vec4 p = texelFetch(bufferD, ivec2(clamp(gl_FragCoord.xy + vec2(x, y), vec2(0), RENDERSIZE - 1.)), 0);
                float dof = min(abs(p.a - camera.focalDistance) / p.a, depthOfFieldMinimum) * scaledAperture;
                p.a = 1.;
                p *= clamp(dof - length(vec2(x, y)) + 0.5, 0., 1.) / (dof*dof + 0.5);
                color += p;
            }
        }
        color /= color.a;
        gl_FragColor = vec4(tonemapACES(color.rgb), 1);
    }
}
