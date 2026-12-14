using System.Collections;           // Dibutuhkan untuk IEnumerator (dipakai oleh Coroutine)
using System.Collections.Generic;   // Dibutuhkan untuk List dan HashSet
using UnityEngine;                  // Library utama Unity (MonoBehaviour, Transform, Vector3, dll.)
using UnityEngine.InputSystem;      // Input System baru Unity (untuk membaca Keyboard.current)

// Script ini mengatur logika permainan: status game, posisi karakter di grid,
// input keyboard WASD, dan animasi perpindahan karakter (berjalan sambil melompat kecil).
// Perubahan terbaru ditandai [SKOR] (sistem skor) dan [AUDIO] (efek suara).
namespace CrossyRoad
{
public class GameManager : MonoBehaviour {

  // Memberi judul "Game objects" di Inspector agar rapi
  [Header("Game objects")]
  // Objek karakter utama yang dipindahkan di dunia (drag & drop: objek "Character")
  [SerializeField] private Transform character;
  // Model 3D karakter (anak dari Character), dipakai untuk memiringkan badan saat melompat
  // (drag & drop: objek "reindeer")
  [SerializeField] private Transform characterModel;
  // Objek kosong yang menjadi "wadah" (parent) semua baris terrain/rumput yang di-spawn
  [SerializeField] private Transform terrainHolder;

  // Judul "Terrain objects" di Inspector
  [Header("Terrain objects")]
  // Prefab baris rumput (harus punya script Grass), drag & drop dari folder prefabs
  [SerializeField] private Grass grassPrefab;
  // Prefab baris jalan (harus punya script Road), drag & drop dari folder prefabs
  [SerializeField] private Road roadPrefab;

  // Judul "Game parameters" di Inspector
  [Header("Game parameters")]
  // Lama (detik) animasi karakter berpindah satu kotak
  [SerializeField] private float moveDuration = 0.2f;
  // Berapa banyak baris terrain yang dibuat ke depan saat level dimulai
  [SerializeField] private int spawnDistance = 20;

  [Header("Pixel explosion")]
  // Jumlah kubus kecil (piksel) yang muncul saat karakter mati
  [SerializeField] private int pixelCount = 25;
  // Berapa lama piksel tetap ada sebelum hancur (detik)
  [SerializeField] private float pixelLife = 1.5f;
  // Kekuatan ledakan piksel (makin besar = makin menjauh)
  [SerializeField] private float pixelExplosionForce = 5f;

  // Enum = daftar status permainan yang mungkin
  enum GameState {
    Ready,    // Karakter diam dan siap menerima input
    Moving,   // Karakter sedang bergerak (input diabaikan)
    Dead,     // Karakter mati
    Paused    // Game sedang dijeda (pause)
  }
  // Menyimpan status game saat ini
  private GameState gameState;
  // Status apakah game sedang pause
  private bool isPaused = false;
  // Posisi karakter di grid (bilangan bulat: x dan y)
  private Vector2Int characterPos;
  // Posisi z berikutnya tempat baris terrain akan dibuat
  private int spawnLocation;
  // Daftar rintangan per baris: tinggi terrain + posisi x yang terisi rintangan (pohon)
  private List<(float terrainHeight, HashSet<int> locations)> obstacles = new();
  // Skala awal model karakter (disimpan agar bisa dikembalikan setelah tergepeng)
  private Vector3 modelStartScale;

  [Header("UI Panels")]
  [SerializeField] private GameObject pausePanel;
  [SerializeField] private GameObject gameOverPanel;

  // ============================================================================
  // Awake()
  // Fungsi: Simpan skala awal model karakter, lalu panggil NewLevel().
  // ============================================================================
  void Awake() {
    // Simpan skala awal model karakter sebelum apa pun diubah
    modelStartScale = characterModel.localScale;
    // Inisialisasi semua state awal.
    NewLevel();
  }

  // ============================================================================
  // NewLevel()
  // Fungsi: Reset status ke Ready, kembalikan skala model karakter, reset posisi
  // karakter ke (0, -1), hapus semua terrain lama, lalu spawn spawnDistance
  // baris terrain baru dari z = 0.
  // ============================================================================
  private void NewLevel() {
    // Pastikan waktu berjalan normal (misal setelah restart dari Game Over / Pause)
    Time.timeScale = 1f;
    // Set status ke Ready supaya pemain bisa langsung bergerak
    gameState = GameState.Ready;

    // [SKOR] Reset skor ke 0 dan sembunyikan panel Game Over saat level dimulai ulang
    if (ScoreManager.Instance != null) {
      ScoreManager.Instance.ResetScore();
    }
    if (gameOverPanel != null) {
      gameOverPanel.SetActive(false);
    }

    // Kembalikan bentuk karakter ke normal (jika sebelumnya tergepeng karena tertabrak)
    characterModel.localScale = modelStartScale;

    // Reset posisi karakter
    // Posisi grid awal: x = 0, y = -1
    characterPos = new Vector2Int(0, -1);
    // Posisi di dunia 3D: x = 0, tinggi (y) = 0.2, z = -1
    character.position = new Vector3(0, 0.2f, -1);

    // Hapus semua terrain lama
    // Kosongkan daftar rintangan
    obstacles.Clear();
    // Hancurkan semua objek anak (baris rumput lama) di terrainHolder
    foreach (Transform child in terrainHolder) {
      Destroy(child.gameObject);
    }

    // Reset level, lalu buat ulang (regenerate)
    // Mulai spawn dari z = 0
    spawnLocation = 0;
    // Buat baris terrain sebanyak spawnDistance
    for (int i = 0; i < spawnDistance; i++) {
      SpawnObstacle();
    }
  }

  // ============================================================================
  // SpawnObstacle()
  // Fungsi: Menghasilkan satu baris terrain (jalan atau rumput) berdasarkan
  // probabilitas yang semakin tinggi seiring bertambahnya z. Memanggil
  // Road.Init() atau Grass.Init(), lalu menyimpan hasilnya ke obstacles.
  // ============================================================================
  private void SpawnObstacle() {
    // Makin jauh karakter berjalan, makin banyak jalan yang muncul.
    // Lerp(0.5, 0.9, spawnLocation / 250): peluang jalan naik dari 50% (di awal)
    // sampai 90% (saat sudah di posisi 250).
    float roadProbability = Mathf.Lerp(0.5f, 0.9f, spawnLocation / 250f);

    // Random.value menghasilkan angka acak 0 sampai 1.
    // Jika lebih kecil dari peluang jalan, buat jalan; jika tidak, buat rumput.
    if (Random.value < roadProbability) {
      // Buat jalan dengan tinggi terrain 0.1f.
      Road road = Instantiate(roadPrefab, terrainHolder);
      obstacles.Add((0.1f, road.Init(spawnLocation)));
    } else {
      // Buat rumput dengan tinggi terrain 0.2f.
      Grass grass = Instantiate(grassPrefab, terrainHolder);
      obstacles.Add((0.2f, grass.Init(spawnLocation)));
    }

    // Pindah ke lokasi kosong berikutnya
    spawnLocation++;
  }

  // ============================================================================
  // InStartArea(Vector2Int location)
  // Fungsi: Mengecek apakah posisi masih berada di area awal aman
  // (y antara -5 dan 0, x antara -6 dan 6).
  // ============================================================================
  private bool InStartArea(Vector2Int location) {
    // Pergerakan ke mana saja di area start diperbolehkan.
    // y harus di antara -5 dan 0, x harus di antara -6 dan 6 (batas tidak termasuk)
    if ((location.y > -5) && (location.y < 0) && (location.x > -6) && (location.x < 6)) {
      return true;    // Posisi masih di dalam area start
    }
    return false;     // Di luar area start
  }

  // ============================================================================
  // Die()
  // Fungsi: Set status menjadi Dead, lalu gepengkan model karakter (tinggi
  // jadi 10% dari awal, lebar melebar 1.3x). Setelah gepeng, memanggil
  // SpawnPixelExplosion() agar karakter pecah menjadi beberapa piksel.
  // Alur: Dipanggil oleh Character.OnTriggerEnter() saat karakter menyentuh
  // kendaraan.
  // ============================================================================
  public void Die() {
    // Jika sudah mati, abaikan (mencegah dipanggil berulang)
    if (gameState == GameState.Dead) {
      return;
    }
    // Ubah status menjadi Dead (input gerak diabaikan dan MoveCharacter tidak kembali ke Ready)
    gameState = GameState.Dead;

    // [SKOR] Simpan skor tertinggi dan isi teks skor di panel Game Over
    if (ScoreManager.Instance != null) {
      ScoreManager.Instance.ShowGameOver();
    }

    // [AUDIO] Mainkan bunyi saat karakter tertabrak
    if (AudioManager.Instance != null) {
      AudioManager.Instance.PlayDeath();
    }

    // Gepengkan model menjadi blok pipih: lebar sedikit melebar, tinggi tinggal 10%
    characterModel.localScale = new Vector3(
      modelStartScale.x * 1.3f,
      modelStartScale.y * 0.1f,
      modelStartScale.z * 1.3f
    );

    // Pecah menjadi beberapa piksel (ledakan) lebih dulu
    SpawnPixelExplosion(character.position);

    // Tampilkan panel Game Over setelah animasi pecah selesai
    StartCoroutine(ShowGameOverAfterDelay(pixelLife));
  }

  // ============================================================================
  // ShowGameOverAfterDelay(float delay)
  // Fungsi: Menunggu animasi ledakan piksel selesai (memakai waktu asli, karena
  // waktu permainan belum dihentikan), lalu menghentikan waktu dan menampilkan
  // panel Game Over berisi tombol Restart dan Exit.
  // ============================================================================
  private IEnumerator ShowGameOverAfterDelay(float delay) {
    yield return new WaitForSecondsRealtime(delay);

    // Hentikan permainan (mobil & sisa animasi berhenti)
    Time.timeScale = 0f;

    // Tampilkan panel Game Over
    if (gameOverPanel != null) {
      gameOverPanel.SetActive(true);
    }
  }

  // ============================================================================
  // IsDead()
  // Fungsi: Mengembalikan true jika karakter sedang dalam status mati.
  // Digunakan oleh PauseMenu untuk mencegah pause saat game over.
  // ============================================================================
  public bool IsDead() {
    return gameState == GameState.Dead;
  }

  // ============================================================================
  // SetPaused(bool paused)
  // Fungsi: Mengubah status pause dan state game sesuai parameter.
  // ============================================================================
  public void SetPaused(bool paused) {
    isPaused = paused;
    gameState = paused ? GameState.Paused : GameState.Ready;
  }

  // ============================================================================
  // RestartLevel()
  // Fungsi: Memulai ulang level dari awal (panggilan ulang NewLevel).
  // Digunakan oleh tombol Restart pada pause dan game over panel.
  // ============================================================================
  public void RestartLevel() {
    NewLevel();
  }

  // ============================================================================
  // SpawnPixelExplosion(Vector3 position)
  // Fungsi: Membuat beberapa kubus kecil (piksel) di posisi karakter dengan
  // offset acak, menambahkan Rigidbody dan gaya ledakan acak ke segala arah,
  // lalu menghancurkannya setelah pixelLife detik.
  // ============================================================================
  private void SpawnPixelExplosion(Vector3 position) {
    for (int i = 0; i < pixelCount; i++) {
      // Buat kubus kecil sebagai satu piksel
      GameObject pixel = GameObject.CreatePrimitive(PrimitiveType.Cube);
      pixel.transform.position = position + new Vector3(
        Random.Range(-0.2f, 0.2f),
        Random.Range(-0.2f, 0.2f),
        Random.Range(-0.2f, 0.2f)
      );
      pixel.transform.localScale = Vector3.one * 0.1f;

      // Set warna piksel sama dengan character model (rusanya)
      Renderer pixelRenderer = pixel.GetComponent<Renderer>();
      Color characterColor = Color.white;
      if (characterModel != null && characterModel.GetComponent<Renderer>() != null) {
        characterColor = characterModel.GetComponent<Renderer>().material.color;
      }
      pixelRenderer.material.color = characterColor;

      // Tambahkan Rigidbody supaya bisa diberi gaya ledakan
      Rigidbody rb = pixel.AddComponent<Rigidbody>();
      rb.AddForce(
        new Vector3(Random.Range(-1f, 1f), Random.Range(0.5f, 1.5f), Random.Range(-1f, 1f)) * pixelExplosionForce,
        ForceMode.Impulse
      );

      // Hancurkan piksel setelah pixelLife detik agar tidak menumpuk di scene
      // (memakai waktu asli supaya tetap hancur walau Time.timeScale = 0)
      Destroy(pixel, pixelLife);
    }

    // Hapus semua piksel memakai waktu asli (tidak terpengaruh Time.timeScale)
    StartCoroutine(DestroyPixelsAfterDelay(pixelLife));
  }

  // ============================================================================
  // DestroyPixelsAfterDelay(float delay)
  // Fungsi: Penanda agar ledakan tetap "hidup" selama delay memakai waktu asli.
  // ============================================================================
  private IEnumerator DestroyPixelsAfterDelay(float delay) {
    yield return new WaitForSecondsRealtime(delay + 0.5f);
  }

  // ============================================================================
  // Update()
  // Fungsi: Deteksi input WASD, validasi pergerakan (cek rintangan di obstacles),
  // panggil MoveCharacter(), dan spawn terrain baru jika perlu.
  // ============================================================================
  void Update() {
    // Saat waktu berhenti (menu pause / game over), abaikan semua input gerak
    if (Time.timeScale == 0f) {
      return;
    }

    // Di lingkungan tanpa keyboard (mis. batchmode/headless), Keyboard.current bisa null.
    if (Keyboard.current == null) {
      return;
    }

    // Jika game sedang pause atau karakter mati, hentikan input WASD
    if (isPaused || gameState == GameState.Dead || gameState == GameState.Paused) {
      return;
    }

    // Jika karakter mati, tekan R untuk mengulang level dari awal
    if (gameState == GameState.Dead && Keyboard.current.rKey.wasPressedThisFrame) {
      NewLevel();
    }

    // Mendeteksi tombol WASD yang ditekan.
    // Hanya proses input jika karakter sedang Ready (tidak sedang bergerak / mati)
    if (gameState == GameState.Ready) {
      // Arah gerak awal = (0,0) alias belum bergerak
      Vector2Int moveDirection = Vector2Int.zero;
      // Memakai satu rangkaian if / else if supaya tidak bisa bergerak diagonal.
      // wasPressedThisFrame = true hanya pada frame saat tombol baru ditekan
      if (Keyboard.current.wKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.identity;         // Tombol W: hadap depan (rotasi 0)
        moveDirection.y = 1;                                   // Gerak ke atas (+y)
      } else if (Keyboard.current.sKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.Euler(0, 180, 0); // Tombol S: putar 180 derajat (hadap belakang)
        moveDirection.y = -1;                                  // Gerak ke bawah (-y)
      } else if (Keyboard.current.aKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.Euler(0, -90, 0); // Tombol A: putar ke kiri
        moveDirection.x = -1;                                  // Gerak ke kiri (-x)
      } else if (Keyboard.current.dKey.wasPressedThisFrame) {
        character.localRotation = Quaternion.Euler(0, 90, 0);  // Tombol D: putar ke kanan
        moveDirection.x = 1;                                   // Gerak ke kanan (+x)
      }

      // Jika pemain ingin bergerak (arah bukan nol)
      if (moveDirection != Vector2Int.zero) {
        // Hitung tujuan = posisi sekarang + arah gerak
        Vector2Int destination = characterPos + moveDirection;
        // Di area start tidak ada rintangan, jadi boleh bergerak ke mana saja.
        // Di luar area start (y >= 0), hanya boleh bergerak jika di posisi x tujuan
        // pada baris itu TIDAK ada rintangan (pohon).
        if (InStartArea(destination) || ((destination.y >= 0) && !obstacles[destination.y].locations.Contains(destination.x))) {
          // Perbarui koordinat grid karakter.
          characterPos = destination;

          // [SKOR] Laporkan baris terjauh ke ScoreManager (skor naik kalau lebih jauh dari sebelumnya)
          if (ScoreManager.Instance != null) {
            ScoreManager.Instance.ReportProgress(characterPos.y);
          }

          // [AUDIO] Mainkan bunyi langkah saat karakter benar-benar bergerak
          if (AudioManager.Instance != null) {
            AudioManager.Instance.PlayMove();
          }

          // Panggil coroutine untuk menganimasikan perpindahan objek karakter.
          StartCoroutine(MoveCharacter());
        }

        // Buat rintangan/baris baru jika perlu (supaya selalu ada terrain di depan karakter).
        // Selama jumlah baris kurang dari posisi karakter + jarak spawn, buat baris baru.
        while (obstacles.Count < (characterPos.y + spawnDistance)) {
          SpawnObstacle();
        }
      }
    }
  }

  // ============================================================================
  // MoveCharacter() (Coroutine)
  // Fungsi: Menganimasikan perpindahan karakter dari posisi awal ke posisi akhir
  // dengan efek lompat (arc), memutar model karakter, lalu kembali ke status
  // Ready.
  // ============================================================================
  private IEnumerator MoveCharacter() {
    // Ubah status jadi Moving agar input baru diabaikan selama animasi
    gameState = GameState.Moving;
    // Waktu yang sudah berjalan sejak animasi dimulai
    float elapsedTime = 0f;

    // Tinggi (y) karakter berubah jika berada di rumput atau jalan.
    // Nilai awal 0.2f (tinggi rumput / area start)
    float yHeight = 0.2f;
    // Jika karakter sudah berada di baris terrain yang di-spawn (y >= 0),
    // ambil tinggi terrain baris itu (rumput = 0.2f, jalan = 0.1f) dari daftar obstacles
    if (characterPos.y >= 0) {
      yHeight = obstacles[characterPos.y].terrainHeight;
    }

    // Posisi awal animasi = posisi karakter saat ini
    Vector3 startPos = character.position;
    // Posisi akhir animasi: x dari grid, y = tinggi, z dari y grid
    Vector3 endPos = new(characterPos.x, yHeight, characterPos.y);

    // Simpan rotasi awal model supaya bisa dikembalikan setelah animasi selesai
    Quaternion startRotation = characterModel.localRotation;

    // Ulangi selama waktu berjalan belum mencapai durasi gerak
    while (elapsedTime < moveDuration) {
      // Seberapa jauh animasi berjalan (0 = awal, 1 = selesai).
      float percent = elapsedTime / moveDuration;

      // Perbarui posisi karakter
      // Lerp = interpolasi linear: titik di antara startPos dan endPos sesuai percent
      Vector3 newPos = Vector3.Lerp(startPos, endPos, percent);
      // Buat karakter melompat membentuk lengkungan (arc):
      // tinggi dasar + 0.5 * Sin(PI * percent) -> naik ke puncak lalu turun
      newPos.y = yHeight + (0.5f * Mathf.Sin(Mathf.PI * percent));
      character.position = newPos;

      // Perbarui rotasi model (badan miring ke depan lalu ke belakang saat melompat)
      Vector3 rotation = characterModel.localRotation.eulerAngles;
      characterModel.localRotation = Quaternion.Euler(-5f * Mathf.PI * Mathf.Cos(Mathf.PI * percent), rotation.y, rotation.z);

      // Perbarui waktu yang sudah berjalan
      // Time.deltaTime = durasi (detik) antara frame sebelumnya dan sekarang
      elapsedTime += Time.deltaTime;

      // Tunggu sampai frame berikutnya, lalu lanjut loop
      yield return null;
    }

    // Pastikan karakter tepat berada di posisi akhir dan rotasi model kembali normal
    // (menghindari selisih kecil akibat perhitungan waktu).
    character.position = endPos;
    characterModel.localRotation = startRotation;

    // Perlu dicek bahwa status masih Moving di akhir.
    // Jika karakter sudah mati, jangan dikembalikan ke Ready.
    if (gameState == GameState.Moving) {
      gameState = GameState.Ready;   // Siap menerima input lagi
    }
  }
}
}