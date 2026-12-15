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

        private void Start()
        {
            if (startButton != null) startButton.onClick.AddListener(() => GameManager.Instance.StartGame());
            if (restartButton != null) restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
            if (menuButton != null) menuButton.onClick.AddListener(() => GameManager.Instance.BackToMenu());
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame); // NEW
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
            if (pauseMenuButton != null) pauseMenuButton.onClick.AddListener(() => GameManager.Instance.BackToMenu());
        }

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

        public void PauseGame()
        {
            isPaused = true;
            Time.timeScale = 0f; // FREEZE TIME
            GameManager.Instance.IsGameActive = false; // Stop enemy/player logic
            SetPanels(false, false, true, false); 
        }

        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f; // UNFREEZE TIME
            GameManager.Instance.IsGameActive = true; // Resume enemy/player logic
            SetPanels(false, false, false, true);
        }

        public void ShowStartPanel() { SetPanels(true, false, false, false); }
        public void ShowGameOverPanel() { SetPanels(false, true, false, false); }
        public void HideAllPanels() { SetPanels(false, false, false, true); }

        // Updated to handle 4 panels
        private void SetPanels(bool start, bool over, bool pause, bool hud)
        {
            startPanel.SetActive(start);
            gameOverPanel.SetActive(over);
            pausePanel.SetActive(pause);
            hudPanel.SetActive(hud);
        }
    }
}