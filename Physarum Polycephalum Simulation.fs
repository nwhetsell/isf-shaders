/*{
    "CATEGORIES": [
        "Filter",
        "Generator"
    ],
    "CREDIT": "Mykhailo Moroz <https://www.shadertoy.com/user/michael0884>",
    "DESCRIPTION": "Voronoi particle tracking to simulate dynamics of slime mold, converted from <https://www.shadertoy.com/view/tlKGDh>",
    "INPUTS": [
        {
            "NAME": "inputImage",
            "TYPE": "image"
        },
        {
            "NAME": "inputImageAmount",
            "LABEL": "Input image amount",
            "TYPE": "float",
            "DEFAULT": 0,
            "MIN": 0,
            "MAX": 1
        },
        {
            "NAME": "decayInputImage",
            "LABEL": "Decay input image",
            "TYPE": "bool",
            "DEFAULT": true
        },
        {
            "NAME": "restart",
            "LABEL": "Restart",
            "TYPE": "event"
        },
        {
            "NAME": "mouse",
            "TYPE": "point2D",
            "DEFAULT": [0.8, 0.05],
            "MIN": [0, 0],
            "MAX": [1, 1]
        },
        {
            "NAME": "simulationSpeed",
            "LABEL": "Simulation speed",
            "TYPE": "float",
            "DEFAULT": 0.25,
            "MAX": 1,
            "MIN": 0
        },
        {
            "NAME": "trailSize",
            "LABEL": "Trail size",
            "TYPE": "float",
            "DEFAULT": 1.4,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "trailDecay",
            "LABEL": "Trail decay",
            "TYPE": "float",
            "DEFAULT": 0.15,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "particleSpeed",
            "LABEL": "Particle speed",
            "TYPE": "float",
            "DEFAULT": 6,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "particleSpeedRandomness",
            "LABEL": "Particle speed randomness",
            "TYPE": "float",
            "DEFAULT": 0.1,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "particleMaxSearchRadius",
            "LABEL": "Particle max. search radius",
            "TYPE": "float",
            "DEFAULT": 5,
            "MAX": 10,
            "MIN": 1
        },
        {
            "NAME": "particleCloneFactor",
            "LABEL": "Particle clone factor",
            "TYPE": "float",
            "DEFAULT": 1,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "particleCloneDistance",
            "LABEL": "Particle clone distance",
            "TYPE": "float",
            "DEFAULT": 10,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "sensorDistance",
            "LABEL": "Sensor distance",
            "TYPE": "float",
            "DEFAULT": 10,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "sensorStrength",
            "LABEL": "Sensor strength",
            "TYPE": "float",
            "DEFAULT": 10,
            "MAX": 100,
            "MIN": 0
        },
        {
            "NAME": "sensorAngle",
            "LABEL": "Sensor angle (radians)",
            "TYPE": "float",
            "DEFAULT": 0.3,
            "MAX": 6,
            "MIN": 0
        },
        {
            "NAME": "sensedDirectionFactor",
            "LABEL": "Sensed direction factor",
            "TYPE": "float",
            "DEFAULT": 3,
            "MAX": 10,
            "MIN": 1
        },
        {
            "NAME": "radiusFactor",
            "LABEL": "Radius factor",
            "TYPE": "float",
            "DEFAULT": 0,
            "MAX": 10,
            "MIN": 0
        },
        {
            "NAME": "blurProportion",
            "LABEL": "Blur proportion",
            "TYPE": "float",
            "DEFAULT": 0.9,
            "MAX": 1,
            "MIN": 0
        }
    ],
    "ISFVSN": "2",
    "PASSES": [
        {
            "TARGET": "particles",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {
            "TARGET": "trails",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {
            "TARGET": "diffuseTrails",
            "PERSISTENT": true,
            "FLOAT": true
        },
        {

        }
    ]
}*/
// This file may include code from LYGIA (https://github.com/patriciogonzalezvivo/lygia).
// Visit https://github.com/nwhetsell/isf-shaders for commented code and license information.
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
#define FNC_GAUSSIAN 
float gaussian(float d, float s) { return exp(-(d*d) / (2.0 * s*s)); }
float gaussian( vec2 d, float s) { return exp(-( d.x*d.x + d.y*d.y) / (2.0 * s*s)); }
float gaussian( vec3 d, float s) { return exp(-( d.x*d.x + d.y*d.y + d.z*d.z ) / (2.0 * s*s)); }
float gaussian( vec4 d, float s) { return exp(-( d.x*d.x + d.y*d.y + d.z*d.z + d.w*d.w ) / (2.0 * s*s)); }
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
#define FLT_MAX 3.402823466e+38
#define SQRT1_2 0.7071067811865475244008443621048
#define SCALE_PARTICLE(PARTICLE) 
#define UNSCALE_PARTICLE(PARTICLE) 
#define INITIAL_PARTICLE_DENSITY 2.
vec2 wrapToRenderSize(vec2 position)
{
    return mod(position, RENDERSIZE);
}
void main()
{
    vec2 position = gl_FragCoord.xy;
    if (PASSINDEX == 0)
    {
        float scaledSensorDistance = sensorDistance;
        float scaledSensorStrength = sensorStrength;
        if (length(mouse.xy) > 0.) {
            scaledSensorDistance *= mouse.x;
            scaledSensorStrength *= mouse.y;
        }
        vec4 particle = IMG_PIXEL(particles, position);
        UNSCALE_PARTICLE(particle);
        vec2 halfSize = 0.5 * RENDERSIZE;
        for (float radius = 1.; radius <= particleMaxSearchRadius; radius += 1.) {
            const int positionOffsetCount = 4;
            vec2 positionOffsets[positionOffsetCount];
            positionOffsets[0] = vec2(-radius, 0);
            positionOffsets[1] = vec2( radius, 0);
            positionOffsets[2] = vec2( 0, -radius);
            positionOffsets[3] = vec2( 0, radius);
            for (int i = 0; i < positionOffsetCount; i++) {
                vec4 neighbor = IMG_PIXEL(particles, wrapToRenderSize(position + positionOffsets[i]));
                UNSCALE_PARTICLE(neighbor);
                float neighborDistance = length(wrapToRenderSize(neighbor.xy - position + halfSize) - halfSize);
                float particleDistance = length(wrapToRenderSize(particle.xy - position + halfSize) - halfSize);
                if (neighborDistance < particleDistance) {
                    particle = neighbor;
                }
            }
        }
        particle.xy = wrapToRenderSize(particle.xy);
        if (length(particle.xy - position) > particleCloneDistance) {
            particle.xy += particleCloneFactor * (random2(position) - 0.5);
        }
        vec2 sensorCounterclockwisePosition = particle.xy + polar2cart(vec2(particle.z + sensorAngle, scaledSensorDistance));
        vec2 sensorClockwisePosition = particle.xy + polar2cart(vec2(particle.z - sensorAngle, scaledSensorDistance));
        float sensedDirection = IMG_NORM_PIXEL(trails, sensorCounterclockwisePosition / RENDERSIZE).x -
                                IMG_NORM_PIXEL(trails, sensorClockwisePosition / RENDERSIZE).x;
        particle.z += simulationSpeed * scaledSensorStrength * tanh(sensedDirectionFactor * sensedDirection);
        vec2 particleVelocity = polar2cart(vec2(particle.z, particleSpeed)) + particleSpeedRandomness * (random2(particle.xy + TIME) - 0.5);
        particle.xy += simulationSpeed * particleVelocity;
        particle.xy = wrapToRenderSize(particle.xy);
        if (radiusFactor > 0.) {
            float minDimension = radiusFactor * min(halfSize.x, halfSize.y);
            if (length(halfSize - particle.xy) > minDimension) {
                particle.xy = minDimension * normalize(particle.xy - halfSize) + halfSize;
                particle.z += PI;
            }
        }
        if (FRAMEINDEX < 1 || restart) {
            particle.xy = vec2(
                INITIAL_PARTICLE_DENSITY * round(position.x / INITIAL_PARTICLE_DENSITY),
                INITIAL_PARTICLE_DENSITY * round(position.y / INITIAL_PARTICLE_DENSITY)
            );
            particle.zw = random2(particle.xy) - 0.5;
        }
        SCALE_PARTICLE(particle);
        gl_FragColor = particle;
    }
    else if (PASSINDEX == 1)
    {
        vec4 trail = IMG_PIXEL(trails, position);
        vec3 dx = vec3(-1, 0, 1);
        vec4 laplacian = IMG_PIXEL(trails, position + dx.xy) +
                         IMG_PIXEL(trails, position + dx.yx) +
                         IMG_PIXEL(trails, position + dx.zy) +
                         IMG_PIXEL(trails, position + dx.yz) -
                         4. * IMG_PIXEL(trails, position);
        trail += simulationSpeed * laplacian;
        vec4 particle = IMG_PIXEL(particles, position);
        UNSCALE_PARTICLE(particle);
        float depositRate = gaussian(position - particle.xy, trailSize * SQRT1_2);
        if (decayInputImage) {
            depositRate += inputImageAmount * length(IMG_PIXEL(inputImage, position).rgb);
        }
        trail += simulationSpeed * depositRate;
        trail -= simulationSpeed * trailDecay * trail;
        if (FRAMEINDEX < 1 || restart) {
            trail = vec4(0);
        }
        if (decayInputImage) {
            gl_FragColor = trail;
        } else {
            gl_FragColor = mix(trail, IMG_PIXEL(inputImage, position), inputImageAmount);
        }
    }
    else if (PASSINDEX == 2)
    {
        gl_FragColor = blurProportion * IMG_PIXEL(diffuseTrails, position) + (1. - blurProportion) * IMG_PIXEL(trails, position);
        if (FRAMEINDEX < 1 || restart) {
            gl_FragColor = vec4(0);
        }
    }
    else
    {
        vec4 diffuseTrail = 2.5 * IMG_PIXEL(diffuseTrails, position);
        gl_FragColor = vec4(sin(diffuseTrail.xyz * vec3(1, 1.2, 1.5)), 1);
    }
}
