using UnityEngine;

namespace SuikaGame
{

    public class LimitLine : MonoBehaviour
    {
        [Header("Pengaturan Batas Kalah")]
        public float timeToGameOver = 1.5f;
        public float batasKiriLuar = -2.45f;
        public float batasKananLuar = 2.45f;
        public float batasBawahLuar = -4.2f;

        private float stayTimer = 0f;
        private bool isGameOver = false;
        private BoxCollider2D boxCol;

        void Awake()
        {
            boxCol = GetComponent<BoxCollider2D>();
        }

        void Update()
        {
            if (isGameOver || Time.timeScale == 0f) return;

            bool adaBuahDiGaris = false;
            MergeObject[] allObjects = FindObjectsOfType<MergeObject>();

            foreach (MergeObject obj in allObjects)
            {
                if (!obj.isDropped) continue;

                Vector3 pos = obj.transform.position;

                // 1. Langsung kalah jika ada buah tumpah keluar dari dinding jar (kiri, kanan, atau bawah)
                if (pos.x < batasKiriLuar || pos.x > batasKananLuar || pos.y < batasBawahLuar)
                {
                    TriggerKalah();
                    return;
                }

                // 2. Cek apakah buah menyentuh area garis merah
                if (boxCol != null)
                {
                    Collider2D objCol = obj.GetComponent<Collider2D>();
                    if (objCol != null && boxCol.IsTouching(objCol))
                    {
                        adaBuahDiGaris = true;
                    }
                }
                else if (Mathf.Abs(pos.y - transform.position.y) <= 0.25f)
                {
                    adaBuahDiGaris = true;
                }
            }

            // Timer terus jalan selama ada minimal 1 buah yang menyentuh garis merah
            if (adaBuahDiGaris)
            {
                stayTimer += Time.deltaTime;
                if (stayTimer >= timeToGameOver)
                {
                    TriggerKalah();
                }
            }
            else
            {
                stayTimer = 0f;
            }
        }

        private void TriggerKalah()
        {
            isGameOver = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }
    }
}
