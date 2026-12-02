/*{
    "CREDIT": "by Harald Walker",
    "CATEGORIES": [
        "Generator"
    ],
    "DESCRIPTION": "Sci-fi radial HUD with rotating rings, arcs, glyph streams, fans, warp streaks and radial bursts around a dark core",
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
            "NAME": "density",
            "LABEL": "Density",
            "TYPE": "float",
            "DEFAULT": 0.6,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "brightness",
            "LABEL": "Brightness",
            "TYPE": "float",
            "DEFAULT": 1.0,
            "MIN": 0.2,
            "MAX": 3.0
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
            "NAME": "seed",
            "LABEL": "Seed",
            "TYPE": "float",
            "DEFAULT": 0.0,
            "MIN": 0.0,
            "MAX": 100.0
        },
        {
            "NAME": "changeRate",
            "LABEL": "Change Rate",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "warp",
            "LABEL": "Warp Streaks",
            "TYPE": "float",
            "DEFAULT": 0.4,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "burst",
            "LABEL": "Radial Burst",
            "TYPE": "float",
            "DEFAULT": 0.4,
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

#define PI 3.14159265
#define TAU 6.2831853

float px;                       // pixel size in uv units
vec3 cRed, cCyan, cWhite;       // palette

float h11(float n) { return fract(sin(n * 127.1 + 31.7) * 43758.5453); }
float h21(vec2 p)  { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

vec3 hsv(float h, float s, float v) {
  vec3 k = clamp(abs(fract(h + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0);
  return v * mix(vec3(1.0), k, s);
}

vec2 rot(vec2 p, float a) {
  float c = cos(a), s = sin(a);
  return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

float boxd(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float adiff(float a, float b) { return mod(a - b + PI, TAU) - PI; }

// ---------------------------------------------------------------
// Dotted / solid rings, each with its own radius, rotation and arc
// ---------------------------------------------------------------
vec3 rings(float r, float a, float T, float P) {
  vec3 acc = vec3(0.0);
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float lt  = T / (P * 2.0) + h11(fi * 3.7 + seed);
    float cyc = floor(lt);
    float ph  = fract(lt);
    float s   = h11(fi * 19.3 + cyc * 7.1 + seed * 2.9);
    if (h11(s * 5.0) > 0.35 + density * 0.65) continue;
    float env = smoothstep(0.0, 0.08, ph) * (1.0 - smoothstep(0.9, 1.0, ph));

    float rad   = 0.12 + 0.95 * pow(h11(s * 11.0), 0.8);
    float sp    = mix(0.012, 0.032, h11(s * 13.0));
    float cnt   = floor(TAU * rad / sp);
    float thick = mix(0.003, 0.008, h11(s * 17.0));
    float dir   = h11(s * 23.0) < 0.5 ? -1.0 : 1.0;
    float a2    = a + dir * T * (0.1 + 0.6 * h11(s * 29.0));

    float cell  = a2 / TAU * cnt;
    float fa    = fract(cell) - 0.5;
    float dotId = mod(floor(cell), cnt);
    float tang  = fa * sp * r / rad;
    float dy    = r - rad;

    float solid = step(h11(s * 31.0), 0.25);
    float d;
    if (solid > 0.5) d = abs(dy) - thick * 0.5;
    else             d = boxd(vec2(tang, dy), vec2(sp * 0.33, thick));

    float arcS = h11(s * 37.0) * TAU;
    float arcL = mix(0.4, 1.0, h11(s * 41.0)) * TAU;
    float m = step(mod(a2 - arcS, TAU), arcL);

    float lit = solid > 0.5 ? 1.0 : step(0.1, h21(vec2(dotId, s * 91.0 + floor(T * 8.0 * h11(s * 3.3)))));
    float I = (1.0 - smoothstep(0.0, px * 1.5, d)) + 0.12 * exp(-max(d, 0.0) * 60.0);

    vec3 col = mix(cRed, cCyan, step(0.85, h11(s * 43.0)));
    acc += col * I * lit * m * env;
  }
  return acc;
}

// ---------------------------------------------------------------
// Fixed-ish red target ring with gaps and crosshair ticks
// ---------------------------------------------------------------
vec3 centerRing(float r, float a, float T) {
  float rad = 0.34 + 0.02 * sin(T * 2.0 + seed);
  float d = abs(r - rad) - 0.004;
  float gaps = step(-0.55, sin(a * 3.0 + T * 1.3));
  float I = ((1.0 - smoothstep(0.0, px * 1.5, d)) + 0.15 * exp(-max(d, 0.0) * 50.0)) * gaps;
  float da = mod(a - T * 0.3 + PI / 4.0, PI / 2.0) - PI / 4.0;
  float tick = (1.0 - smoothstep(px * 0.6, px * 2.0, abs(da * r))) * step(rad - 0.08, r) * step(r, rad - 0.01);
  return cRed * (I + tick * 0.9);
}

// ---------------------------------------------------------------
// Mint/white arc sectors: dotted outlines, hatch bars, tick scales
// ---------------------------------------------------------------
vec3 arcs(float r, float a, float T, float P) {
  vec3 acc = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float lt  = T / P + h11(fi * 5.9 + seed);
    float cyc = floor(lt);
    float ph  = fract(lt);
    float s   = h11(fi * 13.7 + cyc * 3.3 + seed * 1.9);
    if (h11(s * 7.0) > 0.4 + density * 0.6) continue;
    float env = smoothstep(0.0, 0.06, ph) * (1.0 - smoothstep(0.85, 1.0, ph));

    float r0   = 0.22 + 0.7 * h11(s * 11.0);
    float wd   = 0.05 + 0.18 * h11(s * 17.0);
    float alen = 0.35 + 1.1 * h11(s * 19.0);
    float a0   = h11(s * 23.0) * TAU + T * (h11(s * 29.0) - 0.5) * 0.8;
    float da   = mod(a - a0, TAU);
    float rm   = r0 + wd * 0.5;
    vec2  q    = vec2((da - alen * 0.5) * rm, r - rm);
    vec2  hb   = vec2(alen * rm * 0.5, wd * 0.5);
    float d    = boxd(q, hb);
    if (d > 0.03) continue;

    float type = h11(s * 31.0);
    float I = 0.0;
    float yy = (r - r0) / wd;
    float inA = step(da, alen);

    if (type < 0.4) {
      // dotted outline + solid end caps + inner dotted arc
      float edge = 1.0 - smoothstep(0.0, px * 1.6, abs(d));
      float dots = step(0.45, fract((q.x + q.y) * 90.0));
      float cap  = (1.0 - smoothstep(px * 0.8, px * 2.0, abs(abs(q.x) - hb.x))) * step(abs(q.y), hb.y);
      float mid  = (1.0 - smoothstep(px * 0.5, px * 1.5, abs(abs(q.y) - hb.y * 0.5))) * step(abs(q.x), hb.x) * dots;
      I = edge * dots + cap + mid * 0.7;
    } else if (type < 0.75) {
      // radial hatch bars with random lengths, re-rolled quickly
      float nb  = floor(8.0 + 16.0 * h11(s * 37.0));
      float u   = clamp(da / alen, 0.0, 0.9999) * nb;
      float bnd = floor(u);
      float fb  = fract(u);
      float bar = 1.0 - smoothstep(0.30, 0.38, abs(fb - 0.5));
      float lenFrac = 0.15 + 0.85 * h21(vec2(bnd, s * 5.0 + floor(T * 9.0)));
      I = bar * step(0.0, yy) * step(yy, lenFrac) * step(yy, 1.0) * inA;
    } else {
      // tick scale
      float nb = floor(10.0 + 30.0 * h11(s * 37.0));
      float u  = da / alen * nb;
      float fb = fract(u);
      float dd = min(fb, 1.0 - fb) * alen * rm / nb;
      float tl = mod(floor(u + 0.5), 5.0) < 0.5 ? 1.0 : 0.4;
      float tick = (1.0 - smoothstep(px * 0.5, px * 1.5, dd)) * step(0.0, yy) * step(yy, tl) * inA;
      float base = (1.0 - smoothstep(px * 0.5, px * 1.5, abs(r - r0))) * inA;
      I = tick + base * 0.8;
    }
    I *= 0.7 + 0.3 * step(0.3, h21(vec2(floor(T * 12.0), fi + s)));
    vec3 col = mix(cCyan, cWhite, 0.25 * h11(s * 47.0));
    acc += col * I * env;
  }
  return acc;
}

// ---------------------------------------------------------------
// Dot-matrix glyph strings running radially, characters flicker
// ---------------------------------------------------------------
vec3 glyphs(float r, float a, float T, float P) {
  vec3 acc = vec3(0.0);
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float lt  = T / (P * 0.8) + h11(fi * 6.1 + seed);
    float cyc = floor(lt);
    float ph  = fract(lt);
    float s   = h11(fi * 21.7 + cyc * 8.3 + seed * 1.1);
    if (h11(s * 3.0) > 0.3 + density * 0.6) continue;
    float env = smoothstep(0.0, 0.06, ph) * (1.0 - smoothstep(0.85, 1.0, ph));

    float th = h11(s * 5.0) * TAU + T * (h11(s * 7.0) - 0.5) * 0.4;
    float r0 = 0.18 + 0.5 * h11(s * 9.0);
    float g  = 0.06 + 0.07 * h11(s * 11.0);
    float n  = 2.0 + floor(h11(s * 13.0) * 5.0);
    float rad = (r - r0) / g;
    if (rad < 0.0 || rad >= n) continue;
    float tang = adiff(a, th) * r;
    float fx = tang / (g * 0.75) + 0.5;
    if (fx < 0.0 || fx >= 1.0) continue;

    float idx = floor(rad);
    float fy  = fract(rad);
    float gx  = floor(fx * 5.0);
    float gy  = floor(fy * 8.0);
    if (gy > 6.5) continue;
    float mx  = gx > 2.5 ? 4.0 - gx : gx;       // mirror -> letter-like
    float cfx = fract(fx * 5.0) - 0.5;
    float cfy = fract(fy * 8.0) - 0.5;

    float rate = mix(1.0, 9.0, h21(vec2(idx, s * 17.0)));
    float ch   = h21(vec2(idx + s * 31.0, floor(T * rate)));
    float bit  = step(0.48, h21(vec2(ch * 57.0 + mx * 3.7, gy * 5.3 + ch * 13.0)));
    float d    = boxd(vec2(cfx, cfy), vec2(0.28, 0.25));
    float I    = bit * (1.0 - smoothstep(-0.02, 0.12, d));

    vec3 col = mix(cRed, cCyan, step(0.85, h11(s * 19.0)));
    acc += col * I * env;
  }
  return acc;
}

// ---------------------------------------------------------------
// Fans of converging lines (thin red beams and wide white fans)
// ---------------------------------------------------------------
vec3 fans(float r, float a, float T, float P) {
  vec3 acc = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float lt  = T / (P * 0.6) + h11(fi * 8.3 + seed);
    float cyc = floor(lt);
    float ph  = fract(lt);
    float s   = h11(fi * 29.1 + cyc * 4.7 + seed * 3.1);
    if (h11(s * 9.0) > 0.25 + density * 0.5) continue;
    float env = smoothstep(0.0, 0.1, ph) * (1.0 - smoothstep(0.8, 1.0, ph));

    float isWhite = step(0.5, h11(s * 13.0));
    float hh = h11(s * 17.0);
    float spread = isWhite > 0.5 ? mix(0.6, 1.3, hh) : mix(0.08, 0.3, hh);
    float r0 = 0.12 + 0.2 * h11(s * 19.0);
    float r1 = r0 + (isWhite > 0.5 ? 0.15 + 0.25 * hh : 0.4 + 0.5 * hh);
    float th = h11(s * 23.0) * TAU + T * (h11(s * 27.0) - 0.5) * 0.6;
    float t01 = (adiff(a, th) + spread * 0.5) / spread;
    if (t01 < 0.0 || t01 > 1.0 || r < r0 || r > r1) continue;

    float n = floor(mix(6.0, 40.0, h11(s * 31.0)));
    float f = fract(t01 * n);
    float spacing = r * spread / n;
    float dist = abs(f - 0.5) * spacing;
    float line = 1.0 - smoothstep(px * 0.5, px * 1.6, dist);
    float fillMix = 1.0 - smoothstep(px * 2.0, px * 5.0, spacing);
    float I = mix(line, 0.6, fillMix);
    I *= mix(1.0, 0.35, (r - r0) / (r1 - r0));

    vec3 col = isWhite > 0.5 ? mix(cCyan, cWhite, 0.8) : cRed;
    acc += col * I * env * (isWhite > 0.5 ? 1.4 : 1.0);
  }
  return acc;
}

// ---------------------------------------------------------------
// Full radial burst of hot lines around a dark core
// ---------------------------------------------------------------
vec3 burstLayer(float r, float a, float T, float ge, float gph) {
  float ev = step(h11(ge * 5.1 + seed * 1.3), burst * 0.6);
  float E = ev * (1.0 - smoothstep(0.1, 0.7, gph)) * smoothstep(0.0, 0.03, gph);
  if (E < 0.001) return vec3(0.0);

  float n = floor(mix(140.0, 260.0, h11(ge + seed)));
  float cell = (a / TAU + 0.5) * n;
  float id = floor(cell);
  float f  = fract(cell);
  float spacing = r * TAU / n;
  float dist = abs(f - 0.5) * spacing;
  float line = 1.0 - smoothstep(px * 0.4, px * 1.4, dist);
  float fillMix = 1.0 - smoothstep(px * 1.5, px * 4.0, spacing);
  float I = mix(line, 0.55, fillMix);

  float rin  = 0.16;
  float rout = 0.5 + 0.9 * h11(id * 1.7 + ge);
  float inR  = smoothstep(rin, rin + 0.02, r) * (1.0 - smoothstep(rout - 0.05, rout, r));
  float flick = 0.6 + 0.4 * h21(vec2(id, floor(T * 20.0)));

  vec3 warmc = hsv(0.07 + colorShift, 0.8, 1.0);
  vec3 col = mix(warmc, cRed, smoothstep(rin, 0.7, r));
  vec3 core = warmc * exp(-max(r - rin, 0.0) * 12.0) * 0.6 * step(rin, r);
  return (col * I * inR * flick * 0.9 + core) * E;
}

// ---------------------------------------------------------------
// Warp-speed star streaks flying outward
// ---------------------------------------------------------------
vec3 stars(float r, float a, float T) {
  vec3 acc = vec3(0.0);
  float a01 = a / TAU + 0.5;
  for (int L = 0; L < 3; L++) {
    float fL = float(L);
    float K = 60.0 + fL * 45.0;
    float cell = a01 * K;
    float ic = floor(cell);
    float fc = fract(cell);
    for (int j = 0; j < 2; j++) {
      float id  = ic * 2.0 + float(j) + fL * 1000.0 + seed * 0.37;
      float spd = 0.25 + 0.6 * h11(id + 1.0);
      float zz  = T * spd * 0.5 + h11(id + 2.0);
      float cyc = floor(zz);
      float z   = fract(zz);
      if (h11(id + 3.0 + cyc * 1.7) >= warp) continue;
      float pos = 0.3 + 0.4 * h11(id + cyc * 7.31);
      float rs  = z * z * 1.5;
      float len = rs * (0.12 + 0.5 * warp);
      float tang = (fc - pos) * r * TAU / K;
      float w = 0.0012 + 0.0025 * z;
      float I = (1.0 - smoothstep(w, w * 2.2, abs(tang)))
              * smoothstep(rs - len, rs, r) * (1.0 - smoothstep(rs, rs + 0.004, r));
      I *= smoothstep(0.1, 0.2, r);
      vec3 col = h11(id + 5.0) < 0.15 ? cRed : mix(cCyan, cWhite, 0.7);
      acc += col * I * (0.6 + 0.8 * z);
    }
  }
  return acc;
}

void main() {
  float div = RENDERSIZE.y / RENDERSIZE.x;
  vec2 aspect = vec2(1.0, div);
  vec2 uv = (gl_FragCoord.xy / RENDERSIZE * aspect - vec2(0.5, 0.5 * div)) * (2.0 / div);
  px = 2.0 / RENDERSIZE.y;

  cRed   = hsv(0.995 + colorShift, 0.9, 1.0);
  cCyan  = hsv(0.46 + colorShift, 0.6, 1.0);
  cWhite = mix(vec3(1.0), cCyan, 0.2);

  float T = TIME * speed;
  float P = mix(2.5, 0.35, changeRate);   // seconds (at speed 1) per scene change
  float ge  = floor(T / P);
  float gph = fract(T / P);

  // global punch / glitch / rotation on each epoch
  float punch = exp(-gph * 7.0) * step(0.5, h11(ge * 2.3 + seed));
  uv *= 1.0 - 0.1 * punch;
  float row = floor(uv.y * 24.0);
  uv.x += (h11(row + ge * 3.0) - 0.5) * 0.04 * punch * step(0.6, h11(row + ge));
  float ra = 0.15 * sin(T * 0.7) + 0.5 * (mix(h11(ge - 1.0 + seed), h11(ge + seed), smoothstep(0.0, 0.25, gph)) - 0.5);
  uv = rot(uv, ra);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  vec3 bg = vec3(0.012, 0.0, 0.004) + vec3(0.03, 0.0, 0.005) * smoothstep(0.2, -1.0, uv.y);

  vec3 col = vec3(0.0);
  col += stars(r, a, T);
  col += rings(r, a, T, P);
  col += centerRing(r, a, T);
  col += arcs(r, a, T, P);
  col += glyphs(r, a, T, P);
  col += fans(r, a, T, P);
  col += burstLayer(r, a, T, ge, gph);

  col *= smoothstep(0.13, 0.15, r);       // dark core
  col += bg;

  col = 1.0 - exp(-col * brightness * 1.3);

  vec3 finalColor = col;
  gl_FragColor = vec4(finalColor, 1.0);
}
