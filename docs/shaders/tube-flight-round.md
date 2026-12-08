---
layout: shader
title: Tube Flight Round
---

## Tube Flight Round

<video controls preload="none" poster="https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/tube-flight-round/tube-flight-round.png" style="width:100%;border-radius:8px;">
  <source src="https://github.com/user-attachments/assets/231935b7-d07c-4a85-af60-c0f30ea908ad" type="video/mp4">
</video>

A first-person flight through a grid of floating round tubes with glowing interiors, accompanied by thin white light streaks. The camera drifts and rolls gently while the tube colours come from a five-tone palette with a shiftable hue.

### Parameters

| Parameter | Label | Default | Range | Description |
|-----------|-------|---------|-------|-------------|
| `speed` | Speed | 1.0 | 0–4 | Time scale driving the flight motion (ISF version only; VS2 uses the layer Speed control). |
| `camera` | Lens Width | 0.5 | 0–1 | Width of the camera lens — narrow to wide field of view. |
| `density` | Tube Density | 0.5 | 0.05–1 | Fraction of grid cells that contain a tube. |
| `tubeLen` | Tube Length | 0.6 | 0.1–1 | Length of the tubes along the flight axis. |
| `streaks` | Streaks | 0.5 | 0–1 | Amount of thin white light streaks flying past. |
| `sway` | Camera Sway | 0.5 | 0–1 | Amount of camera drift and roll during the flight. |
| `colorShift` | Color Shift | 0.0 | 0–1 | Rotates the hues of the tube palette. |
| `seed` | Seed | 0.0 | 0–100 | Random seed changing the arrangement of tubes and streaks. |

### Downloads

- [tube-flight-round.frag](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/tube-flight-round/tube-flight-round.frag) — VS2 version
- [tube-flight-round.fs](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/tube-flight-round/tube-flight-round.fs) — ISF version
