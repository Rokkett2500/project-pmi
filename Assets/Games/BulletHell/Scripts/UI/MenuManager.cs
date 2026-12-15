using UnityEngine;
using UnityEngine.UI;
using BulletHell.Core;

namespace BulletHell.UI
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject pausePanel; // NEW
        [SerializeField] private GameObject hudPanel;

        [SerializeField] private Button startButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button resumeButton; // NEW
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button pauseMenuButton;

        private bool isPaused = false;

        // Unity calls Start once.
        // It connects every UI Button to the matching GameManager action
        // (start, restart, main menu) or to ResumeGame for the pause button.
        // Each check skips a button that was not assigned in the Inspector.
        private void Start()
        {
            if (startButton != null) startButton.onClick.AddListener(() => GameManager.Instance.StartGame());
            if (restartButton != null) restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
            if (menuButton != null) menuButton.onClick.AddListener(() => GameManager.Instance.BackToMenu());
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame); // NEW
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
            if (pauseMenuButton != null) pauseMenuButton.onClick.AddListener(() => GameManager.Instance.BackToMenu());
        }

        // Unity calls Update every frame.
        // Pressing Escape toggles between pause and resume, but only pauses while the game is active.
        private void Update()
        {
            // Check for Escape key to toggle pause
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused) 
                    ResumeGame();
                else if (GameManager.Instance.IsGameActive) 
                    PauseGame();
            }
        }

        // Freezes the game by setting Time.timeScale to 0,
        // marks the game inactive so enemies and the player stop, and shows the pause panel.
        public void PauseGame()
        {
            isPaused = true;
            Time.timeScale = 0f; // FREEZE TIME
            GameManager.Instance.IsGameActive = false; // Stop enemy/player logic
            SetPanels(false, false, true, false); 
        }

        // Unfreezes time, marks the game active again, and shows the HUD.
        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f; // UNFREEZE TIME
            GameManager.Instance.IsGameActive = true; // Resume enemy/player logic
            SetPanels(false, false, false, true);
        }

        // Small wrappers used by GameManager to switch which panel is visible.
        public void ShowStartPanel() { SetPanels(true, false, false, false); }
        public void ShowGameOverPanel() { SetPanels(false, true, false, false); }
        public void HideAllPanels() { SetPanels(false, false, false, true); }

        // Helper that turns each of the four panel GameObjects on or off at once.
        private void SetPanels(bool start, bool over, bool pause, bool hud)
        {
            startPanel.SetActive(start);
            gameOverPanel.SetActive(over);
            pausePanel.SetActive(pause);
            hudPanel.SetActive(hud);
        }
    }
}
