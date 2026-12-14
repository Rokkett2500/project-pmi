using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Latar belakang langit kosmik natural: 3 lapis bintang lembut yang bergerak perlahan
    /// dan planet siluet bernuansa tenang sesuai tema level.
    /// </summary>
    public class StarfieldBackdrop : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private Sprite dotSprite;
        [SerializeField] private Sprite planetSprite;

        [Header("Starfield")]
        [SerializeField] private int starCount = 70;
        [SerializeField] private Vector2 halfBounds = new Vector2(9.5f, 5.6f);
        [SerializeField] private Color starTint = new Color(0.96f, 0.98f, 1f, 1f);

        [Header("Dekorasi Planet")]
        [SerializeField] private bool showPlanet = true;
        [SerializeField] private Vector3 planetPosition = new Vector3(5.6f, 2.3f, 4f);
        [SerializeField] private float planetScale = 1.6f;
        [SerializeField] private Color planetTint = new Color(0.76f, 0.90f, 1.00f, 0.24f);

        private Transform[] stars;
        private float[] speeds;

        private void Start()
        {
            BuildStars();
            BuildPlanet();
        }

        private void Update()
        {
            if (stars == null) return;
            float dt = Time.unscaledDeltaTime;
            for (int i = 0; i < stars.Length; i++)
            {
                Transform tr = stars[i];
                if (tr == null) continue;
                Vector3 pos = tr.position;
                pos.y -= speeds[i] * dt;
                if (pos.y < -halfBounds.y)
                {
                    pos.y = halfBounds.y;
                    pos.x = Random.Range(-halfBounds.x, halfBounds.x);
                }
                tr.position = pos;
            }
        }

        private void BuildStars()
        {
            if (dotSprite == null) return;
            stars = new Transform[starCount];
            speeds = new float[starCount];

            for (int i = 0; i < starCount; i++)
            {
                int layer = (i % 3) + 1;
                GameObject go = new GameObject("BgStar_" + i);
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(
                    Random.Range(-halfBounds.x, halfBounds.x),
                    Random.Range(-halfBounds.y, halfBounds.y),
                    5f);
                float size = 0.08f + layer * 0.045f;
                go.transform.localScale = Vector3.one * size;

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = dotSprite;
                sr.sortingOrder = -20;
                Color c = starTint;
                c.a = 0.12f + layer * 0.11f;
                sr.color = c;

                stars[i] = go.transform;
                speeds[i] = 0.28f * layer;
            }
        }

        private void BuildPlanet()
        {
            if (!showPlanet || planetSprite == null) return;
            GameObject go = new GameObject("BackdropPlanet");
            go.transform.SetParent(transform, false);
            go.transform.position = planetPosition;
            go.transform.localScale = Vector3.one * planetScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = planetSprite;
            sr.sortingOrder = -15;
            sr.color = planetTint;
        }
    }
}
