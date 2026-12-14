using System.Collections.Generic;
using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Efek partikel ringan (thruster roket dan burst saat mengambil bintang/terkena rintangan)
    /// menggunakan sprite circle_soft dengan palet warna natural.
    /// </summary>
    public class FxLibrary : MonoBehaviour
    {
        public static FxLibrary Instance { get; private set; }

        [SerializeField] private Sprite particleSprite;

        private class Particle
        {
            public GameObject go;
            public SpriteRenderer sr;
            public Vector3 velocity;
            public float age;
            public float life;
            public float startScale;
            public Color color;
        }

        private readonly List<Particle> active = new List<Particle>();

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Thruster(Vector3 position)
        {
            if (particleSprite == null) return;
            Vector3 jitter = new Vector3(Random.Range(-0.07f, 0.07f), Random.Range(-0.04f, 0.04f), 0f);
            Vector3 vel = new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(-2.2f, -1.5f), 0f);
            Color col = Color.Lerp(Palette.Terracotta, Palette.Sand, Random.value);
            col.a = 0.65f;
            Spawn(position + jitter, vel, 0.22f, Random.Range(0.22f, 0.34f), col);
        }

        public void Burst(Vector3 position, Color color, int count, float speed)
        {
            if (particleSprite == null) return;
            for (int i = 0; i < count; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float mag = Random.Range(0.35f, 1f) * speed;
                Vector3 vel = new Vector3(Mathf.Cos(angle) * mag, Mathf.Sin(angle) * mag, 0f);
                Color c = color;
                c.a = 0.82f;
                Spawn(position, vel, Random.Range(0.28f, 0.52f), Random.Range(0.18f, 0.36f), c);
            }
        }

        private void Spawn(Vector3 pos, Vector3 vel, float life, float scale, Color col)
        {
            GameObject go = new GameObject("FxDot");
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = particleSprite;
            sr.sortingOrder = 6;
            sr.color = col;

            active.Add(new Particle
            {
                go = go,
                sr = sr,
                velocity = vel,
                age = 0f,
                life = life,
                startScale = scale,
                color = col
            });
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Particle p = active[i];
                if (p.go == null)
                {
                    active.RemoveAt(i);
                    continue;
                }

                p.age += dt;
                if (p.age >= p.life)
                {
                    Destroy(p.go);
                    active.RemoveAt(i);
                    continue;
                }

                float t = p.age / p.life;
                p.go.transform.position += p.velocity * dt;
                p.velocity *= 0.94f;
                p.go.transform.localScale = Vector3.one * Mathf.Lerp(p.startScale, 0.02f, t);

                Color c = p.color;
                c.a = p.color.a * (1f - t);
                p.sr.color = c;
            }
        }
    }
}
