using UnityEngine;

// ============================================================================
// PauseMenu.cs — Dipasang di Canvas atau objek terpisah.
// Fungsi utama: menampilkan panel pause saat menekan ESC, mengatur waktu
// permainan (Time.timeScale), dan menghubungkan tombol UI ke GameManager.
// ============================================================================
namespace CrossyRoad
{
public class PauseMenu : MonoBehaviour {
  [Header("Referensi")]
  [SerializeField] private GameManager gameManager;
  [SerializeField] private GameObject pausePanel;

  // Status apakah game sedang pause
  private bool isPaused = false;

  // ============================================================================
  // Update()
  // Fungsi: Deteksi tombol ESC untuk toggle pause. Hanya berfungsi jika
  // karakter belum mati (GameState != Dead).
  // ============================================================================
  void Update() {
    // Jika karakter mati, tidak bisa pause (tampilkan GameOverMenu alih-alih)
    if (gameManager != null && gameManager.IsDead()) {
      return;
    }

    // Deteksi tombol ESC ditekan
    if (Input.GetKeyDown(KeyCode.Escape)) {
      TogglePause();
    }
  }

  // ============================================================================
  // TogglePause()
  // Fungsi: Mengubah status pause (nyalakan / matikan).
  // ============================================================================
  public void TogglePause() {
    if (isPaused) {
      Resume();
    } else {
      Pause();
    }
  }

  // ============================================================================
  // Pause()
  // Fungsi: Mematikan permainan dan menampilkan panel pause.
  // ============================================================================
  public void Pause() {
    isPaused = true;
    Time.timeScale = 0f;
    if (pausePanel != null) {
      pausePanel.SetActive(true);
    }
    if (gameManager != null) {
      gameManager.SetPaused(true);
    }
  }

  // ============================================================================
  // Resume() — Dipanggil oleh tombol "Play" / "Lanjut"
  // Fungsi: Melanjutkan permainan dari status pause.
  // ============================================================================
  public void Resume() {
    isPaused = false;
    Time.timeScale = 1f;
    if (pausePanel != null) {
      pausePanel.SetActive(false);
    }
    if (gameManager != null) {
      gameManager.SetPaused(false);
    }
  }

  // ============================================================================
  // Restart() — Dipanggil oleh tombol "Mulai Ulang" pada pause panel
  // Fungsi: Memulai ulang level (kembali ke spawn awal) dari menu pause.
  // ============================================================================
  public void Restart() {
    isPaused = false;
    Time.timeScale = 1f;
    if (pausePanel != null) {
      pausePanel.SetActive(false);
    }
    if (gameManager != null) {
      gameManager.RestartLevel();
    }
  }

  // ============================================================================
  // Exit() — Dipanggil oleh tombol "Keluar"
  // Fungsi: Keluar dari aplikasi (build) atau berhenti bermain (Editor).
  // ============================================================================
  public void Exit() {
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
  }
}
}
