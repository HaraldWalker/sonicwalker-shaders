/*
{
    "author": "Harald Walker",
    "color": "#33ccff",
    "movement": true,
    "parameters": [
        {
            "default": 0.2321,
            "max": 3.0,
            "min": 0.2,
            "name": "zoom",
            "label": "Zoom"
        },
        {
            "default": 0.0,
            "max": 360.0,
            "min": 0.0,
            "name": "rotation",
            "label": "Rotation"
        },
        {
            "default": 0.2857,
            "max": 8.0,
            "min": 1.0,
            "name": "flashes",
            "label": "Flashes"
        },
        {
            "default": 0.2708,
            "max": 100.0,
            "min": 4.0,
            "name": "density",
            "label": "Ring Density"
        },
        {
            "default": 0.675,
            "max": 1.0,
            "min": -1.0,
            "name": "spread",
            "label": "Spread"
        },
        {
            "default": 0.5833,
            "max": 0.9,
            "min": -0.9,
            "name": "sizeVariation",
            "label": "Size Variation"
        },
        {
            "default": 0.333,
            "max": 1.0,
            "min": 0.0,
            "name": "colorShift",
            "label": "Color Shift"
        }
    ],
    "url": "https://github.com/HaraldWalker/sonicwalker-shaders",
    "uuid": "d7bbe838-4d9d-440e-9c40-ad537456a208",
    "version": "1.0.0"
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

#ifdef GL_ES
precision highp float;
#endif

#define PI 3.14159265359
#define PHASE_WRAP 4.0   // phase is kept in 0..4 cycles; per-flash rates are multiples of 0.25 so the wrap is seamless

// ---------------------------------------------------------------
// Geometry: lightning flash polygon, point-symmetric, height = 2
// ---------------------------------------------------------------
float sdSeg(vec2 p, vec2 a, vec2 b)
{
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

float crossing(vec2 p, vec2 a, vec2 b)
{
    bool straddle = ((a.y > p.y) != (b.y > p.y));
    if (!straddle) return 0.0;
    float xAt = (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x;
    return (p.x < xAt) ? 1.0 : 0.0;
}

// signed distance: negative inside, positive outside
float sdBolt(vec2 p)
{
    vec2 T  = vec2( 0.15,  1.00);
    vec2 L  = vec2(-0.60, -0.16);
    vec2 Lb = vec2(-0.20, -0.16);
    vec2 B  = vec2(-0.15, -1.00);
    vec2 R  = vec2( 0.60,  0.16);
    vec2 Rb = vec2( 0.20,  0.16);

    float d = sdSeg(p, T, L);
    d = min(d, sdSeg(p, L,  Lb));
    d = min(d, sdSeg(p, Lb, B));
    d = min(d, sdSeg(p, B,  R));
    d = min(d, sdSeg(p, R,  Rb));
    d = min(d, sdSeg(p, Rb, T));

    float c = crossing(p, T, L) + crossing(p, L, Lb) + crossing(p, Lb, B)
            + crossing(p, B, R) + crossing(p, R, Rb) + crossing(p, Rb, T);
    bool inside = (mod(c, 2.0) > 0.5);
    return inside ? -d : d;
}

float stripe(float t, float aa)
{
    float tri = abs(fract(t) - 0.5) * 2.0;
    aa = clamp(aa, 0.001, 0.45);
    return smoothstep(0.5 - aa, 0.5 + aa, tri);
}

vec3 hue2rgb(float h)
{
    h = fract(h);
    return clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
}

void main()
{
    // Ring phase in cycles (wraps seamlessly, see PHASE_WRAP)
    float phase = mod(time, PHASE_WRAP);

    float aspect = resolution.x / resolution.y;
    vec2 uv = (texCoord - 0.5) * vec2(aspect, 1.0) * 2.0;

    float rad = radians(rotation);
    float c = cos(rad), s = sin(rad);
    vec2 w = vec2(c * uv.x + s * uv.y, -s * uv.x + c * uv.y) / zoom;
    float px = 2.0 / (resolution.y * zoom);

    float n = clamp(floor(flashes + 0.5), 1.0, 8.0);
    float rings = length(w) * density;
    float aa = density * px;

    vec3 col = vec3(0.0);

    for (int i = 0; i < 8; i++) {
        float fi = float(i);
        if (fi >= n) break;

        float t = (n > 1.0) ? (fi / (n - 1.0) - 0.5) * 2.0 : 0.0;
        float sc = max(0.05, 1.0 + sizeVariation * t);
        float xOff = (fi - 0.5 * (n - 1.0)) * spread;

        vec2 f = (w - vec2(xOff, 0.0)) / sc;
        float sd = sdBolt(f) * sc;
        float m = 1.0 - smoothstep(-px, px, sd);

        // each flash drifts at its own rate: 1.0, 0.75, 0.5, 0.25, 0, -0.25 ...
        float rate = 1.0 - 0.25 * fi;
        float pat = stripe(rings - phase * rate, aa);

        vec3 rgb = hue2rgb(colorShift - fi / n);
        col += rgb * m * pat;
    }

    vec3 finalColor = vec3(clamp(col, 0.0, 1.0));
    float coloredPixels = dot(clamp(finalColor, 0., 1.), vec3(1.0));
    fragColor = vec4(finalColor * color.rgb, alpha * coloredPixels);
}
