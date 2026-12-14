using UnityEngine;

namespace NeonOverdrive.Game
{
    public static class HighScoreStore
    {
        private const string HighScoreKey = "NeonOverdrive_HighScore";

        public static int Load()
        {
            return PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        public static bool Submit(int score)
        {
            if (score <= Load())
                return false;

            PlayerPrefs.SetInt(HighScoreKey, score);
            PlayerPrefs.Save();
            return true;
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(HighScoreKey);
            PlayerPrefs.Save();
        }
    }
}
