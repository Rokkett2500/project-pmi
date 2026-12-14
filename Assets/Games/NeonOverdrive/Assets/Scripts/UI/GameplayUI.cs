using UnityEngine;
using TMPro;
using NeonOverdrive.Game;
using NeonOverdrive.Drift;
using NeonOverdrive.Collectibles;

namespace NeonOverdrive.UI
{
    public class GameplayUI : MonoBehaviour
    {
        [Header("Text References")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text driftPointsText;
        [SerializeField] private TMP_Text driftStatusText;
        [SerializeField] private TMP_Text collectibleText;

        [Header("Game References")]
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private DriftDetector driftDetector;
        [SerializeField] private DriftScoring driftScoring;

        [Header("Drift Status Appearance")]
        [SerializeField] private float driftStatusActiveAlpha = 1f;
        [SerializeField] private float driftStatusInactiveAlpha = 0.2f;

        private int totalCollectibles;

        private ScoreManager ActiveScoreManager =>
            scoreManager != null ? scoreManager : ScoreManager.Instance;

        private void Start()
        {
            RefreshEnvironment();

            totalCollectibles =
                FindObjectsByType<Collectible>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None
                ).Length;

            RefreshAll();
        }

        private void Update()
        {
            UpdateScore();
            UpdateDriftPoints();
            UpdateDriftStatus();
            UpdateCollectibles();
        }

        private void RefreshAll()
        {
            UpdateScore();
            UpdateDriftPoints();
            UpdateDriftStatus();
            UpdateCollectibles();
        }

        private static void RefreshEnvironment()
        {
            Material skybox = RenderSettings.skybox;

            RenderSettings.skybox = null;
            RenderSettings.skybox = skybox;

            DynamicGI.UpdateEnvironment();
        }

        private void UpdateScore()
        {
            if (scoreText == null)
                return;

            ScoreManager manager = ActiveScoreManager;
            int totalScore = manager != null ? manager.TotalScore : 0;

            scoreText.text = $"SCORE: {totalScore}";
        }

        private void UpdateDriftPoints()
        {
            if (driftPointsText == null)
                return;

            float driftPoints =
                driftScoring != null ? driftScoring.CurrentDriftPoints : 0f;

            driftPointsText.text =
                $"DRIFT POINTS: {Mathf.RoundToInt(driftPoints)}";
        }

        private void UpdateDriftStatus()
        {
            if (driftStatusText == null)
                return;

            bool isDrifting =
                driftDetector != null && driftDetector.IsDrifting;

            Color statusColor = driftStatusText.color;

            statusColor.a = isDrifting
                ? driftStatusActiveAlpha
                : driftStatusInactiveAlpha;

            driftStatusText.color = statusColor;
        }

        private void UpdateCollectibles()
        {
            if (collectibleText == null)
                return;

            ScoreManager manager = ActiveScoreManager;
            int collected =
                manager != null ? manager.CollectiblesCollected : 0;

            collectibleText.text =
                $"COLLECTIBLES: {collected}/{totalCollectibles}";
        }
    }
}
