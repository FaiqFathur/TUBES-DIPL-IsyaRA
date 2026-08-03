using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Post-build patcher: setelah IsyaUIBuilder bikin semua panel,
/// patcher ini ganti placeholder image dengan sprite yang sudah di-drag
/// ke IsyaUIBuilder di Inspector.
///
/// Cara pakai:
/// 1. Attach script ini ke GameObject yang SAMA dengan IsyaUIBuilder
/// 2. Pastikan sprite sudah diisi di IsyaUIBuilder Inspector
/// 3. Play
/// </summary>
public class PostBuildPatcher : MonoBehaviour
{
    [Header("Auto-read dari IsyaUIBuilder yang sama")]
    public IsyaUIBuilder builder;

    void Start()
    {
        if (builder == null)
            builder = GetComponent<IsyaUIBuilder>();

        if (builder == null)
        {
            Debug.LogWarning("PostBuildPatcher: IsyaUIBuilder tidak ditemukan.");
            return;
        }

        StartCoroutine(DoPatch());
    }

    IEnumerator DoPatch()
    {
        yield return null; // tunggu 1 frame biar UI builder selesai generate

        var safeArea = GameObject.Find("__SafeArea");
        if (safeArea == null) yield break;

        PatchHomeCards(safeArea);       // Home: Hewan -> iconKucing, Buah -> iconApel
        PatchCategoryCards(safeArea);   // Kategori: grid hewan
        PatchProgressCards(safeArea);   // Profile: progres Buah/Hewan
        PatchQuizAnswers(safeArea);     // Quiz: 3 jawaban
        PatchVideoCard(safeArea);       // Video player: hewan
    }

    // ─── HOME: Card Hewan + Buah ────────────────────────────
    void PatchHomeCards(GameObject root)
    {
        var panel = GetPanel(root, "Home");
        if (panel == null) return;

        var cardList = panel.transform.Find("CategoryList");
        if (cardList == null) return;

        foreach (Transform child in cardList)
        {
            var titleTmp = child.Find("Title")?.GetComponent<TextMeshProUGUI>();
            if (titleTmp == null) continue;

            string name = titleTmp.text;
            Sprite sprite = null;

            if (name == "Hewan") sprite = builder.iconKucing;
            else if (name == "Buah") sprite = builder.iconApel;

            if (sprite == null) continue;

            var iconImg = child.Find("Icon")?.GetComponent<Image>();
            if (iconImg == null) continue;

            iconImg.sprite = sprite;
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
        }
    }

    // ─── CATEGORY ANIMAL GRID ───────────────────────────────
    void PatchCategoryCards(GameObject root)
    {
        var panel = GetPanel(root, "Category");
        if (panel == null) return;

        var grid = panel.transform.Find("AnimalGrid");
        if (grid == null) return;

        foreach (Transform child in grid)
        {
            var nameTmp = child.Find("Label")?.GetComponent<TextMeshProUGUI>();
            if (nameTmp == null) continue;

            Sprite sprite = GetAnimalSprite(nameTmp.text);
            if (sprite == null) continue;

            var iconImg = child.Find("IconPlaceholder")?.GetComponent<Image>();
            if (iconImg == null) continue;

            iconImg.sprite = sprite;
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
        }
    }

    // ─── PROFILE PROGRESS ───────────────────────────────────
    void PatchProgressCards(GameObject root)
    {
        var panel = GetPanel(root, "Profile");
        if (panel == null) return;

        var list = panel.transform.Find("ProgressList");
        if (list == null) return;

        foreach (Transform child in list)
        {
            var titleTmp = child.Find("Title")?.GetComponent<TextMeshProUGUI>();
            if (titleTmp == null) continue;

            string name = titleTmp.text;
            Sprite sprite = null;

            if (name == "Buah") sprite = builder.iconApel;
            else sprite = GetAnimalSprite(name);

            if (sprite == null) continue;

            var iconImg = child.Find("Icon")?.GetComponent<Image>();
            if (iconImg == null) continue;

            iconImg.sprite = sprite;
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
        }
    }

    // ─── QUIZ ANSWERS ───────────────────────────────────────
    void PatchQuizAnswers(GameObject root)
    {
        var panel = GetPanel(root, "Quiz");
        if (panel == null) return;

        var answers = panel.transform.Find("Answers");
        if (answers == null) return;

        foreach (Transform child in answers)
        {
            var labelTmp = child.Find("Label")?.GetComponent<TextMeshProUGUI>();
            if (labelTmp == null) continue;

            Sprite sprite = GetAnimalSprite(labelTmp.text);
            if (sprite == null) continue;

            var iconImg = child.Find("Icon")?.GetComponent<Image>();
            if (iconImg == null) continue;

            iconImg.sprite = sprite;
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
        }
    }

    // ─── VIDEO PLAYER ───────────────────────────────────────
    void PatchVideoCard(GameObject root)
    {
        var panel = GetPanel(root, "Video");
        if (panel == null) return;

        var contentCard = panel.transform.Find("ContentCard");
        if (contentCard == null) return;

        var labelTmp = contentCard.Find("Label")?.GetComponent<TextMeshProUGUI>();
        if (labelTmp == null) return;

        Sprite sprite = GetAnimalSprite(labelTmp.text);
        if (sprite == null) return;

        var animalIcon = contentCard.Find("AnimalIcon")?.GetComponent<Image>();
        if (animalIcon == null) return;

        animalIcon.sprite = sprite;
        animalIcon.preserveAspect = true;
        animalIcon.color = Color.white;
    }

    // ─── HELPERS ────────────────────────────────────────────
    Sprite GetAnimalSprite(string name)
    {
        if (string.IsNullOrEmpty(name) || builder == null) return null;

        switch (name.ToLower())
        {
            case "kucing": return builder.iconKucing;
            case "anjing": return builder.iconAnjing;
            case "ayam":   return builder.iconAyam;
            case "rusa":   return builder.iconRusa;
            case "harimau":return builder.iconHarimau;
            case "kuda":   return builder.iconKuda;
            default:       return null;
        }
    }

    GameObject GetPanel(GameObject root, string name)
    {
        var panel = root.transform.Find("Panel_" + name);
        if (panel != null) return panel.gameObject;

        foreach (Transform child in root.transform)
        {
            if (child.name.Contains(name))
                return child.gameObject;
        }
        return null;
    }
}
