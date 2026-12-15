using UnityEngine;

namespace StarfallRush
{
    public enum PowerUpType
    {
        Shield,
        Magnet,
        Heal
    }

    /// <summary>
    /// Power-up Shield (menahan 1 tabrakan) dan Star Magnet (menarik bintang di sekitar pesawat).
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class PowerUpItem : MonoBehaviour
    {
        [SerializeField] private PowerUpType type = PowerUpType.Shield;
        [SerializeField] private float fallSpeed = 2f;

        private float baseX;
        private float seed;
        private bool taken;

        private void Start()
        {
            baseX = transform.position.x;
            seed = Random.Range(0f, 10f);
        }

        private void Update()
        {
            LevelManager lm = LevelManager.Instance;
            if (lm == null || !lm.IsPlaying) return;

            float sway = Mathf.Sin(Time.time * 2.5f + seed) * 0.4f;
            transform.position = new Vector3(baseX + sway, transform.position.y - fallSpeed * Time.deltaTime, 0f);
            float pulse = 1f + Mathf.Sin(Time.time * 5f + seed) * 0.06f;
            transform.localScale = Vector3.one * 0.85f * pulse;

            if (transform.position.y < -6.2f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (taken || !other.CompareTag("Player")) return;
            if (LevelManager.Instance == null || !LevelManager.Instance.IsPlaying) return;

            taken = true;
            PlayerController pc = other.GetComponent<PlayerController>();
            Color fxColor = Palette.Sage;
            string popupMsg = "SHIELD!";

            if (type == PowerUpType.Shield)
            {
                if (pc != null) pc.ActivateShield();
                AudioManager.Instance.PlayPowerUp();
            }
            else if (type == PowerUpType.Magnet)
            {
                if (pc != null) pc.ActivateMagnet();
                fxColor = Palette.Ochre;
                popupMsg = "MAGNET!";
                AudioManager.Instance.PlayPowerUp();
            }
            else
            {
                bool healed = LevelManager.Instance != null && LevelManager.Instance.HealOneLife(transform.position);
                fxColor = Palette.Terracotta;
                popupMsg = healed ? "+1 NYAWA!" : "NYAWA PENUH!";
                AudioManager.Instance.PlayHeal();
            }

            if (FxLibrary.Instance != null)
            {
                FxLibrary.Instance.Burst(transform.position, fxColor, 14, 3f);
            }
            if (LevelUIController.Instance != null)
            {
                LevelUIController.Instance.ShowPopup(popupMsg, transform.position, fxColor);
            }
            Destroy(gameObject);
        }
    }
}
