---
layout: shader
title: Social Popups
---

## Social Popups

<video controls preload="none" poster="https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/social-popups/social-popups.png" style="width:100%;border-radius:8px;">
  <source src="https://github.com/user-attachments/assets/3bdfb3fb-174a-4791-86fb-b85eec1e4783" type="video/mp4">
</video>

Social media notification bubbles with heart, thumbs up and smiley icons that pop in with an overshoot, drift upward, blur and fade out at three depth layers. The background is transparent so the bubbles can be overlaid on other layers.

### Parameters

| Parameter | Label | Default | Range | Description |
|-----------|-------|---------|-------|-------------|
| `speed` | Speed | 1.0 | 0–4 | Time scale driving the popup animation (ISF version only; VS2 uses the layer Speed control). |
| `size` | Size | 0.5 | 0–1 | Size of the notification bubbles. |
| `density` | Density | 0.5 | 0–1 | How often bubbles appear — the fraction of time each grid cell is occupied. |
| `lifetime` | Duration | 3.0 | 0.5–10 | Lifetime of each bubble in seconds, including pop-in, drift and fade. |
| `colorShift` | Color Shift | 0.0 | 0–1 | Rotates the bubble palette around the colour wheel. |
| `icon` | Icon | 0.0 | 0–3 | Icon in the bubble: 0 = Heart, 1 = Thumbs Up, 2 = Smiley, 3 = Random Mix. |
| `blur` | Blur | 0.5 | 0–1 | Edge softness of the bubbles, stronger for the distant layers. |

### Downloads

- [social-popups.frag](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/social-popups/social-popups.frag) — VS2 version
- [social-popups.fs](https://raw.githubusercontent.com/HaraldWalker/sonicwalker-shaders/main/shaders/generators/social-popups/social-popups.fs) — ISF version
