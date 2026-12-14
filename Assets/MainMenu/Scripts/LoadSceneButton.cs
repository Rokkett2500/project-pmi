using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MainMenu
{
    [RequireComponent(typeof(Button))]
    public class LoadSceneButton : MonoBehaviour
    {
        // This is where you will type the placeholder scene names
        [SerializeField] private string sceneName; 

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(LoadScene);
        }

        private void LoadScene()
        {
            if (!string.IsNullOrEmpty(sceneName))
            {
                Time.timeScale = 1f; // Ensure game isn't paused
                SceneManager.LoadScene(sceneName);
            }
            else
            {
                Debug.LogWarning("Scene name is empty for button: " + gameObject.name);
            }
        }
    }
}