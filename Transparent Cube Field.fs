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
            "NAME": "colorize",
            "LABEL": "Colorize",
            "TYPE": "bool",
            "DEFAULT": true
        }
    ],
    "ISFVSN": "2"
}*/
// #define STRICT_RANDOM
/*
contributors: ["Patricio Gonzalez Vivo", "David Hoskins", "Inigo Quilez"]
description: Pass a value and get some random normalize value between 0 and 1
use: float random[2|3](<float|vec2|vec3> value)
options:
    - RANDOM_HIGHER_RANGE: for working with a range over 0 and 1
    - RANDOM_SINLESS: Use sin-less random, which tolerates bigger values before producing pattern. From https://www.shadertoy.com/view/4djSRW
    - RANDOM_SCALE: by default this scale if for number with a big range. For producing good random between 0 and 1 use bigger range
examples:
    - /shaders/generative_random.frag
license:
    - MIT License (MIT) Copyright 2014, David Hoskins
*/
#define RANDOM_SCALE vec4(443.897, 441.423, .0973, .1099)
#define FNC_RANDOM 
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
/*
contributors: Patricio Gonzalez Vivo
description: returns a 3x3 rotation matrix
use: <mat3> rotate3dY(<float> radians)
license:
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Prosperity License - https://prosperitylicense.com/versions/3.0.0
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Patron License - https://lygia.xyz/license
*/
#define FNC_ROTATE3DY 
mat3 rotate3dY(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(c,0.,-s),
                vec3(0.,1.,0.),
                vec3(s,0.,c));
}
/*
contributors: Patricio Gonzalez Vivo
description: returns a 3x3 rotation matrix
use: <mat3> rotate3dZ(<float> radians)
license:
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Prosperity License - https://prosperitylicense.com/versions/3.0.0
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Patron License - https://lygia.xyz/license
*/
#define FNC_ROTATE3DZ 
mat3 rotate3dZ(const in float r){
    float c = cos(r);
    float s = sin(r);
    return mat3(vec3(c,s,0.),
                vec3(-s,c,0.),
                vec3(0.,0.,1.));
}
/*
contributors:  Inigo Quiles
description: generate the SDF of a box
use: <float> boxSDF( in <vec3> pos [, in <vec3> borders ] ) 
*/
#define FNC_BOXSDF 
float boxSDF( vec3 p ) {
    vec3 d = abs(p);
    return min(max(d.x,max(d.y,d.z)),0.0) + length(max(d,0.0));
}
float boxSDF( vec3 p, vec3 b ) {
    vec3 d = abs(p) - b;
    return min(max(d.x,max(d.y,d.z)),0.0) + length(max(d,0.0));
}

/*
description: generate the SDF of a cube
use: <float> cubeSDF( in <vec3> pos, in <float> size ) 
*/
#define FNC_CUBESDF 
float cubeSDF(vec3 p, float s) { return boxSDF(p, vec3(s)); }
/*
contributors:  Inigo Quiles
description: repeat operation for 2D/3D SDFs 
use: <vec4> opElongate( in <vec3> p, in <vec3> h )
*/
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
/*
contributors:  Inigo Quiles
description: round SDFs 
use: <float> opRound( in <float> d, <float> h ) 
*/
#define FNC_OPROUND 
float opRound( in float d, in float h ) {
    return d - h;
}
/*
contributors: Patricio Gonzalez Vivo
description: 'Fix the aspect ratio of a space keeping things squared for you.'
use: <vec2> aspect(<vec2> st, <vec2> st_size)
examples:
    - https://raw.githubusercontent.com/patriciogonzalezvivo/lygia_examples/main/draw_shapes.frag
license:
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Prosperity License - https://prosperitylicense.com/versions/3.0.0
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Patron License - https://lygia.xyz/license
*/
#define FNC_ASPECT 
vec2 aspect(vec2 st, vec2 s) {
    st.x = st.x * (s.x / s.y);
    return st;
}
/*
contributors: Patricio Gonzalez Vivo
description: "It center the coordinates from 0 to 1 to -1 to 1\nSo the center goes\
    \ from 0.5 to 0.0. \n"
use: <float|vec2|vec3> center(<float|vec2|vec3> st)
examples:
    - https://raw.githubusercontent.com/patriciogonzalezvivo/lygia_examples/main/draw_shapes.frag
license:
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Prosperity License - https://prosperitylicense.com/versions/3.0.0
    - Copyright (c) 2021 Patricio Gonzalez Vivo under Patron License - https://lygia.xyz/license
*/
#define FNC_CENTER 
float center(float x) { return x * 2.0 - 1.0; }
vec2 center(vec2 v) { return v * 2.0 - 1.0; }
vec3 center(vec3 v) { return v * 2.0 - 1.0; }
float map(vec3 p)
{
    // Center offset to create a bit of disorder, which breaks the space up a
    // little.
    vec3 offset = random3(floor(p)) * offsetFactor;
    p -= 0.5 * sdfSeparation;
    p = opRepeat(p + offset, vec3(sdfSeparation));
    return opRound(cubeSDF(p, sdfSize) * 0.95, (sdfSize - dot(p, p)) * roundness);
}
void main()
{
    // Screen coordinates.
    vec2 uv = 0.5 * aspect(center(gl_FragCoord.xy / RENDERSIZE), RENDERSIZE);
    // Unit direction ray. The last term is one of many ways to fish-lens the camera.
    // For a regular view, set "rd.z" to something like "0.5."
    vec3 rd = normalize(vec3(uv, (1. - dot(uv, uv)*.5)*.5)); // Fish lens, for that 1337, but tryhardish, demo look. :)
    // There are a few ways to hide artifacts and inconsistencies. Making things go fast is one of them. :)
    // Ray origin, scene color, and surface postion vector.
    vec3 ro = vec3(0, 0, TIME * cameraVelocityZ), col = vec3(0), sp;
    // Swivel the unit ray to look around the scene.
    rd = rotate3dZ(TIME * rotationSpeedZ) * rotate3dY(TIME * rotationSpeedY) * rd;
    // Unit ray jitter is another way to hide artifacts. It can also trick the viewer into believing
    // something hard core, like global illumination, is happening. :)
    rd *= 0.985 + random3(rd)*.03;
    // Ray distance, bail out layer number, surface distance and normalized accumulated distance.
    float t=0., layers=0., d, aD;
    // Surface distance threshold. Smaller numbers give a sharper object. I deliberately
    // wanted some blur, so bumped it up slightly.
    float thD = .035; // + smoothstep(-0.2, 0.2, sin(TIME*0.75 - 3.14159*0.4))*0.025;
    // Only a few iterations seemed to be enough. Obviously, more looks better, but is slower.
    for(int i=0; i<56; i++) {
        // Break conditions. Anything that can help you bail early usually increases frame rate.
        if(layers>15. || col.x>1. || t>10.)
            break;
        // Current ray postion. Slightly redundant here, but sometimes you may wish to reuse
        // it during the accumulation stage.
        sp = ro + rd*t;
        d = map(sp); // Distance to nearest point in the cube field.
        // If we get within a certain distance of the surface, accumulate some surface values.
        // Values further away have less influence on the total.
        //
        // aD - Accumulated distance. I interpolated aD on a whim (see below), because it seemed
        // to look nicer.
        //
        // 1/.(1. + t*t*.25) - Basic distance attenuation. Feel free to substitute your own.
        // Normalized distance from the surface threshold value to our current isosurface value.
        aD = (thD-abs(d)*15./16.)/thD;
        // If we're within the surface threshold, accumulate some color.
        // Two "if" statements in a shader loop makes me nervous. I don't suspect there'll be any
        // problems, but if there are, let us know.
        if(aD>0.) {
            // Smoothly interpolate the accumulated surface distance value, then apply some
            // basic falloff (fog, if you prefer) using the camera to surface distance, "t."
            col += aD*aD*(3. - 2.*aD)/(1. + t*t*.25)*.2;
            layers++;
        }
        // Kind of weird the way this works. I think not allowing the ray to hone in properly is
        // the very thing that gives an even spread of values. The figures are based on a bit of
        // knowledge versus trial and error. If you have a faster computer, feel free to tweak
        // them a bit.
        t += max(abs(d)*.7, thD*1.5);
    }
    // I'm virtually positive "col" doesn't drop below zero, but just to be safe...
    col = max(col, 0.);
    if (colorize) {
        // Mixing the greytone color and some firey orange with a sinusoidal pattern that
        // was completely made up on the spot.
        col = mix(col, pow(col.x*vec3(1.5, 1, 1), vec3(1, 2.5, 12)),
                  dot(sin(rd.yzx*8. + sin(rd.zxy*8.)), vec3(.1666)) + .4);
        // Doing the same again, but this time mixing in some green. I might have gone overboard
        // applying this step. Commenting it out probably looks more sophisticated.
        col = mix(col, vec3(col.x*col.x*.85, col.x, col.x*col.x*.3),
                  dot(sin(rd.yzx*4. + sin(rd.zxy*4.)), vec3(.1666)) + .25);
    }
    // Presenting the color to the screen -- Note that there isn't any gamma correction. That
    // was a style choice.
    gl_FragColor = vec4(max(col, 0.), 1);
}
