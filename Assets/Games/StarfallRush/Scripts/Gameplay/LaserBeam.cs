using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Laser Lane: garis peringatan berkedip lebih dulu, lalu sinar vertikal aktif sebentar.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class LaserBeam : MonoBehaviour
    {
        [SerializeField] private float warningDuration = 1.3f;
        [SerializeField] private float activeDuration = 0.5f;
        [SerializeField] private float warningWidth = 0.08f;
        [SerializeField] private float activeWidth = 0.6f;
        [SerializeField] private float height = 12f;

        private SpriteRenderer sr;
        private BoxCollider2D box;
        private float timer;
        private bool firing;
        private bool hasHit;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.enabled = false;
            transform.localScale = new Vector3(warningWidth, height, 1f);
        }

        private void Start()
        {
            timer = warningDuration;
            AudioManager.Instance.PlayLaserWarn();
        }

        private void Update()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null || !lm.IsPlaying) return;

            timer -= Time.deltaTime;

            if (!firing)
            {
                float blink = Mathf.PingPong(Time.time * 6f, 1f);
                Color warnCol = Palette.Terracotta;
                warnCol.a = Mathf.Lerp(0.32f, 0.78f, blink);
                sr.color = warnCol;
                if (timer <= 0f)
                {
                    firing = true;
                    timer = activeDuration;
                    box.enabled = true;
                    transform.localScale = new Vector3(activeWidth, height, 1f);
                    sr.color = Palette.Hex("#FFC9D4", 0.9f);
                    if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.12f, 0.06f);
                }
            }
            else
            {
                float t = Mathf.Clamp01(timer / activeDuration);
                sr.color = Palette.Hex("#FFC9D4", 0.85f * t + 0.1f);
                if (timer <= 0f) Destroy(gameObject);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!firing || hasHit || !other.CompareTag("Player")) return;
            hasHit = true;
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage();
        }
    }
}
