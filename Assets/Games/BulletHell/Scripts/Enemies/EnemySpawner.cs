using UnityEngine;
using System.Collections;
using BulletHell.Core;

namespace BulletHell.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawners")]
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField] private Transform[] spawnPoints;
        
        [Header("Wave Settings")]
        [SerializeField] private float timeBetweenWaves = 3f; // Wait time after a wave is cleared

        private int currentWave = 1;
        private int enemiesRemainingInWave = 0;
        private bool isSpawning = false;

        // Called by GameManager.StartGame.
        // It ignores repeated calls, then resets to wave 1 and starts the first wave.
        public void StartSpawning()
        {
            if (isSpawning) return;
            isSpawning = true;
            currentWave = 1;
            StartNextWave();
        }

        // Called by GameManager.GameOver.
        // It stops spawning, cancels the wait coroutine, and unsubscribes from the death event.
        public void StopSpawning()
        {
            isSpawning = false;
            StopAllCoroutines();
            // Unsubscribe to prevent memory leaks on restart
            GameManager.Instance.OnEnemyDied -= OnEnemyDied; 
        }

        // Spawns one wave: the wave number decides how many enemies appear.
        // After spawning, it increments the wave number and listens for their deaths.
        private void StartNextWave()
        {
            if (!isSpawning) return;

            // Set how many enemies are in this wave
            enemiesRemainingInWave = currentWave;
            
            // Spawn them
            for (int i = 0; i < currentWave; i++)
            {
                SpawnEnemy();
            }

            // Prepare for the next wave
            currentWave++;
            
            // Listen for enemy deaths
            GameManager.Instance.OnEnemyDied += OnEnemyDied;
        }

        // Event callback from GameManager when one enemy dies.
        // When the wave is empty, it stops listening and starts the delay before the next wave.
        private void OnEnemyDied()
        {
            enemiesRemainingInWave--;
            
            // If all enemies in the wave are dead, start the countdown for the next wave
            if (enemiesRemainingInWave <= 0 && isSpawning)
            {
                GameManager.Instance.OnEnemyDied -= OnEnemyDied; // Stop listening temporarily
                StartCoroutine(WaitForNextWave());
            }
        }

        // Coroutine: waits timeBetweenWaves seconds, then starts the next wave.
        private IEnumerator WaitForNextWave()
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            StartNextWave();
        }

        // Picks a random enemy prefab and a random spawn point,
        // then creates the enemy with Instantiate.
        private void SpawnEnemy()
        {
            if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0) return;
            int prefabIdx = Random.Range(0, enemyPrefabs.Length);
            int pointIdx = Random.Range(0, spawnPoints.Length);
            Instantiate(enemyPrefabs[prefabIdx], spawnPoints[pointIdx].position, Quaternion.identity);
        }
    }
}
