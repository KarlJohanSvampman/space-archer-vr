using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArrowPlanet.Core
{
    [Serializable]
    public struct LatLon
    {
        public double Latitude;  // degrees, -90..90
        public double Longitude; // degrees, -180..180

        public LatLon(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public override string ToString() => $"{Latitude:F5}, {Longitude:F5}";

        public string ToGoogleMapsUrl() =>
            $"https://www.google.com/maps?q={Latitude:F6},{Longitude:F6}";
    }

    [Serializable]
    public class GeoRing
    {
        // Flat [lon,lat, lon,lat, ...] pairs.
        public List<float> lonlat = new List<float>();
    }

    [Serializable]
    public class NationInfo
    {
        public string Name;
        public string IsoCode;
        public double AreaKm2;
        // Bounding box (used for quick reject and as fallback).
        public double MinLat;
        public double MaxLat;
        public double MinLon;
        public double MaxLon;
        // Optional polygon rings (outer rings). When present, used for accurate containment.
        public List<GeoRing> Rings = new List<GeoRing>();

        public bool Contains(LatLon point)
        {
            if (point.Latitude < MinLat || point.Latitude > MaxLat ||
                point.Longitude < MinLon || point.Longitude > MaxLon)
                return false;

            if (Rings == null || Rings.Count == 0)
                return true; // bbox fallback

            // Point-in-polygon over outer rings (any ring contains = inside).
            for (int r = 0; r < Rings.Count; r++)
            {
                var ring = Rings[r];
                if (ring == null || ring.lonlat == null || ring.lonlat.Count < 6) continue;
                if (PointInRing(point.Latitude, point.Longitude, ring.lonlat)) return true;
            }
            return false;
        }

        private static bool PointInRing(double lat, double lon, List<float> lonlat)
        {
            bool inside = false;
            int count = lonlat.Count / 2;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                double yi = lonlat[i * 2 + 1];
                double xi = lonlat[i * 2];
                double yj = lonlat[j * 2 + 1];
                double xj = lonlat[j * 2];
                bool intersect = ((yi > lat) != (yj > lat)) &&
                    (lon < (xj - xi) * (lat - yi) / ((yj - yi) + 1e-12) + xi);
                if (intersect) inside = !inside;
            }
            return inside;
        }
    }

    [Serializable]
    public class WindZone
    {
        public string Id;
        public LatLon Center;
        [Tooltip("Radius in kilometers. Also determines random offset range when triggered.")]
        public float RadiusKm = 100f;
        [Tooltip("0..1 probability that the bullseye is randomized when it falls inside this zone.")]
        [Range(0f, 1f)] public float Strength01 = 0.5f;
        [Tooltip("Optional prevailing wind direction in degrees (for visuals/gameplay hints).")]
        public float DirectionDeg;
    }

    [Serializable]
    public class DifficultyConfig
    {
        public string Name = "Normal";
        [Tooltip("Max nation area in km^2 allowed for this difficulty. Smaller = harder.")]
        public double MaxNationAreaKm2 = 500000;
        public float RoundTimeSeconds = 90f;
        [Tooltip("Atmosphere entry angle (degrees from grazing) above which an arrow burns.")]
        public float BurnAngleFromTangentDeg = 45f;
    }

    public enum ArrowEndReason
    {
        None,
        Impact,
        BurnedUp,
        Missed
    }

    [Serializable]
    public class ShotResult
    {
        public int ShotIndex;
        public ArrowEndReason Reason;
        public LatLon Impact;
        public string ImpactCountry;
        public double DistanceToTargetKm;
        public int Score;
    }

    [Serializable]
    public class TargetSelection
    {
        public NationInfo Nation;
        public LatLon Bullseye;        // pre-generated
        public LatLon AdjustedTarget;  // after wind randomization (may equal Bullseye)
        public WindZone AppliedWindZone; // null if none
        public bool WindRandomized;
    }
}
