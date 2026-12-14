using UnityEngine;
using NeonOverdrive.Drift;

namespace NeonOverdrive.Player
{
    public class CarAudio : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource carAccAudio;
        [SerializeField] private AudioSource driftAudio;

        [Header("References")]
        [SerializeField] private CarController carController;
        [SerializeField] private DriftDetector driftDetector;

        private void Awake()
        {
            if (carController == null)
                carController = GetComponent<CarController>();

            if (driftDetector == null)
                driftDetector = GetComponent<DriftDetector>();
        }

        private void Update()
        {
            HandleAccelerationAudio();
            HandleDriftAudio();
        }

        private void HandleAccelerationAudio()
        {
            if (carAccAudio == null || carController == null)
                return;

            bool isAccelerating = Mathf.Abs(carController.MoveInput) > 0.1f;

            if (isAccelerating)
            {
                if (!carAccAudio.isPlaying)
                    carAccAudio.Play();
            }
            else if (carAccAudio.isPlaying)
            {
                carAccAudio.Stop();
            }
        }

        private void HandleDriftAudio()
        {
            if (driftAudio == null || driftDetector == null)
                return;

            if (driftDetector.IsDrifting)
            {
                if (!driftAudio.isPlaying)
                    driftAudio.Play();
            }
            else if (driftAudio.isPlaying)
            {
                driftAudio.Stop();
            }
        }
    }
}
