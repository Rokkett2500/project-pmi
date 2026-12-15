using UnityEngine;

namespace NeonOverdrive.CameraSystem
{
    public class CameraModeSwitcher : MonoBehaviour
    {
        [Header("Camera Reference")]
        [SerializeField] private CameraFollow cameraFollow;

        [Header("Input Settings")]
        [SerializeField] private KeyCode switchKey = KeyCode.C;

        private void Update()
        {
            if (Input.GetKeyDown(switchKey))
            {
                cameraFollow.ToggleCameraMode();
            }
        }
    }
}
