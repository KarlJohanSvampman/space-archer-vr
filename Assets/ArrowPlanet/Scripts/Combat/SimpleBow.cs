using UnityEngine;

namespace ArrowPlanet.Combat
{
    /// <summary>
    /// Simple bow mechanic: hold to pull, release to fire.
    /// Desktop test: hold left mouse button to pull, release to shoot.
    /// VR: drive pullPoint from your controller (XR Interaction Toolkit grab/select events can call BeginPull/EndPull and move pullPoint).
    /// </summary>
    public class SimpleBow : MonoBehaviour
    {
        public BowLauncher launcher;
        public Transform aimTransform;      // forward = shoot direction (usually bow/camera)
        public Transform pullPoint;         // moved back while pulling
        public Transform restPoint;         // where pullPoint rests
        public float maxPullDistance = 0.5f;
        public float minLaunchSpeed = 4f;
        public float maxLaunchSpeed = 18f;
        public bool autoFindCameraAim = true;

        private bool pulling;
        private float pullAmount01;

        private void Awake()
        {
            if (autoFindCameraAim && aimTransform == null && Camera.main != null)
                aimTransform = Camera.main.transform;
            if (restPoint == null)
            {
                var rest = new GameObject("BowRestPoint");
                rest.transform.SetParent(transform, false);
                rest.transform.localPosition = Vector3.zero;
                restPoint = rest.transform;
            }
            if (pullPoint == null)
            {
                var pull = new GameObject("BowPullPoint");
                pull.transform.SetParent(transform, false);
                pull.transform.localPosition = Vector3.zero;
                pullPoint = pull.transform;
            }
        }

        private void Update()
        {
            if (launcher == null) return;

#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame) BeginPull();
                if (mouse.leftButton.isPressed && pulling) UpdatePullDesktop();
                if (mouse.leftButton.wasReleasedThisFrame && pulling) Release();
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetMouseButtonDown(0)) BeginPull();
            if (Input.GetMouseButton(0) && pulling) UpdatePullDesktop();
            if (Input.GetMouseButtonUp(0) && pulling) Release();
#endif

            // Visual: move pull point back based on pull amount.
            if (aimTransform != null && pullPoint != null && restPoint != null)
            {
                Vector3 back = -aimTransform.forward;
                pullPoint.position = restPoint.position + back * (pullAmount01 * maxPullDistance);
            }
        }

        public void BeginPull()
        {
            pulling = true;
            pullAmount01 = 0f;
        }

        public void SetPullAmount(float amount01)
        {
            pullAmount01 = Mathf.Clamp01(amount01);
        }

        public void Release()
        {
            if (!pulling) return;
            pulling = false;
            float speed = Mathf.Lerp(minLaunchSpeed, maxLaunchSpeed, pullAmount01);
            pullAmount01 = 0f;
            if (aimTransform == null) return;
            launcher.Launch(aimTransform.forward * speed);
        }

        private void UpdatePullDesktop()
        {
            // Simple desktop pull: hold longer = more pull, capped.
            pullAmount01 = Mathf.Clamp01(pullAmount01 + Time.deltaTime * 1.2f);
        }
    }
}
