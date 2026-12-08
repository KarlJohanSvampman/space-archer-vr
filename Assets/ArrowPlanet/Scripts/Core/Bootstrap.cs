using UnityEngine;
using UnityEngine.UI;

namespace ArrowPlanet.Core
{
    using ArrowPlanet.Combat;
    using ArrowPlanet.Environment;
    using ArrowPlanet.Geo;
    using ArrowPlanet.Wind;
    using ArrowPlanet.UI;

    /// <summary>
    /// Builds a minimal playable scene at runtime (desktop/test mode).
    /// For VR, add an XR Origin (Action Based) to the scene and use the BowLauncher with XR interactors.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Ensure()
        {
            if (FindObjectOfType<GameManager>() != null) return;
            var go = new GameObject("ArrowPlanetBootstrap");
            go.AddComponent<Bootstrap>().Build();
        }

        public void Build()
        {
            // Sun
            var sun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sun.name = "Sun";
            sun.transform.position = Vector3.zero;
            sun.transform.localScale = Vector3.one * 2f;
            var sunMr = sun.GetComponent<MeshRenderer>();
            sunMr.material = new Material(Shader.Find("Unlit/Color"));
            sunMr.material.color = new Color(1f, 0.9f, 0.5f);

            // Earth
            var earth = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earth.name = "Earth";
            try { earth.tag = "Planet"; } catch { /* Add "Planet" tag in TagManager for collision filtering. */ }
            earth.transform.localScale = Vector3.one * 2f; // radius 1
            // Optional texture: place an equirectangular earth texture at Assets/ArrowPlanet/Resources/EarthTexture
            var earthTex = Resources.Load<Texture2D>("EarthTexture");
            if (earthTex != null)
            {
                var mr = earth.GetComponent<MeshRenderer>();
                var shader = Shader.Find("Standard") ?? Shader.Find("Unlit/Texture");
                mr.material = new Material(shader);
                mr.material.mainTexture = earthTex;
            }
            else
            {
                var mr = earth.GetComponent<MeshRenderer>();
                var shader = Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
                mr.material = new Material(shader);
                mr.material.color = new Color(0.2f, 0.35f, 0.8f);
            }
            var planetOrbit = earth.AddComponent<PlanetOrbit>();
            planetOrbit.planet = earth.transform;
            planetOrbit.sun = sun.transform;
            planetOrbit.orbitRadius = 12f;
            planetOrbit.orbitDegreesPerSecond = 3f;
            planetOrbit.spinDegreesPerSecond = -15f; // Earth rotates eastward; flip sign if your texture/orientation differs

            var gravity = earth.AddComponent<GravityField>();
            gravity.planetCenter = earth.transform;
            gravity.gravityStrength = 18f; // Lower = easier to get grazing/orbital entries that don't burn up

            var atmosphere = earth.AddComponent<Atmosphere>();
            atmosphere.planetCenter = earth.transform;
            atmosphere.atmosphereRadius = 1.35f;
            atmosphere.burnAngleFromTangentDeg = 45f;

            // Systems
            var systems = new GameObject("Systems");
            var geo = systems.AddComponent<GeoMapper>();
            geo.planet = earth.transform;
            geo.planetRadius = 1f;

            var wind = systems.AddComponent<WindSystem>();
            // Example wind zones (can be replaced with real storm data).
            wind.zones.Add(new WindZone { Id = "NA-Atlantic", Center = new LatLon(35, -40), RadiusKm = 1200, Strength01 = 0.6f });
            wind.zones.Add(new WindZone { Id = "EU-West", Center = new LatLon(48, 2), RadiusKm = 700, Strength01 = 0.4f });
            wind.zones.Add(new WindZone { Id = "Pacific", Center = new LatLon(10, 150), RadiusKm = 1500, Strength01 = 0.7f });

            var targets = systems.AddComponent<TargetSystem>();
            targets.windSystem = wind;
            var nationDb = systems.AddComponent<NationDatabase>();
            nationDb.targetSystem = targets;

            var gm = systems.AddComponent<GameManager>();
            gm.targetSystem = targets;
            gm.geoMapper = geo;
            gm.atmosphere = atmosphere;
            gm.difficulty = new DifficultyConfig { Name = "Normal", MaxNationAreaKm2 = 600000, RoundTimeSeconds = 120f, BurnAngleFromTangentDeg = 45f };

            // Arrow prefab (simple runtime template)
            var arrowTemplate = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            arrowTemplate.name = "ArrowTemplate";
            arrowTemplate.transform.localScale = new Vector3(0.05f, 0.2f, 0.05f);
            var rb = arrowTemplate.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.linearDamping = 0.25f;
            rb.angularDamping = 0.5f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var arrowProj = arrowTemplate.AddComponent<ArrowProjectile>();
            arrowProj.gravityField = gravity;
            arrowProj.atmosphere = atmosphere;
            arrowProj.geoMapper = geo;
            arrowProj.gameManager = gm;
            arrowTemplate.SetActive(false);

            // Launcher / player rig (desktop test). For VR, replace with XR Origin + bow interactable.
            var rig = new GameObject("PlayerRig");
            rig.transform.position = new Vector3(0, 0, -18);
            var cam = rig.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            rig.AddComponent<AudioListener>();

            var launcherGo = new GameObject("BowLauncher");
            launcherGo.transform.SetParent(rig.transform, false);
            launcherGo.transform.localPosition = new Vector3(0, -0.2f, 0.5f);
            var launcher = launcherGo.AddComponent<BowLauncher>();
            launcher.arrowPrefab = arrowProj;
            launcher.spawnPoint = launcherGo.transform;
            launcher.gravityField = gravity;
            launcher.atmosphere = atmosphere;
            launcher.geoMapper = geo;
            launcher.gameManager = gm;
            launcher.testLaunchSpeed = 11f;

            var bow = launcherGo.AddComponent<SimpleBow>();
            bow.launcher = launcher;
            bow.aimTransform = cam.transform;
            bow.maxLaunchSpeed = 16f;
            bow.minLaunchSpeed = 5f;

            var handBow = launcherGo.AddComponent<HandTrackingBow>();
            handBow.bow = bow;
            handBow.bowStringRest = launcherGo.transform;

            // Space background + sun light
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = Color.black;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.05f, 0.08f);

            var lightGo = new GameObject("SunLight");
            lightGo.transform.SetParent(sun.transform, false);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.intensity = 2.2f;
            light.range = 200f;

            // HUD (screen space overlay for desktop test)
            var canvasGo = new GameObject("HUD");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            var hud = canvasGo.AddComponent<HUDController>();
            hud.gameManager = gm;
            hud.targetText = MakeText(canvasGo.transform, "TargetText", new Vector2(10, -10), new Vector2(900, 80), TextAnchor.UpperLeft);
            hud.timerText = MakeText(canvasGo.transform, "TimerText", new Vector2(10, -100), new Vector2(400, 40), TextAnchor.UpperLeft);
            hud.scoreText = MakeText(canvasGo.transform, "ScoreText", new Vector2(10, -140), new Vector2(500, 40), TextAnchor.UpperLeft);
            hud.lastShotText = MakeText(canvasGo.transform, "LastShotText", new Vector2(10, -190), new Vector2(900, 80), TextAnchor.UpperLeft);

            Debug.Log("[ArrowPlanet] Bootstrap created test scene. Press Space to fire (desktop test). Add XR Origin for VR.");
        }

        private static UnityEngine.UI.Text MakeText(Transform parent, string name, Vector2 pos, Vector2 size, TextAnchor anchor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<UnityEngine.UI.Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 20;
            text.color = Color.white;
            text.alignment = anchor;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            return text;
        }

        private static void SetColor(GameObject go, Color color)
        {
            var r = go.GetComponent<Renderer>();
            if (r != null && r.material != null) r.material.color = color;
        }
    }
}









