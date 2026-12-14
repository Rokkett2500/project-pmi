using UnityEngine;

namespace NeonOverdrive.Game
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public int TotalScore { get; private set; }
        public int CollectiblesCollected { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning(
                    "Multiple ScoreManager instances found. Keeping the first one."
                );
                return;
            }

            Instance = this;
        }

        private void OnDisable()
        {
            HighScoreStore.Submit(TotalScore);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void BankDriftScore(float driftPoints)
        {
            if (driftPoints <= 0f)
                return;

            TotalScore += Mathf.RoundToInt(driftPoints);
            HighScoreStore.Submit(TotalScore);
        }

        public void AddCollectibleScore(int pointValue)
        {
            CollectiblesCollected++;
            TotalScore += pointValue;
            HighScoreStore.Submit(TotalScore);
        }

        public void AddScore(int amount)
        {
            if (amount <= 0)
                return;

            TotalScore += amount;
            HighScoreStore.Submit(TotalScore);
        }

        public void ResetScore()
        {
            TotalScore = 0;
            CollectiblesCollected = 0;
        }
    }
}
