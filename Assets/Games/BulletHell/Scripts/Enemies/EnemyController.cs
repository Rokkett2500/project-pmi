using UnityEngine;
using BulletHell.Core;

namespace BulletHell.Enemies
{
    public class EnemyController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float stopDistance = 6f;
        
        [Header("Combat")]
        [SerializeField] private GameObject enemyBulletPrefab;
        [SerializeField] private float fireRate = 1.5f;

        [Header("Audio")]
        [SerializeField] private AudioClip deathClip;
        [SerializeField] private float deathVolume = 1f;

        private Transform player;
        private float nextFireTime;
        private float currentAngleOffset;
        private int currentPatternIndex = 0;

        // Unity calls Start once when the enemy appears.
        // It finds the player by tag, delays the first shot a little,
        // and subscribes OnDeath to this object's Health death event.
        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            nextFireTime = Time.time + Random.Range(0.5f, 1.5f);
            
            var health = GetComponent<Health>();
            if (health != null) health.onDeath.AddListener(OnDeath);
        }

        // Unity calls Update every frame.
        // Flow: stop if there is no player or the game is inactive -> move toward the player
        // until close enough -> rotate to face the player -> fire when the timer is ready.
        private void Update()
        {
            if (player == null || !GameManager.Instance.IsGameActive) return;

            float dist = Vector2.Distance(transform.position, player.position);
            if (dist > stopDistance)
            {
                Vector2 dir = (player.position - transform.position).normalized;
                
                // --- THE FIX ---
                // Instead of transform.Translate, we directly add to the world position.
                // This guarantees it always moves toward the player, regardless of rotation.
                transform.position += new Vector3(dir.x, dir.y, 0) * moveSpeed * Time.deltaTime;
            }

            // Face player (Rotation happens AFTER movement now)
            Vector2 aimDir = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (Time.time >= nextFireTime)
            {
                FirePattern();
                nextFireTime = Time.time + fireRate;
                currentAngleOffset += 20f; 
            }
        }

        // Picks one of three attack patterns, asks BulletPattern for directions,
        // spawns a bullet for each direction, then advances to the next pattern.
        private void FirePattern()
        {
            if (enemyBulletPrefab == null) return;

            if (currentPatternIndex == 0) // Pattern 1: Ring
            {
                var dirs = BulletPattern.GetRingPattern(8, currentAngleOffset);
                foreach (var dir in dirs) SpawnBullet(dir);
            }
            else if (currentPatternIndex == 1) // Pattern 2: Aimed Spread
            {
                Vector2 baseDir = (player.position - transform.position).normalized;
                float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;
                var dirs = BulletPattern.GetSpiralPattern(5, baseAngle - 20f, 40f);
                foreach (var dir in dirs) SpawnBullet(dir);
            }
            else // Pattern 3: Continuous Spiral
            {
                var dirs = BulletPattern.GetSpiralPattern(3, currentAngleOffset, 360f);
                foreach (var dir in dirs) SpawnBullet(dir);
            }

            // Advance to the next pattern
            currentPatternIndex = (currentPatternIndex + 1) % 3;
        }

        // Turns a direction into a Z rotation and Instantiates the enemy bullet prefab
        // at the enemy's position with that rotation.
        private void SpawnBullet(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rot = Quaternion.Euler(0, 0, angle);
            Instantiate(enemyBulletPrefab, transform.position, rot);
        }

        // Called by Health.onDeath when this enemy's health reaches zero.
        // Flow: add score -> notify the spawner -> play the death sound at this position ->
        // destroy this GameObject.
        private void OnDeath()
        {
            GameManager.Instance.AddScore(10);
            GameManager.Instance.NotifyEnemyDied(); 
            
            if (deathClip != null) 
            {
                // Add the deathVolume as the 3rd parameter
                AudioSource.PlayClipAtPoint(deathClip, transform.position, deathVolume); 
            }
            
            Destroy(gameObject);
        }
    }
}
