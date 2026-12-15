using System.Collections.Generic;   // Dibutuhkan untuk HashSet (kumpulan data tanpa duplikat)
using UnityEngine;                  // Library utama Unity (MonoBehaviour, Transform, Vector3, Random, dll.)

// ============================================================================
// Grass.cs — Dipasang di satu baris strip rumput (Grass prefab).
// Fungsi utama: menempatkan baris rumput di posisi z tertentu dan menanam
// pohon secara acak, lalu melaporkan posisi x rintangan ke GameManager.
// ============================================================================
namespace CrossyRoad
{
public class Grass : MonoBehaviour {
  // Prefab pohon yang akan di-spawn (drag & drop prefab pohon di Inspector)
  [SerializeField] private Transform treePrefab;

  // ============================================================================
  // Init(float z)
  // Fungsi: Memindahkan baris rumput ke posisi z yang diberikan, menanam pohon
  // secara acak di posisi x antara -5 sampai 5. Mengembalikan HashSet berisi
  // semua posisi x yang terisi pohon (termasuk -6 dan 6 di luar area permainan).
  // Alur pemakaian: Dipanggil oleh GameManager.SpawnObstacle() saat membuat
  // baris terrain rumput baru.
  // Jika dihilangkan: Rumput tidak dipindahkan ke posisi z yang benar,
  // pohon tidak di-spawn, dan daftar rintangan rumput tidak dikembalikan.
  // ============================================================================
  public HashSet<int> Init(float z) {
    // Letakkan baris rumput (obstacle) di lokasi yang diberikan.
    // y = 0.05 agar sedikit di atas road (y = 0) sehingga tidak z-fighting
    // dan grass tidak menutup road secara visual.
    transform.position = new Vector3(0, 0.05f, z);

    // Selalu ada rintangan di luar area permainan (di x = -6 dan x = 6).
    HashSet<int> locations = new() { -6, 6 };

    // Isi dengan beberapa pohon.
    // Jumlah pohon acak antara 1 sampai 4 (angka maksimum 5 tidak termasuk).
    int numTrees = Random.Range(1, 5);

    // Ulangi sebanyak jumlah pohon
    for (int i = 0; i < numTrees; i++) {
      // Buat objek pohon baru dari prefab, dijadikan anak dari baris rumput ini
      Transform tree = Instantiate(treePrefab, transform);

      // Taruh di posisi x acak (antara -5 sampai 5; angka 6 tidak termasuk)
      int xPos = Random.Range(-5, 6);
      // Tinggi y = 0.2, z mengikuti baris rumput
      tree.position = new Vector3(xPos, 0.2f, z);

      // Catat lokasi pohon di HashSet (agar bisa dicek sebagai rintangan).
      // HashSet otomatis mengabaikan angka yang sama (tidak ada duplikat).
      locations.Add(xPos);
    }

    // Kembalikan daftar posisi x yang terisi rintangan
    return locations;
  }
}
}