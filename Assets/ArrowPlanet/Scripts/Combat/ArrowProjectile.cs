using UnityEngine;

namespace ArrowPlanet.Combat
{
    using ArrowPlanet.Core;
    using ArrowPlanet.Environment;
    using ArrowPlanet.Geo;

    [RequireComponent(typeof(Rigidbody))]
    public class ArrowProjectile : MonoBehaviour
    {
        public GravityField gravityField;
        public Atmosphere atmosphere;
        public GeoMapper geoMapper;
        public ArrowPlanet.Core.GameManager gameManager;

        [Tooltip("Destroy arrow after this many seconds if it never hits.")]
        public float maxLifetimeSeconds = 60f;

        private Rigidbody body;
        private bool resolved;
        private float age;
        private bool wasInsideAtmosphere;
        private int shotIndex;

        public void Initialize(int index, GravityField gravity, Atmosphere atmo, GeoMapper mapper, ArrowPlanet.Core.GameManager gm)
        {
            shotIndex = index;
            gravityField = gravity;
            atmosphere = atmo;
            geoMapper = mapper;
            gameManager = gm;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (resolved) return;
            age += Time.fixedDeltaTime;
            if (age > maxLifetimeSeconds)
            {
                Resolve(ArrowEndReason.Missed, transform.position);
                return;
            }

            if (gravityField != null) gravityField.ApplyGravity(body);

            if (atmosphere != null)
            {
                bool inside = atmosphere.IsInsideAtmosphere(transform.position);
                // Evaluate burn on atmosphere entry.
                if (inside && !wasInsideAtmosphere)
                {
                    if (atmosphere.ShouldBurnUp(transform.position, body.linearVelocity))
                    {
                        Resolve(ArrowEndReason.BurnedUp, transform.position);
                        return;
                    }
                }
                // Light atmospheric drag to make orbits/captures feel natural.
                if (inside)
                {
                    body.linearVelocity *= 0.995f;
                }
                wasInsideAtmosphere = inside;
            }

            // Orient arrow along velocity for readability.
            if (body.linearVelocity.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(body.linearVelocity.normalized, Vector3.up);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (resolved) return;
            // Treat any collision with the planet surface as impact.
            if (collision.collider.GetComponentInParent<ArrowPlanet.Environment.PlanetOrbit>() != null ||
                collision.collider.CompareTag("Planet"))
            {
                Vector3 hitPoint = collision.GetContact(0).point;
                Resolve(ArrowEndReason.Impact, hitPoint);
            }
        }

        private void Resolve(ArrowEndReason reason, Vector3 worldPoint)
        {
            if (resolved) return;
            resolved = true;

            LatLon impact = new LatLon(0, 0);
            if (geoMapper != null)
            {
                impact = geoMapper.WorldToLatLon(worldPoint);
            }

            SpawnEffect(reason, worldPoint);

            if (gameManager != null)
            {
                gameManager.RegisterShot(shotIndex, reason, impact);
            }
            else
            {
                Debug.Log($"[ArrowPlanet] Shot {shotIndex} {reason} at {impact} {impact.ToGoogleMapsUrl()}");
            }

            Destroy(gameObject);
        }

        private void SpawnEffect(ArrowEndReason reason, Vector3 worldPoint)
        {
            Color color;
            int count;
            float size;
            float speed;
            switch (reason)
            {
                case ArrowEndReason.BurnedUp:
                    color = new Color(1f, 0.45f, 0.1f);
                    count = 28;
                    size = 0.12f;
                    speed = 2.5f;
                    break;
                case ArrowEndReason.Impact:
                    color = new Color(0.4f, 1f, 0.5f);
                    count = 20;
                    size = 0.08f;
                    speed = 1.5f;
                    break;
                default:
                    color = new Color(0.8f, 0.8f, 0.8f);
                    count = 10;
                    size = 0.06f;
                    speed = 1f;
                    break;
            }

            var go = new GameObject($"ArrowEffect_{reason}");
            go.transform.position = worldPoint;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = false;
            main.duration = 0.6f;
            main.startLifetime = 0.7f;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.maxParticles = count;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.05f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Unlit/Color"));
            renderer.material.color = color;

            ps.Play();
            Destroy(go, 1.5f);
        }
    }
}
