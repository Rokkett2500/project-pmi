using UnityEngine;

namespace BulletHell.Core
{
    public class GameManager : MonoBehaviour
    {
        // Singleton handle so other scripts (spawner, UI, enemies) can reach the game state.
        public static GameManager Instance { get; private set; }
        
        public int Score { get; private set; }
        public bool IsGameActive { get; set; }

        // Event used by EnemySpawner to know when an enemy died.
        public event System.Action OnEnemyDied;

        [Header("Audio")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private Enemies.EnemySpawner spawner;
        [SerializeField] private UI.MenuManager menuManager;

        // Unity calls Awake once, before Start, when the scene loads.
        // It keeps the first GameManager alive and destroys duplicate copies.
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        // Unity calls Start once after Awake.
        // It resets the score, marks the game inactive, and asks the menu to show the start panel.
        private void Start()
        {
            IsGameActive = false;
            Score = 0;
            menuManager.ShowStartPanel();
        }

        // Called by MenuManager when the Start button is clicked.
        // Flow: activate gameplay -> hide menu panels -> start the enemy spawner -> play music.
        public void StartGame()
        {
            IsGameActive = true;
            Score = 0;
            menuManager.HideAllPanels();
            spawner.StartSpawning();
            
            if (bgmSource != null) bgmSource.Play(); // ADD THIS
        }

        // Called by PlayerController when the player dies.
        // Flow: deactivate gameplay -> stop spawning -> show the game-over panel -> stop music.
        public void GameOver()
        {
            IsGameActive = false;
            spawner.StopSpawning();
            menuManager.ShowGameOverPanel();
            
            if (bgmSource != null) bgmSource.Stop(); // ADD THIS
        }

        // Called by enemies when they are destroyed.
        // It adds points and pushes the new score to the HUD.
        public void AddScore(int amount)
        {
            Score += amount;
            if (UI.HUD.Instance != null) UI.HUD.Instance.UpdateScore(Score);
        }

        // Called by an enemy's death event.
        // It forwards the event to anyone listening (the EnemySpawner).
        public void NotifyEnemyDied()
        {
            OnEnemyDied?.Invoke();
        }

        // Used by the Restart button: reload the BulletHell scene.
        public void RestartGame() => SceneLoader.LoadScene("BulletHell");

        // Used by the Main Menu button: open the shared MainMenu scene.
        public void BackToMenu() => SceneLoader.LoadScene("MainMenu");
    }
}
