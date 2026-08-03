using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Generate TMP Font Asset (SDF) dari font TTF Fredoka One & Nunito.
/// Dipanggil manual via menu Tools/IsyaRA/Generate TMP Font Assets,
/// atau otomatis lewat Unity batch mode:
///   Unity.exe -batchmode -quit -projectPath <proyek> \
///     -executeMethod IsyaRAFontAssetGenerator.GenerateAll
/// </summary>
public static class IsyaRAFontAssetGenerator
{
    private const string OutDir = "Assets/UI/Fonts";

    [MenuItem("Tools/IsyaRA/Generate TMP Font Assets")]
    public static void GenerateAll()
    {
        if (!AssetDatabase.IsValidFolder(OutDir))
        {
            AssetDatabase.CreateFolder("Assets/UI", "Fonts");
        }

        Generate("Assets/SourceFiles/Fonts/FredokaOne-Regular.ttf", "FredokaOne SDF");
        Generate("Assets/SourceFiles/Fonts/Nunito-400.ttf", "Nunito-400 SDF");
        Generate("Assets/SourceFiles/Fonts/Nunito-600.ttf", "Nunito-600 SDF");
        Generate("Assets/SourceFiles/Fonts/Nunito-700.ttf", "Nunito-700 SDF");
        Generate("Assets/SourceFiles/Fonts/Nunito-800.ttf", "Nunito-800 SDF");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("IsyaRA: semua TMP font asset selesai -> " + OutDir);
    }

    private static void Generate(string fontPath, string assetName)
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null)
        {
            Debug.LogError("Font tidak ditemukan: " + fontPath);
            return;
        }

        // Dynamic population: semua glyph (termasuk karakter Indonesia) ikut di atlas.
        TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(
            font,
            samplingPointSize: 90,
            atlasPadding: 8,
            renderMode: GlyphRenderMode.SDFAA,
            atlasWidth: 1024,
            atlasHeight: 1024,
            atlasPopulationMode: AtlasPopulationMode.Dynamic,
            enableMultiAtlasSupport: true
        );

        string path = OutDir + "/" + assetName + ".asset";
        AssetDatabase.CreateAsset(fa, path);
        Debug.Log("Created: " + path);
    }
}
