using System;
using UnityEngine;
using UnityEngine.UI;

namespace StarfallRush
{
    /// <summary>
    /// Main Menu dengan alur:
    /// 1) Layar Utama: Judul Game + Ilustrasi Visual + Tombol PLAY, PANDUAN, SETTING, EXIT.
    /// 2) Panel Pilih Level (muncul setelah klik PLAY): Level 1 terbuka; Level 2 & 3 terkunci (ikon gembok) hingga level sebelumnya selesai.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Serializable]
        public class LevelCardRefs
        {
            public int levelNumber;
            public Text statusText;
            public Text bestScoreText;
            public Text starsText;
            public Button bubbleButton;
            public Button playButton;
            public Text playButtonLabel;
            public Image playButtonBg;
            public GameObject lockOverlay;
        }

        [Header("Panel Utama & Pilih Level")]
        [SerializeField] private GameObject homePanel;
        [SerializeField] private GameObject levelSelectPanel;
        [SerializeField] private Button playMenuButton;
        [SerializeField] private Button backFromLevelsButton;

        [Header("Kartu Level")]
        [SerializeField] private LevelCardRefs[] levelCards;

        [Header("Modal Panduan & Setting")]
        [SerializeField] private GameObject howToPlayPanel;
        [SerializeField] private Button howToPlayButton;
        [SerializeField] private Button closeHowToPlayButton;

        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button closeSettingsButton;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Button sfxButton;
        [SerializeField] private Text sfxLabel;
        [SerializeField] private Button musicButton;
        [SerializeField] private Text musicLabel;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            if (playMenuButton != null) playMenuButton.onClick.AddListener(OpenLevelSelect);
            if (backFromLevelsButton != null) backFromLevelsButton.onClick.AddListener(OpenHome);
            if (howToPlayButton != null) howToPlayButton.onClick.AddListener(() => ToggleHowToPlay(true));
            if (closeHowToPlayButton != null) closeHowToPlayButton.onClick.AddListener(() => ToggleHowToPlay(false));
            if (settingsButton != null) settingsButton.onClick.AddListener(() => ToggleSettings(true));
            if (closeSettingsButton != null) closeSettingsButton.onClick.AddListener(() => ToggleSettings(false));
            if (sfxButton != null) sfxButton.onClick.AddListener(ToggleSfx);
            if (musicButton != null) musicButton.onClick.AddListener(ToggleMusic);
            if (sfxSlider != null)
            {
                sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
                sfxSlider.onValueChanged.AddListener(OnSfxVol);
            }
            if (musicSlider != null)
            {
                musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
                musicSlider.onValueChanged.AddListener(OnMusicVol);
            }
            if (resetButton != null) resetButton.onClick.AddListener(ResetProgress);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuit);

            if (levelCards != null)
            {
                for (int i = 0; i < levelCards.Length; i++)
                {
                    int lvl = levelCards[i].levelNumber;
                    if (levelCards[i].bubbleButton != null)
                    {
                        levelCards[i].bubbleButton.onClick.AddListener(() => OnPlayLevel(lvl));
                    }
                    if (levelCards[i].playButton != null)
                    {
                        levelCards[i].playButton.onClick.AddListener(() => OnPlayLevel(lvl));
                    }
                }
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;
            AudioManager.Instance.ApplySettings();
            if (homePanel != null) homePanel.SetActive(true);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (quitButton != null && SceneLoader.HasGroupHub)
            {
                Text quitLbl = quitButton.GetComponentInChildren<Text>();
                if (quitLbl != null) quitLbl.text = "KE HUB";
            }
            RefreshCards();
            RefreshAudioLabels();
        }

        private void OpenLevelSelect()
        {
            AudioManager.Instance.PlayClick();
            RefreshCards();
            if (homePanel != null) homePanel.SetActive(false);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
        }

        private void OpenHome()
        {
            AudioManager.Instance.PlayClick();
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (homePanel != null) homePanel.SetActive(true);
        }

        private void RefreshCards()
        {
            if (levelCards == null) return;
            for (int i = 0; i < levelCards.Length; i++)
            {
                LevelCardRefs card = levelCards[i];
                bool unlocked = GameSettings.IsLevelUnlocked(card.levelNumber);
                int best = GameSettings.GetBestScore(card.levelNumber);
                int rating = GameSettings.GetRating(card.levelNumber);

                if (card.lockOverlay != null)
                {
                    card.lockOverlay.SetActive(!unlocked);
                }

                if (card.statusText != null)
                {
                    if (!unlocked)
                    {
                        card.statusText.text = "TERKUNCI";
                        card.statusText.color = Palette.TextMuted;
                    }
                    else if (rating > 0)
                    {
                        card.statusText.text = "SELESAI";
                        card.statusText.color = Palette.Sage;
                    }
                    else
                    {
                        card.statusText.text = "TERBUKA";
                        card.statusText.color = Palette.Sand;
                    }
                }

                if (card.bestScoreText != null)
                {
                    card.bestScoreText.text = best > 0 ? string.Format("BEST  {0:N0}", best) : "BEST  -";
                }

                if (card.starsText != null)
                {
                    string s = "";
                    for (int k = 0; k < 3; k++)
                    {
                        if (k > 0) s += " ";
                        s += k < rating ? "★" : "☆";
                    }
                    card.starsText.text = s;
                    card.starsText.color = rating > 0 ? Palette.Sand : Palette.Slate;
                }

                if (card.bubbleButton != null) card.bubbleButton.interactable = unlocked;
                if (card.playButton != null) card.playButton.interactable = unlocked;
                if (card.playButtonLabel != null) card.playButtonLabel.text = unlocked ? "MAIN" : "TERKUNCI";
                if (card.playButtonBg != null) card.playButtonBg.color = unlocked ? Palette.SageDark : Palette.Dim;
            }
        }

        private void RefreshAudioLabels()
        {
            if (sfxLabel != null) sfxLabel.text = GameSettings.SfxOn ? "SFX: ON" : "SFX: OFF";
            if (musicLabel != null) musicLabel.text = GameSettings.MusicOn ? "Musik: ON" : "Musik: OFF";
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        }

        private void OnPlayLevel(int level)
        {
            if (!GameSettings.IsLevelUnlocked(level)) return;
            AudioManager.Instance.PlayClick();
            SceneLoader.LoadLevel(level);
        }

        private void ToggleHowToPlay(bool open)
        {
            AudioManager.Instance.PlayClick();
            if (howToPlayPanel != null) howToPlayPanel.SetActive(open);
        }

        private void ToggleSettings(bool open)
        {
            AudioManager.Instance.PlayClick();
            if (settingsPanel != null) settingsPanel.SetActive(open);
        }

        private void OnSfxVol(float v)
        {
            GameSettings.SfxVolume = v;
            AudioManager.Instance.ApplySettings();
        }

        private void OnMusicVol(float v)
        {
            GameSettings.MusicVolume = v;
            AudioManager.Instance.ApplySettings();
        }

        private void ToggleSfx()
        {
            GameSettings.SfxOn = !GameSettings.SfxOn;
            AudioManager.Instance.ApplySettings();
            AudioManager.Instance.PlayClick();
            RefreshAudioLabels();
        }

        private void ToggleMusic()
        {
            GameSettings.MusicOn = !GameSettings.MusicOn;
            AudioManager.Instance.ApplySettings();
            AudioManager.Instance.PlayClick();
            RefreshAudioLabels();
        }

        private void ResetProgress()
        {
            AudioManager.Instance.PlayClick();
            GameSettings.ResetProgress();
            RefreshCards();
        }

        private void OnQuit()
        {
            AudioManager.Instance.PlayClick();
            SceneLoader.QuitOrReturnToHub();
        }
    }
}
