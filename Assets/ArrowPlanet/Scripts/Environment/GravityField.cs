using UnityEngine;

namespace ArrowPlanet.Environment
{
    /// <summary>Applies radial gravity toward the planet center to registered arrow rigidbodies.</summary>
    public class GravityField : MonoBehaviour
    {
        public Transform planetCenter;
        [Tooltip("Gravitational constant used for gameplay tuning (not real-world scale).")]
        public float gravityStrength = 50f;
        [Tooltip("Max distance where gravity applies. 0 = infinite.")]
        public float maxDistance = 0f;
        [Tooltip("Use inverse-square falloff (more realistic) or constant acceleration.")]
        public bool inverseSquare = true;

        private void Reset()
        {
            planetCenter = transform;
        }

        public void ApplyGravity(Rigidbody body)
        {
            if (body == null || planetCenter == null) return;
            Vector3 toCenter = planetCenter.position - body.position;
            float dist = toCenter.magnitude;
            if (dist < 0.001f) return;
            if (maxDistance > 0f && dist > maxDistance) return;

            float accel = gravityStrength;
            if (inverseSquare)
            {
                accel = gravityStrength / Mathf.Max(dist * dist, 0.01f);
            }

            body.AddForce(toCenter.normalized * accel, ForceMode.Acceleration);
        }
    }
}
