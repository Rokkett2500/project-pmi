using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace SuikaGame
{

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("UI Main Menu & Pause")]
        [Tooltip("Isi di scene LevelLow. Biarkan kosong (None) di LevelHard agar langsung bermain.")]
        public GameObject mainMenuPanel;
        public GameObject pausePanel;

        [Header("UI Skor & Panel Selesai (Menang & Kalah)")]
        public TextMeshProUGUI scoreText;
        public GameObject gameOverPanel;
        public TextMeshProUGUI finalScoreText;

        [Header("Fitur Guncang Toples")]
        public Transform wadahTransform;
        public TextMeshProUGUI guncangText;
        public int sisaGuncang = 3;
        public float durasiGuncang = 3f;
        public float kekuatanGuncang = 0.15f;

        [Header("Audio (Opsional)")]
        public AudioSource audioSource;
        public AudioClip mergeSound;
        public AudioClip winSound;
        public AudioClip gameOverSound;

        private int score = 0;
        private bool isGameEnded = false;
        private bool isShaking = false;
        private bool isPaused = false;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            UpdateScoreUI();
            UpdateGuncangUI();
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);

            if (mainMenuPanel != null)
            {
                mainMenuPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        void Update()
        {
            if (isGameEnded) return;
            if (mainMenuPanel != null && mainMenuPanel.activeSelf) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused) ResumeGame();
                else PauseGame();
            }
        }

        public void PlayGame()
        {
            StartCoroutine(PlayGameRoutine());
        }

        private IEnumerator PlayGameRoutine()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);

            yield return new WaitForSecondsRealtime(0.15f);
            Time.timeScale = 1f;
        }

        // --- FUNGSI PAUSE, RESUME & EXIT ---

        public void PauseGame()
        {
            if (isGameEnded || isPaused) return;
            if (mainMenuPanel != null && mainMenuPanel.activeSelf) return;

            isPaused = true;
            if (pausePanel != null) pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            if (!isPaused) return;
            StartCoroutine(ResumeGameRoutine());
        }

        private IEnumerator ResumeGameRoutine()
        {
            if (pausePanel != null) pausePanel.SetActive(false);

            yield return new WaitForSecondsRealtime(0.15f);
            isPaused = false;
            Time.timeScale = 1f;
        }

        public void BackToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("LevelLow");
        }

        public void QuitGame()
        {
            Time.timeScale = 1f;
            Application.Quit();

            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }

        // --- FUNGSI SKOR, MENANG & KALAH ---

        public void AddScore(int amount)
        {
            if (isGameEnded) return;
            score += amount;
            UpdateScoreUI();
        }

        private void UpdateScoreUI()
        {
            if (scoreText != null)
            {
                scoreText.text = "Skor: " + score;
            }
        }

        public void PlayMergeSound(int level)
        {
            if (audioSource != null && mergeSound != null)
            {
                audioSource.pitch = Mathf.Clamp(0.9f + (level * 0.05f), 0.9f, 1.4f);
                audioSource.PlayOneShot(mergeSound);
            }
        }

        public void TriggerGameWin()
        {
            ShowEndPanel(winSound != null ? winSound : gameOverSound);
        }

        public void TriggerGameOver()
        {
            ShowEndPanel(gameOverSound);
        }

        private void ShowEndPanel(AudioClip endClip)
        {
            if (isGameEnded) return;
            isGameEnded = true;
            if (pausePanel != null) pausePanel.SetActive(false);

            if (audioSource != null && endClip != null)
            {
                audioSource.pitch = 1f;
                audioSource.PlayOneShot(endClip);
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                if (finalScoreText != null)
                {
                    finalScoreText.text = "Final Score: " + score;
                }
            }

            Time.timeScale = 0f;
        }

        public void ShakeContainer()
        {
            if (isGameEnded || isPaused || isShaking || sisaGuncang <= 0 || wadahTransform == null) return;
            sisaGuncang--;
            UpdateGuncangUI();
            StartCoroutine(ShakeRoutine());
        }

        private IEnumerator ShakeRoutine()
        {
            isShaking = true;
            Vector3 awal = wadahTransform.localPosition;
            float elapsed = 0f;
            float nextNudgeTime = 0f;

            while (elapsed < durasiGuncang)
            {
                float offsetX = Mathf.Sin(elapsed * 30f) * kekuatanGuncang;
                wadahTransform.localPosition = awal + new Vector3(offsetX, 0f, 0f);

                if (elapsed >= nextNudgeTime)
                {
                    nextNudgeTime = elapsed + 0.35f;
                    MergeObject[] items = FindObjectsOfType<MergeObject>();
                    foreach (MergeObject item in items)
                    {
                        if (!item.isDropped) continue;
                        Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            Vector2 dorongan = new Vector2(Random.Range(-0.6f, 0.6f) * rb.mass, Random.Range(0.15f, 0.45f) * rb.mass);
                            rb.AddForce(dorongan, ForceMode2D.Impulse);
                        }
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            wadahTransform.localPosition = awal;
            isShaking = false;
        }

        private void UpdateGuncangUI()
        {
            if (guncangText != null)
            {
                guncangText.text = "Guncang (" + sisaGuncang + ")";
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void SwitchLevel(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
