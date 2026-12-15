
using UnityEngine;

namespace NeonOverdrive.Player
{
    public class WheelVisualController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CarController carController;
        [SerializeField] private Rigidbody carRigidbody;

        [Header("Front Wheels")]
        [SerializeField] private Transform frontLeftWheel;
        [SerializeField] private Transform frontRightWheel;

        [Header("Rear Wheels")]
        [SerializeField] private Transform rearLeftWheel;
        [SerializeField] private Transform rearRightWheel;

        [Header("Wheel Settings")]
        [SerializeField] private float wheelRadius = 0.35f;
        [SerializeField] private float maxSteerAngle = 30f;

        private float frontLeftSpin;
        private float frontRightSpin;
        private float rearLeftSpin;
        private float rearRightSpin;

        private Quaternion frontLeftInitialRotation;
        private Quaternion frontRightInitialRotation;
        private Quaternion rearLeftInitialRotation;
        private Quaternion rearRightInitialRotation;

        private void Start()
        {
            if (carController == null || carRigidbody == null)
                return;

            frontLeftInitialRotation = frontLeftWheel.localRotation;
            frontRightInitialRotation = frontRightWheel.localRotation;
            rearLeftInitialRotation = rearLeftWheel.localRotation;
            rearRightInitialRotation = rearRightWheel.localRotation;
        }

        private void Update()
        {
            if (carController == null || carRigidbody == null)
                return;

            float speed = Vector3.Dot(
                carRigidbody.velocity,
                transform.forward
            );

            float rotationSpeed =
                (speed / wheelRadius) * Mathf.Rad2Deg;

            float spinAmount =
                rotationSpeed * Time.deltaTime;

            frontLeftSpin += spinAmount;
            frontRightSpin += spinAmount;
            rearLeftSpin += spinAmount;
            rearRightSpin += spinAmount;

            float steerAngle =
                carController.SteerInput * maxSteerAngle;

            UpdateWheel(
                frontLeftWheel,
                frontLeftInitialRotation,
                frontLeftSpin,
                steerAngle
            );

            UpdateWheel(
                frontRightWheel,
                frontRightInitialRotation,
                frontRightSpin,
                steerAngle
            );

            UpdateWheel(
                rearLeftWheel,
                rearLeftInitialRotation,
                rearLeftSpin,
                0f
            );

            UpdateWheel(
                rearRightWheel,
                rearRightInitialRotation,
                rearRightSpin,
                0f
            );
        }

        private void UpdateWheel(
            Transform wheel,
            Quaternion initialRotation,
            float spinAngle,
            float steerAngle
        )
        {
            if (wheel == null)
                return;

            Quaternion spinRotation =
                Quaternion.AngleAxis(spinAngle, Vector3.right);

            Quaternion steerRotation =
                Quaternion.AngleAxis(steerAngle, Vector3.up);

            wheel.localRotation =
                initialRotation * steerRotation * spinRotation;
        }
    }
}
