# space-archer-vr

VR-first Unity arcade prototype: fire arrows at a spinning/orbiting Earth. Steep entries burn up in the atmosphere; shallow shots can be captured by gravity and land on a target.

## Target platform
- **VR-first** (OpenXR + XR Interaction Toolkit)
- Primary test device: Meta Quest 2
- Secondary compatibility target: HTC (OpenXR runtime)

## Core mechanics
- Earth spins on its axis and orbits a sun.
- Arrows are physical projectiles affected by planet gravity.
- Atmosphere entry angle determines burn-up (too steep = burn).
- A round picks a target nation at random. **Smaller nations = harder**.
- Bullseye is pre-generated inside the target nation.
- **Wind zones** (point + radius + strength):
  - If the bullseye falls inside a wind zone, randomization happens with probability `strength`.
  - Random offset radius is determined by the wind zone size.
  - Wind does **not** physically deflect arrows (target/bullseye randomization only).
- Score is based on all arrows fired and how close impacts are to the (wind-adjusted) target, with timer pressure.

## Coordinate / hit calculation
- The planet uses a `SphereCollider` (analytic, no face resolution limit).
- On impact: convert world hit point -> planet-local point -> lat/lon.
- Planet-local conversion automatically accounts for Earth's current spin at impact time.

## Open in Unity
1. Create/open this folder as a Unity project (Unity 2022.3 LTS or Unity 6 LTS recommended).
2. Install/enable OpenXR + XR Interaction Toolkit.
3. Enable OpenXR feature group for Meta Quest / your HTC runtime.
4. Create a scene with: XR Origin (Action Based), Sun, Earth (SphereCollider + GravityField + Atmosphere), Bow/Arrow rig, and a `GameManager`.

## Folder layout
- `Assets/ArrowPlanet/Scripts/Core` - game state, types, scoring
- `Assets/ArrowPlanet/Scripts/Geo` - lat/lon mapping, target selection
- `Assets/ArrowPlanet/Scripts/Environment` - orbit/spin, gravity, atmosphere
- `Assets/ArrowPlanet/Scripts/Wind` - wind zones and randomization
- `Assets/ArrowPlanet/Scripts/Combat` - arrow projectile / launcher
- `Assets/ArrowPlanet/Scripts/UI` - HUD

## Notes
- Country selection/hit validation needs a country dataset (GeoJSON polygons or a country-id texture aligned to the globe UV). The scaffold includes a simple hook for this.
- Google Maps integration can be added as a link/display (`https://www.google.com/maps?q=<lat>,<lon>`) or reverse-geocoding API (requires key/terms).

## Country data & mapping
- `Assets/ArrowPlanet/Resources/nations_geo.json` contains simplified real-country polygons (outer rings) + approximate areas. Loaded by `NationDatabase` at runtime.
- `TargetSystem` picks nations by `DifficultyConfig.MaxNationAreaKm2` (smaller = harder) and samples bullseye points inside polygon rings.
- See `Assets/ArrowPlanet/UV_MAPPING.md` for Earth texture alignment / lat-lon calibration (`GeoMapper.longitudeOffsetDeg`, `GeoDebugMarker`).
