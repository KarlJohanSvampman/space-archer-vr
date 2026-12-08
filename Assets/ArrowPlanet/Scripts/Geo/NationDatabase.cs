using System.Collections.Generic;
using UnityEngine;

namespace ArrowPlanet.Geo
{
    using ArrowPlanet.Core;

    [System.Serializable]
    public class NationDatabaseFile
    {
        public List<NationInfo> nations = new List<NationInfo>();
    }

    /// <summary>Loads nation data from Resources. Prefers real GeoJSON-derived polygons, falls back to sample.</summary>
    public class NationDatabase : MonoBehaviour
    {
        [Tooltip("Primary resource (GeoJSON-derived, with polygon rings).")]
        public string resourceName = "nations_geo";
        [Tooltip("Fallback resource.")]
        public string fallbackResourceName = "nations_sample";
        public TargetSystem targetSystem;

        private void Awake()
        {
            if (targetSystem == null) targetSystem = GetComponent<TargetSystem>();
            if (targetSystem == null) return;

            TextAsset asset = Resources.Load<TextAsset>(resourceName);
            if (asset == null) asset = Resources.Load<TextAsset>(fallbackResourceName);
            if (asset == null)
            {
                Debug.LogWarning("[ArrowPlanet] No nation database found in Resources.");
                return;
            }

            var data = JsonUtility.FromJson<NationDatabaseFile>(asset.text);
            if (data != null && data.nations != null && data.nations.Count > 0)
            {
                targetSystem.nations = data.nations;
                Debug.Log($"[ArrowPlanet] Loaded {data.nations.Count} nations (polygons: {CountRings(data.nations)} rings).");
            }
        }

        private static int CountRings(List<NationInfo> nations)
        {
            int n = 0;
            foreach (var nation in nations) if (nation.Rings != null) n += nation.Rings.Count;
            return n;
        }
    }
}
