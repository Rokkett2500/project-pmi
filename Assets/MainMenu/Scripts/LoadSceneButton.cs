using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MainMenu
{
    [RequireComponent(typeof(Button))]
    public class LoadSceneButton : MonoBehaviour
    {
        // Scene name set in the Inspector. It must match an enabled scene in Build Settings.
        [SerializeField] private string sceneName; 

        // Unity calls Start once when this GameObject becomes active.
        // It takes the Button on the same object and registers LoadScene as its click listener.
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(LoadScene);
        }

        // Flow: player clicks the Button -> Unity raises Button.onClick ->
        // this method runs -> time is unfrozen -> SceneManager loads the scene by name.
        // An empty name only logs a warning, so the button does nothing in that case.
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
