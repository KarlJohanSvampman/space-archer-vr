# Earth Texture / UV Mapping Guide

This project maps hits using planet-local math (not mesh UVs), so gameplay coordinates work even with a plain sphere.

## Globe orientation assumptions (GeoMapper)
- `Y+` = North pole
- Equatorial plane = XZ
- `lat = asin(y / r)`
- `lon = atan2(z, x) + longitudeOffsetDeg`

If your Earth texture appears rotated/offset, adjust `GeoMapper.longitudeOffsetDeg` until a known point lands correctly.

## Quick calibration
1. Add a small marker object in the scene.
2. At runtime, set its position with `GeoMapper.LatLonToWorld(new LatLon(0, 0), 0.02f)` (Gulf of Guinea / prime meridian-equator) and another for a known city (e.g. Tokyo `35.6762, 139.6503`).
3. If markers are consistently east/west of the texture, change `longitudeOffsetDeg` (e.g. +90, -90, 180).
4. If north/south is flipped, your globe mesh axis is different; rotate the mesh or adjust the mapping.

## Texture tips
- Use an **equirectangular** Earth texture (lon/lat plate carrée).
- A standard Unity sphere UV is equirectangular-like, but prime-meridian alignment varies by texture.
- For visual hit markers, place them using `GeoMapper.LatLonToWorld(hitLatLon, smallOffset)` so they sit on the surface.

## Country borders / target accuracy
- `Assets/ArrowPlanet/Resources/nations_geo.json` contains simplified country polygons (derived from world.geo.json) with `AreaKm2` and outer rings.
- `NationDatabase` loads it by default.
- `TargetSystem` picks a nation by difficulty (`MaxNationAreaKm2`) and samples a point inside polygon rings.
- For higher accuracy (small islands/microstates), replace with a higher-resolution GeoJSON and rerun the conversion script.
