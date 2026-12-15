using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Memunculkan bintang, meteor, chaser meteor, power-up, dan laser lane
    /// sesuai parameter gelombang di LevelManager.
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private StarCollectible goldStarPrefab;
        [SerializeField] private StarCollectible novaStarPrefab;
        [SerializeField] private MeteorObstacle rockMeteorPrefab;
        [SerializeField] private MeteorObstacle chaserMeteorPrefab;
        [SerializeField] private PowerUpItem shieldPrefab;
        [SerializeField] private PowerUpItem magnetPrefab;
        [SerializeField] private PowerUpItem healPrefab;
        [SerializeField] private LaserBeam laserPrefab;

        [Header("Area Spawn")]
        [SerializeField] private float spawnHalfWidth = 7.6f;
        [SerializeField] private float spawnY = 5.6f;

        private float starTimer = 0.4f;
        private float meteorTimer = 0.9f;
        private float powerUpTimer = 8f;
        private float laserTimer = 5f;
        private bool timersInitialized;

        private void Update()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null || !lm.IsPlaying) return;

            if (!timersInitialized)
            {
                timersInitialized = true;
                starTimer = 0.35f;
                meteorTimer = 0.85f;
                powerUpTimer = Random.Range(lm.PowerUpIntervalMin * 0.6f, lm.PowerUpIntervalMax * 0.8f);
                laserTimer = lm.LaserInterval * 0.8f;
            }

            starTimer -= Time.deltaTime;
            if (starTimer <= 0f)
            {
                SpawnStar(lm);
                starTimer = lm.StarInterval;
            }

            meteorTimer -= Time.deltaTime;
            if (meteorTimer <= 0f)
            {
                SpawnMeteor(lm);
                meteorTimer = lm.MeteorInterval;
            }

            powerUpTimer -= Time.deltaTime;
            if (powerUpTimer <= 0f)
            {
                SpawnPowerUp();
                powerUpTimer = Random.Range(lm.PowerUpIntervalMin, lm.PowerUpIntervalMax);
            }

            if (lm.LasersActive && laserPrefab != null)
            {
                laserTimer -= Time.deltaTime;
                if (laserTimer <= 0f)
                {
                    SpawnLaser();
                    laserTimer = lm.LaserInterval;
                }
            }
        }

        private void SpawnStar(LevelManager lm)
        {
            bool isNova = Random.value < lm.NovaChance;
            StarCollectible prefab = isNova && novaStarPrefab != null ? novaStarPrefab : goldStarPrefab;
            if (prefab == null) return;

            Vector3 pos = new Vector3(Random.Range(-spawnHalfWidth, spawnHalfWidth), spawnY, 0f);
            StarCollectible star = Instantiate(prefab, pos, Quaternion.identity);
            star.Configure(Random.Range(2.1f, 2.8f) * Mathf.Lerp(1f, lm.SpeedMultiplier, 0.45f));
        }

        private void SpawnMeteor(LevelManager lm)
        {
            bool isChaser = chaserMeteorPrefab != null && Random.value < lm.ChaserChance;
            MeteorObstacle prefab = isChaser ? chaserMeteorPrefab : rockMeteorPrefab;
            if (prefab == null) return;

            float x = Random.Range(-spawnHalfWidth, spawnHalfWidth);
            Vector3 pos = new Vector3(x, spawnY + 0.3f, 0f);
            MeteorObstacle meteor = Instantiate(prefab, pos, Quaternion.identity);

            float speed = Random.Range(lm.MeteorSpeedMin, lm.MeteorSpeedMax) * lm.SpeedMultiplier;
            float drift = isChaser ? 0f : Random.Range(-0.85f, 0.85f);
            float scale = isChaser ? 0.82f : Random.Range(0.75f, 1.05f);
            meteor.Configure(speed, drift, scale);
        }

        private void SpawnPowerUp()
        {
            LevelManager lm = LevelManager.Instance;
            bool needHeal = lm != null && lm.Lives < lm.MaxLives;
            float roll = Random.value;
            PowerUpItem prefab;

            if (healPrefab != null && roll < (needHeal ? 0.36f : 0.14f))
            {
                prefab = healPrefab;
            }
            else if (roll < 0.65f)
            {
                prefab = shieldPrefab;
            }
            else
            {
                prefab = magnetPrefab;
            }

            if (prefab == null) return;
            Vector3 pos = new Vector3(Random.Range(-spawnHalfWidth + 0.8f, spawnHalfWidth - 0.8f), spawnY, 0f);
            Instantiate(prefab, pos, Quaternion.identity);
        }

        private void SpawnLaser()
        {
            float laneX = Random.Range(-spawnHalfWidth + 0.6f, spawnHalfWidth - 0.6f);
            Instantiate(laserPrefab, new Vector3(laneX, 0f, 0f), Quaternion.identity);
        }
    }
}
