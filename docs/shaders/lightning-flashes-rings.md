---
layout: shader
title: Lightning Flashes Rings
---

## Lightning Flashes Rings

<video controls preload="none" poster="https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/lightning-flashes-rings/lightning-flashes-rings.png" style="width:100%;border-radius:8px;">
  <source src="https://github.com/user-attachments/assets/68b7b854-d36e-4dd0-b7ec-832cba021295" type="video/mp4">
</video>

Multiple lightning bolt shapes filled with expanding concentric rings that pulse outward from the center. Each bolt drifts at its own pace and carries its own hue, creating a hypnotic radial flash pattern. In VS2, map audio or MIDI to the parameters to make it reactive.

### Parameters

| Parameter | Label | Default | Range | Description |
|-----------|-------|---------|-------|-------------|
| `speed` | Speed | 1.0 | 0–4 | Time scale driving the ring animation (ISF version only; VS2 uses the layer Speed control). |
| `zoom` | Zoom | 0.85 | 0.2–3 | Scale of the lightning flashes and rings. |
| `rotation` | Rotation | 0.0 | 0–360 | Rotation of the whole pattern in degrees. |
| `flashes` | Flashes | 3.0 | 1–8 | Number of lightning bolt flashes. |
| `density` | Ring Density | 30.0 | 4–100 | Number and spacing of the concentric rings. |
| `spread` | Spread | 0.35 | -1–1 | Horizontal spacing between the flashes. |
| `sizeVariation` | Size Variation | 0.15 | -0.9–0.9 | Size differences between the flashes. |
| `colorShift` | Color Shift | 0.333 | 0–1 | Shifts the hue palette of the flashes. |

### Downloads

- [lightning-flashes-rings.frag](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/lightning-flashes-rings/lightning-flashes-rings.frag) — VS2 version
- [lightning-flashes-rings.fs](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/lightning-flashes-rings/lightning-flashes-rings.fs) — ISF version
