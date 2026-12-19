/*{
    "CATEGORIES": [
        "Filter",
        "Generator"
    ],
    "CREDIT": "Shane <https://www.shadertoy.com/user/Shane>",
    "DESCRIPTION": "Transparent cube field, converted from <https://www.shadertoy.com/view/ll2SRy>",
    "INPUTS": [
        {
            "NAME": "inputImage",
            "TYPE": "image"
        },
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

// #define STRICT_RANDOM
#ifndef STRICT_RANDOM
#include "lygia/generative/random.glsl"
#else
vec3 random3(vec3 p) {
    return fract(vec3(2097152, 262144, 32768) * sin(dot(p, vec3(7, 157, 113))));
}
#endif
#include "lygia/lighting/material/new.glsl"
#include "lygia/lighting/material/zero.glsl"
#define RAYMARCH_SAMPLES 56
float distanceThreshold = 0.035;
#define RAYMARCH_MIN_DIST 0.
#define RAYMARCH_MAX_DIST 10.
#define RAYMARCH_MIN_HIT_DIST 0.
#define FNC_RAYMARCH_INCREMENT
float raymarchIncrement(Material res) {
    return max(abs(res.sdf) * rayIncrementFactor, distanceThreshold * (1. - rayIncrementFactor + rayIncrementOffset));
}
#define RAYMARCH_ABS_DIST
#include "lygia/lighting/raymarch/cast.glsl"
#include "lygia/math/cubic.glsl"
#include "lygia/math/rotate3dY.glsl"
#include "lygia/math/rotate3dZ.glsl"
#include "lygia/sdf/cubeSDF.glsl"
#include "lygia/sdf/opRepeat.glsl"
#include "lygia/sdf/opRound.glsl"
#include "lygia/space/aspect.glsl"
#include "lygia/space/center.glsl"


float t = RAYMARCH_MIN_DIST;
vec3 color = vec3(0);

Material raymarchMap(vec3 p)
{
    // Center offset to create a bit of disorder, which breaks the space up a
    // little.
    vec3 offset = random3(floor(p)) * offsetFactor;

    p -= 0.5 * sdfSeparation;
    p = opRepeat(p + offset, vec3(sdfSeparation));

    Material mat = materialNew();
    mat.sdf = opRound(cubeSDF(p, sdfSize) * 0.95, (sdfSize - dot(p, p)) * roundness);

    // Normalized distance from the surface threshold value to our current isosurface value.
    float normalizedDistance = (distanceThreshold - abs(mat.sdf) * 15. / 16.) / distanceThreshold;

    // If we're within the surface threshold, accumulate some color.
    if (normalizedDistance > 0.) {
        // Smoothly interpolate the accumulated surface distance value, then apply some
        // basic falloff (fog, if you prefer) using the camera to surface distance t.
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

    // Swivel the unit ray to look around the scene.
    rd = rotate3dZ(TIME * rotationSpeedZ) * rotate3dY(TIME * rotationSpeedY) * rd;

    // Unit ray jitter is another way to hide artifacts. It can also trick the viewer into believing
    // something hard core, like global illumination, is happening. :)
    rd *= 0.985 + random3(rd) * 0.03;

    raymarchCast(ro, rd);

    // I'm virtually positive color doesn't drop below zero, but just to be safe...
    color = max(color, 0.);

    if (colorize) {
        // Mixing the greytone color and some firey orange with a sinusoidal pattern that
        // was completely made up on the spot.
        color = mix(
            color,
            pow(color.x * vec3(1.5, 1, 1), vec3(1, 2.5, 12)),
            dot(sin(rd.yzx * 8. + sin(rd.zxy * 8.)), vec3(1./6.)) + 0.4
        );

        // Doing the same again, but this time mixing in some green. I might have gone overboard
        // applying this step. Commenting it out probably looks more sophisticated.
        color = mix(
            color,
            vec3(color.r*color.r * 0.85, color.r, color.r*color.r * 0.3),
            dot(sin(rd.yzx * 4. + sin(rd.zxy * 4.)), vec3(1./6.)) + 0.25
        );
    }

    // Presenting the color to the screen -- Note that there isn't any gamma correction. That
    // was a style choice.
    gl_FragColor = vec4(max(color, 0.), 1);
}
