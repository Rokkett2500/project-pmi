using UnityEngine;

// ============================================================================
// GameOverMenu.cs — Dipasang di Canvas atau objek terpisah.
// Fungsi utama: menampilkan panel Game Over saat karakter mati (kena mobil),
// serta menyediakan tombol Restart dan Exit.
// ============================================================================
namespace CrossyRoad
{
public class GameOverMenu : MonoBehaviour {
  [Header("Referensi")]
  [SerializeField] private GameManager gameManager;
  [SerializeField] private GameObject gameOverPanel;

  // ============================================================================
  // Show()
  // Fungsi: Tampilkan panel Game Over danbekan waktu permainan.
  // Dipanggil oleh GameManager saat Die().
  // ============================================================================
  public void Show() {
    Time.timeScale = 0f;
    if (gameOverPanel != null) {
      gameOverPanel.SetActive(true);
    }
  }

  // ============================================================================
  // Restart() — Dipanggil oleh tombol "Mulai Ulang"
  // Fungsi: Memulai ulang level (kembali ke spawn awal) dan sembunyikan panel.
  // ============================================================================
  public void Restart() {
    Time.timeScale = 1f;
    if (gameOverPanel != null) {
      gameOverPanel.SetActive(false);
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
