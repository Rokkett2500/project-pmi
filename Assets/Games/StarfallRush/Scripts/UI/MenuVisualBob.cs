using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Animasi mengambang lembut untuk ikon dekorasi di Main Menu.
    /// </summary>
    public class MenuVisualBob : MonoBehaviour
    {
        [SerializeField] private float amplitude = 8f;
        [SerializeField] private float speed = 1.6f;
        [SerializeField] private float phaseOffset = 0f;
        [SerializeField] private float rotateSpeed = 0f;

        private RectTransform rt;
        private Vector2 basePos;

        private void Awake()
        {
            rt = GetComponent<RectTransform>();
            if (rt != null) basePos = rt.anchoredPosition;
        }

        private void Update()
        {
            float t = Time.unscaledTime * speed + phaseOffset;
            if (rt != null)
            {
                rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(t) * amplitude);
            }
            if (Mathf.Abs(rotateSpeed) > 0.01f)
            {
                transform.Rotate(0f, 0f, rotateSpeed * Time.unscaledDeltaTime);
            }
        }
    }
}
