using UnityEngine;
using BulletHell.Core;
using BulletHell.UI;

namespace BulletHell.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 12f;
        
        [Header("Shooting")]
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 0.12f;

        [Header("Audio")]
        [SerializeField] private AudioClip shootClip;
        private AudioSource audioSource;

        private Rigidbody2D rb;
        private float nextFireTime;

        // Unity calls Awake once before Start.
        // It caches the Rigidbody2D and AudioSource, turns off gravity and rotation,
        // and subscribes to the Health events before Health.Start sends its first values.
        private void Awake() 
        { 
            rb = GetComponent<Rigidbody2D>(); 
            rb.gravityScale = 0; 
            rb.freezeRotation = true; 

            // We moved the subscription here so it happens BEFORE Health.Start() runs
            var health = GetComponent<Core.Health>();
            if (health != null)
            {
                health.onHealthChanged.AddListener(OnHealthChanged);
                health.onDeath.AddListener(OnDeath);
            }
            audioSource = GetComponent<AudioSource>();
        }

        // Unity calls Start once. It is intentionally empty because the event
        // subscriptions were moved to Awake (the old code is kept below as a reference).
        private void Start()
        {
            // var health = GetComponent<Health>();
            // if (health != null)
            // {
            //     health.onHealthChanged.AddListener(OnHealthChanged);
            //     health.onDeath.AddListener(OnDeath);
            // }
        }

        // Unity calls Update every frame.
        // Flow: stop if the game is inactive -> read WASD/arrow axes -> move the Rigidbody2D ->
        // aim at the mouse -> shoot while the mouse button is held and the cooldown is over.
        private void Update()
        {
            if (!GameManager.Instance.IsGameActive) return;

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector2 moveDir = new Vector2(h, v).normalized;
            rb.velocity = moveDir * moveSpeed;

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            Vector2 aimDir = ((Vector2)mousePos - (Vector2)transform.position).normalized;
            
            if (aimDir.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }

            if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }

        // Creates a bullet at the fire point and plays the shoot sound once.
        private void Shoot()
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            
            // Play the sound without interrupting itself if fired rapidly
            if (audioSource != null && shootClip != null) 
            {
                audioSource.PlayOneShot(shootClip);
            }
        }

        // Listener for Health.onHealthChanged.
        // It forwards the current and maximum health to the HUD health bar.
        private void OnHealthChanged(int current, int max)
        {
            if (HUD.Instance != null) HUD.Instance.UpdateHealth(current, max);
        }

        // Listener for Health.onDeath.
        // It tells the GameManager the run is over and hides the player object.
        private void OnDeath()
        {
            GameManager.Instance.GameOver();
            gameObject.SetActive(false);
        }
    }
}
