using UnityEngine;
using NeonOverdrive.Game;

namespace NeonOverdrive.Drift
{
    public class DriftScoring : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DriftDetector driftDetector;
        [SerializeField] private ScoreManager scoreManager;

        [Header("Scoring Settings")]
        [SerializeField] private float pointsPerSecond = 100f;
        [SerializeField] private bool useAngleMultiplier = true;
        [SerializeField] private float minAngleMultiplier = 1f;
        [SerializeField] private float maxAngleMultiplier = 2.5f;

        public float CurrentDriftPoints { get; private set; }

        private void OnEnable()
        {
            if (driftDetector == null)
                return;

            driftDetector.OnDriftStarted += HandleDriftStarted;
            driftDetector.OnDriftEnded += HandleDriftEnded;
        }

        private void OnDisable()
        {
            if (driftDetector == null)
                return;

            driftDetector.OnDriftStarted -= HandleDriftStarted;
            driftDetector.OnDriftEnded -= HandleDriftEnded;
        }

        private void Update()
        {
            if (driftDetector == null ||
                !driftDetector.isActiveAndEnabled ||
                !driftDetector.IsDrifting)
                return;

            CurrentDriftPoints +=
                pointsPerSecond *
                GetAngleMultiplier() *
                Time.deltaTime;
        }

        private float GetAngleMultiplier()
        {
            if (!useAngleMultiplier)
                return 1f;

            float minAngle = driftDetector.MinimumDriftAngle;
            float maxAngle = driftDetector.MaximumDriftAngle;

            if (maxAngle <= minAngle)
                return minAngleMultiplier;

            float t = Mathf.InverseLerp(
                minAngle,
                maxAngle,
                driftDetector.DriftAngle
            );

            return Mathf.Lerp(
                minAngleMultiplier,
                maxAngleMultiplier,
                t
            );
        }

        private void HandleDriftStarted()
        {
            CurrentDriftPoints = 0f;
        }

        private void HandleDriftEnded()
        {
            ScoreManager targetScoreManager =
                scoreManager != null ? scoreManager : ScoreManager.Instance;

            if (targetScoreManager != null && CurrentDriftPoints > 0f)
            {
                targetScoreManager.BankDriftScore(CurrentDriftPoints);
            }

            CurrentDriftPoints = 0f;
        }
    }
}
