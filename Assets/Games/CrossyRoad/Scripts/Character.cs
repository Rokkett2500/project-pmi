using UnityEngine;                  // Library utama Unity (MonoBehaviour, Collider, dll.)

// ============================================================================
// Character.cs — Dipasang di objek "Character".
// Fungsi utama: mendeteksi tabrakan karakter dengan objek lain melalui collider,
// dan memberi tahu GameManager jika yang disentuh adalah kendaraan (memiliki Rigidbody).
// ============================================================================
namespace CrossyRoad
{
public class Character : MonoBehaviour {
  // Referensi ke GameManager (drag & drop objek "GameManager" di Inspector)
  [SerializeField] private GameManager gameManager;

  // ============================================================================
  // OnTriggerEnter(Collider other)
  // Fungsi: Dipanggil Unity saat collider karakter (Is Trigger) menyentuh collider
  // lain. Jika objek yang disentuh memiliki Rigidbody (berarti kendaraan),
  // panggil gameManager.Die().
  // Alur: Dipanggil Unity otomatis saat tabrakan terjadi.
  // Jika dihilangkan: Tabrakan dengan kendaraan tidak terdeteksi, karakter tidak
  // akan mati ketika disentuh mobil.
  // ============================================================================
  private void OnTriggerEnter(Collider other) {
    // Kendaraan punya Rigidbody, sedangkan pohon/rumput/jalan tidak.
    // Jadi jika yang disentuh punya Rigidbody, berarti itu kendaraan.
    if (other.attachedRigidbody != null) {
      // Beri tahu GameManager bahwa karakter tertabrak
      gameManager.Die();
    }
  }
}
}