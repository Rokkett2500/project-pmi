using UnityEngine;

namespace NeonOverdrive.Drift
{
    public class DriftTrail : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DriftDetector driftDetector;
        [SerializeField] private TrailRenderer[] trails;

        [Header("Settings")]
        [SerializeField] private bool clearOnDisable = true;

        private void Awake()
        {
            SetEmitting(false);
        }

        private void Update()
        {
            bool shouldEmit = driftDetector != null && driftDetector.IsDrifting;
            SetEmitting(shouldEmit);
        }

        private void OnDisable()
        {
            SetEmitting(false);

            if (!clearOnDisable || trails == null)
                return;

            for (int i = 0; i < trails.Length; i++)
            {
                if (trails[i] != null)
                    trails[i].Clear();
            }
        }

        private void SetEmitting(bool emitting)
        {
            if (trails == null)
                return;

            for (int i = 0; i < trails.Length; i++)
            {
                TrailRenderer trail = trails[i];
                if (trail == null || trail.emitting == emitting)
                    continue;

                trail.emitting = emitting;
            }
        }
    }
}
