---
layout: shader
title: Radial HUD
---

## Radial HUD

<video controls preload="none" poster="https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/radial-hud/radial-hud.png" style="width:100%;border-radius:8px;">
  <source src="https://github.com/user-attachments/assets/07cb719a-f16e-4a10-a298-1a1ff9aafbdf" type="video/mp4">
</video>

A sci-fi heads-up display rotating in polar space: dotted and solid rings, arc sectors with hatch bars and tick scales, dot-matrix glyph streams, converging fan beams, warp-speed star streaks and hot radial bursts around a dark core. Elements re-roll on timed epochs with a glitch punch and slow rotation.

### Parameters

| Parameter | Label | Default | Range | Description |
|-----------|-------|---------|-------|-------------|
| `speed` | Speed | 1.0 | 0–4 | Time scale driving all animation (ISF version only; VS2 uses the layer Speed control). |
| `density` | Density | 0.6 | 0–1 | How many rings, arcs, glyphs and fans appear per scene change. |
| `brightness` | Brightness | 1.0 | 0.2–3 | Overall glow exposure of the HUD elements. |
| `colorShift` | Color Shift | 0.0 | 0–1 | Shifts the red and cyan palette hues. |
| `seed` | Seed | 0.0 | 0–100 | Randomizes the procedural layout of all elements. |
| `changeRate` | Change Rate | 0.5 | 0–1 | How often the scene re-rolls — higher values change faster. |
| `warp` | Warp Streaks | 0.4 | 0–1 | Amount of outward-flying warp star streaks. |
| `burst` | Radial Burst | 0.4 | 0–1 | Frequency and intensity of full radial line bursts. |

### Downloads

- [radial-hud.frag](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/radial-hud/radial-hud.frag) — VS2 version
- [radial-hud.fs](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/radial-hud/radial-hud.fs) — ISF version
