using UnityEngine;

namespace BulletHell.Weapons
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 25f;
        [SerializeField] private float lifeTime = 3f;

        // Unity calls Start once. It schedules this bullet to be destroyed after lifeTime seconds.
        private void Start() => Destroy(gameObject, lifeTime);

        // Unity calls Update every frame. It moves the bullet to the right in world space,
        // scaled by speed and frame time so the motion is smooth on any frame rate.
        private void Update() => transform.Translate(Vector2.right * speed * Time.deltaTime);
    }
}
