AR TARGET IMAGE FOLDER

Masukkan gambar target AR baru ke folder ini.

Nama file yang disarankan:

1. Apel.jpg
2. Kucing.jpg
3. Tas.jpg
4. Anjing.jpg
5. Rusa.jpg
6. Ayam.jpg
7. Kuda.jpg
8. Harimau.jpg

Syarat gambar agar gampang ke-scan ARCore:

- Pakai foto asli, bukan PNG cutout polos.
- Jangan pakai watermark.
- Background jangan polos. Pilih background yang bertekstur: rumput, kayu, sofa, tanah, kandang, hutan, meja.
- Resolusi minimal 1000 px kalau bisa.
- Objek jangan terlalu kecil, tapi juga jangan cuma objek polos di tengah.
- Banyak detail/keypoints di seluruh gambar.
- Hindari gambar kartun/simple icon.

Keyword download yang disarankan:

Apel:
- apple photo wooden table
- red apple on table high resolution

Kucing:
- cat sitting on sofa photo
- cat on grass high resolution

Tas:
- backpack on wooden table photo
- bag on chair textured background

Anjing:
- dog sitting on grass photo
- dog outdoor high resolution

Rusa:
- deer in forest photo
- deer grass field high resolution

Ayam:
- chicken on farm photo
- rooster on ground photo

Kuda:
- horse in field photo
- horse standing grass high resolution

Harimau:
- tiger forest photo
- tiger walking high resolution

Tempat download:
- https://unsplash.com
- https://www.pexels.com
- https://pixabay.com
- https://commons.wikimedia.org

Setelah gambar dimasukkan:

1. Buka Unity.
2. Klik file gambar di Assets/ARTargets.
3. Buka IsyaRaImageLibrary.
4. Ganti texture lama dengan file baru sesuai nama target.
5. Pastikan nama target tetap sama persis:
   Apel, Kucing, Tas, Anjing, Rusa, Ayam, Kuda, Harimau
6. Build ulang APK.

Catatan penting:
Nama target di Image Library harus sama dengan Image Name di ARImageSpawner.
Contoh:
- Image Library name: Kucing
- ARImageSpawner Image Name: Kucing
Kalau beda huruf/spasi, prefab tidak akan spawn.
