# Dodgeball VR
Proyek game 3D Virtual Reality (VR) berbasis Unity. 
Dalam game ini, pemain berada di sebuah arena untuk bermain *dodgeball* (bola beracun) melawan karakter NPC (Skeleton). 
Pemain harus menghindari atau menangkis lemparan bola dari NPC sambil berusaha melempar bola tepat sasaran untuk mencetak skor.

## Arsitektur Sistem
Sistem interaksi dalam game berjalan secara dua arah antara pemain dan NPC dengan memanfaatkan komponen fisika Unity (Rigidbody & Collider):
`Player (XR Rig/Kamera) <--> Sistem Fisika Bola (Bounciness & Force) <--> NPC (AI Tracking & Thrower)`

## Teknologi yang Digunakan
1. Unity 3D (Game Engine)
2. C# (Scripting)
3. Universal Render Pipeline (URP)
4. XR Interaction Toolkit (Sistem VR)
5. Unity New Input System (Sistem Kontrol)
6. TextMeshPro (Sistem UI)
7. Mixamo / Mini Simple Characters (Aset Animasi 3D)

## Instalasi
1. *Clone* atau *download* repositori ini ke komputer Anda.
2. Buka **Unity Hub**, klik tombol **Add Project**, dan arahkan ke folder proyek ini.
3. Pastikan Anda menggunakan versi Unity Editor yang mendukung URP dan XR Interaction Toolkit (direkomendasikan versi 2021 LTS atau 2022 LTS ke atas).
4. Biarkan proses *importing* aset dan *resolving packages* berjalan hingga selesai.

## Konfigurasi dan Menjalankan Game
1. Buka scene utama permainan yang berada di dalam folder `Assets/Scenes`.
2. Pastikan Headset VR Anda (contoh: Meta Quest) sudah terhubung ke PC dan terdeteksi oleh Unity via Oculus Link / SteamVR.
3. Jika Anda tidak memiliki Headset VR saat *development*, Anda dapat menggunakan **XR Device Simulator** yang sudah terinstal di dalam proyek ini.
4. Tekan tombol **Play** (▶) di bagian atas Unity Editor untuk memulai permainan.

## MEKANIK & FITUR GAME
Logika permainan dipisahkan ke dalam beberapa *script* modular.

| Sistem | Script Utama | Deskripsi |
| :--- | :--- | :--- |
| **AI Musuh** | `SkeletonThrower.cs` | NPC otomatis menghadap pemain (melalui `facing.cs`) dan melempar bola berdasar waktu *cooldown*. Terdapat pembatasan maksimal 3 bola musuh di arena (Queue System) untuk optimasi memori. |
| **Sistem Kematian** | `RagdollPopOff.cs` | Menghentikan animasi *Animator* dan mengaktifkan fisik *Rigidbody* pada masing-masing tulang (limbs) NPC saat terkena lemparan agar jatuh secara realistis. |
| **Respawn Musuh** | `NPCRespawn.cs` | Setelah NPC mati/jatuh, sistem akan menunggu beberapa detik lalu menghidupkan kembali NPC di salah satu *Respawn Points* yang dipilih secara acak. |
| **Manajemen Skor** | `ScoreManager.cs` | Bertindak sebagai *Singleton* yang menghitung dan menyimpan data skor Pemain maupun NPC secara *real-time* saat terjadi tumbukan objek (Collision). |
| **Deteksi Hit** | `HitTarget.cs` & `PlayerHitbox.cs`| Mendeteksi benturan bola berdasarkan *Tag* (`"Dodgeball"` untuk bola pemain, `"EnemyBall"` untuk bola musuh). |

## Sistem Kontrol (Input Actions)
Game ini mendukung berbagai input *device* (VR Controller, Gamepad, Keyboard & Mouse) yang dikonfigurasi menggunakan New Input System (`InputSystem_Actions.inputactions`).

*   **Move**: Kiri Joystick (VR/Gamepad) / Tombol W, A, S, D (Keyboard)
*   **Look**: Kanan Joystick (VR/Gamepad) / Gerakan Mouse
*   **Attack / Throw**: Trigger Button (VR) / Klik Kiri (Mouse) / Tombol West (Gamepad)
*   **Jump**: Secondary Button (VR) / Spasi (Keyboard) / Tombol South (Gamepad)
*   **Interact**: Hold Button (Diatur untuk interaksi UI/Objek)
