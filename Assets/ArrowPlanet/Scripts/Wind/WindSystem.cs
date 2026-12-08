using System.Collections.Generic;
using UnityEngine;

namespace ArrowPlanet.Wind
{
    using ArrowPlanet.Core;
    using ArrowPlanet.Geo;

    /// <summary>
    /// Holds wind zones and applies target randomization (no physical arrow deflection).
    /// </summary>
    public class WindSystem : MonoBehaviour
    {
        public List<WindZone> zones = new List<WindZone>();

        [Tooltip("Earth radius in km used to convert km offsets to lat/lon degrees.")]
        public double earthRadiusKm = 6371.0;

        public WindZone FindContainingZone(LatLon point)
        {
            WindZone best = null;
            double bestDist = double.MaxValue;
            foreach (var zone in zones)
            {
                double dist = GeoMapper.DistanceKm(point, zone.Center, earthRadiusKm);
                if (dist <= zone.RadiusKm && dist < bestDist)
                {
                    best = zone;
                    bestDist = dist;
                }
            }
            return best;
        }

        /// <summary>
        /// Returns the (possibly randomized) target. Randomization happens only when the bullseye is inside a zone
        /// and a strength roll passes. Offset radius is limited by the zone radius.
        /// </summary>
        public LatLon ApplyWindRandomization(LatLon bullseye, out WindZone appliedZone, out bool randomized)
        {
            appliedZone = FindContainingZone(bullseye);
            randomized = false;
            if (appliedZone == null) return bullseye;
            if (Random.value > appliedZone.Strength01) return bullseye;

            // Random point within zone radius (uniform over area).
            double rKm = appliedZone.RadiusKm * System.Math.Sqrt(Random.value);
            double bearingRad = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            LatLon offset = OffsetLatLon(bullseye, rKm, bearingRad);
            randomized = true;
            return offset;
        }

        private LatLon OffsetLatLon(LatLon origin, double distanceKm, double bearingRad)
        {
            double angular = distanceKm / earthRadiusKm;
            double lat1 = origin.Latitude * Mathf.Deg2Rad;
            double lon1 = origin.Longitude * Mathf.Deg2Rad;

            double lat2 = System.Math.Asin(
                System.Math.Sin(lat1) * System.Math.Cos(angular) +
                System.Math.Cos(lat1) * System.Math.Sin(angular) * System.Math.Cos(bearingRad));
            double lon2 = lon1 + System.Math.Atan2(
                System.Math.Sin(bearingRad) * System.Math.Sin(angular) * System.Math.Cos(lat1),
                System.Math.Cos(angular) - System.Math.Sin(lat1) * System.Math.Sin(lat2));

            return new LatLon(lat2 * Mathf.Rad2Deg, GeoMapper.NormalizeLongitude(lon2 * Mathf.Rad2Deg));
        }
    }
}
