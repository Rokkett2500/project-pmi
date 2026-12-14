using System;
using UnityEngine;

namespace StarfallRush
{
    public enum LevelState
    {
        Intro,
        Countdown,
        Playing,
        Paused,
        Won,
        Lost
    }

    /// <summary>
    /// Otak utama setiap level: target skor, waktu, nyawa, kombo, wave bertahap,
    /// kondisi menang/kalah, serta penyimpanan high score & progres level.
    /// Setiap scene Level1/Level2/Level3 memiliki satu LevelManager dengan konfigurasi berbeda.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Info Level")]
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private string levelName = "Orbit Senja";
        [SerializeField, TextArea(2, 4)] private string levelDescription = "Kumpulkan bintang dan hindari meteor.";

        [Header("Target")]
        [SerializeField] private int targetScore = 400;
        [SerializeField] private float timeLimit = 75f;
        [SerializeField] private int maxLives = 3;

        [Header("Wave (rintangan bertahap)")]
        [SerializeField] private float waveDuration = 20f;
        [SerializeField] private float meteorIntervalStart = 0.95f;
        [SerializeField] private float meteorIntervalMin = 0.5f;
        [SerializeField] private float meteorSpeedMin = 2.6f;
        [SerializeField] private float meteorSpeedMax = 3.6f;
        [SerializeField, Range(0f, 1f)] private float chaserChance = 0f;
        [SerializeField] private int chaserFromWave = 1;
        [SerializeField] private bool enableLasers = false;
        [SerializeField] private int laserFromWave = 1;
        [SerializeField] private float laserIntervalStart = 6f;
        [SerializeField] private float laserIntervalMin = 3.5f;

        [Header("Bintang & Power-Up")]
        [SerializeField] private float starInterval = 0.75f;
        [SerializeField, Range(0f, 1f)] private float novaChance = 0.15f;
        [SerializeField] private float powerUpIntervalMin = 10f;
        [SerializeField] private float powerUpIntervalMax = 15f;

        [Header("Kombo")]
        [SerializeField] private float comboDuration = 4f;
        [SerializeField] private int maxComboMultiplier = 5;
        [SerializeField] private int starsPerComboStep = 3;

        // ---------------- State ----------------
        public LevelState State { get; private set; } = LevelState.Intro;
        public int LevelNumber { get { return levelNumber; } }
        public string LevelName { get { return levelName; } }
        public string LevelDescription { get { return levelDescription; } }
        public int TargetScore { get { return targetScore; } }
        public float TimeLimit { get { return timeLimit; } }
        public int MaxLives { get { return maxLives; } }
        public bool IsLastLevel { get { return levelNumber >= GameSettings.LevelCount; } }

        public int Score { get; private set; }
        public int Lives { get; private set; }
        public int Wave { get; private set; } = 1;
        public float TimeRemaining { get; private set; }
        public float ElapsedTime { get; private set; }
        public int StarsCollected { get; private set; }
        public int ComboMultiplier { get; private set; } = 1;
        public int MaxComboReached { get; private set; } = 1;
        public float ComboProgress { get { return comboDuration > 0f ? Mathf.Clamp01(comboTimer / comboDuration) : 0f; } }
        public int Rating { get; private set; }
        public bool IsNewBest { get; private set; }
        public string LoseReason { get; private set; } = "";
        public int CountdownValue { get; private set; }
        public bool IsPlaying { get { return State == LevelState.Playing; } }

        // Konfigurasi spawn untuk WaveSpawner
        public float StarInterval { get { return Mathf.Max(0.4f, starInterval * Mathf.Pow(0.97f, Wave - 1)); } }
        public float NovaChance { get { return novaChance; } }
        public float PowerUpIntervalMin { get { return powerUpIntervalMin; } }
        public float PowerUpIntervalMax { get { return powerUpIntervalMax; } }
        public float MeteorInterval { get { return Mathf.Max(meteorIntervalMin, meteorIntervalStart * Mathf.Pow(0.88f, Wave - 1)); } }
        public float SpeedMultiplier { get { return 1f + 0.1f * (Wave - 1); } }
        public float MeteorSpeedMin { get { return meteorSpeedMin; } }
        public float MeteorSpeedMax { get { return meteorSpeedMax; } }
        public float ChaserChance { get { return Wave >= chaserFromWave ? Mathf.Min(0.6f, chaserChance + 0.05f * (Wave - chaserFromWave)) : 0f; } }
        public bool LasersActive { get { return enableLasers && Wave >= laserFromWave; } }
        public float LaserInterval { get { return Mathf.Max(laserIntervalMin, laserIntervalStart * Mathf.Pow(0.88f, Wave - laserFromWave)); } }

        // ---------------- Events ----------------
        public event Action<LevelState> StateChanged;
        public event Action<int> ScoreChanged;
        public event Action<int> LivesChanged;
        public event Action<int> WaveChanged;
        public event Action<int, float> ComboChanged;
        public event Action<int, Vector3, bool> PointsGained;
        public event Action<int> CountdownTick;

        private float comboTimer;
        private int comboStreak;
        private float countdownTimer;

        private void Awake()
        {
            Instance = this;
            Lives = maxLives;
            TimeRemaining = timeLimit;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            AudioManager.Instance.ApplySettings();
            SetState(LevelState.Intro);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
            {
                if (State == LevelState.Playing || State == LevelState.Paused)
                {
                    TogglePause();
                }
            }

            if (State == LevelState.Intro && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
            {
                BeginCountdown();
            }

            if (State == LevelState.Countdown)
            {
                UpdateCountdown();
                return;
            }

            if (State != LevelState.Playing) return;

            float dt = Time.deltaTime;
            ElapsedTime += dt;
            TimeRemaining = Mathf.Max(0f, TimeRemaining - dt);

            if (comboTimer > 0f)
            {
                comboTimer -= dt;
                if (comboTimer <= 0f)
                {
                    comboTimer = 0f;
                    comboStreak = 0;
                    ComboMultiplier = 1;
                }
                if (ComboChanged != null) ComboChanged(ComboMultiplier, ComboProgress);
            }

            int nextWave = 1 + Mathf.FloorToInt(ElapsedTime / Mathf.Max(1f, waveDuration));
            if (nextWave != Wave)
            {
                Wave = nextWave;
                AudioManager.Instance.PlayWave();
                if (WaveChanged != null) WaveChanged(Wave);
            }

            if (TimeRemaining <= 0f)
            {
                Lose("Waktu habis sebelum target tercapai!");
            }
        }

        // ---------------- Public API ----------------

        public void BeginCountdown()
        {
            if (State != LevelState.Intro) return;
            countdownTimer = 3f;
            CountdownValue = 3;
            SetState(LevelState.Countdown);
            AudioManager.Instance.PlayCountdown();
            if (CountdownTick != null) CountdownTick(CountdownValue);
        }

        public void TogglePause()
        {
            if (State == LevelState.Playing)
            {
                Time.timeScale = 0f;
                SetState(LevelState.Paused);
            }
            else if (State == LevelState.Paused)
            {
                Time.timeScale = 1f;
                SetState(LevelState.Playing);
            }
        }

        public void AddStar(int basePoints, Vector3 worldPosition, bool isNova)
        {
            if (State != LevelState.Playing) return;

            comboStreak++;
            ComboMultiplier = Mathf.Min(maxComboMultiplier, 1 + comboStreak / Mathf.Max(1, starsPerComboStep));
            MaxComboReached = Mathf.Max(MaxComboReached, ComboMultiplier);
            comboTimer = comboDuration;
            StarsCollected++;

            int gained = basePoints * ComboMultiplier;
            Score += gained;

            AudioManager.Instance.PlayStar(isNova);
            if (ScoreChanged != null) ScoreChanged(Score);
            if (ComboChanged != null) ComboChanged(ComboMultiplier, 1f);
            if (PointsGained != null) PointsGained(gained, worldPosition, isNova);

            if (Score >= targetScore)
            {
                Win();
            }
        }

        /// <summary>Dipanggil PlayerController saat pemain benar-benar kehilangan nyawa.</summary>
        public void RegisterHit()
        {
            if (State != LevelState.Playing) return;

            Lives = Mathf.Max(0, Lives - 1);
            comboStreak = 0;
            comboTimer = 0f;
            ComboMultiplier = 1;

            if (LivesChanged != null) LivesChanged(Lives);
            if (ComboChanged != null) ComboChanged(ComboMultiplier, 0f);

            if (Lives <= 0)
            {
                Lose("Pesawatmu hancur terkena rintangan!");
            }
        }

        /// <summary>Menambah 1 nyawa jika belum penuh, atau memberi bonus poin jika nyawa sudah penuh.</summary>
        public bool HealOneLife(Vector3 worldPosition)
        {
            if (State != LevelState.Playing) return false;
            if (Lives < maxLives)
            {
                Lives++;
                if (LivesChanged != null) LivesChanged(Lives);
                return true;
            }
            AddStar(50, worldPosition, true);
            return false;
        }

        // ---------------- Internal ----------------

        private void UpdateCountdown()
        {
            countdownTimer -= Time.unscaledDeltaTime;
            int value = Mathf.CeilToInt(countdownTimer);
            if (value != CountdownValue)
            {
                CountdownValue = value;
                if (CountdownValue > 0)
                {
                    AudioManager.Instance.PlayCountdown();
                }
                else
                {
                    AudioManager.Instance.PlayGo();
                }
                if (CountdownTick != null) CountdownTick(CountdownValue);
            }

            if (countdownTimer <= 0f)
            {
                SetState(LevelState.Playing);
                if (WaveChanged != null) WaveChanged(Wave);
            }
        }

        private void Win()
        {
            Rating = Mathf.Clamp(Lives, 1, 3);
            IsNewBest = GameSettings.TrySetBestScore(levelNumber, Score);
            GameSettings.SetRating(levelNumber, Rating);
            GameSettings.UnlockLevel(levelNumber + 1);
            Time.timeScale = 1f;
            AudioManager.Instance.PlayWin();
            SetState(LevelState.Won);
        }

        private void Lose(string reason)
        {
            LoseReason = reason;
            Rating = 0;
            IsNewBest = GameSettings.TrySetBestScore(levelNumber, Score);
            Time.timeScale = 1f;
            AudioManager.Instance.PlayLose();
            SetState(LevelState.Lost);
        }

        private void SetState(LevelState next)
        {
            State = next;
            if (StateChanged != null) StateChanged(State);
        }
    }
}
