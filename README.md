# Project Akhir PMI

Di project ini, kita pakai **Unity 2022 LTS** terbaru dengan versi **`2022.3.62f3`**. Download dan install sendiri ya, kudune wis reti lah

---

## 1. Clone Repository *(Sekali saja)*

Pertama, pindah ke folder yang mau ditaruh project ini. Buat jaga-jaga, install `git lfs` dulu, kemudian clone repo ini:

```bash
git lfs install
git clone https://github.com/Rokkett2500/project-pmi
cd project-pmi
```

---

## 2. Buka Project di Unity Hub

1. Buka **Unity Hub** > **Projects** > **Add** (tombol di samping *New Project*) > **Add Project from Disk**
2. Buka folder yang di-clone tadi
3. Nanti muncul di Unity, tinggal buka aja

---

## 3. Setup Folder & Scene Game

1. Buka folder `Assets/Games`
2. Di situ ada **5 folder kosong**. Ganti nama **SATU** foldernya jadi nama game kalian (**tanpa spasi**), kemudian masuk ke foldernya

|Nama|Folder yang di-rename|
|---|---|
|Dipta|Game1|
|Faiz|Game2|
|Ida|Game3|
|Bela|Game4|
|Lintar|Game5|

4. Di dalam folder tersebut, di Unity, klik kanan > **Create** > **Scene**, lalu namai scene-nya sesuai nama foldernya

![Unity](unity.png)

4. Kemudian buka scene-nya

---

## 4. Aturan Struktur Folder & Kode

* **Semua file masuk ke folder game masing-masing:** Scene, asset, script, dll., semua masukin situ. **JANGAN ADA** yang keluar dari folder game mu. Kalo misal emang butuh banget, bilang aku dulu
* **Gunakan `namespace`:** Biar kodenya nggak tabrakan sama yang lain. cari Google / ngeprompt AI aja , pasti ada lah
