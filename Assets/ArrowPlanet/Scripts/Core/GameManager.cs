using System.Collections.Generic;
using UnityEngine;

namespace ArrowPlanet.Core
{
    using ArrowPlanet.Geo;
    using ArrowPlanet.Environment;

    public class GameManager : MonoBehaviour
    {
        [Header("Refs")]
        public TargetSystem targetSystem;
        public GeoMapper geoMapper;
        public Atmosphere atmosphere;

        [Header("Round")]
        public DifficultyConfig difficulty = new DifficultyConfig();
        public bool autoStartOnPlay = true;

        [Header("Scoring")]
        public int maxPointsPerHit = 1000;
        [Tooltip("Points lost per km of distance from target.")]
        public float pointsPerKm = 1f;
        public int burnPenalty = 100;
        public int missPenalty = 50;
        public int nationHitBonus = 250;

        public float TimeRemaining { get; private set; }
        public int TotalScore { get; private set; }
        public int ShotsFired { get; private set; }
        public bool RoundActive { get; private set; }
        public TargetSelection CurrentTarget { get; private set; }
        public readonly List<ShotResult> Results = new List<ShotResult>();

        private void Start()
        {
            if (autoStartOnPlay) StartRound();
        }

        private void Update()
        {
            if (!RoundActive) return;
            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                EndRound();
            }
        }

        public void StartRound()
        {
            Results.Clear();
            TotalScore = 0;
            ShotsFired = 0;
            TimeRemaining = difficulty.RoundTimeSeconds;
            RoundActive = true;

            if (atmosphere != null)
            {
                atmosphere.burnAngleFromTangentDeg = difficulty.BurnAngleFromTangentDeg;
            }

            if (targetSystem != null)
            {
                CurrentTarget = targetSystem.PickTarget(difficulty);
                Debug.Log($"[ArrowPlanet] Target: {CurrentTarget.Nation?.Name} bullseye={CurrentTarget.Bullseye} adjusted={CurrentTarget.AdjustedTarget} windRandomized={CurrentTarget.WindRandomized}");
            }
            else
            {
                Debug.LogWarning("[ArrowPlanet] No TargetSystem assigned.");
            }
        }

        public void EndRound()
        {
            RoundActive = false;
            Debug.Log($"[ArrowPlanet] Round over. Score={TotalScore} shots={ShotsFired}");
        }

        public void NotifyShotFired(int shotIndex)
        {
            ShotsFired = Mathf.Max(ShotsFired, shotIndex);
        }

        public void RegisterShot(int shotIndex, ArrowEndReason reason, LatLon impact)
        {
            var result = new ShotResult
            {
                ShotIndex = shotIndex,
                Reason = reason,
                Impact = impact,
            };

            if (reason == ArrowEndReason.Impact && CurrentTarget != null)
            {
                result.DistanceToTargetKm = GeoMapper.DistanceKm(impact, CurrentTarget.AdjustedTarget);
                int distanceScore = Mathf.Max(0, maxPointsPerHit - Mathf.RoundToInt((float)result.DistanceToTargetKm * pointsPerKm));
                result.Score = distanceScore;

                if (CurrentTarget.Nation != null && CurrentTarget.Nation.Contains(impact))
                {
                    result.Score += nationHitBonus;
                    result.ImpactCountry = CurrentTarget.Nation.Name;
                }
            }
            else if (reason == ArrowEndReason.BurnedUp)
            {
                result.Score = -burnPenalty;
            }
            else if (reason == ArrowEndReason.Missed)
            {
                result.Score = -missPenalty;
            }

            TotalScore += result.Score;
            Results.Add(result);

            Debug.Log($"[ArrowPlanet] Shot#{shotIndex} {reason} impact={impact} distKm={result.DistanceToTargetKm:F1} score={result.Score} total={TotalScore} map={impact.ToGoogleMapsUrl()}");
        }
    }
}

