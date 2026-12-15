using UnityEngine;

namespace BulletHell.Core
{
    [RequireComponent(typeof(Collider2D))]
    public class DamageDealer : MonoBehaviour
    {
        [SerializeField] private int damage = 10;
        [SerializeField] private string targetTag = "Player"; 

        // Unity physics calls this when another 2D collider enters this object's trigger.
        // It needs a Collider2D (enforced above) and a Rigidbody2D on one of the two objects.
        // Flow: check the other object's tag -> get its Health -> apply damage ->
        // if this object is a bullet, destroy the bullet.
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
