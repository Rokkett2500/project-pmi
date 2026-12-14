using UnityEngine;
using UnityEngine.UI;
using TMPro; // Added for TextMeshPro support

namespace BulletHell.UI
{
    public class HUD : MonoBehaviour
    {
        public static HUD Instance { get; private set; }
        
        [SerializeField] private Slider healthBar;
        [SerializeField] private TMP_Text scoreText; // Changed to TMP_Text

        private void Awake() { Instance = this; }

        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null) 
            {
                // Slider value goes from 0 to 1
                healthBar.value = (float)current / max; 
            }
        }

        public void UpdateScore(int score)
        {
            if (scoreText != null) 
            {
                scoreText.text = "SCORE: " + score.ToString("D6");
            }
        }
    }
}