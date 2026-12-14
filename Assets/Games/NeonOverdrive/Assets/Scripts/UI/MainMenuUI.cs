using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using NeonOverdrive.Game;

namespace NeonOverdrive.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button exitButton;

        [Header("High Score")]
        [SerializeField] private TMP_Text highScoreText;

        [Header("Scene Names")]
        [SerializeField] private string gameplaySceneName = "Gameplay";
        [SerializeField] private string teamMenuSceneName = "MainMenu";

        private void Awake()
        {
            Time.timeScale = 1f;

            if (playButton != null)
                playButton.onClick.AddListener(StartGame);

            if (exitButton != null)
                exitButton.onClick.AddListener(ExitToTeamMenu);
        }

        private void Start()
        {
            RefreshHighScore();
        }

        private void OnDestroy()
        {
            if (playButton != null)
                playButton.onClick.RemoveListener(StartGame);

            if (exitButton != null)
                exitButton.onClick.RemoveListener(ExitToTeamMenu);
        }

        public void StartGame()
        {
            if (!CanLoadScene(gameplaySceneName))
                return;

            SceneManager.LoadScene(gameplaySceneName);
        }

        public void RefreshHighScore()
        {
            if (highScoreText == null)
                return;

            highScoreText.text = HighScoreStore.Load().ToString("D6");
        }

        public void ExitToTeamMenu()
        {
            if (!CanLoadScene(teamMenuSceneName))
            {
                Debug.LogWarning(
                    $"MainMenuUI: Scene '{teamMenuSceneName}' is not in Build Settings."
                );
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(teamMenuSceneName);
        }

        private static bool CanLoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("MainMenuUI: Scene name is empty.");
                return false;
            }

            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
                string buildSceneName =
                    System.IO.Path.GetFileNameWithoutExtension(scenePath);

                if (buildSceneName == sceneName)
                    return true;
            }

            Debug.LogWarning(
                $"MainMenuUI: Scene '{sceneName}' is not available in Build Settings."
            );
            return false;
        }
    }
}
