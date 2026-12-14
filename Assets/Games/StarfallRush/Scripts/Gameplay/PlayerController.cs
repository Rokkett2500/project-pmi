using UnityEngine;
using UnityEngine.EventSystems;

namespace StarfallRush
{
    /// <summary>
    /// Kontrol roket 4 arah (WASD / panah / tahan klik mouse), batas arena, efek miring,
    /// power-up Shield & Magnet, serta invulnerability frames setelah terkena rintangan.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Gerak & Dash")]
        [SerializeField] private float moveSpeed = 7f;
        [SerializeField] private float acceleration = 40f;
        [SerializeField] private float dashSpeed = 16.5f;
        [SerializeField] private float dashDuration = 0.18f;
        [SerializeField] private float dashCooldown = 2.0f;
        [SerializeField] private Vector2 minBounds = new Vector2(-8.2f, -4.5f);
        [SerializeField] private Vector2 maxBounds = new Vector2(8.2f, 3.6f);
        [SerializeField] private float maxTilt = 16f;

        [Header("Pertahanan & Power-Up")]
        [SerializeField] private float invulnerableDuration = 1.6f;
        [SerializeField] private float magnetDuration = 7f;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private GameObject shieldVisual;
        [SerializeField] private GameObject magnetVisual;

        [Header("Efek")]
        [SerializeField] private Transform thrusterPoint;
        [SerializeField] private float thrusterInterval = 0.035f;

        public bool HasShield { get; private set; }
        public float MagnetRemaining { get; private set; }
        public bool IsMagnetActive { get { return MagnetRemaining > 0f; } }
        public float MagnetDuration { get { return magnetDuration; } }
        public bool IsDashing { get { return dashTimer > 0f; } }
        public float DashChargeNormalized { get { return dashCooldown > 0f ? Mathf.Clamp01(1f - (dashCooldownTimer / dashCooldown)) : 1f; } }

        private Rigidbody2D rb;
        private Vector2 input;
        private Vector2 velocity;
        private Vector2 dashDir;
        private float dashTimer;
        private float dashCooldownTimer;
        private float invulnTimer;
        private float thrusterTimer;
        private Camera cam;

        private void Awake()
        {
            Instance = this;
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            if (bodyRenderer == null) bodyRenderer = GetComponentInChildren<SpriteRenderer>();
            cam = Camera.main;
            UpdateVisuals();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private bool CanControl
        {
            get { return LevelManager.Instance != null && LevelManager.Instance.IsPlaying; }
        }

        private void Update()
        {
            if (!CanControl)
            {
                input = Vector2.zero;
                if (bodyRenderer != null && !bodyRenderer.enabled) bodyRenderer.enabled = true;
                return;
            }

            input = ReadInput();

            if (dashCooldownTimer > 0f) dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.deltaTime);
            if (dashTimer > 0f) dashTimer = Mathf.Max(0f, dashTimer - Time.deltaTime);

            bool dashPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) ||
                               Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1);
            if (dashPressed && dashCooldownTimer <= 0f)
            {
                dashDir = input.sqrMagnitude > 0.04f ? input.normalized : Vector2.up;
                dashTimer = dashDuration;
                dashCooldownTimer = dashCooldown;
                AudioManager.Instance.PlayDash();
                if (FxLibrary.Instance != null) FxLibrary.Instance.Burst(transform.position, Palette.Sand, 8, 2.6f);
            }

            if (invulnTimer > 0f)
            {
                invulnTimer -= Time.deltaTime;
                if (bodyRenderer != null)
                {
                    bodyRenderer.enabled = invulnTimer <= 0f || Mathf.FloorToInt(invulnTimer * 12f) % 2 == 0;
                }
            }

            if (MagnetRemaining > 0f)
            {
                MagnetRemaining = Mathf.Max(0f, MagnetRemaining - Time.deltaTime);
                if (MagnetRemaining <= 0f) UpdateVisuals();
            }

            float targetTilt = -velocity.x / Mathf.Max(0.01f, moveSpeed) * maxTilt;
            float z = Mathf.LerpAngle(transform.eulerAngles.z, targetTilt, Time.deltaTime * 10f);
            transform.rotation = Quaternion.Euler(0f, 0f, z);

            thrusterTimer -= Time.deltaTime;
            if (thrusterTimer <= 0f && FxLibrary.Instance != null)
            {
                thrusterTimer = thrusterInterval;
                Vector3 p = thrusterPoint != null ? thrusterPoint.position : transform.position + Vector3.down * 0.45f;
                FxLibrary.Instance.Thruster(p);
            }
        }

        private void FixedUpdate()
        {
            if (!CanControl)
            {
                velocity = Vector2.zero;
                rb.velocity = Vector2.zero;
                return;
            }

            Vector2 target = dashTimer > 0f ? dashDir * dashSpeed : input * moveSpeed;
            float accel = dashTimer > 0f ? acceleration * 4f : acceleration;
            velocity = Vector2.MoveTowards(velocity, target, accel * Time.fixedDeltaTime);

            Vector2 next = rb.position + velocity * Time.fixedDeltaTime;
            if (next.x < minBounds.x || next.x > maxBounds.x) velocity.x = 0f;
            if (next.y < minBounds.y || next.y > maxBounds.y) velocity.y = 0f;
            next.x = Mathf.Clamp(next.x, minBounds.x, maxBounds.x);
            next.y = Mathf.Clamp(next.y, minBounds.y, maxBounds.y);

            rb.velocity = Vector2.zero;
            rb.MovePosition(next);
        }

        private Vector2 ReadInput()
        {
            Vector2 dir = Vector2.zero;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dir.x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dir.x += 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) dir.y += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) dir.y -= 1f;

            if (dir == Vector2.zero && Input.GetMouseButton(0) && cam != null)
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUI)
                {
                    Vector3 world = cam.ScreenToWorldPoint(Input.mousePosition);
                    Vector2 delta = (Vector2)world - rb.position;
                    if (delta.magnitude > 0.2f)
                    {
                        dir = delta.normalized * Mathf.Clamp01(delta.magnitude / 1.2f);
                    }
                }
            }

            return dir.sqrMagnitude > 1f ? dir.normalized : dir;
        }

        // ---------------- Power-ups & damage ----------------

        public void ActivateShield()
        {
            HasShield = true;
            UpdateVisuals();
        }

        public void ActivateMagnet()
        {
            MagnetRemaining = magnetDuration;
            UpdateVisuals();
        }

        public void TakeDamage()
        {
            if (invulnTimer > 0f || !CanControl) return;

            if (HasShield)
            {
                HasShield = false;
                invulnTimer = 0.8f;
                UpdateVisuals();
                AudioManager.Instance.PlayShieldBreak();
                if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.15f, 0.1f);
                if (FxLibrary.Instance != null) FxLibrary.Instance.Burst(transform.position, Palette.Sage, 14, 3.5f);
                return;
            }

            invulnTimer = invulnerableDuration;
            AudioManager.Instance.PlayHit();
            if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.28f, 0.22f);
            if (FxLibrary.Instance != null) FxLibrary.Instance.Burst(transform.position, Palette.Terracotta, 18, 4f);
            if (LevelManager.Instance != null) LevelManager.Instance.RegisterHit();
        }

        private void UpdateVisuals()
        {
            if (shieldVisual != null) shieldVisual.SetActive(HasShield);
            if (magnetVisual != null) magnetVisual.SetActive(IsMagnetActive);
        }
    }
}
