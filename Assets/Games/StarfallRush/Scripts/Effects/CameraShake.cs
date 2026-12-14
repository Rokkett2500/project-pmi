using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Efek getaran kamera halus saat pemain terkena meteor atau laser.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private Vector3 origin;
        private float timer;
        private float intensity;

        private void Awake()
        {
            Instance = this;
            origin = transform.position;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Shake(float duration, float amount)
        {
            timer = Mathf.Max(timer, duration);
            intensity = Mathf.Max(intensity, amount);
        }

        private void LateUpdate()
        {
            if (timer > 0f)
            {
                timer -= Time.unscaledDeltaTime;
                Vector2 offset = Random.insideUnitCircle * intensity;
                transform.position = origin + new Vector3(offset.x, offset.y, 0f);
                if (timer <= 0f)
                {
                    intensity = 0f;
                    transform.position = origin;
                }
            }
        }
    }
}
