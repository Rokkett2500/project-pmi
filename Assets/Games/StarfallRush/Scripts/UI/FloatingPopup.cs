using UnityEngine;
using UnityEngine.UI;

namespace StarfallRush
{
    /// <summary>
    /// Teks melayang singkat (+10, +30, SHIELD!, MAGNET!) di atas posisi item yang diambil.
    /// </summary>
    public class FloatingPopup : MonoBehaviour
    {
        private Text label;
        private Color baseColor;
        private float age;
        private float duration = 0.75f;
        private RectTransform rt;

        public void Init(Text textComponent, string message, Color color)
        {
            label = textComponent;
            rt = GetComponent<RectTransform>();
            baseColor = color;
            label.text = message;
            label.color = color;
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age >= duration)
            {
                Destroy(gameObject);
                return;
            }

            float t = age / duration;
            if (rt != null)
            {
                rt.anchoredPosition += new Vector2(0f, 48f * Time.deltaTime);
            }
            if (label != null)
            {
                Color c = baseColor;
                c.a = 1f - t;
                label.color = c;
            }
        }
    }
}
