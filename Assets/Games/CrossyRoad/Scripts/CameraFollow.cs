using UnityEngine;                  // Library utama Unity (MonoBehaviour, Transform, Vector3, Time, dll.)

// ============================================================================
// CameraFollow.cs — Dipasang di Main Camera.
// Fungsi utama: membuat kamera mengikuti posisi karakter (tanpa ikut berputar),
// dengan jarak/offset tetap supaya jalan ke depan terlihat jelas.
// ============================================================================
namespace CrossyRoad
{
public class CameraFollow : MonoBehaviour {

  // Judul "Camera settings" di Inspector agar rapi
  [Header("Camera settings")]
  // Objek yang diikuti kamera (drag & drop objek "Character")
  [SerializeField] private Transform target;
  // Jarak kamera dari karakter: x = kiri/kanan, y = tinggi, z = depan/belakang.
  // Makin kecil (kurang negatif) nilai z, makin banyak jalan di depan yang terlihat.
  [SerializeField] private Vector3 offset = new Vector3(0, 8, -4);
  // Kecepatan kamera mengejar karakter (makin besar = makin cepat/kaku)
  [SerializeField] private float followSpeed = 5f;
  // Zoom kamera: 1 = jarak normal, di atas 1 = zoom in (lebih dekat), di bawah 1 = zoom out.
  // Contoh: 1.5 berarti kamera 1,5x lebih dekat ke karakter.
  [SerializeField] private float zoom = 1.5f;

  // ============================================================================
  // LateUpdate()
  // Fungsi: Mengikuti posisi karakter dengan offset tetap, menggunakan Lerp untuk
  // gerak halus tanpa mengubah rotasi kamera.
  // Alur: Dipanggil Unity setelah semua Update selesai, selama kamera aktif.
  // Jika dihilangkan: Kamera tidak mengikuti karakter, pemain akan kehilangan
  // panduan visual saat berjalan ke depan.
  // ============================================================================
  void LateUpdate() {
    // Jika target belum diisi di Inspector, hentikan agar tidak error
    if (target == null) {
      return;
    }

    // Offset diputar mengikuti rotasi Y (yaw) kamera, supaya kamera tetap berada
    // "di belakang" karakter walaupun kamera dimiringkan ke samping (sudut diagonal).
    // Dibagi zoom: makin besar zoom, makin kecil jarak kamera (makin dekat).
    Vector3 rotatedOffset = Quaternion.Euler(0, transform.eulerAngles.y, 0) * offset / zoom;

    // Posisi yang diinginkan kamera = posisi karakter + offset yang sudah diputar
    Vector3 desiredPosition = target.position + rotatedOffset;

    // Lerp = geser kamera sedikit demi sedikit menuju posisi yang diinginkan (gerak halus).
    // Time.deltaTime membuat kecepatan sama di semua komputer (tidak tergantung FPS).
    transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

    // Catatan: rotasi kamera TIDAK diubah di sini, jadi atur sudutnya manual di Inspector
    // (Rotation X sekitar 50, Y bebas untuk sudut diagonal, Z = 0).
  }
}
}