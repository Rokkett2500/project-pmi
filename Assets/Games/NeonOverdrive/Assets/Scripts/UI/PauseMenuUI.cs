using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using NeonOverdrive.Game;

namespace NeonOverdrive.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button exitButton;
        [SerializeField] private TMP_Text currentScoreText;

        [Header("Game References")]
        [SerializeField] private ScoreManager scoreManager;

        [Header("Scene")]
        [SerializeField] private string mainMenuSceneName = "NeonOverdrive";

        private bool isPaused;

        private ScoreManager ActiveScoreManager =>
            scoreManager != null ? scoreManager : ScoreManager.Instance;

        private void Awake()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(Resume);

            if (exitButton != null)
                exitButton.onClick.AddListener(ExitToMenu);
        }

        private void Start()
        {
            SetPaused(false);
        }

        private void OnDestroy()
        {
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(Resume);

            if (exitButton != null)
                exitButton.onClick.RemoveListener(ExitToMenu);

            if (isPaused)
                Time.timeScale = 1f;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();
        }

        public void TogglePause()
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }

        public void Pause()
        {
            SetPaused(true);
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void ExitToMenu()
        {
            Time.timeScale = 1f;
            isPaused = false;

            if (string.IsNullOrWhiteSpace(mainMenuSceneName))
            {
                Debug.LogWarning("PauseMenuUI: Main menu scene name is empty.");
                return;
            }

            SceneManager.LoadScene(mainMenuSceneName);
        }

        private void SetPaused(bool paused)
        {
            isPaused = paused;
            Time.timeScale = paused ? 0f : 1f;

            if (pausePanel != null)
                pausePanel.SetActive(paused);

            if (paused)
                UpdateCurrentScore();
        }

        private void UpdateCurrentScore()
        {
            if (currentScoreText == null)
                return;

            ScoreManager activeScoreManager = ActiveScoreManager;
            int totalScore = activeScoreManager != null ? activeScoreManager.TotalScore : 0;
            currentScoreText.text = $"SCORE: {totalScore}";
        }
    }
}
