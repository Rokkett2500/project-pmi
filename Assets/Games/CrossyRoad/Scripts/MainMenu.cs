using UnityEngine;
using UnityEngine.SceneManagement;
namespace CrossyRoad
{
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "dipta"; // nama scene game kamu

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
}