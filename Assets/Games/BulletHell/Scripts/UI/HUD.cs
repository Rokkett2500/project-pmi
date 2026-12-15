using UnityEngine;
using UnityEngine.UI;
using TMPro; // Added for TextMeshPro support

namespace BulletHell.UI
{
    public class HUD : MonoBehaviour
    {
        // Singleton so the player and game manager can find the HUD easily.
        public static HUD Instance { get; private set; }
        
        [SerializeField] private Slider healthBar;
        [SerializeField] private TMP_Text scoreText; // Changed to TMP_Text

        // Unity calls Awake once. It stores this HUD as the active instance.
        private void Awake() { Instance = this; }

        // Called when the player's health changes.
        // The UI Slider expects 0..1, so current health is divided by maximum health.
        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null) 
            {
                // Slider value goes from 0 to 1
                healthBar.value = (float)current / max; 
            }
        }

        // Called by GameManager when the score changes.
        // It writes the score into the TextMeshPro label as six digits (e.g. 000120).
        public void UpdateScore(int score)
        {
            if (scoreText != null) 
            {
                scoreText.text = "SCORE: " + score.ToString("D6");
            }
        }
    }
}
