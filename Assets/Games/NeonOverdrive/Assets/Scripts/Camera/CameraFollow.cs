
using UnityEngine;

namespace NeonOverdrive.CameraSystem
{
    public class CameraFollow : MonoBehaviour
    {
        public enum CameraMode
        {
            ThirdPerson,
            Isometric,
            TopDown
        }

        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Camera Mode")]
        [SerializeField] private CameraMode currentMode =
            CameraMode.ThirdPerson;

        [Header("Third Person Settings")]
        [SerializeField] private Vector3 thirdPersonOffset =
            new Vector3(0f, 5f, -8f);

        [Header("Isometric Settings")]
        [SerializeField] private Vector3 isometricOffset =
            new Vector3(0f, 12f, -8f);

        [Header("Top Down Settings")]
        [SerializeField] private float topDownHeight = 15f;

        [Header("Follow Settings")]
        [SerializeField] private float positionSmoothness = 5f;
        [SerializeField] private float rotationSmoothness = 5f;
        [SerializeField] private float lookAtHeight = 1f;

        private Vector3 currentVelocity;

        private void LateUpdate()
        {
            if (target == null)
                return;

            UpdateCameraPosition();
            UpdateCameraRotation();
        }

        private void UpdateCameraPosition()
        {
            Vector3 desiredPosition;

            switch (currentMode)
            {
                case CameraMode.ThirdPerson:
                    desiredPosition =
                        target.TransformPoint(thirdPersonOffset);
                    break;

                case CameraMode.Isometric:
                    desiredPosition =
                        target.TransformPoint(isometricOffset);
                    break;

                case CameraMode.TopDown:
                    // Posisi tepat di atas player tanpa offset horizontal.
                    desiredPosition =
                        target.position + Vector3.up * topDownHeight;
                    break;

                default:
                    desiredPosition =
                        target.TransformPoint(thirdPersonOffset);
                    break;
            }

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref currentVelocity,
                1f / positionSmoothness
            );
        }

        private void UpdateCameraRotation()
        {
            Vector3 lookTarget =
                target.position + Vector3.up * lookAtHeight;

            Vector3 direction =
                lookTarget - transform.position;

            if (direction.sqrMagnitude < 0.001f)
                return;

            Quaternion desiredRotation;

            if (currentMode == CameraMode.TopDown)
            {
                // Hadap lurus ke bawah, atas layar mengikuti arah mobil.
                desiredRotation = Quaternion.LookRotation(
                    direction,
                    target.forward
                );
            }
            else
            {
                desiredRotation =
                    Quaternion.LookRotation(direction);
            }

            float rotationT = 1f - Mathf.Exp(-rotationSmoothness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                rotationT
            );
        }

        public void ToggleCameraMode()
        {
            // Siklus 3 mode kamera.
            switch (currentMode)
            {
                case CameraMode.ThirdPerson:
                    currentMode = CameraMode.Isometric;
                    break;

                case CameraMode.Isometric:
                    currentMode = CameraMode.TopDown;
                    break;

                default:
                    currentMode = CameraMode.ThirdPerson;
                    break;
            }
        }
    }
}
