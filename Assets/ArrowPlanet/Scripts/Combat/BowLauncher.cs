using UnityEngine;
#if UNITY_EDITOR && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ArrowPlanet.Combat
{
    using ArrowPlanet.Environment;
    using ArrowPlanet.Geo;

    /// <summary>
    /// Minimal launcher stub. In VR, wire this to an XR grab/pull interaction (XR Interaction Toolkit)
    /// and call Launch() on release with the computed velocity.
    /// </summary>
    public class BowLauncher : MonoBehaviour
    {
        public ArrowProjectile arrowPrefab;
        public Transform spawnPoint;
        public GravityField gravityField;
        public Atmosphere atmosphere;
        public GeoMapper geoMapper;
        public ArrowPlanet.Core.GameManager gameManager;

        [Tooltip("Fallback launch speed for desktop/testing.")]
        public float testLaunchSpeed = 15f;

        private int shotCount;

        public ArrowProjectile Launch(Vector3 velocity)
        {
            if (arrowPrefab == null || spawnPoint == null) return null;
            shotCount++;
            ArrowProjectile arrow = Instantiate(arrowPrefab, spawnPoint.position, Quaternion.LookRotation(velocity.normalized, Vector3.up));
            arrow.gameObject.SetActive(true);
            Rigidbody rb = arrow.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.linearVelocity = velocity;
            arrow.Initialize(shotCount, gravityField, atmosphere, geoMapper, gameManager);
            if (gameManager != null) gameManager.NotifyShotFired(shotCount);
            return arrow;
        }

#if UNITY_EDITOR
        private void Update()
        {
            // Desktop debug: press Space to fire forward.
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Launch(spawnPoint.forward * testLaunchSpeed);
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Launch(spawnPoint.forward * testLaunchSpeed);
            }
#endif
        }
#endif
    }
}
