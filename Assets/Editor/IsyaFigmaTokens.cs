#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace IsyaRA.EditorTools
{
    /// <summary>
    /// Design tokens + aset factory untuk restyle UI 1:1 dengan Figma (folder "Figma Html").
    /// - Generate TMP font asset FredokaOne & Nunito (kalau belum ada)
    /// - Generate sprite rounded / pill / gradien (bake) ke Assets/UI/Sprites/_figma
    /// Semua fungsi idempoten: re-run = repair, tidak dobel.
    /// </summary>
    public static class IsyaFigmaTokens
    {
        // ===================== PALETTE FIGMA =====================
        public static readonly Color32 C_BG        = new Color32(235, 247, 255, 255); // #EBF7FF
        public static readonly Color32 C_NAVY      = new Color32(26, 58, 92, 255);    // #1A3A5C
        public static readonly Color32 C_SEC       = new Color32(74, 127, 165, 255);  // #4A7FA5
        public static readonly Color32 C_YELLOW    = new Color32(255, 214, 0, 255);   // #FFD600
        public static readonly Color32 C_BLUE      = new Color32(91, 184, 245, 255);  // #5BB8F5
        public static readonly Color32 C_BLUE_DEEP = new Color32(33, 150, 243, 255);  // #2196F3
        public static readonly Color32 C_MIST      = new Color32(214, 239, 255, 255); // #D6EFFF
        public static readonly Color32 C_GREEN     = new Color32(76, 175, 80, 255);   // #4CAF50
        public static readonly Color32 C_GREEN_DK  = new Color32(46, 125, 50, 255);   // #2E7D32
        public static readonly Color32 C_GREEN_BG  = new Color32(232, 245, 233, 255); // #E8F5E9
        public static readonly Color32 C_RED       = new Color32(255, 107, 138, 255); // #FF6B8A
        public static readonly Color32 C_RED_BG    = new Color32(255, 240, 243, 255); // #FFF0F3
        public static readonly Color32 C_PINK      = new Color32(255, 179, 198, 255); // #FFB3C6
        public static readonly Color32 C_VIDEO_BG  = new Color32(8, 14, 24, 255);     // #080E18
        public static readonly Color32 C_WHITE_25  = new Color32(255, 255, 255, 64);  // rgba white .25
        public static readonly Color32 C_WHITE_20  = new Color32(255, 255, 255, 51);  // rgba white .20
        public static readonly Color32 C_WHITE_15  = new Color32(255, 255, 255, 38);  // rgba white .15
        public static readonly Color32 C_WHITE_10  = new Color32(255, 255, 255, 26);  // rgba white .10
        public static readonly Color32 C_BLACK_50  = new Color32(0, 0, 0, 128);       // rgba black .50

        // ===================== FONT TMP =====================
        public static TMP_FontAsset FontFredoka { get; private set; }
        public static TMP_FontAsset FontNunito400 { get; private set; }
        public static TMP_FontAsset FontNunito600 { get; private set; }
        public static TMP_FontAsset FontNunito700 { get; private set; }
        public static TMP_FontAsset FontNunito800 { get; private set; }

        private const string FontDir = "Assets/UI/Fonts";

        /// <summary>Pastikan font TMP Fredoka + Nunito ada (generate kalau belum).</summary>
        public static void EnsureFonts()
        {
            if (FontFredoka != null) return; // sudah di-load

            // Cek dulu, kalau belum ada generate (idempoten)
            if (!AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontDir + "/FredokaOne SDF.asset"))
            {
                IsyaRAFontAssetGenerator.GenerateAll();
            }

            FontFredoka   = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontDir + "/FredokaOne SDF.asset");
            FontNunito400 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontDir + "/Nunito-400 SDF.asset");
            FontNunito600 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontDir + "/Nunito-600 SDF.asset");
            FontNunito700 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontDir + "/Nunito-700 SDF.asset");
            FontNunito800 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontDir + "/Nunito-800 SDF.asset");

            if (FontFredoka == null)
                Debug.LogWarning("[Figma] FredokaOne SDF belum ada. Jalankan Tools/IsyaRA/Generate TMP Font Assets dulu.");
        }

        // ===================== SPRITE FACTORY =====================
        private const string SpriteDir = "Assets/UI/Sprites/_figma";
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        /// <summary>Ambil sprite yang sudah di-generate (dipanggil restyle tool).</summary>
        public static Sprite GetSprite(string key)
        {
            if (Cache.TryGetValue(key, out Sprite cached)) return cached;

            if (!AssetDatabase.IsValidFolder(SpriteDir))
                AssetDatabase.CreateFolder("Assets/UI/Sprites", "_figma");

            string path = SpriteDir + "/" + key + ".png";
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null)
            {
                Debug.LogError("[Figma] Sprite belum di-generate: " + path + ". Jalankan menu Apply Figma Style dulu (GenerateSprites).");
                return null;
            }
            Cache[key] = sp;
            return sp;
        }

        /// <summary>Generate semua sprite yang dipakai restyle. Panggil sekali di awal tool.</summary>
        public static void GenerateSprites()
        {
            if (!AssetDatabase.IsValidFolder(SpriteDir))
                AssetDatabase.CreateFolder("Assets/UI/Sprites", "_figma");

            // Rounded putih (untuk kartu/button, di-tint via Image.color)
            MakeRound("figma_round16_v1", 128, 128, 16, new Color32(255, 255, 255, 255), null, 0);
            MakeRound("figma_round24_v1", 128, 128, 24, new Color32(255, 255, 255, 255), null, 0);
            MakeRound("figma_pill_v1", 64, 64, 32, new Color32(255, 255, 255, 255), null, 0);
            MakeRound("figma_round_top24_v1", 128, 128, 24, new Color32(255, 255, 255, 255), null, 0, onlyTop: true);
            // Rounded + stroke putih (untuk border dinamis: benar=hijau, salah=merah, di-tint)
            MakeRound("figma_round16_stroke_v1", 128, 128, 16, new Color32(0, 0, 0, 0), new Color32(255, 255, 255, 255), 4);
            // Lingkaran
            MakeCircle("figma_circle_v1", 128, new Color32(255, 255, 255, 255));

            // Gradien header biru (160deg ~ vertikal)
            MakeGrad("figma_grad_blue_v1", 256, 256, 0, C_BLUE, C_BLUE_DEEP, false, true);
            // Gradien header biru + rounded bawah 24 (header nempel atas layar)
            MakeGrad("figma_grad_blue_rb24_v1", 256, 256, 24, C_BLUE, C_BLUE_DEEP, false, true, onlyBottom: true);
            // Kartu kategori
            MakeGrad("figma_grad_hewan_v1", 256, 256, 16, new Color32(179, 229, 252, 255), new Color32(214, 239, 255, 255), true, false);
            MakeGrad("figma_grad_buah_v1", 256, 256, 16, new Color32(255, 179, 198, 255), new Color32(255, 214, 224, 255), true, false);
            MakeGrad("figma_grad_alat_v1", 256, 256, 16, new Color32(255, 245, 179, 255), new Color32(255, 249, 214, 255), true, false);
            // Background onboarding
            MakeGrad("figma_grad_lightblue_v1", 128, 256, 0, C_MIST, C_BG, false, true);
            MakeGrad("figma_grad_lightyellow_v1", 128, 256, 0, new Color32(255, 249, 214, 255), C_BG, false, true);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Cache.Clear(); // pastikan ambil versi terbaru
            Debug.Log("[Figma] Sprite siap: Assets/UI/Sprites/_figma");
        }

        // ---- pembuat tekstur ----
        private static void MakeRound(string name, int w, int h, int radius, Color32 fill, Color32? stroke, int strokeW, bool onlyTop = false)
        {
            string path = SpriteDir + "/" + name + ".png";
            if (File.Exists(path)) return; // idempoten

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float alpha = RoundAlpha(x, y, w, h, radius, onlyTop);
                    Color c = fill;
                    if (alpha <= 0f) c = new Color(1, 1, 1, 0);
                    else if (stroke.HasValue && strokeW > 0)
                    {
                        float edge = EdgeDist(x, y, w, h, radius, onlyTop);
                        if (edge <= strokeW) c = stroke.Value; // stroke di dalam pinggir
                    }
                    // alpha fill ikut dihormati (fill transparan => hanya ring stroke yang terlihat)
                    c.a = alpha * (fill.a / 255f);
                    tex.SetPixel(x, y, c);
                }
            }
            // Border 9-slice: (left, bottom, right, top). onlyTop => rounded atas, bawah kotak.
            Vector4 border = onlyTop ? new Vector4(radius, 0, radius, radius) : new Vector4(radius, radius, radius, radius);
            SaveSprite(tex, path, border);
        }

        private static void MakeCircle(string name, int size, Color32 fill)
        {
            string path = SpriteDir + "/" + name + ".png";
            if (File.Exists(path)) return;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size / 2f;
            Vector2 center = new Vector2(r, r);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    float alpha = Mathf.Clamp01(r - d + 0.5f);
                    Color c = fill;
                    c.a = alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SaveSprite(tex, path, new Vector4(r, r, r, r));
        }

        private static void MakeGrad(string name, int w, int h, int radius, Color32 a, Color32 b, bool diagonal, bool vertical, bool onlyBottom = false)
        {
            string path = SpriteDir + "/" + name + ".png";
            if (File.Exists(path)) return;

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float alpha = RoundAlpha(x, y, w, h, radius, false);
                    if (onlyBottom) alpha = BottomAlpha(x, y, w, h, radius); // buang sudut atas utk header nempel atas
                    float t;
                    if (diagonal) t = (float)(x + y) / (w + h);
                    else if (vertical) t = (float)y / h;
                    else t = (float)x / w;
                    Color c = Color.Lerp(a, b, t);
                    c.a = alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            // onlyBottom => rounded bawah, atas kotak
            Vector4 border = radius > 0
                ? (onlyBottom ? new Vector4(radius, radius, radius, 0) : new Vector4(radius, radius, radius, radius))
                : Vector4.zero;
            SaveSprite(tex, path, border);
        }

        // alpha mask rounded rect (sudut radius). onlyTop=true -> sudut bawah kotak.
        private static float RoundAlpha(int x, int y, int w, int h, int r, bool onlyTop)
        {
            if (r <= 0) return 1f;
            bool nearCorner = false;
            Vector2 cc = Vector2.zero; // pusat lingkaran corner
            if (x < r && y < r) { nearCorner = true; cc = new Vector2(r, r); }
            else if (x >= w - r && y < r) { nearCorner = true; cc = new Vector2(w - r, r); }
            else if (!onlyTop && x < r && y >= h - r) { nearCorner = true; cc = new Vector2(r, h - r); }
            else if (!onlyTop && x >= w - r && y >= h - r) { nearCorner = true; cc = new Vector2(w - r, h - r); }

            if (!nearCorner) return 1f;
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), cc);
            return Mathf.Clamp01(r - d + 0.5f);
        }

        // alpha utk gradien yang cuma rounded di bawah
        private static float BottomAlpha(int x, int y, int w, int h, int r)
        {
            if (r <= 0) return 1f;
            if (y < h - r) return 1f;
            bool nearCorner = (x < r || x >= w - r);
            if (!nearCorner) return 1f;
            Vector2 cc = new Vector2(x < r ? r : w - r, h - r);
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), cc);
            return Mathf.Clamp01(r - d + 0.5f);
        }

        // jarak pixel ke tepi rounded rect (untuk stroke)
        private static float EdgeDist(int x, int y, int w, int h, int r, bool onlyTop)
        {
            bool cornerTL = x < r && y < r;
            bool cornerTR = x >= w - r && y < r;
            bool cornerBL = !onlyTop && x < r && y >= h - r;
            bool cornerBR = !onlyTop && x >= w - r && y >= h - r;
            if (cornerTL || cornerTR || cornerBL || cornerBR)
            {
                Vector2 cc = cornerTL ? new Vector2(r, r)
                    : cornerTR ? new Vector2(w - r, r)
                    : cornerBL ? new Vector2(r, h - r)
                    : new Vector2(w - r, h - r);
                return Mathf.Abs(Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), cc) - r);
            }
            float dx = Mathf.Min(x + 0.5f, w - 0.5f - x);
            float dy = Mathf.Min(y + 0.5f, h - 0.5f - y);
            return Mathf.Min(dx, dy);
        }

        private static void SaveSprite(Texture2D tex, string path, Vector4 spriteBorder)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spriteBorder = spriteBorder;
                ti.filterMode = FilterMode.Bilinear;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }
    }
}
#endif
