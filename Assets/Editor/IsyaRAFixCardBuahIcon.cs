// IsyaRA - Fix Icon Card_Buah
// ============================================================
// Menambahkan / MEMPERBAIKI Image_Icon di Card_Buah (HomeScene).
// Posisi, ukuran, anchor, pivot disalin 1:1 dari Image_Icon
// milik Card_Hewan, tapi tipe image DIPAKSA Simple + preserveAspect
// supaya sprite buah TIDAK PERNAH MELEBAR/STRETCH, apa pun rasio
// gambar aslinya (beda dgn kucing.png yang pas dengan kotaknya).
//
// Cara pakai: Unity -> menu Tools -> IsyaRA -> Fix Icon Card_Buah
// Tool bisa dijalankan berulang kali (idempoten):
//  - Icon belum ada  -> dibuat baru
//  - Icon sudah ada  -> diperbaiki di tempat (sprite/type/aspect)
// Scene otomatis dibuka & disimpan. Bisa di-undo (Ctrl+Z).
//
// EXTRA: kalau import settings Apel.png ternyata "Sprite-Multiple
// tanpa slice" (spriteMode 2, sprites: []) yang bikin sprite-nya
// nggak kebaca, tool ini AUTO-HEAL jadi Sprite-Single lalu reimport.
// ============================================================

using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IsyaRA.EditorTools
{
    public static class IsyaRAFixCardBuahIcon
    {
        private const string ScenePath = "Assets/Scenes/HomeScene.unity";
        private const string RefCardName = "Card_Hewan";
        private const string TargetCardName = "Card_Buah";
        private const string IconName = "Image_Icon";
        private const string FruitSpritePath = "Assets/UI/Sprites/Apel.png";

        [MenuItem("Tools/IsyaRA/Fix Icon Card_Buah")]
        public static void FixCardBuahIcon()
        {
            Debug.Log("[IsyaRA] Fix Icon Card_Buah DIJALANKAN (edit mode)...");
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("IsyaRA Fix",
                    "Tool ini harus dijalankan di EDIT mode (bukan Play mode).\n" +
                    "Stop Play mode dulu, lalu jalankan lagi. (Perubahan di Play mode\n" +
                    "akan HILANG saat Stop, jadi jangan jalanin di Play mode.)", "OK");
                return;
            }

            if (!OpenHomeScene()) return;

            RectTransform refCard = FindCard(RefCardName);
            RectTransform targetCard = FindCard(TargetCardName);

            if (refCard == null)
            {
                EditorUtility.DisplayDialog("IsyaRA Fix",
                    "Card_Hewan tidak ditemukan di scene. Batal.", "OK");
                return;
            }
            if (targetCard == null)
            {
                EditorUtility.DisplayDialog("IsyaRA Fix",
                    "Card_Buah tidak ditemukan di scene. Batal.", "OK");
                return;
            }

            RectTransform refIcon = FindDirectChildIcon(refCard);
            if (refIcon == null)
            {
                EditorUtility.DisplayDialog("IsyaRA Fix",
                    "Card_Hewan tidak punya anak bernama 'Image_Icon'.\n" +
                    "Tidak bisa jadi referensi. Batal.", "OK");
                return;
            }

            Sprite fruitSprite = LoadOrHealSprite(FruitSpritePath);
            if (fruitSprite == null)
            {
                EditorUtility.DisplayDialog("IsyaRA Fix",
                    "Sprite '" + FruitSpritePath + "' gagal dimuat meski sudah di-auto-fix.\n" +
                    "Cek pengaturan import Assets/UI/Sprites/Apel.png di Inspector.", "OK");
                return;
            }

            // ---- Cari icon yang sudah ada / buat yang baru ----
            RectTransform icon = FindDirectChildIcon(targetCard);
            bool createdNew = false;
            if (icon == null)
            {
                GameObject iconGO = new GameObject(IconName, typeof(RectTransform), typeof(Image));
                Undo.RegisterCreatedObjectUndo(iconGO, "Add Image_Icon to Card_Buah");
                iconGO.transform.SetParent(targetCard, false);
                // Urutan pertama = tampil di bawah Text/Badge (sama seperti Card_Hewan)
                iconGO.transform.SetSiblingIndex(0);
                icon = (RectTransform)iconGO.transform;
                createdNew = true;
            }
            else
            {
                Undo.RecordObject(icon.gameObject, "Fix Image_Icon Card_Buah");
            }

            // ---- Salin RectTransform 1:1 dari referensi ----
            CopyRectTransform(refIcon, icon);

            // ---- Set Image: SIMPLE + PRESERVE ASPECT = anti melebar ----
            Image refImg = refIcon.GetComponent<Image>();
            Image newImg = icon.GetComponent<Image>();
            newImg.sprite = fruitSprite;          // ganti sprite: ikon buah
            newImg.type = Image.Type.Simple;      // dipaksa Simple (bukan ikut ref)
            newImg.preserveAspect = true;         // DIPAKSA true -> tidak akan stretch
            newImg.color = refImg != null ? refImg.color : Color.white;
            newImg.raycastTarget = false;         // jangan halangi klik tombol
            if (refImg != null && refImg.material != null)
                newImg.material = refImg.material;

            EditorUtility.SetDirty(targetCard.gameObject);

            // Auto-save scene — dibungkus try/catch biar nggak ngecrash tool
            // kalau scene lagi terkunci (mis. Play mode / scene belum kebuka).
            bool saved = true;
            Scene scene = SceneManager.GetActiveScene();
            try
            {
                if (scene.isLoaded && !string.IsNullOrEmpty(scene.path))
                    EditorSceneManager.SaveScene(scene);
                else
                    saved = false;
            }
            catch (System.Exception e)
            {
                saved = false;
                Debug.LogWarning("[IsyaRA] Auto-save scene gagal: " + e.Message +
                    "\nScene sudah ditandai dirty — tekan Ctrl+S (File > Save) manual.");
            }
            if (!saved)
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }

            Debug.Log("[IsyaRA] Image_Icon Card_Buah " +
                (createdNew ? "dibuat" : "diperbaiki") +
                " (sprite: Apel.png, Simple + preserveAspect, gaya ikut Card_Hewan).");
            EditorUtility.DisplayDialog("IsyaRA Fix",
                (createdNew
                    ? "Image_Icon Card_Buah berhasil ditambahkan."
                    : "Image_Icon Card_Buah yang lama berhasil DIPERBAIKI.") +
                "\nSprite: Apel.png (Simple + preserveAspect, tidak melebar).\n" +
                "Posisi/ukuran ikut Card_Hewan." +
                (saved ? "\nScene sudah disimpan." : "\nAUTO-SAVE GAGAL — tekan Ctrl+S manual!"), "OK");
        }

        // ---- Helpers ----

        private static bool OpenHomeScene()
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.isLoaded && active.path == ScenePath) return true;

            if (EditorUtility.DisplayDialog("IsyaRA Fix",
                "Scene HomeScene belum terbuka. Tool ini akan membukanya.\nLanjut?",
                "Buka", "Batal"))
            {
                Scene scene = EditorSceneManager.OpenScene(ScenePath);
                return scene.isLoaded;
            }
            return false;
        }

        private static RectTransform FindCard(string cardName)
        {
            // Include inactive: kartu kategori bisa berada di dalam panel
            // yang default-nya inactive di scene (baru aktif pas runtime).
            RectTransform[] all = Object.FindObjectsByType<RectTransform>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            RectTransform hit = all.FirstOrDefault(rt => rt.name == cardName);
            if (hit == null)
            {
                string names = string.Join(", ",
                    all.Select(rt => rt.name).Distinct().Take(40).ToArray());
                Debug.LogWarning("[IsyaRA] '" + cardName + "' tidak ketemu di scene.\n" +
                    "Nama objek yang ada: " + names);
            }
            return hit;
        }

        private static RectTransform FindDirectChildIcon(RectTransform card)
        {
            foreach (RectTransform child in card)
            {
                if (child.name == IconName) return child;
            }
            return null;
        }

        private static void CopyRectTransform(RectTransform from, RectTransform to)
        {
            to.anchorMin = from.anchorMin;
            to.anchorMax = from.anchorMax;
            to.pivot = from.pivot;
            to.anchoredPosition = from.anchoredPosition;
            to.sizeDelta = from.sizeDelta;
            to.localScale = from.localScale;
            to.localRotation = from.localRotation;
        }

        // Apel.png dulu ter-import sebagai "Sprite-Multiple tanpa slice"
        // (spriteMode 2, sprites: []) -> Unity tidak menghasilkan sprite
        // apa pun dari file itu -> LoadAssetAtPath<Sprite> null.
        // Helper ini auto-heal import settings jadi Sprite-Single, lalu reload.
        private static Sprite LoadOrHealSprite(string assetPath)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite != null) return sprite;

            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return null;

            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            importer.alphaIsTransparency = true;
            if (changed)
            {
                importer.SaveAndReimport();
                AssetDatabase.Refresh();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }
    }
}