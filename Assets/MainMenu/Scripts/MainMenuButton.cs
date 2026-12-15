using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MainMenu
{
    [RequireComponent(typeof(Button))]
    public class MainMenuButton : MonoBehaviour
    {
        // Scene name set in the Inspector. It must match an enabled scene in Build Settings.
        [SerializeField] private string sceneNameToLoad;

        // Unity calls Start once when this GameObject becomes active.
        // It takes the Button on the same object and registers OnClick as its click listener.
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(OnClick);
        }

        // Flow: player clicks the Button -> Unity raises Button.onClick ->
        // this method runs -> time is unfrozen -> SceneManager loads the configured scene.
        private void OnClick()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneNameToLoad);
        }
    }
}
