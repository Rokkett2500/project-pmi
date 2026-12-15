using UnityEngine;
using UnityEngine.UI;

namespace MainMenu
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private Button quitButton;

        private void Start()
        {
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        private void QuitGame()
        {
            Debug.Log("Quitting game...");
            Application.Quit();
        }
    }
}