
using System;
using UnityEngine;
using NeonOverdrive.Player;

namespace NeonOverdrive.Drift
{
    [RequireComponent(typeof(Rigidbody))]
    public class DriftDetector : MonoBehaviour
    {
        [Header("Drift Settings")]
        [SerializeField] private float minimumSpeed = 5f;
        [SerializeField] private float minimumDriftAngle = 12f;
        [SerializeField] private float maximumDriftAngle = 55f;

        private Rigidbody rb;
        private CarController carController;

        public bool IsDrifting { get; private set; }
        public float DriftAngle { get; private set; }
        public float CurrentSpeed { get; private set; }
        public float MinimumDriftAngle => minimumDriftAngle;
        public float MaximumDriftAngle => maximumDriftAngle;

        public event Action OnDriftStarted;
        public event Action OnDriftEnded;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            carController = GetComponent<CarController>();
        }

        private void FixedUpdate()
        {
            DetectDrift();
        }

        private void DetectDrift()
        {
            bool wasDrifting = IsDrifting;

            Vector3 velocity = rb.velocity;
            velocity.y = 0f;

            CurrentSpeed = velocity.magnitude;

            if (CurrentSpeed < minimumSpeed)
            {
                IsDrifting = false;
                DriftAngle = 0f;
            }
            else
            {
                DriftAngle = Vector3.Angle(
                    transform.forward,
                    velocity.normalized
                );

                IsDrifting =
                    DriftAngle >= minimumDriftAngle &&
                    DriftAngle <= maximumDriftAngle &&
                    carController != null &&
                    Mathf.Abs(carController.SteerInput) > 0.1f;
            }

            UpdateDriftEvents(wasDrifting);
        }

        private void UpdateDriftEvents(bool wasDrifting)
        {
            if (IsDrifting == wasDrifting)
                return;

            if (IsDrifting)
                OnDriftStarted?.Invoke();
            else
                OnDriftEnded?.Invoke();
        }
    }
}
