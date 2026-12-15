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

        public void StartSpawning()
        {
            if (isSpawning) return;
            isSpawning = true;
            currentWave = 1;
            StartNextWave();
        }

        public void StopSpawning()
        {
            isSpawning = false;
            StopAllCoroutines();
            // Unsubscribe to prevent memory leaks on restart
            GameManager.Instance.OnEnemyDied -= OnEnemyDied; 
        }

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

        private IEnumerator WaitForNextWave()
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            StartNextWave();
        }

        private void SpawnEnemy()
        {
            if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0) return;
            int prefabIdx = Random.Range(0, enemyPrefabs.Length);
            int pointIdx = Random.Range(0, spawnPoints.Length);
            Instantiate(enemyPrefabs[prefabIdx], spawnPoints[pointIdx].position, Quaternion.identity);
        }
    }
}