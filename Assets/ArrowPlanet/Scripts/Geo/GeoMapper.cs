using UnityEngine;

namespace ArrowPlanet.Geo
{
    using ArrowPlanet.Core;

    /// <summary>
    /// Maps between world hit points and geographic coordinates on a spherical planet.
    /// The planet is treated as an analytic sphere (SphereCollider); mesh resolution does not affect hit precision.
    /// </summary>
    public class GeoMapper : MonoBehaviour
    {
        [Tooltip("Planet transform whose local space defines the globe. Must match the planet's visual orientation.")]
        public Transform planet;
        [Tooltip("Planet radius in world units (must match SphereCollider radius * scale).")]
        public float planetRadius = 1f;
        [Tooltip("Longitude offset in degrees to align local +X/+Z with the texture's prime meridian.")]
        public double longitudeOffsetDeg = 0;

        public LatLon WorldToLatLon(Vector3 worldPoint)
        {
            Vector3 local = planet.InverseTransformPoint(worldPoint);
            return LocalToLatLon(local);
        }

        public LatLon LocalToLatLon(Vector3 localPoint)
        {
            // Normalize to sphere surface direction.
            Vector3 n = localPoint.normalized;
            // Assumes Y is north pole, X/Z form equatorial plane. Adjust if your globe mesh uses a different axis.
            double lat = System.Math.Asin(Mathf.Clamp(n.y, -1f, 1f)) * Mathf.Rad2Deg;
            double lon = System.Math.Atan2(n.z, n.x) * Mathf.Rad2Deg + longitudeOffsetDeg;
            lon = NormalizeLongitude(lon);
            return new LatLon(lat, lon);
        }

        public Vector3 LatLonToWorld(LatLon latLon, float radiusOffset = 0f)
        {
            return planet.TransformPoint(LatLonToLocal(latLon, radiusOffset));
        }

        public Vector3 LatLonToLocal(LatLon latLon, float radiusOffset = 0f)
        {
            double latRad = latLon.Latitude * Mathf.Deg2Rad;
            double lonRad = (latLon.Longitude - longitudeOffsetDeg) * Mathf.Deg2Rad;
            double cosLat = System.Math.Cos(latRad);
            float x = (float)(cosLat * System.Math.Cos(lonRad));
            float y = (float)(System.Math.Sin(latRad));
            float z = (float)(cosLat * System.Math.Sin(lonRad));
            return new Vector3(x, y, z) * (planetRadius + radiusOffset);
        }

        public static double NormalizeLongitude(double lon)
        {
            while (lon > 180) lon -= 360;
            while (lon < -180) lon += 360;
            return lon;
        }

        /// <summary>Great-circle distance in kilometers (assumes Earth-like radius in km for scoring).</summary>
        public static double DistanceKm(LatLon a, LatLon b, double sphereRadiusKm = 6371.0)
        {
            double lat1 = a.Latitude * Mathf.Deg2Rad;
            double lat2 = b.Latitude * Mathf.Deg2Rad;
            double dLat = (b.Latitude - a.Latitude) * Mathf.Deg2Rad;
            double dLon = (b.Longitude - a.Longitude) * Mathf.Deg2Rad;
            double h = System.Math.Sin(dLat / 2) * System.Math.Sin(dLat / 2) +
                       System.Math.Cos(lat1) * System.Math.Cos(lat2) *
                       System.Math.Sin(dLon / 2) * System.Math.Sin(dLon / 2);
            return 2 * sphereRadiusKm * System.Math.Asin(System.Math.Min(1, System.Math.Sqrt(h)));
        }
    }
}
