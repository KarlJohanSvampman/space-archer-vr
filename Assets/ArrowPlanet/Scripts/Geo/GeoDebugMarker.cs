using UnityEngine;

namespace ArrowPlanet.Geo
{
    using ArrowPlanet.Core;

    /// <summary>Places this object at a lat/lon on the globe (useful for texture/calibration checks).</summary>
    public class GeoDebugMarker : MonoBehaviour
    {
        public GeoMapper mapper;
        public double latitude;
        public double longitude;
        public float surfaceOffset = 0.02f;

        private void LateUpdate()
        {
            if (mapper == null) return;
            transform.position = mapper.LatLonToWorld(new LatLon(latitude, longitude), surfaceOffset);
            transform.up = (transform.position - mapper.planet.position).normalized;
        }
    }
}
