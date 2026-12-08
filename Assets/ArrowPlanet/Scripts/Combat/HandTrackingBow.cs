using UnityEngine;

namespace ArrowPlanet.Combat
{
    /// <summary>
    /// Finger/hand-tracking bow pull (no hard XR Hands package dependency).
    /// Works by finding hand joint transforms by name in the scene (XR Hands / XR Origin hand rigs).
    /// Pinch (thumb tip near index tip) while near the bow string to pull; release pinch to fire.
    /// </summary>
    public class HandTrackingBow : MonoBehaviour
    {
        public SimpleBow bow;
        public Transform bowStringRest; // center of bow string / grab zone
        public float grabRadius = 0.12f;
        public float pinchDistance = 0.03f;
        public float maxPullDistance = 0.45f;

        [Header("Optional manual joint refs (auto-found by name if empty)")]
        public Transform leftThumbTip;
        public Transform leftIndexTip;
        public Transform rightThumbTip;
        public Transform rightIndexTip;

        private bool pulling;
        private Transform activeHand; // index tip driving pull

        private void Update()
        {
            if (bow == null) return;
            if (bowStringRest == null) bowStringRest = transform;

            TryResolveJoints();

            bool leftPinch = IsPinching(leftThumbTip, leftIndexTip);
            bool rightPinch = IsPinching(rightThumbTip, rightIndexTip);

            if (!pulling)
            {
                if (leftPinch && IsNearString(leftIndexTip)) StartPull(leftIndexTip);
                else if (rightPinch && IsNearString(rightIndexTip)) StartPull(rightIndexTip);
            }
            else
            {
                bool stillPinching = (activeHand == leftIndexTip && leftPinch) || (activeHand == rightIndexTip && rightPinch);
                if (!stillPinching || activeHand == null)
                {
                    bow.Release();
                    pulling = false;
                    activeHand = null;
                    return;
                }

                // Pull amount = distance pulled back from string rest along bow's aim direction.
                Vector3 aimForward = bow.aimTransform != null ? bow.aimTransform.forward : transform.forward;
                float pull = Vector3.Dot(bowStringRest.position - activeHand.position, aimForward);
                float amount = Mathf.Clamp01(pull / maxPullDistance);
                bow.SetPullAmount(amount);
            }
        }

        private void StartPull(Transform hand)
        {
            activeHand = hand;
            pulling = true;
            bow.BeginPull();
        }

        private bool IsPinching(Transform thumb, Transform index)
        {
            if (thumb == null || index == null) return false;
            return Vector3.Distance(thumb.position, index.position) <= pinchDistance;
        }

        private bool IsNearString(Transform hand)
        {
            if (hand == null || bowStringRest == null) return false;
            return Vector3.Distance(hand.position, bowStringRest.position) <= grabRadius;
        }

        private void TryResolveJoints()
        {
            if (leftThumbTip == null) leftThumbTip = FindContains("Left", "ThumbTip");
            if (leftIndexTip == null) leftIndexTip = FindContains("Left", "IndexTip");
            if (rightThumbTip == null) rightThumbTip = FindContains("Right", "ThumbTip");
            if (rightIndexTip == null) rightIndexTip = FindContains("Right", "IndexTip");
        }

        private static Transform FindContains(string hand, string joint)
        {
            // Common XR Hands naming patterns.
            var all = GameObject.FindObjectsOfType<Transform>(true);
            Transform best = null;
            for (int i = 0; i < all.Length; i++)
            {
                string n = all[i].name;
                if (n.IndexOf(joint, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (n.IndexOf(hand, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                best = all[i];
                break;
            }
            return best;
        }
    }
}
