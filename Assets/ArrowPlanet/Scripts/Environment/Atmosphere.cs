using UnityEngine;

namespace ArrowPlanet.Environment
{
    /// <summary>
    /// Detects atmosphere entry and decides burn-up based on entry angle.
    /// Angle is measured from grazing (0 = tangent/grazing, 90 = straight in).
    /// </summary>
    public class Atmosphere : MonoBehaviour
    {
        public Transform planetCenter;
        [Tooltip("Atmosphere radius in world units.")]
        public float atmosphereRadius = 1.2f;
        [Tooltip("Degrees from grazing above which the arrow burns up.")]
        public float burnAngleFromTangentDeg = 45f;

        private void Reset()
        {
            planetCenter = transform;
        }

        public bool IsInsideAtmosphere(Vector3 worldPoint)
        {
            if (planetCenter == null) return false;
            return (worldPoint - planetCenter.position).magnitude <= atmosphereRadius;
        }

        /// <summary>
        /// Returns entry angle in degrees from grazing (0..90). Steeper = larger.
        /// </summary>
        public float EntryAngleFromTangentDeg(Vector3 worldPoint, Vector3 velocity)
        {
            if (planetCenter == null || velocity.sqrMagnitude < 0.0001f) return 0f;
            Vector3 normal = (worldPoint - planetCenter.position).normalized; // outward
            float radialComponent = Mathf.Abs(Vector3.Dot(velocity.normalized, normal));
            // radialComponent = sin(angle from tangent)
            return Mathf.Asin(Mathf.Clamp(radialComponent, 0f, 1f)) * Mathf.Rad2Deg;
        }

        public bool ShouldBurnUp(Vector3 worldPoint, Vector3 velocity)
        {
            return EntryAngleFromTangentDeg(worldPoint, velocity) > burnAngleFromTangentDeg;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (planetCenter == null) return;
            Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.25f);
            Gizmos.DrawWireSphere(planetCenter.position, atmosphereRadius);
        }
#endif
    }
}
