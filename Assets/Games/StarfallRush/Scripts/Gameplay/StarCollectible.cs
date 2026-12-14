using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Bintang koleksi: Gold Star (+10) dan Nova Star (+30). Tertarik ke pemain saat Star Magnet aktif.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class StarCollectible : MonoBehaviour
    {
        [SerializeField] private bool isNova;
        [SerializeField] private int basePoints = 10;
        [SerializeField] private float fallSpeed = 2.4f;
        [SerializeField] private float magnetRadius = 4.5f;
        [SerializeField] private float magnetSpeed = 9f;
        [SerializeField] private float baseScale = 0.8f;

        private float seed;
        private bool collected;

        public void Configure(float speed)
        {
            fallSpeed = speed;
        }

        private void Start()
        {
            seed = Random.Range(0f, 10f);
        }

        private void Update()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null || !lm.IsPlaying) return;

            PlayerController player = PlayerController.Instance;
            bool pulled = false;
            if (player != null && player.IsMagnetActive)
            {
                Vector3 toPlayer = player.transform.position - transform.position;
                if (toPlayer.magnitude <= magnetRadius)
                {
                    transform.position = Vector3.MoveTowards(transform.position, player.transform.position, magnetSpeed * Time.deltaTime);
                    pulled = true;
                }
            }

            if (!pulled)
            {
                float sway = Mathf.Sin(Time.time * 2f + seed) * 0.25f;
                transform.position += new Vector3(sway * Time.deltaTime, -fallSpeed * Time.deltaTime, 0f);
            }

            float pulse = 1f + Mathf.Sin(Time.time * 4f + seed) * 0.07f;
            transform.localScale = Vector3.one * baseScale * pulse;
            transform.Rotate(0f, 0f, 40f * Time.deltaTime);

            if (transform.position.y < -6.2f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.CompareTag("Player")) return;
            if (LevelManager.Instance == null || !LevelManager.Instance.IsPlaying) return;

            collected = true;
            if (FxLibrary.Instance != null)
            {
                FxLibrary.Instance.Burst(transform.position, isNova ? Palette.Sage : Palette.Sand, 10, 2.8f);
            }
            LevelManager.Instance.AddStar(basePoints, transform.position, isNova);
            Destroy(gameObject);
        }
    }
}
