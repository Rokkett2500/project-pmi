using UnityEngine;

namespace BulletHell.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        public int Score { get; private set; }
        public bool IsGameActive { get; set; }

        // Event to notify when an enemy dies
        public event System.Action OnEnemyDied;

        [Header("Audio")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private Enemies.EnemySpawner spawner;
        [SerializeField] private UI.MenuManager menuManager;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            IsGameActive = false;
            Score = 0;
            menuManager.ShowStartPanel();
        }

        public void StartGame()
        {
            IsGameActive = true;
            Score = 0;
            menuManager.HideAllPanels();
            spawner.StartSpawning();
            
            if (bgmSource != null) bgmSource.Play(); // ADD THIS
        }

        public void GameOver()
        {
            IsGameActive = false;
            spawner.StopSpawning();
            menuManager.ShowGameOverPanel();
            
            if (bgmSource != null) bgmSource.Stop(); // ADD THIS
        }

        public void AddScore(int amount)
        {
            Score += amount;
            if (UI.HUD.Instance != null) UI.HUD.Instance.UpdateScore(Score);
        }

        // Called by enemies when they die
        public void NotifyEnemyDied()
        {
            OnEnemyDied?.Invoke();
        }

        public void RestartGame() => SceneLoader.LoadScene("BulletHell");
        public void BackToMenu() => SceneLoader.LoadScene("MainMenu");
    }
}