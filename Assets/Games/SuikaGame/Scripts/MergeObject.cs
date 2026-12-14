using UnityEngine;

namespace SuikaGame
{

    public class MergeObject : MonoBehaviour
    {
        [Header("Pengaturan Objek")]
        public int level = 1;
        public bool isObstacle = false;
        public int scoreValue = 10;
        public GameObject nextLevelPrefab;
        public GameObject mergeParticlePrefab;

        [HideInInspector] public bool isDropped = false;
        private bool hasMerged = false;
        private Collider2D myCol;

        void Awake()
        {
            myCol = GetComponent<Collider2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryMergeWith(collision.gameObject);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryMergeWith(collision.gameObject);
        }

        private void FixedUpdate()
        {
            if (isObstacle || hasMerged || !isDropped || myCol == null) return;

            Collider2D[] nearby = Physics2D.OverlapBoxAll(myCol.bounds.center, myCol.bounds.size + new Vector3(0.06f, 0.06f, 0f), 0f);
            foreach (Collider2D col in nearby)
            {
                if (col.gameObject == gameObject) continue;

                ColliderDistance2D dist = Physics2D.Distance(myCol, col);
                if (dist.isValid && dist.distance <= 0.02f)
                {
                    TryMergeWith(col.gameObject);
                    if (hasMerged) break;
                }
            }
        }

        private void TryMergeWith(GameObject otherObj)
        {
            if (isObstacle || hasMerged || !isDropped) return;

            MergeObject other = otherObj.GetComponent<MergeObject>();

            if (other != null && !other.isObstacle && !other.hasMerged && other.isDropped && other.level == this.level)
            {
                hasMerged = true;
                other.hasMerged = true;

                Vector2 midPoint = (transform.position + other.transform.position) / 2f;

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.PlayMergeSound(level);
                    GameManager.Instance.AddScore(scoreValue);
                }

                if (mergeParticlePrefab != null)
                {
                    Instantiate(mergeParticlePrefab, midPoint, Quaternion.identity);
                }

                // Jika tingkat tertinggi (EsBuah / KopiSusu) bertemu sesamanya -> Permainan Selesai / Menang
                if (nextLevelPrefab == null)
                {
                    Destroy(other.gameObject);
                    Destroy(gameObject);

                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.TriggerGameWin();
                    }
                    return;
                }

                GameObject newObj = Instantiate(nextLevelPrefab, midPoint, Quaternion.identity);
                newObj.GetComponent<MergeObject>().isDropped = true;

                Destroy(other.gameObject);
                Destroy(gameObject);
            }
        }
    }
}
