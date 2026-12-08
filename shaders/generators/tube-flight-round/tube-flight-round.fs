/*{
    "CREDIT": "by Harald Walker",
    "CATEGORIES": [
        "Generator"
    ],
    "DESCRIPTION": "First-person flight through a grid of floating round tubes with white light streaks",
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
            "NAME": "camera",
            "LABEL": "Lens Width",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "density",
            "LABEL": "Tube Density",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.05,
            "MAX": 1.0
        },
        {
            "NAME": "tubeLen",
            "LABEL": "Tube Length",
            "TYPE": "float",
            "DEFAULT": 0.6,
            "MIN": 0.1,
            "MAX": 1.0
        },
        {
            "NAME": "streaks",
            "LABEL": "Streaks",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
        },
        {
            "NAME": "sway",
            "LABEL": "Camera Sway",
            "TYPE": "float",
            "DEFAULT": 0.5,
            "MIN": 0.0,
            "MAX": 1.0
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

#define TAU 6.2831853
#define MAXD 70.0

// grid cell size; z period of the hash is 509 cells so the camera can wrap seamlessly
#define CS vec3(2.4, 2.4, 6.0)
#define ZPERIOD 3054.0

float px;
float gpix;        // angular size of one pixel (for minimum streak width)
float gIsStreak;   // set by trace(): 1 if the hit was a streak

// ---------------------------------------------------------------
// helpers
// ---------------------------------------------------------------
float h11(float n) { return fract(sin(n * 127.1 + 31.7) * 43758.5453); }

float rnd(vec3 id, float k) {
  vec3 q = mod(id, vec3(257.0, 263.0, 509.0)) + seed * 0.131;
  return fract(sin(dot(q, vec3(127.1, 311.7, 74.7)) + k * 17.31) * 43758.5453);
}

vec2 rot2(vec2 p, float a) {
  float c = cos(a), s = sin(a);
  return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec3 hueRot(vec3 c, float h) {
  float a = h * TAU;
  vec3 k = vec3(0.57735);
  return c * cos(a) + cross(k, c) * sin(a) + k * dot(k, c) * (1.0 - cos(a));
}

vec3 palette(float x) {
  float i = floor(x * 5.0);
  vec3 c = i < 0.5 ? vec3(0.17, 0.62, 0.57)          // teal
         : (i < 1.5 ? vec3(0.88, 0.25, 0.19)         // coral red
         : (i < 2.5 ? vec3(0.93, 0.50, 0.24)         // orange
         : (i < 3.5 ? vec3(0.92, 0.70, 0.28)         // mustard
         :            vec3(0.20, 0.23, 0.32))));     // slate
  return clamp(hueRot(c, colorShift), 0.0, 1.0);
}

// ---------------------------------------------------------------
// the tube living in the current grid cell (globals set by setup)
// ---------------------------------------------------------------
vec3  gc;      // centre
vec3  gh;      // bounding-box half extents (world)
float gw;      // outer half width of the square section
float gL;      // half length along the axis
float gtn;     // wall thickness
float grc;     // corner radius
float gori;    // 0 = z axis, 1 = x axis, 2 = y axis
float gcol;    // colour pick

float setup(vec3 id, vec3 rel) {
  if (rnd(id, 0.0) > density) return 0.0;
  gori = 0.0;   // all tubes run along the depth (z) axis
  float w  = 0.25 + 0.65 * rnd(id, 2.0);
  float Lh = (0.4 + 2.4 * rnd(id, 3.0)) * (0.3 + 1.2 * tubeLen);
  vec3 hv = gori < 0.5 ? vec3(w, w, Lh) : (gori < 1.5 ? vec3(Lh, w, w) : vec3(w, Lh, w));
  hv = min(hv, 0.5 * CS - 0.02);
  gw = gori < 0.5 ? min(hv.x, hv.y) : (gori < 1.5 ? min(hv.y, hv.z) : min(hv.x, hv.z));
  gL = gori < 0.5 ? hv.z : (gori < 1.5 ? hv.x : hv.y);
  hv = gori < 0.5 ? vec3(gw, gw, gL) : (gori < 1.5 ? vec3(gL, gw, gw) : vec3(gw, gL, gw));
  vec3 jit = vec3(rnd(id, 4.0), rnd(id, 5.0), rnd(id, 6.0)) - 0.5;
  gc  = (rel + 0.5) * CS + jit * (CS - 2.0 * hv);   // camera-relative: small, precise numbers
  gh  = hv;
  gtn = gw * (0.12 + 0.10 * rnd(id, 7.0));
  grc = gw * (0.20 + 0.30 * rnd(id, 8.0));
  gcol = rnd(id, 9.0);
  return 1.0;
}

vec3 toLocal(vec3 q) {
  return gori < 0.5 ? q : (gori < 1.5 ? vec3(q.y, q.z, q.x) : vec3(q.x, q.z, q.y));
}

float sdTube(vec3 p) {
  vec3 l = toLocal(p - gc);
  float outer = length(l.xy) - gw;     // circular cross-section
  float shell = abs(outer + gtn * 0.5) - gtn * 0.5;
  float rr = gtn * 0.4;
  vec2 w2 = vec2(shell + rr, abs(l.z) - gL + rr);
  return min(max(w2.x, w2.y), 0.0) + length(max(w2, 0.0)) - rr;
}

vec3 calcNormal(vec3 p) {
  vec2 e = vec2(0.002, -0.002);
  return normalize(e.xyy * sdTube(p + e.xyy) + e.yyx * sdTube(p + e.yyx)
                 + e.yxy * sdTube(p + e.yxy) + e.xxx * sdTube(p + e.xxx));
}

// ---------------------------------------------------------------
// streaks: very thin, long white tubes. Their xy position is fixed per
// (x,y) column, so segments in consecutive z cells line up into longer lines.
// ---------------------------------------------------------------
vec3  sc;   // centre
float sw;   // half width
float sL;   // half length

float setupStreak(vec3 id, vec3 rel) {
  if (rnd(id, 20.0) > streaks * 0.35) return 0.0;
  vec3 cid = vec3(id.x, id.y, 0.0);
  vec2 xy = vec2(0.2 + 0.6 * rnd(cid, 21.0), 0.2 + 0.6 * rnd(cid, 22.0)) * CS.xy;
  sw = 0.008 + 0.07 * pow(rnd(cid, 23.0), 3.0);
  sL = 1.5 + 1.47 * rnd(id, 24.0);
  float zc = 0.5 * CS.z + (rnd(id, 25.0) - 0.5) * 2.0 * (0.5 * CS.z - sL - 0.02);
  sc = vec3(rel.xy * CS.xy + xy, rel.z * CS.z + zc);
  return 1.0;
}

float sdStreak(vec3 p) {
  float r = min(sw * 0.9, 0.05);
  vec2 w2 = vec2(length((p - sc).xy) - sw + r, abs(p.z - sc.z) - sL + r);
  return min(max(w2.x, w2.y), 0.0) + length(max(w2, 0.0)) - r;
}

float marchStreak(vec3 ro, vec3 rd, vec3 inv, float infl) {
  vec3 hb = vec3(sw + infl, sw + infl, sL);
  vec3 t0 = (sc - hb - ro) * inv;
  vec3 t1 = (sc + hb - ro) * inv;
  vec3 a = min(t0, t1);
  vec3 b = max(t0, t1);
  float tn = max(max(a.x, a.y), a.z);
  float tf = min(min(b.x, b.y), b.z);
  if (tf <= 0.25) return -1.0;
  float t = max(tn - 0.003, 0.25);
  for (int k = 0; k < 40; k++) {
    // never thinner than ~1 pixel, so far streaks do not flicker
    float d = sdStreak(ro + rd * t) - 0.6 * t * gpix;
    if (k == 0 && d < 0.0) return -1.0;
    if (d < 0.0004 + 0.0003 * t) return t;
    t += d * 0.95;
    if (t > tf + 0.01) break;
  }
  return -1.0;
}

float marchTube(vec3 ro, vec3 rd, vec3 inv) {
  vec3 t0 = (gc - gh - ro) * inv;
  vec3 t1 = (gc + gh - ro) * inv;
  vec3 a = min(t0, t1);
  vec3 b = max(t0, t1);
  float tn = max(max(a.x, a.y), a.z);
  float tf = min(min(b.x, b.y), b.z);
  bool startInside = tn < 0.25;
  if (tf <= 0.25) return -1.0;
  float t = max(tn - 0.003, 0.25);
  float d = 1.0;
  for (int k = 0; k < 48; k++) {
    d = sdTube(ro + rd * t);
    if (k == 0 && startInside && d < 0.0) return -1.0;   // camera inside a wall: ignore
    if (d < 0.0005 + 0.0004 * t) return t;
    t += d * 0.95;
    if (t > tf + 0.01) break;
  }
  // ran out of iterations at a grazing angle: accept a near miss as a hit
  if (d < 0.003 * (1.0 + t) && t <= tf + 0.01) return t;
  return -1.0;
}

// ---------------------------------------------------------------
// grid traversal; only cells that the ray actually enters are tested.
// ro is the camera position inside its own cell (0..CS), base is that cell's
// absolute index (used for hashing only) -> no large coordinates, no precision loss.
// ---------------------------------------------------------------
float trace(vec3 ro, vec3 base, vec3 rd0) {
  vec3 rd = vec3(abs(rd0.x) < 1e-4 ? 1e-4 : rd0.x,
                 abs(rd0.y) < 1e-4 ? 1e-4 : rd0.y,
                 abs(rd0.z) < 1e-4 ? 1e-4 : rd0.z);
  vec3 inv = 1.0 / rd;
  vec3 rel = vec3(0.0);
  vec3 stp = sign(rd);
  vec3 tDelta = abs(CS * inv);
  vec3 tMax = (step(0.0, stp) * CS - ro) * inv;

  for (int i = 0; i < 44; i++) {
    float tExit = min(min(tMax.x, tMax.y), tMax.z);
    if (tExit > MAXD) break;

    vec3 id = base + rel;
    float tS = -1.0;
    if (setupStreak(id, rel) > 0.5) tS = marchStreak(ro, rd, inv, 0.7 * gpix * (tExit + 2.0));
    float tT = -1.0;
    if (setup(id, rel) > 0.5) tT = marchTube(ro, rd, inv);

    if (tS > 0.0 && (tT < 0.0 || tS < tT)) { gIsStreak = 1.0; return tS; }
    if (tT > 0.0) { gIsStreak = 0.0; return tT; }

    if (tMax.x <= tMax.y && tMax.x <= tMax.z) { rel.x += stp.x; tMax.x += tDelta.x; }
    else if (tMax.y <= tMax.z)                { rel.y += stp.y; tMax.y += tDelta.y; }
    else                                      { rel.z += stp.z; tMax.z += tDelta.z; }
  }
  return -1.0;
}

vec3 shade(vec3 p, vec3 rd) {
  vec3 n = calcNormal(p);
  vec3 base = palette(gcol);
  vec3 L = normalize(vec3(0.4, 0.8, -0.5));
  float dif  = clamp(dot(n, L), 0.0, 1.0);
  float hemi = 0.5 + 0.5 * n.y;
  vec3 col = base * (0.28 + 0.55 * dif + 0.25 * hemi);

  // inside of the tube gets darker the deeper it goes
  vec3 l = toLocal(p - gc);
  float inside = step(length(l.xy), gw - gtn * 0.9);
  float e = gL - abs(l.z);
  float depthLight = exp(-e / (gw * 1.6));
  col *= mix(1.0, mix(0.12, 1.0, depthLight), inside);

  float spe = pow(clamp(dot(reflect(rd, n), L), 0.0, 1.0), 24.0) * 0.15;
  float rim = pow(clamp(1.0 + dot(rd, n), 0.0, 1.0), 3.0) * 0.15;
  col += spe + base * rim;
  return col;
}

void main() {
  vec2 uv = (gl_FragCoord.xy / RENDERSIZE - 0.5) * 2.0 * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
  px = 2.0 / RENDERSIZE.y;

  float Ts = TIME * speed;
  float ct = Ts * 0.25;

  // camera: forward flight with gentle drift and roll
  vec3 ro = vec3(sway * (sin(ct * 0.7) * 0.8 + sin(ct * 1.7) * 0.2),
                 sway * (cos(ct * 0.55) * 0.6 + cos(ct * 1.3) * 0.15),
                 mod(Ts * 4.0, ZPERIOD));
  float roll = sway * (0.5 * sin(ct * 0.43) + 0.25 * sin(ct * 1.1));
  float tanHalf = mix(0.5, 1.6, camera);
  gpix = px * tanHalf;
  vec3 rd = normalize(vec3(rot2(uv, roll) * tanHalf, 1.0));

  float r = length(uv);
  vec3 bg = mix(vec3(0.02, 0.07, 0.07), vec3(0.008, 0.03, 0.035), smoothstep(0.0, 1.5, r));

  vec3 col = bg;

  vec3 base = floor(ro / CS);
  vec3 rol  = ro - base * CS;          // camera position inside its own cell
  float t = trace(rol, base, rd);
  if (t > 0.0) {
    vec3 p = rol + rd * t;
    vec3 c = gIsStreak > 0.5 ? vec3(1.0) : shade(p, rd);
    float fog = 1.0 - exp(-t * (gIsStreak > 0.5 ? 0.025 : 0.04));
    col = mix(c, bg, fog);
  }

  col *= 1.0 - 0.12 * dot(uv, uv);

  vec3 finalColor = clamp(col, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, 1.0);
}
