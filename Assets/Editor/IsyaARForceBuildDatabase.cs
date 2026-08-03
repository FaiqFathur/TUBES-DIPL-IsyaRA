#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.XR.ARSubsystems;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Generate ARCore image database (blob) di Editor pake arcoreimg.exe yang SAMA
/// dengan build processor, lalu tulis ke asset via SetDataForKey (public API).
/// SELF-HEALING: kalau ada gambar yang gagal keypoint (mis. Gunting/Pulpen/Pensil),
/// tool otomatis hapus gambar itu dari library lalu build ulang. Sekali klik beres.
/// Menu: Tools > IsyaRA > Force Build ARCore Database NOW
/// </summary>
public static class IsyaARForceBuildDatabase
{
    const string k_LibPath = "Assets/IsyaRaImageLibrary.asset";
    const string k_DataStoreKey = "com.unity.xr.arcore";

    [MenuItem("Tools/IsyaRA/Force Build ARCore Database NOW")]
    public static void BuildAndSave()
    {
        var removedNames = new List<string>();

        // Maksimal 2 percobaan: percobaan 1 build semua, percobaan 2 build sisa
        // setelah gambar yang gagal keypoint otomatis dibuang.
        for (int attempt = 1; attempt <= 2; attempt++)
        {
            var lib = AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(k_LibPath);
            if (lib == null)
            {
                EditorUtility.DisplayDialog("IsyaRA", "Library tidak ditemukan:\n" + k_LibPath, "OK");
                return;
            }

            var imagesProp = new SerializedObject(lib).FindProperty("m_Images");
            if (imagesProp == null || imagesProp.arraySize == 0)
            {
                EditorUtility.DisplayDialog("IsyaRA", "Library kosong (m_Images = 0)", "OK");
                return;
            }

            UnityEngine.Debug.Log($"[IsyaRA] Attempt {attempt}: building ARCore database for {imagesProp.arraySize} images...");

            // 1. Siapkan file input list (guid|path|width) per image
            string tempDir = Path.Combine(Path.GetTempPath(), "IsyaRA_arcoreimg_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            string inputListPath = Path.Combine(tempDir, "input.txt");
            string outputDbPath = Path.Combine(tempDir, "database.imgdb");

            var entries = new List<string>();
            var missingTextures = new List<string>();

            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

            foreach (var refImg in lib)
            {
                string texPath = AssetDatabase.GUIDToAssetPath(refImg.textureGuid.ToString("N"));
                if (string.IsNullOrEmpty(texPath) || !File.Exists(texPath))
                {
                    missingTextures.Add($"{refImg.name} ({texPath})");
                    continue;
                }
                // arcoreimg butuh ABSOLUTE path karena WorkingDirectory = tempDir
                string absTexPath = Path.GetFullPath(Path.Combine(projectRoot, texPath));
                // arcoreimg supports .jpg/.jpeg/.png - ARTargets are .jpg
                string line = refImg.specifySize
                    ? $"{refImg.guid:N}|{absTexPath}|{refImg.width.ToString("G", System.Globalization.CultureInfo.InvariantCulture)}"
                    : $"{refImg.guid:N}|{absTexPath}";
                entries.Add(line);
            }

            if (missingTextures.Count > 0)
            {
                Cleanup(tempDir);
                EditorUtility.DisplayDialog("IsyaRA", "Texture hilang:\n" + string.Join("\n", missingTextures), "OK");
                return;
            }

            File.WriteAllText(inputListPath, string.Join("\n", entries));
            UnityEngine.Debug.Log($"[IsyaRA] Input list:\n{File.ReadAllText(inputListPath)}");

            // 2. Find arcoreimg.exe (Unity resolves Packages/... to package cache)
            string arcoreimgPath = Path.GetFullPath("Packages/com.unity.xr.arcore/Tools~/Windows/arcoreimg.exe");
            if (!File.Exists(arcoreimgPath))
            {
                // Fallback: direct package cache path
                string cachePath = Path.Combine(Application.dataPath, "..", "Library", "PackageCache");
                var dirs = Directory.GetDirectories(cachePath, "com.unity.xr.arcore@*");
                if (dirs.Length > 0)
                {
                    arcoreimgPath = Path.Combine(dirs[0], "Tools~", "Windows", "arcoreimg.exe");
                }
            }

            if (!File.Exists(arcoreimgPath))
            {
                Cleanup(tempDir);
                EditorUtility.DisplayDialog("IsyaRA", $"arcoreimg.exe TIDAK DITEMUKAN di:\n{arcoreimgPath}\n\nBuka Package Manager > ARCore > Verify installation.", "OK");
                return;
            }

            // 3. Run arcoreimg build-db
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = arcoreimgPath,
                Arguments = $"build-db --input_image_list_path=\"{inputListPath}\" --output_db_path=\"{outputDbPath}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WorkingDirectory = tempDir
            };

            string stderr = "";
            string stdout = "";
            int exitCode = -1;
            try
            {
                using var proc = System.Diagnostics.Process.Start(psi);
                stdout = proc.StandardOutput.ReadToEnd();
                stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                exitCode = proc.ExitCode;
            }
            catch (Exception ex)
            {
                Cleanup(tempDir);
                EditorUtility.DisplayDialog("IsyaRA", $"Error: {ex.Message}", "OK");
                return;
            }

            if (exitCode != 0)
            {
                var failed = ExtractFailedImages(stderr + "\n" + stdout);
                if (failed.Count > 0 && attempt < 2)
                {
                    // Buang gambar yang gagal keypoint dari library, lalu retry
                    removedNames.AddRange(failed);
                    UnityEngine.Debug.Log($"[IsyaRA] {failed.Count} gambar gagal keypoint, otomatis dihapus dari library: {string.Join(", ", failed)}");
                    RemoveImagesFromLibrary(lib, failed);
                    Cleanup(tempDir);
                    continue; // retry dengan sisa gambar
                }

                Cleanup(tempDir);
                string msg = $"arcoreimg GAGAL (exit {exitCode}):\n{stderr}\n\n{stdout}";
                if (failed.Count > 0)
                    msg += "\n\nGambar yang gagal (keypoint kurang):\n" + string.Join("\n", failed);
                EditorUtility.DisplayDialog("IsyaRA", msg, "OK");
                return;
            }

            if (!File.Exists(outputDbPath))
            {
                Cleanup(tempDir);
                EditorUtility.DisplayDialog("IsyaRA", "arcoreimg jalan tapi file output tdk terbentuk.", "OK");
                return;
            }

            byte[] dbBytes = File.ReadAllBytes(outputDbPath);
            if (dbBytes.Length == 0)
            {
                Cleanup(tempDir);
                EditorUtility.DisplayDialog("IsyaRA", "Database kosong (0 bytes).", "OK");
                return;
            }

            // 4. Write to library via PUBLIC editor API
            lib.SetDataForKey(k_DataStoreKey, dbBytes);
            EditorUtility.SetDirty(lib);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Cleanup(tempDir);

            // 5. Verify
            var lib2 = AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(k_LibPath);
            bool hasBlob = false;
            int blobSize = 0;
            if (lib2 != null)
            {
                if (lib2.dataStore.TryGetValue(k_DataStoreKey, out var bytes))
                {
                    hasBlob = bytes != null && bytes.Length > 0;
                    blobSize = bytes?.Length ?? 0;
                }
            }

            string removedNote = removedNames.Count > 0
                ? "\n\nGambar yang DIBUANG (gagal keypoint):\n" + string.Join("\n", removedNames)
                : "";

            if (hasBlob)
            {
                EditorUtility.DisplayDialog(
                    "IsyaRA - SUKSES",
                    $"ARCore database DIBUAT & DISIMPAN ke asset!\n" +
                    $"Blob size: {blobSize:N0} bytes ({blobSize / 1024f:F1} KB)" +
                    $"\nJumlah gambar di database: {imagesProp.arraySize}" +
                    removedNote +
                    "\n\nSekarang: Build APK ulang -> install ke HP -> test scan.\n" +
                    "Overlay kuning harus muncul: 'Library: N imgs | Detected: 1' + 'MUNCUL: <nama>'",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("IsyaRA", "Write gagal - datastore tetap kosong.", "OK");
            }
            return;
        }
    }

    /// <summary>
    /// Parse stderr arcoreimg: "C:\...\Gunting.jpg: Failed to get enough keypoints from target image."
    /// -> nama gambar yang gagal (tanpa ekstensi).
    /// </summary>
    static List<string> ExtractFailedImages(string output)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(output)) return result;
        foreach (var line in output.Split('\n'))
        {
            string trimmed = line.Trim();
            int idx = trimmed.IndexOf(": Failed to get enough keypoints", StringComparison.Ordinal);
            if (idx <= 0) continue;
            string path = trimmed.Substring(0, idx);
            string name = Path.GetFileNameWithoutExtension(path);
            if (!string.IsNullOrEmpty(name) && !result.Contains(name))
                result.Add(name);
        }
        return result;
    }

    /// <summary>
    /// Hapus gambar dari m_Images library (by m_Name), save, refresh.
    /// </summary>
    static void RemoveImagesFromLibrary(XRReferenceImageLibrary lib, List<string> namesToRemove)
    {
        var so = new SerializedObject(lib);
        var imagesProp = so.FindProperty("m_Images");
        if (imagesProp == null) return;

        // Iterate backward biar index aman saat dihapus
        for (int i = imagesProp.arraySize - 1; i >= 0; i--)
        {
            var elem = imagesProp.GetArrayElementAtIndex(i);
            var nameProp = elem.FindPropertyRelative("m_Name");
            if (nameProp != null && namesToRemove.Contains(nameProp.stringValue))
            {
                string removedName = nameProp.stringValue; // capture SEBELUM delete (property invalid setelah delete)
                imagesProp.DeleteArrayElementAtIndex(i);
                UnityEngine.Debug.Log($"[IsyaRA] Dihapus dari library: {removedName}");
            }
        }
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static void Cleanup(string dir)
    {
        try { if (Directory.Exists(dir)) Directory.Delete(dir, true); } catch { }
    }
}
#endif
