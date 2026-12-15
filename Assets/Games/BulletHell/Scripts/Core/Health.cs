using UnityEngine;
using UnityEngine.Events;

namespace BulletHell.Core
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        private int currentHealth;
        
        // UnityEvents shown in the Inspector: one reports health changes, one reports death.
        public UnityEvent<int, int> onHealthChanged;
        public UnityEvent onDeath;

        // Unity calls Start once.
        // It fills health to the maximum and tells listeners (such as the HUD) the starting values.
        private void Start() 
        { 
            currentHealth = maxHealth; 
            onHealthChanged?.Invoke(currentHealth, maxHealth); 
        }

        // Called by DamageDealer when a hit lands.
        // Flow: subtract damage -> report the new values -> if health is zero or less,
        // clamp it to zero and fire the onDeath event.
        public void TakeDamage(int amount) 
        {
            currentHealth -= amount;
            onHealthChanged?.Invoke(currentHealth, maxHealth);
            if (currentHealth <= 0) 
            {
                currentHealth = 0;
                onDeath?.Invoke();
            }
        }
    }
}
