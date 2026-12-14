using UnityEngine;
using NeonOverdrive.Game;
using NeonOverdrive.Player;

namespace NeonOverdrive.Collectibles
{
    public class Collectible : MonoBehaviour
    {
        [Header("Collectible Settings")]
        [SerializeField] private int pointValue = 50;

        [Header("References")]
        [SerializeField] private ScoreManager scoreManager;

        private bool collected;

        private void Reset()
        {
            Collider triggerCollider = GetComponent<Collider>();

            if (triggerCollider != null)
                triggerCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected)
                return;

            if (other.GetComponentInParent<CarController>() == null &&
                other.gameObject.tag != "Player")
                return;

            ScoreManager targetScoreManager =
                scoreManager != null ? scoreManager : ScoreManager.Instance;

            if (targetScoreManager == null)
            {
                Debug.LogWarning(
                    "Collectible: ScoreManager tidak ditemukan."
                );
                return;
            }

            targetScoreManager.AddCollectibleScore(pointValue);

            collected = true;
            gameObject.SetActive(false);
        }
    }
}
