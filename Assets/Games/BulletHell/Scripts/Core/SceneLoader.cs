using UnityEngine.SceneManagement;

namespace BulletHell.Core
{
    public static class SceneLoader
    {
        // Static helper used by the menu buttons.
        // It unfreezes time first, then asks Unity's SceneManager to load the scene by name.
        public static void LoadScene(string sceneName)
        {
            UnityEngine.Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
