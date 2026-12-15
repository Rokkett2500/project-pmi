using UnityEngine;
using UnityEngine.Events;

namespace BulletHell.Core
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        private int currentHealth;
        
        public UnityEvent<int, int> onHealthChanged;
        public UnityEvent onDeath;

        private void Start() 
        { 
            currentHealth = maxHealth; 
            onHealthChanged?.Invoke(currentHealth, maxHealth); 
        }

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