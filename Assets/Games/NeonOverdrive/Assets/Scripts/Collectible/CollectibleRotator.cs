using UnityEngine;

namespace NeonOverdrive.Collectibles
{
    public class CollectibleRotator : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

        [Header("Bobbing Settings")]
        [SerializeField] private bool enableBobbing = true;
        [SerializeField] private float bobbingHeight = 0.1f;
        [SerializeField] private float bobbingSpeed = 2f;

        private Vector3 startLocalPosition;

        private void Awake()
        {
            startLocalPosition = transform.localPosition;
        }

        private void Update()
        {
            Rotate();
            Bob();
        }

        private void Rotate()
        {
            transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);
        }

        private void Bob()
        {
            if (!enableBobbing || bobbingHeight <= 0f || bobbingSpeed <= 0f)
                return;

            Vector3 position = transform.localPosition;
            float bobOffset = Mathf.Sin(Time.time * bobbingSpeed) * bobbingHeight;
            position.y = startLocalPosition.y + bobOffset;
            transform.localPosition = position;
        }
    }
}
