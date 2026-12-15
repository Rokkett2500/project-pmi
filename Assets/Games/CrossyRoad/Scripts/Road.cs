using System.Collections.Generic;   // Dibutuhkan untuk List dan HashSet
using UnityEngine;                  // Library utama Unity

// Road.cs — Dipasang di satu baris strip jalan (Road prefab).
// Menempatkan jalan di posisi z, menentukan arah & kecepatan kendaraan,
// mem-spawn kendaraan, dan melaporkan posisi rintangan ke GameManager.
namespace CrossyRoad
{
public class Road : MonoBehaviour {
  // Daftar prefab kendaraan (harus punya Rigidbody); isi di Inspector
  [SerializeField] private List<Rigidbody> vehicles;

  [Header("Kecepatan kendaraan")]
  // Kecepatan dasar di baris paling awal (z = 0)
  [SerializeField] private float baseSpeed = 1.5f;
  // Tambahan kecepatan untuk setiap baris yang makin jauh dari base (naik konstan)
  [SerializeField] private float speedIncreasePerRow = 0.05f;
  // Batas kecepatan tertinggi supaya game tidak mustahil dimainkan
  [SerializeField] private float speedCap = 18f;
  // Variasi acak antar jalan: 0.25 = kecepatan bisa 25% lebih lambat / lebih cepat
  [SerializeField, Range(0f, 0.5f)] private float speedVariation = 0.25f;

  // Arah gerak kendaraan: 1 = ke kanan, -1 = ke kiri
  private int direction = 1;
  // Kecepatan kendaraan di jalan ini
  private float speed = 1f;
  // Daftar kendaraan yang sudah di-spawn di jalan ini
  private List<Rigidbody> spawnedVehicles = new();

  // Dipanggil GameManager.SpawnObstacle() saat membuat baris jalan baru.
  public HashSet<int> Init(float z) {
    transform.position = new Vector3(0, 0, z);

    // Arah acak: -1 atau +1
    direction = 2 * Random.Range(0, 2) - 1;

    // Kecepatan naik konstan mengikuti jarak (z), lalu diberi variasi acak.
    // Contoh (default): baris 0 = 1.5, baris 50 = 4, baris 100 = 6.5, baris 200 = 11.5
    float targetSpeed = baseSpeed + (z * speedIncreasePerRow);
    float variation = Random.Range(1f - speedVariation, 1f + speedVariation);
    speed = Mathf.Min(targetSpeed * variation, speedCap);

    // Pilih jenis kendaraan, jumlah, dan jarak antar kendaraan
    int idx = Random.Range(0, vehicles.Count);
    int vehicleCount = Random.Range(1, 5);
    float gap = Random.Range(2f, 6f);

    for (int i = 0; i < vehicleCount; i++) {
      Rigidbody vehicle = Instantiate(
        vehicles[idx],
        new Vector3((i * gap) * -direction, 0.1f, z),
        Quaternion.Euler(0f, 90 * direction, 0f),
        transform
      );
      spawnedVehicles.Add(vehicle);
    }

    // Rintangan hanya di luar area permainan (x = -6 dan x = 6)
    return new() { -6, 6 };
  }

  // Gerakkan semua kendaraan; muncul lagi di sisi seberang saat keluar kamera.
  private void FixedUpdate() {
    foreach (Rigidbody vehicle in spawnedVehicles) {
      Vector3 moveAmount = new(speed * direction * Time.fixedDeltaTime, 0f, 0f);
      vehicle.MovePosition(vehicle.position + moveAmount);

      Vector3 pos = vehicle.position;
      if ((direction > 0) && (pos.x > 12)) {
        pos.x = -12;
        vehicle.position = pos;
      } else if ((direction < 0) && (pos.x < -12)) {
        pos.x = 12;
        vehicle.position = pos;
      }
    }
  }
}
}