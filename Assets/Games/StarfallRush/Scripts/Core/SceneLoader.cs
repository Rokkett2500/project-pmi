using UnityEngine;
using UnityEngine.SceneManagement;

namespace StarfallRush
{
    /// <summary>
    /// Navigasi antar scene Starfall Rush di project kelompok (StarfallRush, StarfallRush_Level1..3)
    /// dan kembali ke Hub Kelompok (MainMenu) jika tersedia di Build Settings.
    /// </summary>
    public static class SceneLoader
    {
        public const string MainMenuScene = "StarfallRush";
        public const string GroupHubScene = "MainMenu";

        public static bool HasGroupHub
        {
            get { return Application.CanStreamedLevelBeLoaded(GroupHubScene); }
        }

        public static string LevelSceneName(int level)
        {
            return "StarfallRush_Level" + level;
        }

        public static void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuScene);
        }

        public static void LoadLevel(int level)
        {
            level = Mathf.Clamp(level, 1, GameSettings.LevelCount);
            Time.timeScale = 1f;
            SceneManager.LoadScene(LevelSceneName(level));
        }

        public static void ReloadCurrent()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public static void QuitOrReturnToHub()
        {
            Time.timeScale = 1f;
            if (HasGroupHub)
            {
                AudioManager.DestroyIfExists();
                SceneManager.LoadScene(GroupHubScene);
                return;
            }
            QuitGame();
        }

        public static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
