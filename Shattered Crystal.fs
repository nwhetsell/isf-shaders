/*{
    "CATEGORIES": [
        "Generator"
    ],
    "CREDIT": "Hyeve <https://www.shadertoy.com/user/Hyeve>",
    "DESCRIPTION": "Converted from <https://www.shadertoy.com/view/ssXcR2>",
    "INPUTS": [
        {
            "NAME": "objectColor",
            "LABEL": "Object Color",
            "TYPE": "color",
            "DEFAULT": [0.5, 0.5, 0.8, 1]
        },
        {
            "NAME": "backgroundColor",
            "LABEL": "Background Color",
            "TYPE": "color",
            "DEFAULT": [0.3, 0.45, 0.7, 1]
        },
        {
            "NAME": "baseSubsurfaceColor",
            "LABEL": "Base Subsurface Color",
            "TYPE": "color",
            "DEFAULT": [0.5, 0.4, 0.6, 1]
        },
        {
            "NAME": "objectSize",
            "LABEL": "Box Size",
            "TYPE": "float",
            "DEFAULT": 2,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "subsurfaceSize",
            "LABEL": "Subsurface Size",
            "TYPE": "float",
            "DEFAULT": 1.2,
            "MAX": 100,
            "MIN": 0
        }
    ],
    "ISFVSN": "2"
}*/
// This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
// Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.
#define FNC_ROTATE2D 
mat2 rotate2d(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat2(c, s, -s, c);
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
#define FNC_ASPECT 
vec2 aspect(vec2 st, vec2 s) {
    st.x = st.x * (s.x / s.y);
    return st;
}
#define FNC_CENTER 
float center(float x) { return x * 2.0 - 1.0; }
vec2 center(vec2 v) { return v * 2.0 - 1.0; }
vec3 center(vec3 v) { return v * 2.0 - 1.0; }
float sh(vec3 p, float d, float a, float s, float o)
{
    for (float i = 0.; i < 9.; i++) {
        p.xy *= rotate2d(a);
        p.xz *= rotate2d(a * 0.5);
        p.yz *= rotate2d(a + a);
        float c = mod(i, 3.) == 0. ? p.x : mod(i, 3.) == 1. ? p.y : p.z;
        c = abs(c - o) - s;
        d = max(d, -c);
    }
    return d;
}
float time = 0.;
vec4 subsurfaceColor = vec4(0, 0, 0, 1);
vec4 glowColor = vec4(0, 0, 0, 0);
float objectTransmission = 0.;
float indexOfRefraction = 0.;
float mp(vec3 p)
{
    p.xz *= rotate2d(time * 0.03 + 1.);
    p.yz *= rotate2d(time * 0.05 + 0.5);
    float d = boxSDF(p, vec3(objectSize)) - 0.1;
    float c = boxSDF(p, vec3(subsurfaceSize));
    d = sh(p, d, sin(time * 0.01 + 0.3) * 3., (cos(time * 0.1) * 0.5 + 0.5) * 0.5 + 0.008, 0.4);
    float sceneDistance = d;
    glowColor.rgb += 0.001 / (0.001 + d*d) * normalize(p*p) * 0.008;
    if (sceneDistance < 0.001) {
        subsurfaceColor = pow(c, 3.) * baseSubsurfaceColor;
        indexOfRefraction = 1.5 + c * 0.1;
        objectTransmission = 0.8 - c * 0.2;
    }
    return sceneDistance;
}
void tr(vec3 rayOrigin, vec3 originalRayDirection, float transparencyInversion, out float currentDistance)
{
    currentDistance = 0.;
    for (float i = 0.; i < 222.; i++) {
        float sceneDistance = mp(rayOrigin + originalRayDirection * currentDistance);
        sceneDistance *= transparencyInversion;
        currentDistance += sceneDistance;
        if (sceneDistance < 0.00005 || currentDistance > 16.)
            break;
    }
}
vec3 nm(vec3 currentRayPosition)
{
    mat3 k = mat3(currentRayPosition, currentRayPosition, currentRayPosition) - mat3(.0001);
    return normalize(mp(currentRayPosition) - vec3(mp(k[0]), mp(k[1]), mp(k[2])));
}
vec4 px(vec3 currentRayPosition, vec3 currentRayNormal, vec3 currentRayDirection, float currentDistance)
{
    vec4 currentColor;
    if (currentDistance > 16.) {
        currentColor = backgroundColor + length(currentRayDirection * currentRayDirection) * 0.2 + glowColor;
    } else {
        vec3 l = vec3(0.7, 0.4, 0.9);
        float df = length(currentRayNormal * l);
        float fr = pow(1. - df, 2.) * 0.5;
        float sp = (1. - length(cross(currentRayDirection, currentRayNormal))) * 0.2;
        float ao = min(mp(currentRayPosition + currentRayNormal * 0.5) - 0.5, 0.3) * 0.3;
        currentColor = objectColor * (df + fr + subsurfaceColor) + fr + sp + ao + glowColor;
    }
    return currentColor;
}
void main()
{
    time = mod(TIME + 19., 120.);
    vec2 uv = 0.5 * aspect(center(gl_FragCoord.xy / RENDERSIZE), RENDERSIZE);
    vec3 rayOrigin = vec3(0, 0 , -8);
    vec3 originalRayDirection = normalize(vec3(uv, 1));
    float currentTransmission = 1.;
    float transparencyInversion = 1.;
    vec4 finalColor = vec4(0);
    for (int i = 0; i < 6 * 2; i++) {
        float currentDistance;
        tr(rayOrigin, originalRayDirection, transparencyInversion, currentDistance);
        vec3 currentRayPosition = rayOrigin + originalRayDirection * currentDistance;
        vec3 currentRayNormal = nm(currentRayPosition);
        vec3 currentRayDirection = originalRayDirection;
        rayOrigin = currentRayPosition - currentRayNormal * (0.01 * transparencyInversion);
        originalRayDirection = refract(currentRayDirection, currentRayNormal * transparencyInversion, transparencyInversion > 0. ? 1. / indexOfRefraction : indexOfRefraction);
        if (length(originalRayDirection) == 0.)
            originalRayDirection = reflect(currentRayDirection, currentRayNormal * transparencyInversion);
        vec4 currentColor = px(currentRayPosition, currentRayNormal, currentRayDirection, currentDistance);
        transparencyInversion *= -1.;
        if (transparencyInversion < 0.)
            finalColor = mix(finalColor, currentColor, currentTransmission);
        currentTransmission *= objectTransmission;
        if (currentTransmission <= 0. || currentDistance > 128.)
            break;
    }
    gl_FragColor = finalColor;
}
