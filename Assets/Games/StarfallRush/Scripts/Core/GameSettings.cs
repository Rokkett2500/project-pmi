using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Penyimpanan data permanen (PlayerPrefs): level yang terbuka & selesai, high score per level,
    /// serta pengaturan audio.
    /// </summary>
    public static class GameSettings
    {
        public const int LevelCount = 3;

        private const string UnlockedKey = "SR_UnlockedLevel";
        private const string BestKeyPrefix = "SR_Best_L";
        private const string CompletedKeyPrefix = "SR_Done_L";
        private const string SfxKey = "SR_SfxOn";
        private const string MusicKey = "SR_MusicOn";
        private const string SfxVolKey = "SR_SfxVol";
        private const string MusicVolKey = "SR_MusicVol";

        public static int UnlockedLevel
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, LevelCount); }
        }

        public static bool IsLevelUnlocked(int level)
        {
            return level >= 1 && level <= UnlockedLevel;
        }

        public static void UnlockLevel(int level)
        {
            level = Mathf.Clamp(level, 1, LevelCount);
            if (level > UnlockedLevel)
            {
                PlayerPrefs.SetInt(UnlockedKey, level);
                PlayerPrefs.Save();
            }
        }

        public static int GetBestScore(int level)
        {
            return PlayerPrefs.GetInt(BestKeyPrefix + level, 0);
        }

        /// <returns>true jika skor ini adalah rekor baru.</returns>
        public static bool TrySetBestScore(int level, int score)
        {
            if (score <= GetBestScore(level)) return false;
            PlayerPrefs.SetInt(BestKeyPrefix + level, score);
            PlayerPrefs.Save();
            return true;
        }

        public static bool IsLevelCompleted(int level)
        {
            return PlayerPrefs.GetInt(CompletedKeyPrefix + level, 0) == 1;
        }

        public static void MarkLevelCompleted(int level)
        {
            PlayerPrefs.SetInt(CompletedKeyPrefix + level, 1);
            PlayerPrefs.Save();
        }

        public static bool SfxOn
        {
            get { return PlayerPrefs.GetInt(SfxKey, 1) == 1; }
            set { PlayerPrefs.SetInt(SfxKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool MusicOn
        {
            get { return PlayerPrefs.GetInt(MusicKey, 1) == 1; }
            set { PlayerPrefs.SetInt(MusicKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static float SfxVolume
        {
            get { return Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolKey, 0.85f)); }
            set { PlayerPrefs.SetFloat(SfxVolKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static float MusicVolume
        {
            get { return Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolKey, 0.35f)); }
            set { PlayerPrefs.SetFloat(MusicVolKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static void ResetProgress()
        {
            PlayerPrefs.DeleteKey(UnlockedKey);
            for (int i = 1; i <= LevelCount; i++)
            {
                PlayerPrefs.DeleteKey(BestKeyPrefix + i);
                PlayerPrefs.DeleteKey(CompletedKeyPrefix + i);
                PlayerPrefs.DeleteKey("SR_Rating_L" + i);
            }
            PlayerPrefs.Save();
        }
    }
}
