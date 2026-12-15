using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace CrossyRoad
{
public class GameUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;   // panel berisi Play/Pause/Restart/Exit
    [SerializeField] private GameObject pauseButton;  // OPSIONAL: kosongkan kalau cuma mau pakai Esc

    [Header("Referensi")]
    [SerializeField] private GameManager gameManager; // untuk mengunci input WASD saat pause

    [Header("Scene")]
    [SerializeField] private string menuSceneName = "MainMenu";

    private bool isPaused;

    private void Start()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
    }

    private void Update()
    {
        if (EscPressed())
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // Mendukung Input System baru maupun Input Manager lama
    private bool EscPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
        // Kunci input WASD di GameManager
        if (gameManager != null) gameManager.SetPaused(true);
    }

    // Alias "Play" agar muncul di dropdown OnClick dengan nama yang jelas
    public void Play()
    {
        Resume();
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
        // Buka kembali input WASD di GameManager
        if (gameManager != null) gameManager.SetPaused(false);
    }

    public void Restart()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (gameManager != null) gameManager.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (gameManager != null) gameManager.SetPaused(false);
        SceneManager.LoadScene(menuSceneName);
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
}