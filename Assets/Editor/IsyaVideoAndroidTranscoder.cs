#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Auto-force Android transcoding (H.264) untuk semua video di Assets/Resources/Videos/.
/// Jalan OTOMATIS pas Unity import/reimport — gak perlu klik tools apa-apa.
/// Kenapa: banyak device Android gak bisa muter video non-transcoded via VideoPlayer.
/// API dicocokkan ke Unity 6000.5.3f1: GetTargetSettings("Android") pakai string platform,
/// resizeMode=VideoResizeMode.OriginalSize (bukan width/height),
/// enum spatialQuality/bitrateMode yang bener.
/// </summary>
public class IsyaVideoAndroidPostProcessor : AssetPostprocessor
{
    static readonly List<string> pending = new List<string>();

    static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        bool any = false;

        foreach (string path in importedAssets)
        {
            if (ShouldTranscodeForAndroid(path) && !pending.Contains(path))
            {
                pending.Add(path);
                any = true;
            }
        }
        foreach (string path in movedAssets)
        {
            if (ShouldTranscodeForAndroid(path) && !pending.Contains(path))
            {
                pending.Add(path);
                any = true;
            }
        }

        if (any)
        {
            // Proses SETELAH import pass selesai (biar gak re-entrancy/import loop)
            EditorApplication.delayCall -= ProcessPending;
            EditorApplication.delayCall += ProcessPending;
        }
    }

    static bool ShouldTranscodeForAndroid(string assetPath)
    {
        if (string.IsNullOrEmpty(assetPath)) return false;
        if (!assetPath.StartsWith("Assets/Resources/Videos/")) return false;
        if (assetPath.EndsWith(".meta")) return false;
        if (!assetPath.EndsWith(".mp4", System.StringComparison.OrdinalIgnoreCase) &&
            !assetPath.EndsWith(".mov", System.StringComparison.OrdinalIgnoreCase) &&
            !assetPath.EndsWith(".m4v", System.StringComparison.OrdinalIgnoreCase))
            return false;
        return true;
    }

    static void ProcessPending()
    {
        EditorApplication.delayCall -= ProcessPending;
        if (pending.Count == 0) return;

        var paths = new List<string>(pending);
        pending.Clear();

        foreach (string assetPath in paths)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as VideoClipImporter;
            if (importer == null) continue;

            try
            {
                // API Unity 6: platform string ("Android"), bukan BuildTarget
                var settings = importer.GetTargetSettings("Android");
                bool needsFix = settings == null || !settings.enableTranscoding || settings.codec != VideoCodec.H264;
                if (!needsFix) continue; // udah H.264 — skip biar gak import loop

                if (settings == null) settings = new VideoImporterTargetSettings();

                UnityEngine.Debug.Log($"[IsyaRA] Force Android transcode (H.264): {assetPath}");

                settings.enableTranscoding = true;
                settings.codec = VideoCodec.H264;
                settings.resizeMode = VideoResizeMode.OriginalSize; // pertahankan resolusi asli
                settings.spatialQuality = VideoSpatialQuality.HighSpatialQuality;
                settings.bitrateMode = VideoBitrateMode.High;

                importer.SetTargetSettings("Android", settings);
                importer.SaveAndReimport();
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"[IsyaRA] Gagal set transcode {assetPath}: {ex.Message}");
            }
        }
    }
}
#endif
