using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SuikaGame
{

    public class SpawnerController : MonoBehaviour
    {
        [Header("Prefab Objek (Isi Tingkat 1, 2, 3)")]
        public GameObject[] spawnablePrefabs;
        public Image nextPreviewImage; // UI Image untuk menampilkan objek berikutnya

        [Header("Rintangan Khusus Mode Hard")]
        public bool enableObstacles = false; // Centang di LevelHard, biarkan kosong di LevelLow
        public GameObject rockObstaclePrefab;
        public int dropIntervalForRock = 5;

        [Header("Batas Gerak & Jeda")]
        public float minX = -2.2f;
        public float maxX = 2.2f;
        public float dropCooldown = 0.6f;

        private GameObject currentObject;
        private GameObject nextPrefabToSpawn;
        private bool canDrop = true;
        private int dropCount = 0;

        void Start()
        {
            PickNextPrefab();
            SpawnHeldObject();
        }

        void Update()
        {
            if (Time.timeScale == 0f) return;

            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float clampedX = Mathf.Clamp(mouseWorldPos.x, minX, maxX);
            transform.position = new Vector3(clampedX, transform.position.y, 0f);

            if (currentObject != null)
            {
                currentObject.transform.position = transform.position;
            }

            if (Input.GetMouseButtonUp(0) && canDrop && currentObject != null)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return;

                DropObject();
            }
        }

        void PickNextPrefab()
        {
            if (enableObstacles && rockObstaclePrefab != null && (dropCount + 1) % dropIntervalForRock == 0)
            {
                nextPrefabToSpawn = rockObstaclePrefab;
            }
            else
            {
                int randomIndex = Random.Range(0, spawnablePrefabs.Length);
                nextPrefabToSpawn = spawnablePrefabs[randomIndex];
            }

            if (nextPreviewImage != null && nextPrefabToSpawn != null)
            {
                SpriteRenderer sr = nextPrefabToSpawn.GetComponent<SpriteRenderer>();
                nextPreviewImage.sprite = sr.sprite;
                nextPreviewImage.color = sr.color;
            }
        }

        void SpawnHeldObject()
        {
            currentObject = Instantiate(nextPrefabToSpawn, transform.position, Quaternion.identity);
            currentObject.GetComponent<Rigidbody2D>().simulated = false;
            currentObject.GetComponent<MergeObject>().isDropped = false;

            dropCount++;
            PickNextPrefab();
            canDrop = true;
        }

        void DropObject()
        {
            canDrop = false;
            currentObject.GetComponent<Rigidbody2D>().simulated = true;
            currentObject.GetComponent<MergeObject>().isDropped = true;
            currentObject = null;

            Invoke(nameof(SpawnHeldObject), dropCooldown);
        }
    }
}
