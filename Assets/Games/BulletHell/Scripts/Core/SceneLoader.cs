using UnityEngine.SceneManagement;

namespace BulletHell.Core
{
    public static class SceneLoader
    {
        public static void LoadScene(string sceneName)
        {
            UnityEngine.Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}