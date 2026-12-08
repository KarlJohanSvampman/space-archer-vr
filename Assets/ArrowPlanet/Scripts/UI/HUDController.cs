using UnityEngine;
using UnityEngine.UI;

namespace ArrowPlanet.UI
{
    using ArrowPlanet.Core;

    /// <summary>Simple HUD stub. Wire up Text fields in a world-space VR canvas.</summary>
    public class HUDController : MonoBehaviour
    {
        public GameManager gameManager;
        public Text targetText;
        public Text timerText;
        public Text scoreText;
        public Text lastShotText;

        private void Update()
        {
            if (gameManager == null) return;

            if (timerText != null)
                timerText.text = $"Time: {Mathf.CeilToInt(gameManager.TimeRemaining)}s";

            if (scoreText != null)
                scoreText.text = $"Score: {gameManager.TotalScore}  Shots: {gameManager.ShotsFired}";

            if (targetText != null && gameManager.CurrentTarget != null)
            {
                var t = gameManager.CurrentTarget;
                string wind = t.WindRandomized ? $" (wind-shifted from {t.Bullseye})" : "";
                targetText.text = $"Target: {t.Nation?.Name}\n{t.AdjustedTarget}{wind}";
            }

            if (lastShotText != null && gameManager.Results.Count > 0)
            {
                var last = gameManager.Results[gameManager.Results.Count - 1];
                lastShotText.text = $"Last: {last.Reason}  {last.Impact}\nDist: {last.DistanceToTargetKm:F1} km  Score: {last.Score}";
            }
        }
    }
}
