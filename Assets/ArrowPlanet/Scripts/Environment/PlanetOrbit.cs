using UnityEngine;

namespace ArrowPlanet.Environment
{
    /// <summary>Spins the planet on its axis and orbits it around a sun.</summary>
    public class PlanetOrbit : MonoBehaviour
    {
        [Header("Spin")]
        public Transform planet;
        public Vector3 spinAxisLocal = Vector3.up;
        [Tooltip("Degrees per second.")]
        public float spinDegreesPerSecond = 10f;

        [Header("Orbit")]
        public Transform sun;
        public float orbitRadius = 20f;
        [Tooltip("Degrees per second around the sun.")]
        public float orbitDegreesPerSecond = 2f;
        public Vector3 orbitAxis = Vector3.up;

        private float orbitAngle;

        private void Reset()
        {
            planet = transform;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (planet != null)
            {
                planet.Rotate(spinAxisLocal, spinDegreesPerSecond * dt, Space.Self);
            }

            if (sun != null)
            {
                orbitAngle += orbitDegreesPerSecond * dt;
                Quaternion rot = Quaternion.AngleAxis(orbitAngle, orbitAxis.normalized);
                Vector3 offset = rot * (Vector3.right * orbitRadius);
                transform.position = sun.position + offset;
            }
        }
    }
}
