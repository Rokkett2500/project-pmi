using System;
using UnityEngine;
using UnityEngine.UI;

namespace StarfallRush
{
    /// <summary>
    /// Pengelola seluruh UI level: HUD atas, progress bar target skor, combo bar, status power-up,
    /// banner wave, countdown 3-2-1, popup skor melayang, panel Intro, Pause, dan Hasil (Menang/Kalah).
    /// </summary>
    public class LevelUIController : MonoBehaviour
    {
        public static LevelUIController Instance { get; private set; }

        [Header("HUD")]
        [SerializeField] private Font popupFont;
        [SerializeField] private Text levelBadgeText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Image scoreProgressFill;
        [SerializeField] private Text comboText;
        [SerializeField] private Image comboFillBar;
        [SerializeField] private Text waveText;
        [SerializeField] private Text timeText;
        [SerializeField] private Text livesText;
        [SerializeField] private Image livesFillBar;
        [SerializeField] private Image dashFillBar;
        [SerializeField] private Text powerUpText;
        [SerializeField] private GameObject waveBanner;
        [SerializeField] private Text waveBannerText;
        [SerializeField] private Text countdownText;
        [SerializeField] private RectTransform popupLayer;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button hudSfxButton;
        [SerializeField] private Text hudSfxLabel;

        [Header("Intro Panel")]
        [SerializeField] private GameObject introPanel;
        [SerializeField] private Text introTitleText;
        [SerializeField] private Text introTargetText;
        [SerializeField] private Text introBestText;
        [SerializeField] private Button introStartButton;
        [SerializeField] private Button introMenuButton;

        [Header("Pause Panel")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartPauseButton;
        [SerializeField] private Button pauseSfxButton;
        [SerializeField] private Text pauseSfxLabel;
        [SerializeField] private Slider pauseSfxSlider;
        [SerializeField] private Button pauseMusicButton;
        [SerializeField] private Text pauseMusicLabel;
        [SerializeField] private Slider pauseMusicSlider;
        [SerializeField] private Button pauseMenuButton;

        [Header("Result Panel")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultTitleText;
        [SerializeField] private Text resultSubtitleText;
        [SerializeField] private Text resultStarsText;
        [SerializeField] private GameObject newBestBadge;
        [SerializeField] private Text resultStatsText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button resultMenuButton;

        private float waveBannerTimer;
        private Font uiFont;
        private Camera mainCam;

        private void Awake()
        {
            Instance = this;
            mainCam = Camera.main;
            uiFont = popupFont;
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (pauseButton != null) pauseButton.onClick.AddListener(OnPauseClick);
            if (hudSfxButton != null) hudSfxButton.onClick.AddListener(OnToggleSfx);
            if (introStartButton != null) introStartButton.onClick.AddListener(OnStartClick);
            if (introMenuButton != null) introMenuButton.onClick.AddListener(OnMenuClick);
            if (resumeButton != null) resumeButton.onClick.AddListener(OnPauseClick);
            if (restartPauseButton != null) restartPauseButton.onClick.AddListener(OnRetryClick);
            if (pauseSfxButton != null) pauseSfxButton.onClick.AddListener(OnToggleSfx);
            if (pauseMusicButton != null) pauseMusicButton.onClick.AddListener(OnToggleMusic);
            if (pauseSfxSlider != null)
            {
                pauseSfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
                pauseSfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
            }
            if (pauseMusicSlider != null)
            {
                pauseMusicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
                pauseMusicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }
            if (pauseMenuButton != null) pauseMenuButton.onClick.AddListener(OnMenuClick);
            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelClick);
            if (retryButton != null) retryButton.onClick.AddListener(OnRetryClick);
            if (resultMenuButton != null) resultMenuButton.onClick.AddListener(OnMenuClick);
        }

        private void Start()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null) return;

            lm.StateChanged += HandleStateChanged;
            lm.ScoreChanged += UpdateScore;
            lm.LivesChanged += UpdateLives;
            lm.WaveChanged += HandleWaveChanged;
            lm.ComboChanged += UpdateCombo;
            lm.PointsGained += HandlePointsGained;
            lm.CountdownTick += HandleCountdownTick;

            if (levelBadgeText != null)
            {
                levelBadgeText.text = string.Format("LEVEL {0} • {1}", lm.LevelNumber, lm.LevelName);
            }
            if (introTitleText != null)
            {
                introTitleText.text = string.Format("LEVEL {0}  •  {1}", lm.LevelNumber, lm.LevelName);
            }
            if (introTargetText != null)
            {
                introTargetText.text = string.Format("TARGET  {0:N0}   •   {1}   •   ♥♥♥",
                    lm.TargetScore, FormatTime(lm.TimeLimit));
            }
            if (introBestText != null)
            {
                introBestText.text = string.Format("BEST  {0:N0}", GameSettings.GetBestScore(lm.LevelNumber));
            }

            UpdateScore(lm.Score);
            UpdateLives(lm.Lives);
            UpdateCombo(lm.ComboMultiplier, 0f);
            if (waveText != null) waveText.text = "WAVE 1";
            RefreshAudioLabels();
            HandleStateChanged(lm.State);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            LevelManager lm = LevelManager.Instance;
            if (lm == null) return;

            lm.StateChanged -= HandleStateChanged;
            lm.ScoreChanged -= UpdateScore;
            lm.LivesChanged -= UpdateLives;
            lm.WaveChanged -= HandleWaveChanged;
            lm.ComboChanged -= UpdateCombo;
            lm.PointsGained -= HandlePointsGained;
            lm.CountdownTick -= HandleCountdownTick;
        }

        private void Update()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null) return;

            if (timeText != null)
            {
                timeText.text = FormatTime(lm.TimeRemaining);
                timeText.color = lm.TimeRemaining <= 15f && lm.IsPlaying ? Palette.Terracotta : Palette.TextMain;
            }

            if (powerUpText != null && PlayerController.Instance != null)
            {
                PlayerController pc = PlayerController.Instance;
                string status = "";
                if (pc.HasShield) status += "[Shield Aktif]  ";
                if (pc.IsMagnetActive) status += string.Format("[Magnet {0:0.0}d]", pc.MagnetRemaining);
                powerUpText.text = status;
                if (dashFillBar != null) dashFillBar.fillAmount = pc.DashChargeNormalized;
            }

            if (waveBannerTimer > 0f && waveBanner != null)
            {
                waveBannerTimer -= Time.unscaledDeltaTime;
                if (waveBannerTimer <= 0f) waveBanner.SetActive(false);
            }
        }

        // ---------------- Public ----------------

        public void ShowPopup(string message, Vector3 worldPos, Color color)
        {
            if (popupLayer == null || mainCam == null) return;
            Vector3 screen = mainCam.WorldToScreenPoint(worldPos);
            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(popupLayer, screen, null, out localPoint))
            {
                return;
            }

            GameObject go = new GameObject("Popup");
            go.transform.SetParent(popupLayer, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = localPoint + new Vector2(0f, 18f);
            rt.sizeDelta = new Vector2(180f, 40f);

            Text txt = go.AddComponent<Text>();
            txt.font = uiFont;
            txt.fontSize = 20;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;

            FloatingPopup popup = go.AddComponent<FloatingPopup>();
            popup.Init(txt, message, color);
        }

        // ---------------- Handlers ----------------

        private void HandlePointsGained(int gained, Vector3 worldPos, bool isNova)
        {
            ShowPopup("+" + gained, worldPos, isNova ? Palette.Sage : Palette.Sand);
        }

        private void UpdateScore(int score)
        {
            LevelManager lm = LevelManager.Instance;
            int target = lm != null ? lm.TargetScore : 1;
            if (scoreText != null) scoreText.text = string.Format("SKOR  {0:N0} / {1:N0}", score, target);
            if (scoreProgressFill != null) scoreProgressFill.fillAmount = Mathf.Clamp01((float)score / Mathf.Max(1, target));
        }

        private void UpdateCombo(int multiplier, float progress)
        {
            if (comboText != null) comboText.text = "x" + multiplier;
            if (comboFillBar != null) comboFillBar.fillAmount = progress;
        }

        private void UpdateLives(int lives)
        {
            if (livesText == null || LevelManager.Instance == null) return;
            int max = LevelManager.Instance.MaxLives;
            string hearts = "";
            for (int i = 0; i < max; i++)
            {
                if (i > 0) hearts += " ";
                hearts += i < lives ? "♥" : "♡";
            }
            livesText.text = hearts;
            if (livesFillBar != null) livesFillBar.fillAmount = Mathf.Clamp01((float)lives / Mathf.Max(1, max));
        }

        private void HandleWaveChanged(int wave)
        {
            if (waveText != null) waveText.text = "WAVE " + wave;
            if (waveBanner != null && waveBannerText != null)
            {
                waveBannerText.text = "WAVE " + wave;
                waveBanner.SetActive(true);
                waveBannerTimer = 1.6f;
            }
        }

        private void HandleCountdownTick(int val)
        {
            if (countdownText == null) return;
            countdownText.text = val > 0 ? val.ToString() : "MULAI!";
        }

        private void HandleStateChanged(LevelState state)
        {
            if (introPanel != null) introPanel.SetActive(state == LevelState.Intro);
            if (pausePanel != null) pausePanel.SetActive(state == LevelState.Paused);
            if (resultPanel != null) resultPanel.SetActive(state == LevelState.Won || state == LevelState.Lost);
            if (countdownText != null) countdownText.gameObject.SetActive(state == LevelState.Countdown);
            if (pauseButton != null) pauseButton.interactable = (state == LevelState.Playing || state == LevelState.Paused);

            if (state == LevelState.Won || state == LevelState.Lost)
            {
                PopulateResultPanel(state == LevelState.Won);
            }
        }

        private void PopulateResultPanel(bool won)
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null) return;

            if (resultTitleText != null)
            {
                resultTitleText.text = won ? "LEVEL SELESAI!" : "MISI GAGAL";
                resultTitleText.color = won ? Palette.Sage : Palette.Terracotta;
            }

            if (resultSubtitleText != null)
            {
                if (won)
                {
                    resultSubtitleText.text = lm.IsLastLevel
                        ? "Selamat! Seluruh 3 level Starfall Rush berhasil dituntaskan."
                        : string.Format("Level {0} terbuka! Siap melanjutkan misi berikutnya.", lm.LevelNumber + 1);
                }
                else
                {
                    resultSubtitleText.text = lm.LoseReason;
                }
            }

            if (resultStarsText != null)
            {
                resultStarsText.gameObject.SetActive(won);
                if (won)
                {
                    string stars = "";
                    for (int i = 0; i < 3; i++)
                    {
                        if (i > 0) stars += "  ";
                        stars += i < lm.Rating ? "★" : "☆";
                    }
                    resultStarsText.text = stars;
                }
            }

            if (newBestBadge != null) newBestBadge.SetActive(lm.IsNewBest);

            if (resultStatsText != null)
            {
                int best = GameSettings.GetBestScore(lm.LevelNumber);
                resultStatsText.text = string.Format(
                    "Skor Akhir : {0:N0}   (Target: {1:N0})\n" +
                    "Rekor Terbaik : {2:N0}\n" +
                    "Bintang Terkumpul : {3}   •   Max Kombo : x{4}\n" +
                    "Waktu Bertahan : {5}",
                    lm.Score, lm.TargetScore, best, lm.StarsCollected, lm.MaxComboReached, FormatTime(lm.ElapsedTime));
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(won && !lm.IsLastLevel);
            }
        }

        private void RefreshAudioLabels()
        {
            string sfx = GameSettings.SfxOn ? "SFX: ON" : "SFX: OFF";
            string mus = GameSettings.MusicOn ? "Musik: ON" : "Musik: OFF";
            if (hudSfxLabel != null) hudSfxLabel.text = sfx;
            if (pauseSfxLabel != null) pauseSfxLabel.text = sfx;
            if (pauseMusicLabel != null) pauseMusicLabel.text = mus;
            if (pauseSfxSlider != null) pauseSfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            if (pauseMusicSlider != null) pauseMusicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        }

        private void OnSfxVolumeChanged(float v)
        {
            GameSettings.SfxVolume = v;
            AudioManager.Instance.ApplySettings();
        }

        private void OnMusicVolumeChanged(float v)
        {
            GameSettings.MusicVolume = v;
            AudioManager.Instance.ApplySettings();
        }

        private void OnStartClick()
        {
            AudioManager.Instance.PlayClick();
            if (LevelManager.Instance != null) LevelManager.Instance.BeginCountdown();
        }

        private void OnPauseClick()
        {
            AudioManager.Instance.PlayClick();
            if (LevelManager.Instance != null) LevelManager.Instance.TogglePause();
        }

        private void OnToggleSfx()
        {
            GameSettings.SfxOn = !GameSettings.SfxOn;
            AudioManager.Instance.ApplySettings();
            AudioManager.Instance.PlayClick();
            RefreshAudioLabels();
        }

        private void OnToggleMusic()
        {
            GameSettings.MusicOn = !GameSettings.MusicOn;
            AudioManager.Instance.ApplySettings();
            AudioManager.Instance.PlayClick();
            RefreshAudioLabels();
        }

        private void OnNextLevelClick()
        {
            AudioManager.Instance.PlayClick();
            if (LevelManager.Instance != null)
            {
                SceneLoader.LoadLevel(LevelManager.Instance.LevelNumber + 1);
            }
        }

        private void OnRetryClick()
        {
            AudioManager.Instance.PlayClick();
            SceneLoader.ReloadCurrent();
        }

        private void OnMenuClick()
        {
            AudioManager.Instance.PlayClick();
            SceneLoader.LoadMainMenu();
        }

        private static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return string.Format("{0:00}:{1:00}", s / 60, s % 60);
        }
    }
}
