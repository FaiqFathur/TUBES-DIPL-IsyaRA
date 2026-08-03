#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using IsyaRA.EditorTools;
using IsyaRA.UI;

/// <summary>
/// Restyle SEMUA panel HomeScene ke tema Figma (folder "Assets/Figma Html") — 1:1.
/// Memakai objek yang sudah dibuat-Heart generator (nama objek DI-PERTAHANKAN => wiring aman).
/// </summary>
public static class IsyaFigmaRestyle
{
    private static UIManager _ui;
    private static ProgressManager _prog;
    private static TMP_FontAsset _fred, _n400, _n600;
    private static readonly Dictionary<string, Sprite> _spr = new Dictionary<string, Sprite>();

    private static readonly Color C_Navy   = new Color32(26, 58, 92, 255);     // #1A3A5C
    private static readonly Color C_Sec    = new Color32(74, 127, 165, 255);   // #4A7FA5
    private static readonly Color C_Yellow = new Color32(255, 214, 0, 255);    // #FFD600
    private static readonly Color C_Blue   = new Color32(91, 184, 245, 255);   // #5BB8F5
    private static readonly Color C_Green  = new Color32(76, 175, 80, 255);    // #4CAF50
    private static readonly Color C_Gray   = new Color32(150, 170, 190, 255);  // label non-aktif
    private static readonly Color C_Pink   = new Color32(255, 179, 198, 255);  // #FFB3C6 avatar
    private static readonly Color C_Mist   = new Color32(179, 229, 252, 255);  // #B3E5FC pill bintang

    [MenuItem("Tools/IsyaRA/Apply Figma Style (1:1)")]
    public static void Apply()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        if (!scene.isLoaded || scene.name != "HomeScene")
        {
            EditorUtility.DisplayDialog("Error", "Buka HomeScene dulu lalu jalankan tool ini.", "OK");
            return;
        }

        // 1) Font + sprite (idempoten)
        IsyaFigmaTokens.EnsureFonts();
        IsyaFigmaTokens.GenerateSprites();
        _fred = IsyaFigmaTokens.FontFredoka;
        _n400 = IsyaFigmaTokens.FontNunito400;
        _n600 = IsyaFigmaTokens.FontNunito600;

        // 2) Manager
        _ui   = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
        _prog = Object.FindFirstObjectByType<ProgressManager>(FindObjectsInactive.Include);
        if (_ui == null) { EditorUtility.DisplayDialog("Error", "UIManager tidak ditemukan di scene.", "OK"); return; }

        // 3) Panel satu per satu
        if (_ui.panelSplash)      Splash(_ui.panelSplash.transform);
        if (_ui.panelOnboarding1) Onboarding(_ui.panelOnboarding1.transform, true);
        if (_ui.panelOnboarding2) Onboarding(_ui.panelOnboarding2.transform, false);
        if (_ui.panelHome)        Home(_ui.panelHome.transform);
        if (_ui.panelWordList)    WordList(_ui.panelWordList.transform);
        if (_ui.panelVideoDetail) VideoDetail(_ui.panelVideoDetail.transform);
        if (_ui.panelQuiz)        Quiz(_ui.panelQuiz.transform);
        if (_ui.popupReward)      Reward(_ui.popupReward.transform);
        if (_ui.panelProfile)     Profile(_ui.panelProfile.transform);
        if (_ui.panelAROverlay)   Overlay(_ui.panelAROverlay.transform);

        // 4) Simpan
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        Debug.Log("[FigmaStyle] Selesai restyle semua panel -> tema Figma 1:1. Scene tersimpan.");
        EditorUtility.DisplayDialog("Selesai", "Tema Figma 1:1 diterapkan ke semua panel.\nScene tersimpan. Cek di Game view.", "OK");
    }

    // ==================== HELPERS ====================
    private static Sprite S(string key)
    {
        if (!_spr.TryGetValue(key, out var s)) { s = IsyaFigmaTokens.GetSprite(key); if (s != null) _spr[key] = s; }
        return s;
    }

    private static void StyleImage(Image im, string key, Color c)
    {
        if (im == null) return;
        var sp = S(key);
        if (sp != null) { im.sprite = sp; im.type = Image.Type.Sliced; im.color = c; }
        else im.color = c;
    }

    private static RectTransform FindRT(Transform p, string path)
    {
        var t = p ? p.Find(path) : null;
        return t ? t as RectTransform : null;
    }

    private static void PosAbs(RectTransform rt, float x, float y, float w, float h)
    {
        if (rt == null) return;
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    private static TMP_Text FindTxt(Transform p, string path)
    {
        var t = p ? p.Find(path) : null;
        return t ? t.GetComponent<TMP_Text>() : null;
    }

    private static void TxtAt(Transform p, string path, string text, float size, Color c, TMP_FontAsset f, bool bold = false)
    {
        var t = FindTxt(p, path);
        if (t == null) return;
        if (!string.IsNullOrEmpty(text)) t.text = text;
        t.font = f;
        if (size > 0) t.fontSize = size;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.color = c;
        t.alignment = TextAlignmentOptions.Center;
    }

    private static RectTransform NewRT(Transform p, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(p, false);
        return go.transform as RectTransform;
    }

    private static Image NewImage(Transform p, string name, string spriteKey, Color c)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(p, false);
        var im = go.GetComponent<Image>();
        StyleImage(im, spriteKey, c);
        return im;
    }

    private static TMP_Text NewText(Transform p, string name, string text, float size, Color c, TMP_FontAsset f, bool bold)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(p, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text; t.font = f; t.fontSize = size;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.color = c; t.alignment = TextAlignmentOptions.Center;
        return t;
    }

    private static void Head(Transform p, string headerName, string spriteKey)
    {
        var t = p ? p.Find(headerName) : null;
        var im = t ? t.GetComponent<Image>() : null;
        if (im != null) StyleImage(im, spriteKey, Color.white);
    }

    private static void Btn(Transform p, string path, string spriteKey, string label, Color bg, Color fg)
    {
        var t = p ? p.Find(path) : null;
        if (t == null) { Debug.Log("[FigmaStyle] (skip) " + path + " tidak ada"); return; }
        var im = t.GetComponent<Image>();
        if (im != null) StyleImage(im, spriteKey, bg);
        TxtAt(t, "Text", label, 26, fg, _fred, true);
    }

    private static void DestroyChild(Transform p, string name)
    {
        var c = p ? p.Find(name) : null;
        if (c != null) Object.DestroyImmediate(c.gameObject);
    }

    private static void Shadow(Transform t, Color c, Vector2 dist)
    {
        if (t == null) return;
        var sh = t.GetComponent<Shadow>() ?? t.gameObject.AddComponent<Shadow>();
        sh.effectColor = c;
        sh.effectDistance = dist;
    }

    private static void Log(string tag, string what = "ok")
    {
        Debug.Log("[FigmaStyle] " + tag + " :: " + what);
    }

    // ==================== SPLASH ====================
    private static void Splash(Transform p)
    {
        var bg = p.GetComponent<Image>();
        if (bg != null) { bg.sprite = S("figma_grad_blue_v1"); bg.type = Image.Type.Simple; bg.color = Color.white; }
        TxtAt(p, "Text_Title", "IsyaRA", 96, Color.white, _fred, true);
        TxtAt(p, "Text_Subtitle", "Belajar Isyarat dengan AR", 32, new Color(1, 1, 1, 0.85f), _n600);
        Log("Splash");
    }

    // ==================== ONBOARDING ====================
    private static void Onboarding(Transform p, bool isFirst)
    {
        var bg = p.GetComponent<Image>();
        if (bg != null)
        {
            bg.sprite = S(isFirst ? "figma_grad_lightblue_v1" : "figma_grad_lightyellow_v1");
            bg.type = Image.Type.Simple;
            bg.color = Color.white;
        }
        var sheet = p.Find("Image_BottomSheet");
        if (sheet) StyleImage(sheet.GetComponent<Image>(), "figma_round_top24_v1", Color.white);

        TxtAt(p, "Text_Title", isFirst ? "Arahkan Kamera ke Kartu!" : "Kumpulkan Bintang!", 40, C_Navy, _fred, true);
        TxtAt(p, "Text_Subtitle", isFirst ? "Arahkan kamera ke kartu hewan agar muncul di AR" : "Jawab kuis dan raih bintang-bintang", 24, C_Sec, _n400);
        TxtAt(p, "Button_Lewati", "Lewati", 24, C_Sec, _n600);

        string btnName = isFirst ? "Button_Lanjut" : "Button_MulaiBelajar";
        Btn(p, btnName, "figma_pill_v1", isFirst ? "Lanjut" : "Mulai Belajar", C_Yellow, C_Navy);
        Log(isFirst ? "Onboarding1" : "Onboarding2");
    }

    // ==================== HOME ====================
    private static void Home(Transform p)
    {
        Head(p, "Header_TopBar", "figma_grad_blue_v1");
        TxtAt(p, "Header_TopBar/Text_Greeting", "Halo, Aisyah!", 32, Color.white, _fred, true);
        TxtAt(p, "Header_TopBar/Text_SubGreeting", "Ayo belajar isyarat hari ini!", 20, new Color(1, 1, 1, 0.85f), _n600);
        var badge = FindRT(p, "Header_TopBar/Badge_StarCount");
        if (badge) StyleImage(badge.GetComponent<Image>(), "figma_pill_v1", new Color32(255, 255, 255, 80));

        // JANGAN set text (biar perbaikan "  Pilih Kategori" milik user tetap ada)
        TxtAt(p, "Text_PilihKategori", null, 34, C_Navy, _fred, true);

        CatCard(p, "Card_Hewan", "Blue", false);
        CatCard(p, "Card_Buah", "Pink", true);
        CatCard(p, "Card_Alat", "Yellow", true);
        Nav(p);
        Log("Home");
    }

    private static void CatCard(Transform p, string name, string kind, bool locked)
    {
        var card = p ? p.Find(name) : null;
        if (card == null) { Log(name, "tidak ada"); return; }
        var img = card.GetComponent<Image>();
        if (img == null) return;

        // Hanya ubah warna/sprite background, JANGAN pindahkan posisi apapun
        string key = kind == "Blue" ? "figma_grad_hewan_v1" : kind == "Pink" ? "figma_grad_buah_v1" : "figma_grad_alat_v1";
        StyleImage(img, key, locked ? new Color(1, 1, 1, 0.62f) : Color.white);

        // Hanya ubah font & warna teks, posisi tetap dari generator
        var title = FindTxt(card, "Text_Title");
        if (title) { title.font = _fred; title.fontSize = 36; title.color = C_Navy; }

        // Pill badge: hanya ubah warna & font, posisi tetap dari generator
        var chipT = card.Find("Pill_LevelBadge");
        if (chipT)
        {
            var chipIm = chipT.GetComponent<Image>();
            if (chipIm)
            {
                if (locked)
                    chipIm.color = new Color32(180, 180, 180, 255);
                else
                    chipIm.color = kind == "Blue" ? C_Blue : C_Green;
            }
            var chipTxt = FindTxt(chipT, "Text");
            if (chipTxt) { chipTxt.font = _fred; chipTxt.color = Color.white; }
        }

        Log(name);
    }

    private static void Nav(Transform p)
    {
        var nav = p.Find("Bottom_Navbar");
        if (nav) StyleImage(nav.GetComponent<Image>(), "figma_round_top24_v1", Color.white);
        TxtAt(p, "Bottom_Navbar/Tab_Beranda/Text_Label", "Beranda", 14, C_Blue, _n600, true);
        TxtAt(p, "Bottom_Navbar/Tab_Profil/Text_Label", "Profil", 14, C_Gray, _n600, true);
    }

    // ==================== WORD LIST ====================
    private static void WordList(Transform p)
    {
        Head(p, "Header_TopBar", "figma_grad_blue_rb24_v1");
        TxtAt(p, "Header_TopBar/Text_Title", "Hewan", 22, Color.white, _fred, true);
        Btn(p, "Button_KameraAR", "figma_round16_v1", "Kamera AR", C_Blue, Color.white);
        Btn(p, "Button_MulaiKuis", "figma_round16_v1", "Mulai Kuis", C_Yellow, C_Navy);

        string[] cards = { "Card_Kucing", "Card_Anjing", "Card_Rusa", "Card_Harimau", "Card_Kuda", "Card_Ayam" };
        foreach (var n in cards) WordCard(p, n);
        Nav(p);
        Log("WordList");
    }

    private static void WordCard(Transform p, string name)
    {
        var card = p ? p.Find(name) : null;
        if (card == null) { Log(name, "tidak ada"); return; }
        var img = card.GetComponent<Image>();
        if (img) StyleImage(img, "figma_round16_v1", Color.white);
        Shadow(card, new Color(91, 169, 245, 30), new Vector2(0, -6));
        var title = FindTxt(card, "Text_Title");
        if (title) { title.font = _fred; title.fontSize = 20; title.color = C_Navy; }
    }

    // ==================== VIDEO DETAIL ====================
    private static void VideoDetail(Transform p)
    {
        Head(p, "Header_TopBar", "figma_grad_blue_rb24_v1");
        TxtAt(p, "Header_TopBar/Text_Title", "Kucing", 22, Color.white, _fred, true);

        var vid = FindRT(p, "VideoPlayer_Container");
        if (vid)
        {
            PosAbs(vid, 0, 340, 940, 320);
            var ri = vid.GetComponent<RawImage>();
            if (ri) ri.color = Color.black;
        }

        var info = p.Find("Card_WordInfo");
        if (info)
        {
            StyleImage(info.GetComponent<Image>(), "figma_round24_v1", Color.white);
            Shadow(info, new Color(91, 169, 245, 30), new Vector2(0, -8));
        }

        Btn(p, "Button_LihatModelAR", "figma_round16_v1", "Putar Ulang", C_Blue, Color.white);
        Nav(p);
        Log("VideoDetail");
    }

    // ==================== QUIZ ====================
    private static void Quiz(Transform p)
    {
        Head(p, "Header_Quiz", "figma_grad_blue_rb24_v1");
        var badge = FindRT(p, "Header_Quiz/Badge_Progress");
        if (badge) StyleImage(badge.GetComponent<Image>(), "figma_pill_v1", new Color32(255, 255, 255, 60));

        var vid = FindRT(p, "VideoPlayer_Container");
        if (vid) PosAbs(vid, 0, 320, 940, 340);

        WireOption(p, "Option_A", 0);
        WireOption(p, "Option_B", 1);
        WireOption(p, "Option_C", 2);

        Btn(p, "Button_Lanjut", "figma_round16_v1", "Lanjut", C_Yellow, C_Navy);
        Btn(p, "Button_CobaLagi", "figma_round16_v1", "Coba Lagi", C_Blue, Color.white);
        Log("Quiz");
    }

    private static void WireOption(Transform p, string name, int idx)
    {
        var opt = p ? p.Find(name) : null;
        if (opt == null) { Log(name, "tidak ada"); return; }
        var img = opt.GetComponent<Image>();
        if (img) StyleImage(img, "figma_round16_v1", Color.white);

        var b = NewImage(opt, "Image_Border", "figma_round16_stroke_v1", new Color32(217, 239, 255, 255));
        b.rectTransform.anchorMin = Vector2.zero;
        b.rectTransform.anchorMax = Vector2.one;
        b.rectTransform.offsetMin = Vector2.zero;
        b.rectTransform.offsetMax = Vector2.zero;

        var qc = p.GetComponent<QuizController>();
        if (qc == null) { Log(name, "QuizController null"); return; }
        if (idx == 0) qc.imgBorderOptionA = b;
        else if (idx == 1) qc.imgBorderOptionB = b;
        else qc.imgBorderOptionC = b;
        EditorUtility.SetDirty(qc);
    }

    // ==================== REWARD ====================
    private static void Reward(Transform p)
    {
        var card = p.Find("Modal_Container");
        if (card) StyleImage(card.GetComponent<Image>(), "figma_round24_v1", Color.white);
        TxtAt(p, "Modal_Container/Text_Headline", "Hebat Sekali!", 40, C_Navy, _fred, true);
        TxtAt(p, "Modal_Container/Text_Sub", "Kamu mendapatkan 1 bintang", 22, C_Sec, _n400);
        TxtAt(p, "Modal_Container/Badge_TotalStars/Text", "Total: 13 Bintang", 22, C_Navy, _fred, true);
        Btn(p, "Modal_Container/Button_Lanjut", "figma_pill_v1", "Lanjut", C_Yellow, C_Navy);
        Btn(p, "Modal_Container/Button_KembaliBeranda", "figma_pill_v1", "Kembali ke Beranda", C_Blue, Color.white);
        Log("Reward");
    }

    // ==================== PROFILE ====================
    private static void Profile(Transform p)
    {
        Head(p, "Header_Profile", "figma_grad_blue_rb24_v1");



        TxtAt(p, "Header_Profile/Text_Name", "Aisyah", 28, Color.white, _fred, true);
        // Posisi Text_Name dibiarkan sesuai generator agar tidak hilang ke atas layar

        DestroyChild(p, "Badge_TotalStars");
        var pillRT = NewRT(p, "Badge_TotalStars");
        PosAbs(pillRT, 0, 480, 280, 46); // Pindahkan ke atas agar tidak menimpa
        pillRT.gameObject.AddComponent<CanvasRenderer>();
        var pill = pillRT.gameObject.AddComponent<Image>();
        StyleImage(pill, "figma_pill_v1", C_Mist);
        var pillTxt = NewText(pillRT, "Text", "12 Bintang", 22, C_Navy, _fred, true);
        PosAbs(pillTxt.rectTransform, 0, 0, 280, 46);

        var stats = p.Find("Card_Stats");
        if (stats)
        {
            StyleImage(stats.GetComponent<Image>(), "figma_round24_v1", Color.white);
            var statsRT = stats as RectTransform;
            if (statsRT) PosAbs(statsRT, 0, 360, 920, 180); // Kembalikan ke posisi generator (360) agar tidak menimpa Progres Belajar
            foreach (Transform c in stats)
            {
                var cnt = c ? c.Find("Text_Count") : null;
                var cntTxt = cnt ? cnt.GetComponent<TMP_Text>() : null;
                if (cntTxt) { cntTxt.font = _fred; cntTxt.color = C_Navy; }
                var lbl = c ? c.Find("Text_Label") : null;
                var lblTxt = lbl ? lbl.GetComponent<TMP_Text>() : null;
                if (lblTxt) { lblTxt.font = _n600; lblTxt.color = C_Sec; }
            }
        }

        Nav(p);
        Log("Profile");
    }

    // ==================== AR OVERLAY (fallback) ====================
    private static void Overlay(Transform p)
    {
        var pill = p.Find("Pill_ARStatus");
        if (pill) StyleImage(pill.GetComponent<Image>(), "figma_pill_v1", new Color32(0, 0, 0, 150));
        Log("AROverlay");
    }
}
#endif