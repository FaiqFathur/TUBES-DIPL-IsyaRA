using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using IsyaRA.UI;

public class IsyaRACleanupDuplicates : EditorWindow
{
    [MenuItem("Tools/IsyaRA/Cleanup Duplicate Controllers")]
    public static void Cleanup()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        if (!scene.isLoaded || scene.name != "HomeScene")
        {
            EditorUtility.DisplayDialog("Error", "Buka HomeScene dulu!", "OK");
            return;
        }

        int totalRemoved = 0;

        // ---- 1. QuizController: 30 -> 1, wire ke Panel_Quiz children ----
        totalRemoved += DedupAndWire<QuizController>("QuizController", go =>
        {
            var qc = go.GetComponent<QuizController>();
            if (qc == null) return;

            Transform t = go.transform;
            qc.txtProgress = t.Find("Header_Quiz/Badge_Progress/Text")?.GetComponent<TMPro.TextMeshProUGUI>();
            qc.txtQuestion = t.Find("Text_Question")?.GetComponent<TMPro.TextMeshProUGUI>();

            qc.videoPlayer   = t.GetComponentInChildren<UnityEngine.Video.VideoPlayer>(true);
            qc.videoRawImage = t.GetComponentInChildren<UnityEngine.UI.RawImage>(true);

            qc.btnOptionA = t.Find("Option_A")?.GetComponent<UnityEngine.UI.Button>();
            qc.btnOptionB = t.Find("Option_B")?.GetComponent<UnityEngine.UI.Button>();
            qc.btnOptionC = t.Find("Option_C")?.GetComponent<UnityEngine.UI.Button>();

            qc.imgOptionA = t.Find("Option_A")?.GetComponent<UnityEngine.UI.Image>();
            qc.imgOptionB = t.Find("Option_B")?.GetComponent<UnityEngine.UI.Image>();
            qc.imgOptionC = t.Find("Option_C")?.GetComponent<UnityEngine.UI.Image>();

            qc.imgIconA = t.Find("Option_A/Image_Icon")?.GetComponent<UnityEngine.UI.Image>();
            qc.imgIconB = t.Find("Option_B/Image_Icon")?.GetComponent<UnityEngine.UI.Image>();
            qc.imgIconC = t.Find("Option_C/Image_Icon")?.GetComponent<UnityEngine.UI.Image>();

            qc.txtTitleA = t.Find("Option_A/Text_Title")?.GetComponent<TMPro.TextMeshProUGUI>();
            qc.txtTitleB = t.Find("Option_B/Text_Title")?.GetComponent<TMPro.TextMeshProUGUI>();
            qc.txtTitleC = t.Find("Option_C/Text_Title")?.GetComponent<TMPro.TextMeshProUGUI>();

            qc.btnLanjut   = t.Find("Button_Lanjut")?.GetComponent<UnityEngine.UI.Button>();
            qc.btnCobaLagi = t.Find("Button_CobaLagi")?.GetComponent<UnityEngine.UI.Button>();

            // Isi 5 soal Hewan dari Resources
            qc.questions = BuildHewanQuestions();
            EditorUtility.SetDirty(qc);
        });

        // ---- 2. VideoDetailController: 17 -> 1, wire ke Panel_VideoDetail ----
        totalRemoved += DedupAndWire<VideoDetailController>("VideoDetailController", go =>
        {
            var vdc = go.GetComponent<VideoDetailController>();
            if (vdc == null) return;

            Transform t = go.transform;
            vdc.txtHeaderTitle = t.Find("Header_TopBar/Text_Title")?.GetComponent<TMPro.TextMeshProUGUI>();
            vdc.btnBack        = t.Find("Header_TopBar/Button_Back")?.GetComponent<UnityEngine.UI.Button>();
            vdc.videoPlayer    = t.GetComponentInChildren<UnityEngine.Video.VideoPlayer>(true);
            vdc.videoRawImage  = t.GetComponentInChildren<UnityEngine.UI.RawImage>(true);
            vdc.txtWordTitle   = t.Find("Card_WordInfo/Text_WordTitle")?.GetComponent<TMPro.TextMeshProUGUI>();
            vdc.txtDescription = t.Find("Card_WordInfo/Text_Description")?.GetComponent<TMPro.TextMeshProUGUI>();
            vdc.imgWordIcon    = t.Find("Card_WordInfo/Image_Icon")?.GetComponent<UnityEngine.UI.Image>();
            vdc.btnViewAR      = t.Find("Button_LihatModelAR")?.GetComponent<UnityEngine.UI.Button>();
            EditorUtility.SetDirty(vdc);
        });

        // ---- 3. AROverlayController: 17 -> 1, wire ke Panel_AROverlay ----
        totalRemoved += DedupAndWire<AROverlayController>("AROverlayController", go =>
        {
            var ac = go.GetComponent<AROverlayController>();
            if (ac == null) return;

            Transform t = go.transform;
            ac.btnClose  = t.Find("Button_Close")?.GetComponent<UnityEngine.UI.Button>();
            ac.txtStatus = t.Find("Pill_ARStatus/Text_Status")?.GetComponent<TMPro.TextMeshProUGUI>();
            EditorUtility.SetDirty(ac);
        });

        // ---- 4. Hapus QuizManager lama (objek bernama "QuizManager") ----
        var oldQM = GameObject.Find("QuizManager");
        if (oldQM != null)
        {
            Undo.DestroyObjectImmediate(oldQM);
            totalRemoved++;
            Debug.Log("[Cleanup] Removed legacy QuizManager object");
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Cleanup] Done. Removed {totalRemoved} duplicate components/objects.");
        EditorUtility.DisplayDialog("Selesai", $"Dihapus {totalRemoved} duplikan + wiring otomatis.\nScene sudah di-save.", "OK");
    }

    static int DedupAndWire<T>(string typeName, System.Action<GameObject> wireAction) where T : Component
    {
        var all = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (all.Length == 0) return 0;

        var byGO = all.GroupBy(c => c.gameObject).ToList();
        int removed = 0;

        foreach (var grp in byGO)
        {
            var list = grp.ToList();
            for (int i = 1; i < list.Count; i++)
            {
                Undo.DestroyObjectImmediate(list[i]);
                removed++;
            }
            // Wiring SELALU dijalankan (termasuk saat re-run / sudah tidak ada
            // duplikat) biar referensi & daftar soal selalu ke-update.
            wireAction(grp.Key);
        }
        Debug.Log($"[Cleanup] {typeName}: {all.Length} -> {byGO.Count} (removed {removed})");
        return removed;
    }

    static List<QuizQuestionData> BuildHewanQuestions()
    {
        // Ikon quiz pakai sprite ASLI dari Assets/UI/Sprites
        // (kucing.png, anjing.png, ayam.png, rusa.png, harimau.png, kuda.png).
        // BUKAN QuizIcons/*.jpg — itu ternyata salinan gambar target AR.
        // Load via AssetDatabase (editor-only), referensi sprite ke-serialize
        // ke scene, jadi di runtime jalan tanpa Resources.Load.
        Sprite LoadQuizIcon(string name)
        {
            string assetPath = $"Assets/UI/Sprites/{name.ToLower()}.png";
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (s == null)
                Debug.LogWarning($"[Cleanup] Ikon quiz tidak ketemu: {assetPath}");
            return s;
        }

        return new List<QuizQuestionData>
        {
            new QuizQuestionData {
                videoName = "bisindo_kucing",
                questionText = "Isyarat ini artinya...",
                optionAName = "Kucing", optionASprite = LoadQuizIcon("Kucing"),
                optionBName = "Anjing", optionBSprite = LoadQuizIcon("Anjing"),
                optionCName = "Harimau", optionCSprite = LoadQuizIcon("Harimau"),
                correctOptionIndex = 0
            },
            new QuizQuestionData {
                videoName = "bisindo_anjing",
                questionText = "Isyarat ini artinya...",
                optionAName = "Kucing", optionASprite = LoadQuizIcon("Kucing"),
                optionBName = "Anjing", optionBSprite = LoadQuizIcon("Anjing"),
                optionCName = "Rusa", optionCSprite = LoadQuizIcon("Rusa"),
                correctOptionIndex = 1
            },
            new QuizQuestionData {
                videoName = "bisindo_rusa",
                questionText = "Isyarat ini artinya...",
                optionAName = "Rusa", optionASprite = LoadQuizIcon("Rusa"),
                optionBName = "Harimau", optionBSprite = LoadQuizIcon("Harimau"),
                optionCName = "Kuda", optionCSprite = LoadQuizIcon("Kuda"),
                correctOptionIndex = 0
            },
            new QuizQuestionData {
                videoName = "bisindo_harimau",
                questionText = "Isyarat ini artinya...",
                optionAName = "Harimau", optionASprite = LoadQuizIcon("Harimau"),
                optionBName = "Kuda", optionBSprite = LoadQuizIcon("Kuda"),
                optionCName = "Ayam", optionCSprite = LoadQuizIcon("Ayam"),
                correctOptionIndex = 0
            },
            new QuizQuestionData {
                videoName = "bisindo_kuda",
                questionText = "Isyarat ini artinya...",
                optionAName = "Ayam", optionASprite = LoadQuizIcon("Ayam"),
                optionBName = "Kuda", optionBSprite = LoadQuizIcon("Kuda"),
                optionCName = "Kucing", optionCSprite = LoadQuizIcon("Kucing"),
                correctOptionIndex = 1
            },
        };
    }
}