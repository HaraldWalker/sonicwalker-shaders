/*{
    "CREDIT": "by Harald Walker",
    "CATEGORIES": [
        "Generator"
    ],
    "DESCRIPTION": "Social media notification bubbles (heart / thumbs up / smiley) that pop up, drift, blur and fade out. Transparent background so the bubbles can be overlaid on other layers",
    "INPUTS": [
        {
            "NAME": "speed",
            "LABEL": "Speed",
            "TYPE": "float",
            "DEFAULT": 1.0,
            "MIN": 0.0,
            "MAX": 4.0
        },
        {
            "NAME": "size",
            "LABEL": "Size",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "density",
            "LABEL": "Density",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "lifetime",
            "LABEL": "Duration",
            "TYPE": "float",
            "DEFAULT": 3.0,
            "MIN": 0.5,
            "MAX": 10.0
        },
        {
            "NAME": "colorShift",
            "LABEL": "Color Shift",
            "TYPE": "float",
            "DEFAULT": 0.0,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "icon",
            "LABEL": "Icon",
            "TYPE": "float",
            "DEFAULT": 0.0,
            "MIN": 0.0,
            "MAX": 3.0
        },
        {
            "NAME": "blur",
            "LABEL": "Blur",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
        }
    ],
    "ISFVSN": 2.0
}
*/

/*
 * Copyright (c) Harald Walker / Sonic Walker
 * https://github.com/HaraldWalker/sonicwalker-shaders
 *
 * Licensed under CC BY-NC-SA 4.0
 * https://creativecommons.org/licenses/by-nc-sa/4.0/
 *
 * You may use the visual output of this shader freely.
 * If you profit from it, consider supporting the artist:
 * https://www.sonicwalker.com
 */

// Social Popups - ISF version
// Social media notification bubbles (heart / thumbs up / smiley) that pop up,
// drift, blur and fade out. Three depth layers. Background is transparent so
// the bubbles can be overlaid on other layers.
// icon values: 0 = Heart, 1 = Thumbs Up, 2 = Smiley, 3 = Random Mix

// ---------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------

float dot2(vec2 v) { return dot(v, v); }

vec3 hash33(vec3 p) {
    p = vec3(dot(p, vec3(127.1, 311.7,  74.7)),
             dot(p, vec3(269.5, 183.3, 246.1)),
             dot(p, vec3(113.5, 271.9, 124.6)));
    return fract(sin(p) * 43758.5453123);
}

float smin(float a, float b, float k) {
    float h = clamp(0.5 + 0.5 * (b - a) / k, 0.0, 1.0);
    return mix(b, a, h) - k * h * (1.0 - h);
}

// union join that survives heavy blur: a min-union field stays shallow in the
// overlap of the two parts (shows as a seam), while a wide smooth-min smears
// the join outward (shows as a pyramid halo). So blend both: tight fillet
// outside (true skirt), smooth blend inside (fused join), switching across the
// shape boundary.
float sJoin(float a, float b, float soft) {
    float m    = min(a, b);
    float dOut = smin(a, b, 0.12);
    float dIn  = smin(a, b, max(0.12, soft));
    return mix(dOut, dIn, 1.0 - smoothstep(-0.02, 0.02, m));
}

// rotates the hue of a colour around the grey axis (angle in radians)
vec3 hueRotate(vec3 c, float a) {
    const vec3 k = vec3(0.57735);
    float ca = cos(a);
    float sa = sin(a);
    return c * ca + cross(k, c) * sa + k * dot(k, c) * (1.0 - ca);
}

// pop-in with a little overshoot
float easeOutBack(float x) {
    float c1 = 1.70158;
    float c3 = c1 + 1.0;
    float y = x - 1.0;
    return 1.0 + c3 * y * y * y + c1 * y * y;
}

// ---------------------------------------------------------------
// Signed distance functions (negative = inside)
// ---------------------------------------------------------------

float sdRoundBox(vec2 p, vec2 b, float r) {
    vec2 d = abs(p) - b + r;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0) - r;
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

// isosceles triangle: apex at the origin, widening upward to half width q.x at height q.y (q.y > 0)
float sdTriangle(vec2 p, vec2 q) {
    p.x = abs(p.x);
    vec2 a = p - q * clamp(dot(p, q) / dot(q, q), 0.0, 1.0);
    vec2 b = p - q * vec2(clamp(p.x / q.x, 0.0, 1.0), 1.0);
    float s = -sign(q.y);
    vec2 d = min(vec2(dot(a, a), s * (p.x * q.y - p.y * q.x)),
                 vec2(dot(b, b), s * (p.y - q.y)));
    return -sqrt(d.x) * sign(d.y);
}

// heart, tip at origin, lobes pointing up (after Inigo Quilez)
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0) {
        return sqrt(dot2(p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
    }
    return sqrt(min(dot2(p - vec2(0.0, 1.0)),
                    dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// thumbs up, roughly 1.4 x 1.3 units, centred on the origin
float sdThumb(vec2 p, float soft) {
    vec2 sp = p + vec2(-0.085, 0.11);
    float cuff  = sdRoundBox(sp - vec2(-0.62, -0.12), vec2(0.17, 0.42), 0.05);
    float body  = sdRoundBox(sp - vec2( 0.11, -0.14), vec2(0.51, 0.38), 0.14);
    float thumb = sdSegment(sp, vec2(-0.12, 0.15), vec2(0.02, 0.60)) - 0.14;
    return sJoin(cuff, sJoin(body, thumb, soft), soft);
}

// smiley: face with eyes and mouth cut out
float sdSmiley(vec2 p) {
    float face  = length(p) - 0.62;
    float eyes  = min(length(p - vec2(-0.22, 0.20)), length(p - vec2(0.22, 0.20))) - 0.09;
    float mouth = max(abs(length(p - vec2(0.0, 0.06)) - 0.34) - 0.06, p.y - 0.06);
    return max(face, -min(eyes, mouth));
}

// notification bubble with a tail at the bottom, half width = 1
float sdBubble(vec2 q, float soft) {
    float box  = sdRoundBox(q - vec2(0.0, 0.12), vec2(1.0, 0.65), 0.30);
    // apex at q.y = -0.9 (pointing down), wide end at q.y = -0.45 (inside the box)
    float tail = sdTriangle(vec2(q.x, q.y + 0.90), vec2(0.28, 0.45)) - 0.06;
    return sJoin(box, tail, soft);
}

// ---------------------------------------------------------------
// Main
// ---------------------------------------------------------------

void main() {
    float t = TIME * speed;

    vec2 p = (gl_FragCoord.xy / RENDERSIZE - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec3 col = vec3(0.0);

    // density = fraction of time each cell is occupied
    float duty   = mix(0.06, 0.85, density);
    float period = lifetime / duty;
    float iconF  = floor(icon + 0.5);

    // three depth layers, back (0) to front (2)
    for (int L = 0; L < 3; L++) {
        float lf = float(L);
        float d  = lf * 0.5;                                      // depth 0..1
        float cs = (L == 0) ? 0.16 : ((L == 1) ? 0.26 : 0.42);   // cell size
        float bf = (L == 0) ? 0.70 : ((L == 1) ? 0.08 : 1.00);   // blur factor per layer

        vec2 g    = p / cs + vec2(lf * 3.7, lf * 1.9);
        vec2 base = floor(g);

        // check neighbouring cells too, so bubbles can overlap cell borders
        for (int j = -1; j <= 1; j++) {
            for (int i = -1; i <= 1; i++) {
                vec2 cell = base + vec2(float(i), float(j));

                // lifecycle of this cell
                vec3  r0  = hash33(vec3(cell, lf * 13.7 + 1.3));
                float tt  = t + r0.x * period;
                float k   = floor(tt / period);
                float age = (tt - k * period) / lifetime;
                if (age >= 1.0) continue;

                // random values that change with every new cycle
                vec3 r1 = hash33(vec3(cell + 17.0,   k + lf * 101.0));
                vec3 r2 = hash33(vec3(cell.yx + 41.0, k * 1.7 + lf * 57.0));

                // pop in with overshoot, shrink away at the end
                float sc = easeOutBack(clamp(age / 0.12, 0.0, 1.0))
                         * (1.0 - smoothstep(0.80, 1.0, age));
                if (sc < 0.02) continue;

                // position: jitter, slow upward drift (more for near layers), sway
                vec2 c = cell + 0.5 + (r1.xy - 0.5) * 0.6;
                c.y += (age - 0.5) * 0.6 * mix(0.6, 1.4, d);
                c.x += sin(age * 4.0 + r1.z * 6.2832) * 0.06;

                float R = cs * 0.5 * mix(0.35, 0.95, size) * (0.75 + 0.5 * r2.x) * sc;
                vec2  q = (g - c) * cs / R;                       // bubble space
                if (dot(q, q) > 8.0) continue;

                // edge softness = blur (SDF edge widening, no multi-sampling)
                float soft = 0.02 + (blur * bf + (1.0 - smoothstep(0.0, 0.25, age)) * 0.35) * 0.55;

                // bubble
                float dB = sdBubble(q, soft);
                float aB = 1.0 - smoothstep(-soft, soft, dB);
                aB *= mix(0.70, 1.0, d);                          // far layers more transparent
                aB *= 1.0 - smoothstep(0.85, 1.0, age);           // fade out
                aB *= mix(1.0, 0.8, clamp(soft, 0.0, 1.0));       // blurry = less opaque

                // icon
                float id = (iconF < 2.5) ? iconF : min(floor(r2.z * 3.0), 2.0);
                vec2  iq = q - vec2(0.0, 0.12);
                float dI;
                if (id < 0.5) {
                    vec2 hp = iq / 0.62;
                    hp.y += 0.55;
                    dI = sdHeart(hp) * 0.62;
                } else if (id < 1.5) {
                    dI = sdThumb(iq / 0.55, soft / 0.55) * 0.55;
                } else {
                    dI = sdSmiley(iq / 0.60) * 0.60;
                }
                float aI = 1.0 - smoothstep(-soft, soft, dI);

                // colour: vertical gradient, global hue shift + per-bubble variation
                vec3 bc = mix(vec3(0.90, 0.20, 0.32), vec3(1.0, 0.38, 0.50),
                              clamp(q.y * 0.5 + 0.5, 0.0, 1.0));
                bc = hueRotate(bc, colorShift * 6.2832 + (r2.y - 0.5) * 0.6);
                bc = clamp(bc, 0.0, 1.0) * mix(0.60, 1.0, d);     // far layers darker

                vec3 oc = mix(bc, vec3(1.0, 0.97, 0.97), aI);
                col = mix(col, oc, aB);
            }
        }
    }

    vec3 finalColor = col;
    float alpha = clamp(dot(clamp(finalColor, 0.0, 1.0), vec3(1.0)), 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}
