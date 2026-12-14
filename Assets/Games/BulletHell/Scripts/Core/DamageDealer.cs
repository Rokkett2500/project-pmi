using UnityEngine;

namespace BulletHell.Core
{
    [RequireComponent(typeof(Collider2D))]
    public class DamageDealer : MonoBehaviour
    {
        [SerializeField] private int damage = 10;
        [SerializeField] private string targetTag = "Player"; 

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(targetTag))
            {
                var health = other.GetComponent<Health>();
                if (health != null) health.TakeDamage(damage);
                
                if (CompareTag("Bullet") || CompareTag("EnemyBullet"))
                    Destroy(gameObject);
            }
        }
    }
}