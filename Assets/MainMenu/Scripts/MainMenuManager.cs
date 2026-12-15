using UnityEngine;
using UnityEngine.UI;

namespace MainMenu
{
    public class MainMenuManager : MonoBehaviour
    {
        // Quit button set in the Inspector.
        [SerializeField] private Button quitButton;

        // Unity calls Start once when the scene begins.
        // If a Quit button is assigned, it connects that Button's onClick event to QuitGame.
        private void Start()
        {
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        // Flow: player clicks Quit -> Button.onClick fires -> this method runs ->
        // Application.Quit asks the built player to close. In the Unity Editor it has no visible effect.
        private void QuitGame()
        {
            Debug.Log("Quitting game...");
            Application.Quit();
        }
    }
}
