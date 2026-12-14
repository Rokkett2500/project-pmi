using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Meteor jatuh. Mode biasa: jatuh sambil berputar & sedikit bergeser.
    /// Mode Chaser: berbelok perlahan mengejar posisi pemain.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class MeteorObstacle : MonoBehaviour
    {
        [SerializeField] private bool isChaser;
        [SerializeField] private float fallSpeed = 3f;
        [SerializeField] private float drift;
        [SerializeField] private float chaserSteer = 3f;
        [SerializeField] private float chaserMaxDrift = 3f;

        private float spin;
        private bool hit;

        public void Configure(float speed, float horizontalDrift, float scale)
        {
            fallSpeed = speed;
            drift = horizontalDrift;
            transform.localScale = Vector3.one * scale;
        }

        private void Start()
        {
            spin = Random.Range(-120f, 120f);
        }

        private void Update()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null || !lm.IsPlaying) return;

            PlayerController player = PlayerController.Instance;
            if (isChaser && player != null && transform.position.y > player.transform.position.y + 0.6f)
            {
                float dir = Mathf.Sign(player.transform.position.x - transform.position.x);
                drift = Mathf.Clamp(drift + dir * chaserSteer * Time.deltaTime, -chaserMaxDrift, chaserMaxDrift);
            }

            transform.position += new Vector3(drift, -fallSpeed, 0f) * Time.deltaTime;
            transform.Rotate(0f, 0f, spin * Time.deltaTime);

            if (transform.position.y < -6.5f || Mathf.Abs(transform.position.x) > 11f)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hit || !other.CompareTag("Player")) return;
            if (LevelManager.Instance == null || !LevelManager.Instance.IsPlaying) return;

            hit = true;
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage();
            if (FxLibrary.Instance != null)
            {
                FxLibrary.Instance.Burst(transform.position, isChaser ? Palette.Terracotta : Palette.RockBurst, 12, 3f);
            }
            Destroy(gameObject);
        }
    }
}
