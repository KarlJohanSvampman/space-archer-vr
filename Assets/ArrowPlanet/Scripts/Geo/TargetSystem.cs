using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ArrowPlanet.Geo
{
    using ArrowPlanet.Core;
    using ArrowPlanet.Wind;

    /// <summary>
    /// Picks a target nation by difficulty (smaller nations = harder) and generates a bullseye.
    /// Wind randomization is applied via WindSystem (target-only; no physical deflection).
    /// </summary>
    public class TargetSystem : MonoBehaviour
    {
        public WindSystem windSystem;
        public List<NationInfo> nations = new List<NationInfo>();

        [Tooltip("Fallback if no nation dataset is loaded.")]
        public NationInfo fallbackNation = new NationInfo
        {
            Name = "Test Nation",
            IsoCode = "TST",
            AreaKm2 = 100000,
            MinLat = 40, MaxLat = 50,
            MinLon = -5, MaxLon = 10
        };

        public TargetSelection PickTarget(DifficultyConfig difficulty)
        {
            NationInfo nation = PickNation(difficulty.MaxNationAreaKm2);
            LatLon bullseye = RandomPointInNation(nation);
            LatLon adjusted = bullseye;
            WindZone zone = null;
            bool randomized = false;

            if (windSystem != null)
            {
                adjusted = windSystem.ApplyWindRandomization(bullseye, out zone, out randomized);
                // Optional: clamp adjusted target back into nation bounds/polygon when you have real borders.
            }

            return new TargetSelection
            {
                Nation = nation,
                Bullseye = bullseye,
                AdjustedTarget = adjusted,
                AppliedWindZone = zone,
                WindRandomized = randomized
            };
        }

        private NationInfo PickNation(double maxAreaKm2)
        {
            var candidates = nations.Where(n => n.AreaKm2 <= maxAreaKm2 && n.AreaKm2 > 0).ToList();
            if (candidates.Count == 0) candidates = nations.Where(n => n.AreaKm2 > 0).ToList();
            if (candidates.Count == 0) return fallbackNation;
            return candidates[Random.Range(0, candidates.Count)];
        }

        private LatLon RandomPointInNation(NationInfo nation)
        {
            // Uniform in bounding box, rejected by polygon containment when rings are available.
            for (int i = 0; i < 300; i++)
            {
                double lat = Random.Range((float)nation.MinLat, (float)nation.MaxLat);
                double lon = Random.Range((float)nation.MinLon, (float)nation.MaxLon);
                var p = new LatLon(lat, lon);
                if (nation.Contains(p)) return p;
            }
            return new LatLon((nation.MinLat + nation.MaxLat) / 2.0, (nation.MinLon + nation.MaxLon) / 2.0);
        }
    }
}
