#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;
using IsyaRA.UI;

namespace IsyaRA.EditorTools
{
    public class IsyaRACanvasGenerator : MonoBehaviour
    {
        [MenuItem("IsyaRA/Generate Full UI Canvas", false, 10)]
        public static void GenerateCanvas()
        {
            // 0. Optimize Texture Import Settings untuk seluruh aset di Assets/UI/Sprites
            OptimizeAllUISprites();

            // 1. Buat atau cari Canvas utama
            GameObject canvasGO = GameObject.Find("IsyaRA_Canvas");
            if (canvasGO == null)
            {
                canvasGO = new GameObject("IsyaRA_Canvas");
                Undo.RegisterCreatedObjectUndo(canvasGO, "Create IsyaRA Canvas");
            }

            Canvas canvas = canvasGO.GetComponent<Canvas>();
            if (canvas == null) canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (canvasGO.GetComponent<GraphicRaycaster>() == null)
            {
                canvasGO.AddComponent<GraphicRaycaster>();
            }

            // Ensure EventSystem exists
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
            }

            // Bersihkan objek liar di bawah canvasGO
            for (int i = canvasGO.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = canvasGO.transform.GetChild(i);
                if (!child.name.StartsWith("Panel_") && !child.name.StartsWith("Popup_"))
                {
                    Undo.DestroyObjectImmediate(child.gameObject);
                }
            }

            // 2. Pasang UIManager & ProgressManager
            UIManager uiManager = canvasGO.GetComponent<UIManager>();
            if (uiManager == null) uiManager = canvasGO.AddComponent<UIManager>();

            ProgressManager progManager = canvasGO.GetComponent<ProgressManager>();
            if (progManager == null) progManager = canvasGO.AddComponent<ProgressManager>();

            // 3. Load Sprites dari Assets/UI/Sprites
            Sprite logoSprite = LoadSprite("Logo - IsyaRA 1.png");
            Sprite kucingSprite = LoadSprite("kucing.png");
            Sprite ayamSprite = LoadSprite("ayam.png");
            Sprite anjingSprite = LoadSprite("anjing.png");
            Sprite harimauSprite = LoadSprite("harimau.png");
            Sprite kudaSprite = LoadSprite("kuda.png");
            Sprite rusaSprite = LoadSprite("rusa.png");
            Sprite trophySprite = LoadSprite("trophy 1.png");
            Sprite starSprite = LoadSprite("star 4.png");
            Sprite starsSprite = LoadSprite("stars 1.png");
            Sprite confettiSprite = LoadSprite("confetti 1.png");
            Sprite fireworkSprite = LoadSprite("firework 1.png");
            Sprite iconBeranda = LoadSprite("IconBeranda.png");
            Sprite iconProfil = LoadSprite("IconProfil.png");
            Sprite apelSprite = LoadSprite("jeruk.png");
            Sprite jamSprite = LoadSprite("jam.png");
            Sprite kunciSprite = LoadSprite("kunci.png");

            // 4. Generate Panel-Panel UI
            uiManager.panelSplash = BuildSplashPanel(canvasGO.transform, logoSprite, uiManager);
            uiManager.panelOnboarding1 = BuildOnboarding1Panel(canvasGO.transform, kucingSprite, uiManager);
            uiManager.panelOnboarding2 = BuildOnboarding2Panel(canvasGO.transform, trophySprite, starsSprite, confettiSprite, fireworkSprite, uiManager);
            uiManager.panelHome = BuildHomePanel(canvasGO.transform, ayamSprite, apelSprite, jamSprite, kunciSprite, starSprite, iconBeranda, iconProfil, uiManager, progManager);
            uiManager.panelProfile = BuildProfilePanel(canvasGO.transform, apelSprite, ayamSprite, jamSprite, kunciSprite, starSprite, trophySprite, iconBeranda, iconProfil, uiManager, progManager);
            uiManager.panelWordList = BuildWordListPanel(canvasGO.transform, kucingSprite, anjingSprite, rusaSprite, harimauSprite, kudaSprite, ayamSprite, starSprite, iconBeranda, iconProfil, uiManager);
            uiManager.panelQuiz = BuildQuizPanel(canvasGO.transform, ayamSprite, kucingSprite, anjingSprite, harimauSprite, kudaSprite, rusaSprite, uiManager);
            uiManager.panelAROverlay = BuildAROverlayPanel(canvasGO.transform, uiManager);
            uiManager.panelVideoDetail = BuildVideoDetailPanel(canvasGO.transform, kucingSprite, iconBeranda, iconProfil, uiManager);
            uiManager.popupReward = BuildRewardPopup(canvasGO.transform, starSprite, confettiSprite, uiManager);

            // Refresh Progress Manager UI
            progManager.RefreshUI();

            // Hide all panels, show Splash by default
            uiManager.HideAllPanels();
            uiManager.ShowSplash();

            // Automatic Scene Save to ensure build includes generated elements
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();

            // Update AR Scene Back Button dynamically
            string arScenePath = "Assets/Scenes/ARScene.unity";
            if (System.IO.File.Exists(arScenePath))
            {
                var arScene = EditorSceneManager.OpenScene(arScenePath, OpenSceneMode.Additive);
                var roots = arScene.GetRootGameObjects();
                foreach(var root in roots)
                {
                    var arCtrls = root.GetComponentsInChildren<IsyaRA.UI.AROverlayController>(true);
                    foreach(var arCtrl in arCtrls)
                    {
                        if (arCtrl.btnClose != null)
                        {
                            Image img = arCtrl.btnClose.GetComponent<Image>();
                            if (img != null)
                            {
                                img.sprite = LoadSprite("back.png");
                                img.color = Color.white;
                                img.preserveAspect = true;
                                UnityEditor.EditorUtility.SetDirty(arCtrl.btnClose.gameObject);
                            }
                        }
                    }
                }
                EditorSceneManager.SaveScene(arScene);
                EditorSceneManager.CloseScene(arScene, true);
            }

            Selection.activeGameObject = canvasGO;
            Debug.Log("🎉 BERHASIL & OTOMATIS TERSIMPAN (SAVED TO DISK)! Siap di-build APK!");
        }

        private static void OptimizeAllUISprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/UI/Sprites" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    bool changed = false;
                    if (importer.textureType != TextureImporterType.Sprite)
                    {
                        importer.textureType = TextureImporterType.Sprite;
                        changed = true;
                    }
                    if (importer.filterMode != FilterMode.Bilinear)
                    {
                        importer.filterMode = FilterMode.Bilinear;
                        changed = true;
                    }
                    if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                    {
                        importer.textureCompression = TextureImporterCompression.Uncompressed;
                        changed = true;
                    }
                    if (changed)
                    {
                        importer.SaveAndReimport();
                    }
                }
            }
        }

        private static Sprite LoadSprite(string fileName)
        {
            string path = "Assets/UI/Sprites/" + fileName;
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static GameObject CreateEmptyPanel(Transform parent, string panelName, Color bgColor)
        {
            Transform existing = parent.Find(panelName);
            GameObject panelGO;
            if (existing != null)
            {
                panelGO = existing.gameObject;
                for (int i = panelGO.transform.childCount - 1; i >= 0; i--)
                {
                    DestroyImmediate(panelGO.transform.GetChild(i).gameObject);
                }
            }
            else
            {
                panelGO = new GameObject(panelName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                panelGO.transform.SetParent(parent, false);
                Undo.RegisterCreatedObjectUndo(panelGO, "Create " + panelName);
            }

            RectTransform rt = panelGO.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = panelGO.GetComponent<Image>();
            img.color = bgColor;

            return panelGO;
        }

        private static void AddButtonListener(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null || action == null) return;
            UnityEventTools.AddPersistentListener(btn.onClick, action);
        }

        // --- 1. SPLASH PANEL ---
        private static GameObject BuildSplashPanel(Transform parent, Sprite logoSprite, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_Splash", new Color32(56, 182, 255, 255));

            GameObject overlayBtnGO = new GameObject("Button_ClickOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            overlayBtnGO.transform.SetParent(panel.transform, false);
            RectTransform overlayRt = overlayBtnGO.GetComponent<RectTransform>();
            overlayRt.anchorMin = Vector2.zero; overlayRt.anchorMax = Vector2.one;
            overlayRt.offsetMin = Vector2.zero; overlayRt.offsetMax = Vector2.zero;
            overlayBtnGO.GetComponent<Image>().color = Color.clear;
            AddButtonListener(overlayBtnGO.GetComponent<Button>(), uiManager.ShowOnboarding1);

            GameObject logoGO = new GameObject("Image_Logo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            logoGO.transform.SetParent(panel.transform, false);
            RectTransform logoRt = logoGO.GetComponent<RectTransform>();
            logoRt.anchoredPosition = new Vector2(0, 100);
            logoRt.sizeDelta = new Vector2(280, 280);
            Image logoImg = logoGO.GetComponent<Image>();
            if (logoSprite != null) { logoImg.sprite = logoSprite; logoImg.preserveAspect = true; }

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(panel.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, -90);
            titleRt.sizeDelta = new Vector2(600, 100);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "IsyaRA";
            titleTmp.fontSize = 64;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = Color.white;

            GameObject subGO = new GameObject("Text_Subtitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGO.transform.SetParent(panel.transform, false);
            RectTransform subRt = subGO.GetComponent<RectTransform>();
            subRt.anchoredPosition = new Vector2(0, -160);
            subRt.sizeDelta = new Vector2(600, 60);
            TextMeshProUGUI subTmp = subGO.GetComponent<TextMeshProUGUI>();
            subTmp.text = "Belajar Isyarat dengan AR";
            subTmp.fontSize = 28;
            subTmp.alignment = TextAlignmentOptions.Center;
            subTmp.color = new Color(1f, 1f, 1f, 0.9f);

            return panel;
        }

        // --- 2. ONBOARDING 1 PANEL ---
        private static GameObject BuildOnboarding1Panel(Transform parent, Sprite catSprite, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_Onboarding1", new Color32(232, 245, 255, 255));

            GameObject frameGO = new GameObject("Image_CardFrame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            frameGO.transform.SetParent(panel.transform, false);
            RectTransform frameRt = frameGO.GetComponent<RectTransform>();
            frameRt.anchoredPosition = new Vector2(0, 250);
            frameRt.sizeDelta = new Vector2(500, 600);
            frameGO.GetComponent<Image>().color = new Color32(20, 45, 75, 255);

            if (catSprite != null)
            {
                GameObject catGO = new GameObject("Image_CatIllustration", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                catGO.transform.SetParent(frameGO.transform, false);
                RectTransform catRt = catGO.GetComponent<RectTransform>();
                catRt.anchoredPosition = Vector2.zero;
                catRt.sizeDelta = new Vector2(300, 300);
                Image catImg = catGO.GetComponent<Image>();
                catImg.sprite = catSprite;
                catImg.preserveAspect = true;
            }

            GameObject sheetGO = new GameObject("Image_BottomSheet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            sheetGO.transform.SetParent(panel.transform, false);
            RectTransform sheetRt = sheetGO.GetComponent<RectTransform>();
            sheetRt.anchorMin = new Vector2(0, 0);
            sheetRt.anchorMax = new Vector2(1, 0.42f);
            sheetRt.offsetMin = Vector2.zero; sheetRt.offsetMax = Vector2.zero;
            sheetGO.GetComponent<Image>().color = Color.white;

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(sheetGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, 180);
            titleRt.sizeDelta = new Vector2(900, 80);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Arahkan Kamera ke Kartu!";
            titleTmp.fontSize = 44;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color32(20, 45, 75, 255);

            GameObject subGO = new GameObject("Text_Subtitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGO.transform.SetParent(sheetGO.transform, false);
            RectTransform subRt = subGO.GetComponent<RectTransform>();
            subRt.anchoredPosition = new Vector2(0, 100);
            subRt.sizeDelta = new Vector2(900, 60);
            TextMeshProUGUI subTmp = subGO.GetComponent<TextMeshProUGUI>();
            subTmp.text = "Lihat hewan 3D muncul dari kartu";
            subTmp.fontSize = 28;
            subTmp.alignment = TextAlignmentOptions.Center;
            subTmp.color = new Color32(100, 120, 140, 255);

            GameObject btnGO = new GameObject("Button_Lanjut", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGO.transform.SetParent(sheetGO.transform, false);
            RectTransform btnRt = btnGO.GetComponent<RectTransform>();
            btnRt.anchoredPosition = new Vector2(0, -60);
            btnRt.sizeDelta = new Vector2(800, 120);
            btnGO.GetComponent<Image>().color = new Color32(255, 204, 0, 255);
            AddButtonListener(btnGO.GetComponent<Button>(), uiManager.ShowOnboarding2);

            GameObject btnTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            btnTxtGO.transform.SetParent(btnGO.transform, false);
            RectTransform btnTxtRt = btnTxtGO.GetComponent<RectTransform>();
            btnTxtRt.offsetMin = Vector2.zero; btnTxtRt.offsetMax = Vector2.zero;
            btnTxtRt.anchorMin = Vector2.zero; btnTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI btnTmp = btnTxtGO.GetComponent<TextMeshProUGUI>();
            btnTmp.text = "Lanjut";
            btnTmp.fontSize = 36;
            btnTmp.fontStyle = FontStyles.Bold;
            btnTmp.alignment = TextAlignmentOptions.Center;
            btnTmp.color = new Color32(20, 45, 75, 255);

            GameObject skipGO = new GameObject("Button_Lewati", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            skipGO.transform.SetParent(sheetGO.transform, false);
            RectTransform skipRt = skipGO.GetComponent<RectTransform>();
            skipRt.anchoredPosition = new Vector2(0, -170);
            skipRt.sizeDelta = new Vector2(300, 60);
            skipGO.GetComponent<Image>().color = Color.clear;
            AddButtonListener(skipGO.GetComponent<Button>(), uiManager.ShowHome);

            GameObject skipTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            skipTxtGO.transform.SetParent(skipGO.transform, false);
            RectTransform skipTxtRt = skipTxtGO.GetComponent<RectTransform>();
            skipTxtRt.offsetMin = Vector2.zero; skipTxtRt.offsetMax = Vector2.zero;
            skipTxtRt.anchorMin = Vector2.zero; skipTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI skipTmp = skipTxtGO.GetComponent<TextMeshProUGUI>();
            skipTmp.text = "Lewati";
            skipTmp.fontSize = 28;
            skipTmp.alignment = TextAlignmentOptions.Center;
            skipTmp.color = new Color32(100, 120, 140, 255);

            return panel;
        }

        // --- 3. ONBOARDING 2 PANEL ---
        private static GameObject BuildOnboarding2Panel(Transform parent, Sprite trophySprite, Sprite starsSprite, Sprite confettiSprite, Sprite fireworkSprite, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_Onboarding2", new Color32(255, 253, 230, 255));

            if (trophySprite != null)
            {
                GameObject trophyGO = new GameObject("Image_Trophy", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                trophyGO.transform.SetParent(panel.transform, false);
                RectTransform trophyRt = trophyGO.GetComponent<RectTransform>();
                trophyRt.anchoredPosition = new Vector2(0, 360);
                trophyRt.sizeDelta = new Vector2(280, 280);
                Image img = trophyGO.GetComponent<Image>();
                img.sprite = trophySprite; img.preserveAspect = true;
            }

            if (starsSprite != null)
            {
                GameObject starsGO = new GameObject("Image_Stars", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                starsGO.transform.SetParent(panel.transform, false);
                RectTransform starsRt = starsGO.GetComponent<RectTransform>();
                starsRt.anchoredPosition = new Vector2(0, 180);
                starsRt.sizeDelta = new Vector2(240, 80);
                Image img = starsGO.GetComponent<Image>();
                img.sprite = starsSprite; img.preserveAspect = true;
            }

            if (confettiSprite != null)
            {
                GameObject confGO = new GameObject("Image_Confetti", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                confGO.transform.SetParent(panel.transform, false);
                RectTransform confRt = confGO.GetComponent<RectTransform>();
                confRt.anchoredPosition = new Vector2(-180, 100);
                confRt.sizeDelta = new Vector2(120, 120);
                Image img = confGO.GetComponent<Image>();
                img.sprite = confettiSprite; img.preserveAspect = true;
            }

            if (fireworkSprite != null)
            {
                GameObject fireGO = new GameObject("Image_Firework", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                fireGO.transform.SetParent(panel.transform, false);
                RectTransform fireRt = fireGO.GetComponent<RectTransform>();
                fireRt.anchoredPosition = new Vector2(180, 100);
                fireRt.sizeDelta = new Vector2(120, 120);
                Image img = fireGO.GetComponent<Image>();
                img.sprite = fireworkSprite; img.preserveAspect = true;
            }

            GameObject sheetGO = new GameObject("Image_BottomSheet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            sheetGO.transform.SetParent(panel.transform, false);
            RectTransform sheetRt = sheetGO.GetComponent<RectTransform>();
            sheetRt.anchorMin = new Vector2(0, 0);
            sheetRt.anchorMax = new Vector2(1, 0.42f);
            sheetRt.offsetMin = Vector2.zero; sheetRt.offsetMax = Vector2.zero;
            sheetGO.GetComponent<Image>().color = Color.white;

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(sheetGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, 180);
            titleRt.sizeDelta = new Vector2(900, 80);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Kumpulkan Bintang!";
            titleTmp.fontSize = 44;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color32(20, 45, 75, 255);

            GameObject subGO = new GameObject("Text_Subtitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGO.transform.SetParent(sheetGO.transform, false);
            RectTransform subRt = subGO.GetComponent<RectTransform>();
            subRt.anchoredPosition = new Vector2(0, 100);
            subRt.sizeDelta = new Vector2(900, 60);
            TextMeshProUGUI subTmp = subGO.GetComponent<TextMeshProUGUI>();
            subTmp.text = "Jawab kuis dan dapatkan hadiah";
            subTmp.fontSize = 28;
            subTmp.alignment = TextAlignmentOptions.Center;
            subTmp.color = new Color32(100, 120, 140, 255);

            GameObject btnGO = new GameObject("Button_MulaiBelajar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGO.transform.SetParent(sheetGO.transform, false);
            RectTransform btnRt = btnGO.GetComponent<RectTransform>();
            btnRt.anchoredPosition = new Vector2(0, -60);
            btnRt.sizeDelta = new Vector2(800, 120);
            btnGO.GetComponent<Image>().color = new Color32(255, 204, 0, 255);
            AddButtonListener(btnGO.GetComponent<Button>(), uiManager.ShowHome);

            GameObject btnTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            btnTxtGO.transform.SetParent(btnGO.transform, false);
            RectTransform btnTxtRt = btnTxtGO.GetComponent<RectTransform>();
            btnTxtRt.offsetMin = Vector2.zero; btnTxtRt.offsetMax = Vector2.zero;
            btnTxtRt.anchorMin = Vector2.zero; btnTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI btnTmp = btnTxtGO.GetComponent<TextMeshProUGUI>();
            btnTmp.text = "Mulai Belajar";
            btnTmp.fontSize = 36;
            btnTmp.fontStyle = FontStyles.Bold;
            btnTmp.alignment = TextAlignmentOptions.Center;
            btnTmp.color = new Color32(20, 45, 75, 255);

            return panel;
        }

        // --- 4. HOME PANEL ---
        private static GameObject BuildHomePanel(Transform parent, Sprite ayamSprite, Sprite apelSprite, Sprite jamSprite, Sprite kunciSprite, Sprite starSprite, Sprite iconBeranda, Sprite iconProfil, UIManager uiManager, ProgressManager progManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_Home", new Color32(235, 245, 255, 255));

            // Top Header Bar
            GameObject headerGO = new GameObject("Header_TopBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            headerGO.transform.SetParent(panel.transform, false);
            RectTransform headerRt = headerGO.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0, 0.82f);
            headerRt.anchorMax = Vector2.one;
            headerRt.offsetMin = Vector2.zero; headerRt.offsetMax = Vector2.zero;
            headerGO.GetComponent<Image>().color = new Color32(56, 182, 255, 255);

            GameObject greetGO = new GameObject("Text_Greeting", typeof(RectTransform), typeof(TextMeshProUGUI));
            greetGO.transform.SetParent(headerGO.transform, false);
            RectTransform greetRt = greetGO.GetComponent<RectTransform>();
            greetRt.anchoredPosition = new Vector2(-150, 20);
            greetRt.sizeDelta = new Vector2(600, 70);
            TextMeshProUGUI greetTmp = greetGO.GetComponent<TextMeshProUGUI>();
            greetTmp.text = "Halo, Aisyah!";
            greetTmp.fontSize = 44;
            greetTmp.fontStyle = FontStyles.Bold;
            greetTmp.color = Color.white;

            GameObject subTitleGO = new GameObject("Text_SubGreeting", typeof(RectTransform), typeof(TextMeshProUGUI));
            subTitleGO.transform.SetParent(headerGO.transform, false);
            RectTransform subTitleRt = subTitleGO.GetComponent<RectTransform>();
            subTitleRt.anchoredPosition = new Vector2(-150, -40);
            subTitleRt.sizeDelta = new Vector2(600, 50);
            TextMeshProUGUI subTitleTmp = subTitleGO.GetComponent<TextMeshProUGUI>();
            subTitleTmp.text = "Ayo belajar isyarat hari ini!";
            subTitleTmp.fontSize = 26;
            subTitleTmp.color = new Color(1f, 1f, 1f, 0.9f);

            // Star Badge
            GameObject starBadge = new GameObject("Badge_StarCount", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            starBadge.transform.SetParent(headerGO.transform, false);
            RectTransform starBadgeRt = starBadge.GetComponent<RectTransform>();
            starBadgeRt.anchoredPosition = new Vector2(360, 0);
            starBadgeRt.sizeDelta = new Vector2(180, 70);
            starBadge.GetComponent<Image>().color = new Color32(255, 255, 255, 60);

            if (starSprite != null)
            {
                GameObject starGO = new GameObject("Icon_Star", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                starGO.transform.SetParent(starBadge.transform, false);
                RectTransform starRt = starGO.GetComponent<RectTransform>();
                starRt.anchoredPosition = new Vector2(-40, 0);
                starRt.sizeDelta = new Vector2(45, 45);
                Image img = starGO.GetComponent<Image>();
                img.sprite = starSprite; img.preserveAspect = true;
            }

            GameObject starTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            starTxtGO.transform.SetParent(starBadge.transform, false);
            RectTransform starTxtRt = starTxtGO.GetComponent<RectTransform>();
            starTxtRt.anchoredPosition = new Vector2(30, 0);
            starTxtRt.sizeDelta = new Vector2(80, 50);
            TextMeshProUGUI starTmp = starTxtGO.GetComponent<TextMeshProUGUI>();
            starTmp.text = "0";
            starTmp.fontSize = 34;
            starTmp.fontStyle = FontStyles.Bold;
            starTmp.color = Color.white;
            progManager.txtHeaderStars = starTmp;

            // Section Title: Pilih Kategori
            GameObject catTitleGO = new GameObject("Text_PilihKategori", typeof(RectTransform), typeof(TextMeshProUGUI));
            catTitleGO.transform.SetParent(panel.transform, false);
            RectTransform catTitleRt = catTitleGO.GetComponent<RectTransform>();
            catTitleRt.anchoredPosition = new Vector2(-300, 530);
            catTitleRt.sizeDelta = new Vector2(400, 60);
            TextMeshProUGUI catTitleTmp = catTitleGO.GetComponent<TextMeshProUGUI>();
            catTitleTmp.text = "Pilih Kategori";
            catTitleTmp.fontSize = 40;
            catTitleTmp.fontStyle = FontStyles.Bold;
            catTitleTmp.color = new Color32(20, 45, 75, 255);

            // 3 Category Cards
            GameObject cardHewan = CreateCategoryCard(panel.transform, "Card_Hewan", 360, new Color32(200, 235, 255, 255), "Hewan", "Level 1 (0%)", ayamSprite, null, progManager);
            AddButtonListener(cardHewan.GetComponent<Button>(), uiManager.ShowWordList);

            CreateCategoryCard(panel.transform, "Card_Buah", 100, new Color32(255, 215, 225, 255), "Buah", "Level 2 (Terkunci)", apelSprite, kunciSprite, null);
            CreateCategoryCard(panel.transform, "Card_Alat", -160, new Color32(255, 250, 215, 255), "Alat", "Terkunci", jamSprite, kunciSprite, null);

            CreateBottomNavbar(panel.transform, iconBeranda, iconProfil, true, uiManager);

            return panel;
        }

        private static GameObject CreateCategoryCard(Transform parent, string cardName, float posY, Color bgColor, string title, string levelText, Sprite iconSprite, Sprite lockSprite, ProgressManager progManager)
        {
            GameObject cardGO = new GameObject(cardName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            cardGO.transform.SetParent(parent, false);
            RectTransform cardRt = cardGO.GetComponent<RectTransform>();
            cardRt.anchoredPosition = new Vector2(0, posY);
            cardRt.sizeDelta = new Vector2(920, 230);
            cardGO.GetComponent<Image>().color = bgColor;

            if (iconSprite != null)
            {
                GameObject iconGO = new GameObject("Image_Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(cardGO.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(-300, 0);
                iconRt.sizeDelta = new Vector2(160, 160);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = iconSprite;
                img.preserveAspect = true;
            }

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(cardGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(-50, 35);
            titleRt.sizeDelta = new Vector2(300, 60);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = title;
            titleTmp.fontSize = 40;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.color = new Color32(20, 45, 75, 255);

            GameObject pillGO = new GameObject("Pill_LevelBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
            pillGO.transform.SetParent(cardGO.transform, false);
            RectTransform pillRt = pillGO.GetComponent<RectTransform>();
            pillRt.anchoredPosition = new Vector2(-50, -35);
            pillRt.sizeDelta = new Vector2(280, 50);

            Image pillImg = pillGO.GetComponent<Image>();
            pillGO.GetComponent<Mask>().showMaskGraphic = true;

            if (progManager != null)
            {
                pillImg.color = new Color32(200, 200, 200, 255);

                GameObject fillGO = new GameObject("FillBar_Blue", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                fillGO.transform.SetParent(pillGO.transform, false);
                RectTransform fillRt = fillGO.GetComponent<RectTransform>();
                fillRt.anchorMin = new Vector2(0, 0);
                fillRt.anchorMax = new Vector2(0, 1);
                fillRt.offsetMin = Vector2.zero;
                fillRt.offsetMax = Vector2.zero;
                fillGO.GetComponent<Image>().color = new Color32(255, 204, 0, 255);

                progManager.fillBarHewan = fillRt;

                GameObject pillTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                pillTxtGO.transform.SetParent(pillGO.transform, false);
                RectTransform pillTxtRt = pillTxtGO.GetComponent<RectTransform>();
                pillTxtRt.offsetMin = Vector2.zero; pillTxtRt.offsetMax = Vector2.zero;
                pillTxtRt.anchorMin = Vector2.zero; pillTxtRt.anchorMax = Vector2.one;
                TextMeshProUGUI pillTmp = pillTxtGO.GetComponent<TextMeshProUGUI>();
                pillTmp.text = levelText;
                pillTmp.fontSize = 24;
                pillTmp.fontStyle = FontStyles.Bold;
                pillTmp.alignment = TextAlignmentOptions.Center;
                pillTmp.color = Color.white;

                progManager.txtLevelHewan = pillTmp;
            }
            else
            {
                pillImg.color = new Color32(180, 180, 180, 255);

                GameObject pillTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                pillTxtGO.transform.SetParent(pillGO.transform, false);
                RectTransform pillTxtRt = pillTxtGO.GetComponent<RectTransform>();
                pillTxtRt.offsetMin = Vector2.zero; pillTxtRt.offsetMax = Vector2.zero;
                pillTxtRt.anchorMin = Vector2.zero; pillTxtRt.anchorMax = Vector2.one;
                TextMeshProUGUI pillTmp = pillTxtGO.GetComponent<TextMeshProUGUI>();
                pillTmp.text = levelText;
                pillTmp.fontSize = 24;
                pillTmp.fontStyle = FontStyles.Bold;
                pillTmp.alignment = TextAlignmentOptions.Center;
                pillTmp.color = Color.white;
            }

            if (lockSprite != null)
            {
                GameObject lockGO = new GameObject("Image_Lock", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                lockGO.transform.SetParent(cardGO.transform, false);
                RectTransform lockRt = lockGO.GetComponent<RectTransform>();
                lockRt.anchoredPosition = new Vector2(360, 0);
                lockRt.sizeDelta = new Vector2(70, 70);
                Image img = lockGO.GetComponent<Image>();
                img.sprite = lockSprite;
                img.preserveAspect = true;
            }

            return cardGO;
        }

        private static void CreateBottomNavbar(Transform parent, Sprite iconBeranda, Sprite iconProfil, bool isBerandaActive, UIManager uiManager)
        {
            GameObject navGO = new GameObject("Bottom_Navbar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            navGO.transform.SetParent(parent, false);
            RectTransform navRt = navGO.GetComponent<RectTransform>();
            navRt.anchorMin = Vector2.zero;
            navRt.anchorMax = new Vector2(1, 0.09f);
            navRt.offsetMin = Vector2.zero; navRt.offsetMax = Vector2.zero;
            navGO.GetComponent<Image>().color = Color.white;

            GameObject btnHome = new GameObject("Tab_Beranda", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnHome.transform.SetParent(navGO.transform, false);
            RectTransform homeRt = btnHome.GetComponent<RectTransform>();
            homeRt.anchoredPosition = new Vector2(-250, 0);
            homeRt.sizeDelta = new Vector2(240, 140);
            btnHome.GetComponent<Image>().color = Color.clear;
            AddButtonListener(btnHome.GetComponent<Button>(), uiManager.ShowHome);

            if (iconBeranda != null)
            {
                GameObject iconGO = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(btnHome.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(0, 20);
                iconRt.sizeDelta = new Vector2(60, 60);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = iconBeranda; img.preserveAspect = true;
                if (!isBerandaActive) img.color = new Color(0.6f, 0.6f, 0.6f);
            }

            GameObject homeTxt = new GameObject("Text_Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            homeTxt.transform.SetParent(btnHome.transform, false);
            RectTransform homeTxtRt = homeTxt.GetComponent<RectTransform>();
            homeTxtRt.anchoredPosition = new Vector2(0, -35);
            homeTxtRt.sizeDelta = new Vector2(200, 40);
            TextMeshProUGUI homeTmp = homeTxt.GetComponent<TextMeshProUGUI>();
            homeTmp.text = "Beranda";
            homeTmp.fontSize = 24;
            homeTmp.fontStyle = FontStyles.Bold;
            homeTmp.alignment = TextAlignmentOptions.Center;
            homeTmp.color = isBerandaActive ? new Color32(56, 182, 255, 255) : new Color32(150, 150, 150, 255);

            GameObject btnProf = new GameObject("Tab_Profil", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnProf.transform.SetParent(navGO.transform, false);
            RectTransform profRt = btnProf.GetComponent<RectTransform>();
            profRt.anchoredPosition = new Vector2(250, 0);
            profRt.sizeDelta = new Vector2(240, 140);
            btnProf.GetComponent<Image>().color = Color.clear;
            AddButtonListener(btnProf.GetComponent<Button>(), uiManager.ShowProfile);

            if (iconProfil != null)
            {
                GameObject iconGO = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(btnProf.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(0, 20);
                iconRt.sizeDelta = new Vector2(60, 60);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = iconProfil; img.preserveAspect = true;
                if (isBerandaActive) img.color = new Color(0.6f, 0.6f, 0.6f);
            }

            GameObject profTxt = new GameObject("Text_Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            profTxt.transform.SetParent(btnProf.transform, false);
            RectTransform profTxtRt = profTxt.GetComponent<RectTransform>();
            profTxtRt.anchoredPosition = new Vector2(0, -35);
            profTxtRt.sizeDelta = new Vector2(200, 40);
            TextMeshProUGUI profTmp = profTxt.GetComponent<TextMeshProUGUI>();
            profTmp.text = "Profil";
            profTmp.fontSize = 24;
            profTmp.fontStyle = FontStyles.Bold;
            profTmp.alignment = TextAlignmentOptions.Center;
            profTmp.color = !isBerandaActive ? new Color32(56, 182, 255, 255) : new Color32(150, 150, 150, 255);
        }

        // --- 5. PROFILE PANEL ---
        private static GameObject BuildProfilePanel(Transform parent, Sprite apelSprite, Sprite ayamSprite, Sprite jamSprite, Sprite kunciSprite, Sprite starSprite, Sprite trophySprite, Sprite iconBeranda, Sprite iconProfil, UIManager uiManager, ProgressManager progManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_Profile", new Color32(235, 245, 255, 255));

            GameObject headerGO = new GameObject("Header_Profile", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            headerGO.transform.SetParent(panel.transform, false);
            RectTransform headerRt = headerGO.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0, 0.72f);
            headerRt.anchorMax = Vector2.one;
            headerRt.offsetMin = Vector2.zero; headerRt.offsetMax = Vector2.zero;
            headerGO.GetComponent<Image>().color = new Color32(56, 182, 255, 255);

            Sprite containerSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/Container.png");
            if (containerSprite != null)
            {
                GameObject avatarGO = new GameObject("Image_Avatar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                avatarGO.transform.SetParent(headerGO.transform, false);
                RectTransform avatarRt = avatarGO.GetComponent<RectTransform>();
                avatarRt.anchoredPosition = new Vector2(0, 80);
                avatarRt.sizeDelta = new Vector2(170, 170);
                Image avatarImg = avatarGO.GetComponent<Image>();
                avatarImg.sprite = containerSprite;
                avatarImg.preserveAspect = true;
            }

            GameObject nameGO = new GameObject("Text_Name", typeof(RectTransform), typeof(TextMeshProUGUI));
            nameGO.transform.SetParent(headerGO.transform, false);
            RectTransform nameRt = nameGO.GetComponent<RectTransform>();
            nameRt.anchoredPosition = new Vector2(0, -50);
            nameRt.sizeDelta = new Vector2(500, 60);
            TextMeshProUGUI nameTmp = nameGO.GetComponent<TextMeshProUGUI>();
            nameTmp.text = "Aisyah";
            nameTmp.fontSize = 44;
            nameTmp.fontStyle = FontStyles.Bold;
            nameTmp.alignment = TextAlignmentOptions.Center;
            nameTmp.color = Color.white;

            GameObject statsGO = new GameObject("Card_Stats", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            statsGO.transform.SetParent(panel.transform, false);
            RectTransform statsRt = statsGO.GetComponent<RectTransform>();
            statsRt.anchoredPosition = new Vector2(0, 360);
            statsRt.sizeDelta = new Vector2(920, 180);
            statsGO.GetComponent<Image>().color = Color.white;

            progManager.txtProfileLevels = CreateProfileStatItem(statsGO.transform, -300, "0", "Level Selesai");
            progManager.txtProfileStars = CreateProfileStatItem(statsGO.transform, 0, "0", "Bintang");
            progManager.txtProfileWords = CreateProfileStatItem(statsGO.transform, 300, "0", "Kata Dipelajari");

            // ---------------- NEW SECTION: Progres Belajar ----------------
            GameObject progTitleGO = new GameObject("Text_ProgTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            progTitleGO.transform.SetParent(panel.transform, false);
            RectTransform progTitleRt = progTitleGO.GetComponent<RectTransform>();
            progTitleRt.anchoredPosition = new Vector2(-250, 180); 
            progTitleRt.sizeDelta = new Vector2(400, 60);
            TextMeshProUGUI progTitleTmp = progTitleGO.GetComponent<TextMeshProUGUI>();
            progTitleTmp.text = "Progres Belajar";
            progTitleTmp.fontSize = 40;
            progTitleTmp.fontStyle = FontStyles.Bold;
            progTitleTmp.color = new Color32(20, 45, 75, 255);

            // --------------------------------------------------------------

            // --- PROGRESS CARDS (Buah, Hewan, Alat) ---
            progManager.spriteTrophy = trophySprite;
            progManager.spriteStar = starSprite;
            progManager.spriteLock = kunciSprite;

            BuildProfileProgressCard(panel.transform, "Card_ProgHewan", 110, ayamSprite, "Hewan", out progManager.fillBarProgHewan, out progManager.txtProgHewanSub, out progManager.imgProgHewanStatus);
            BuildProfileProgressCard(panel.transform, "Card_ProgBuah", -30, apelSprite, "Buah", out progManager.fillBarProgBuah, out progManager.txtProgBuahSub, out progManager.imgProgBuahStatus);
            BuildProfileProgressCard(panel.transform, "Card_ProgAlat", -170, jamSprite, "Alat", out progManager.fillBarProgAlat, out progManager.txtProgAlatSub, out progManager.imgProgAlatStatus);

            CreateBottomNavbar(panel.transform, iconBeranda, iconProfil, false, uiManager);
            return panel;
        }

        private static GameObject BuildProfileProgressCard(Transform parent, string cardName, float posY, Sprite iconSprite, string title, out RectTransform fillRt, out TextMeshProUGUI subTxt, out Image statusImg)
        {
            GameObject progCardGO = new GameObject(cardName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            progCardGO.transform.SetParent(parent, false);
            RectTransform progCardRt = progCardGO.GetComponent<RectTransform>();
            progCardRt.anchoredPosition = new Vector2(0, posY);
            progCardRt.sizeDelta = new Vector2(920, 120);
            progCardGO.GetComponent<Image>().color = Color.white;

            if (iconSprite != null)
            {
                GameObject iconGO = new GameObject("Image_Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(progCardGO.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(-380, 0);
                iconRt.sizeDelta = new Vector2(80, 80);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = iconSprite;
                img.preserveAspect = true;
            }

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(progCardGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(-220, 20);
            titleRt.sizeDelta = new Vector2(200, 40);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = title;
            titleTmp.fontSize = 32;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Left;
            titleTmp.color = new Color32(20, 45, 75, 255);

            GameObject subGO = new GameObject("Text_Sub", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGO.transform.SetParent(progCardGO.transform, false);
            RectTransform subRt = subGO.GetComponent<RectTransform>();
            subRt.anchoredPosition = new Vector2(-40, 20);
            subRt.sizeDelta = new Vector2(250, 40);
            subTxt = subGO.GetComponent<TextMeshProUGUI>();
            subTxt.text = "...";
            subTxt.fontSize = 24;
            subTxt.alignment = TextAlignmentOptions.Left;
            subTxt.color = new Color32(100, 120, 140, 255);

            GameObject barBgGO = new GameObject("Bar_Bg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            barBgGO.transform.SetParent(progCardGO.transform, false);
            RectTransform barBgRt = barBgGO.GetComponent<RectTransform>();
            barBgRt.anchoredPosition = new Vector2(-70, -25);
            barBgRt.sizeDelta = new Vector2(500, 20);
            barBgGO.GetComponent<Image>().color = new Color32(230, 230, 230, 255);

            GameObject barFillGO = new GameObject("Bar_Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            barFillGO.transform.SetParent(barBgGO.transform, false);
            fillRt = barFillGO.GetComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0, 0);
            fillRt.anchorMax = new Vector2(0, 1);
            fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;
            barFillGO.GetComponent<Image>().color = new Color32(255, 204, 0, 255);

            GameObject statusGO = new GameObject("Image_Status", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            statusGO.transform.SetParent(progCardGO.transform, false);
            RectTransform statusRt = statusGO.GetComponent<RectTransform>();
            statusRt.anchoredPosition = new Vector2(380, 0);
            statusRt.sizeDelta = new Vector2(60, 60);
            statusImg = statusGO.GetComponent<Image>();
            
            return progCardGO;
        }

        private static TextMeshProUGUI CreateProfileStatItem(Transform parent, float posX, string countText, string labelText)
        {
            GameObject itemGO = new GameObject("Stat_" + labelText, typeof(RectTransform));
            itemGO.transform.SetParent(parent, false);
            RectTransform itemRt = itemGO.GetComponent<RectTransform>();
            itemRt.anchoredPosition = new Vector2(posX, 0);
            itemRt.sizeDelta = new Vector2(250, 140);

            GameObject countGO = new GameObject("Text_Count", typeof(RectTransform), typeof(TextMeshProUGUI));
            countGO.transform.SetParent(itemGO.transform, false);
            RectTransform countRt = countGO.GetComponent<RectTransform>();
            countRt.anchoredPosition = new Vector2(0, 25);
            countRt.sizeDelta = new Vector2(250, 60);
            TextMeshProUGUI countTmp = countGO.GetComponent<TextMeshProUGUI>();
            countTmp.text = countText;
            countTmp.fontSize = 48;
            countTmp.fontStyle = FontStyles.Bold;
            countTmp.alignment = TextAlignmentOptions.Center;
            countTmp.color = new Color32(20, 45, 75, 255);

            GameObject labelGO = new GameObject("Text_Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGO.transform.SetParent(itemGO.transform, false);
            RectTransform labelRt = labelGO.GetComponent<RectTransform>();
            labelRt.anchoredPosition = new Vector2(0, -30);
            labelRt.sizeDelta = new Vector2(250, 40);
            TextMeshProUGUI labelTmp = labelGO.GetComponent<TextMeshProUGUI>();
            labelTmp.text = labelText;
            labelTmp.fontSize = 22;
            labelTmp.alignment = TextAlignmentOptions.Center;
            labelTmp.color = new Color32(120, 140, 160, 255);

            return countTmp;
        }

        // --- 6. WORD LIST PANEL ---
        private static GameObject BuildWordListPanel(Transform parent, Sprite kucingSprite, Sprite anjingSprite, Sprite rusaSprite, Sprite harimauSprite, Sprite kudaSprite, Sprite ayamSprite, Sprite starSprite, Sprite iconBeranda, Sprite iconProfil, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_WordList", new Color32(235, 245, 255, 255));

            GameObject headerGO = new GameObject("Header_TopBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            headerGO.transform.SetParent(panel.transform, false);
            RectTransform headerRt = headerGO.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0, 0.88f);
            headerRt.anchorMax = Vector2.one;
            headerRt.offsetMin = Vector2.zero; headerRt.offsetMax = Vector2.zero;
            headerGO.GetComponent<Image>().color = new Color32(56, 182, 255, 255);

            GameObject backBtnGO = new GameObject("Button_Back", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            backBtnGO.transform.SetParent(headerGO.transform, false);
            RectTransform backRt = backBtnGO.GetComponent<RectTransform>();
            backRt.anchoredPosition = new Vector2(-420, 0);
            backRt.sizeDelta = new Vector2(80, 80);
            Image backImg = backBtnGO.GetComponent<Image>();
            backImg.sprite = LoadSprite("back.png");
            backImg.color = Color.white;
            backImg.preserveAspect = true;
            AddButtonListener(backBtnGO.GetComponent<Button>(), uiManager.ShowHome);

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(headerGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = Vector2.zero;
            titleRt.sizeDelta = new Vector2(400, 60);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Hewan";
            titleTmp.fontSize = 44;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = Color.white;

            GameObject btnAR = new GameObject("Button_KameraAR", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnAR.transform.SetParent(panel.transform, false);
            RectTransform arRt = btnAR.GetComponent<RectTransform>();
            arRt.anchoredPosition = new Vector2(-230, 640);
            arRt.sizeDelta = new Vector2(420, 100);
            btnAR.GetComponent<Image>().color = new Color32(56, 182, 255, 255);
            AddButtonListener(btnAR.GetComponent<Button>(), uiManager.ShowAROverlay);

            GameObject arTxt = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            arTxt.transform.SetParent(btnAR.transform, false);
            RectTransform arTxtRt = arTxt.GetComponent<RectTransform>();
            arTxtRt.anchorMin = Vector2.zero; arTxtRt.anchorMax = Vector2.one;
            arTxtRt.offsetMin = Vector2.zero; arTxtRt.offsetMax = Vector2.zero;
            TextMeshProUGUI arTmp = arTxt.GetComponent<TextMeshProUGUI>();
            arTmp.text = "Kamera AR";
            arTmp.fontSize = 30; arTmp.fontStyle = FontStyles.Bold;
            arTmp.alignment = TextAlignmentOptions.Center; arTmp.color = Color.white;

            GameObject btnQuiz = new GameObject("Button_MulaiKuis", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnQuiz.transform.SetParent(panel.transform, false);
            RectTransform quizRt = btnQuiz.GetComponent<RectTransform>();
            quizRt.anchoredPosition = new Vector2(230, 640);
            quizRt.sizeDelta = new Vector2(420, 100);
            btnQuiz.GetComponent<Image>().color = new Color32(255, 204, 0, 255);
            AddButtonListener(btnQuiz.GetComponent<Button>(), uiManager.ShowQuiz);

            GameObject quizTxt = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            quizTxt.transform.SetParent(btnQuiz.transform, false);
            RectTransform quizTxtRt = quizTxt.GetComponent<RectTransform>();
            quizTxtRt.anchorMin = Vector2.zero; quizTxtRt.anchorMax = Vector2.one;
            quizTxtRt.offsetMin = Vector2.zero; quizTxtRt.offsetMax = Vector2.zero;
            TextMeshProUGUI quizTmp = quizTxt.GetComponent<TextMeshProUGUI>();
            quizTmp.text = "Mulai Kuis";
            quizTmp.fontSize = 30; quizTmp.fontStyle = FontStyles.Bold;
            quizTmp.alignment = TextAlignmentOptions.Center; quizTmp.color = new Color32(20, 45, 75, 255);

            CreateWordGridCard(panel.transform, "Card_Kucing", -230, 360, "Kucing", kucingSprite, uiManager.ShowVideoDetailKucing);
            CreateWordGridCard(panel.transform, "Card_Anjing", 230, 360, "Anjing", anjingSprite, uiManager.ShowVideoDetailAnjing);
            CreateWordGridCard(panel.transform, "Card_Rusa", -230, 0, "Rusa", rusaSprite, uiManager.ShowVideoDetailRusa);
            CreateWordGridCard(panel.transform, "Card_Harimau", 230, 0, "Harimau", harimauSprite, uiManager.ShowVideoDetailHarimau);
            CreateWordGridCard(panel.transform, "Card_Kuda", -230, -360, "Kuda", kudaSprite, uiManager.ShowVideoDetailKuda);
            CreateWordGridCard(panel.transform, "Card_Ayam", 230, -360, "Ayam", ayamSprite, uiManager.ShowVideoDetailAyam);

            CreateBottomNavbar(panel.transform, iconBeranda, iconProfil, true, uiManager);
            return panel;
        }

        private static GameObject CreateWordGridCard(Transform parent, string cardName, float posX, float posY, string title, Sprite iconSprite, UnityEngine.Events.UnityAction onClickAction)
        {
            GameObject cardGO = new GameObject(cardName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            cardGO.transform.SetParent(parent, false);
            RectTransform cardRt = cardGO.GetComponent<RectTransform>();
            cardRt.anchoredPosition = new Vector2(posX, posY);
            cardRt.sizeDelta = new Vector2(420, 320);
            cardGO.GetComponent<Image>().color = Color.white;
            if (onClickAction != null) AddButtonListener(cardGO.GetComponent<Button>(), onClickAction);

            if (iconSprite != null)
            {
                GameObject iconGO = new GameObject("Image_Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(cardGO.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(0, 30);
                iconRt.sizeDelta = new Vector2(180, 180);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = iconSprite; img.preserveAspect = true;
            }

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(cardGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, -100);
            titleRt.sizeDelta = new Vector2(380, 50);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = title;
            titleTmp.fontSize = 32;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color32(20, 45, 75, 255);

            return cardGO;
        }

        // --- 7. QUIZ PANEL ---
        private static GameObject BuildQuizPanel(Transform parent, Sprite ayamSprite, Sprite kucingSprite, Sprite anjingSprite, Sprite harimauSprite, Sprite kudaSprite, Sprite rusaSprite, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_Quiz", new Color32(235, 245, 255, 255));

            QuizController quizCtrl = panel.AddComponent<QuizController>();

            quizCtrl.questions = new List<QuizQuestionData>()
            {
                new QuizQuestionData { videoName = "bisindo_kucing", questionText = "Hewan apa ini?", optionAName = "Ayam", optionASprite = ayamSprite, optionBName = "Kucing", optionBSprite = kucingSprite, optionCName = "Anjing", optionCSprite = anjingSprite, correctOptionIndex = 1 },
                new QuizQuestionData { videoName = "bisindo_ayam", questionText = "Hewan apa ini?", optionAName = "Ayam", optionASprite = ayamSprite, optionBName = "Harimau", optionBSprite = harimauSprite, optionCName = "Kuda", optionCSprite = kudaSprite, correctOptionIndex = 0 },
                new QuizQuestionData { videoName = "bisindo_anjing", questionText = "Hewan apa ini?", optionAName = "Rusa", optionASprite = rusaSprite, optionBName = "Anjing", optionBSprite = anjingSprite, optionCName = "Ayam", optionCSprite = ayamSprite, correctOptionIndex = 1 },
                new QuizQuestionData { videoName = "bisindo_harimau", questionText = "Hewan apa ini?", optionAName = "Harimau", optionASprite = harimauSprite, optionBName = "Kucing", optionBSprite = kucingSprite, optionCName = "Kuda", optionCSprite = kudaSprite, correctOptionIndex = 0 },
                new QuizQuestionData { videoName = "bisindo_kuda", questionText = "Hewan apa ini?", optionAName = "Anjing", optionASprite = anjingSprite, optionBName = "Rusa", optionBSprite = rusaSprite, optionCName = "Kuda", optionCSprite = kudaSprite, correctOptionIndex = 2 }
            };

            // Header Top Bar
            GameObject headerGO = new GameObject("Header_Quiz", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            headerGO.transform.SetParent(panel.transform, false);
            RectTransform headerRt = headerGO.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0, 0.88f);
            headerRt.anchorMax = Vector2.one;
            headerRt.offsetMin = Vector2.zero; headerRt.offsetMax = Vector2.zero;
            headerGO.GetComponent<Image>().color = new Color32(56, 182, 255, 255);

            // Back Button
            GameObject backBtnGO = new GameObject("Button_Back", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            backBtnGO.transform.SetParent(headerGO.transform, false);
            RectTransform backRt = backBtnGO.GetComponent<RectTransform>();
            backRt.anchoredPosition = new Vector2(-420, 0);
            backRt.sizeDelta = new Vector2(80, 80);
            Image backImg = backBtnGO.GetComponent<Image>();
            backImg.sprite = LoadSprite("back.png");
            backImg.color = Color.white;
            backImg.preserveAspect = true;
            AddButtonListener(backBtnGO.GetComponent<Button>(), uiManager.ShowWordList);

            // Header Title
            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(headerGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = Vector2.zero;
            titleRt.sizeDelta = new Vector2(500, 60);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Kuis Hewan";
            titleTmp.fontSize = 40;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = Color.white;

            // Progress Pill (1 / 5)
            GameObject progGO = new GameObject("Badge_Progress", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            progGO.transform.SetParent(headerGO.transform, false);
            RectTransform progRt = progGO.GetComponent<RectTransform>();
            progRt.anchoredPosition = new Vector2(380, 0);
            progRt.sizeDelta = new Vector2(140, 50);
            progGO.GetComponent<Image>().color = new Color32(255, 255, 255, 60);

            GameObject progTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            progTxtGO.transform.SetParent(progGO.transform, false);
            RectTransform progTxtRt = progTxtGO.GetComponent<RectTransform>();
            progTxtRt.offsetMin = Vector2.zero; progTxtRt.offsetMax = Vector2.zero;
            progTxtRt.anchorMin = Vector2.zero; progTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI progTmp = progTxtGO.GetComponent<TextMeshProUGUI>();
            progTmp.text = "1 / 5";
            progTmp.fontSize = 24;
            progTmp.fontStyle = FontStyles.Bold;
            progTmp.alignment = TextAlignmentOptions.Center;
            progTmp.color = Color.white;

            quizCtrl.txtProgress = progTmp;

            // Video Player Container Box
            GameObject videoBoxGO = new GameObject("VideoPlayer_Container", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(VideoPlayer));
            videoBoxGO.transform.SetParent(panel.transform, false);
            RectTransform videoRt = videoBoxGO.GetComponent<RectTransform>();
            videoRt.anchoredPosition = new Vector2(0, 340);
            videoRt.sizeDelta = new Vector2(920, 500);

            VideoPlayer vp = videoBoxGO.GetComponent<VideoPlayer>();
            RawImage rawImg = videoBoxGO.GetComponent<RawImage>();
            rawImg.color = Color.black;

            quizCtrl.videoPlayer = vp;
            quizCtrl.videoRawImage = rawImg;

            // Label: Tebak isyarat ini!
            GameObject pillGO = new GameObject("Pill_Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            pillGO.transform.SetParent(videoBoxGO.transform, false);
            RectTransform pillRt = pillGO.GetComponent<RectTransform>();
            pillRt.anchoredPosition = new Vector2(0, 190);
            pillRt.sizeDelta = new Vector2(320, 60);
            pillGO.GetComponent<Image>().color = new Color32(0, 0, 0, 160);

            GameObject pillTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            pillTxtGO.transform.SetParent(pillGO.transform, false);
            RectTransform pillTxtRt = pillTxtGO.GetComponent<RectTransform>();
            pillTxtRt.offsetMin = Vector2.zero; pillTxtRt.offsetMax = Vector2.zero;
            pillTxtRt.anchorMin = Vector2.zero; pillTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI pillTmp = pillTxtGO.GetComponent<TextMeshProUGUI>();
            pillTmp.text = "Tebak isyarat ini!";
            pillTmp.fontSize = 26;
            pillTmp.fontStyle = FontStyles.Bold;
            pillTmp.alignment = TextAlignmentOptions.Center;
            pillTmp.color = Color.white;

            // Question Text: Hewan apa ini?
            GameObject qTextGO = new GameObject("Text_Question", typeof(RectTransform), typeof(TextMeshProUGUI));
            qTextGO.transform.SetParent(panel.transform, false);
            RectTransform qRt = qTextGO.GetComponent<RectTransform>();
            qRt.anchoredPosition = new Vector2(0, 30);
            qRt.sizeDelta = new Vector2(800, 60);
            TextMeshProUGUI qTmp = qTextGO.GetComponent<TextMeshProUGUI>();
            qTmp.text = "Hewan apa ini?";
            qTmp.fontSize = 40;
            qTmp.fontStyle = FontStyles.Bold;
            qTmp.alignment = TextAlignmentOptions.Center;
            qTmp.color = new Color32(20, 45, 75, 255);

            // 3 Option Cards (A, B, C)
            GameObject optA = CreateQuizOptionCard(panel.transform, "Option_A", -300, -220, "Ayam", ayamSprite);
            GameObject optB = CreateQuizOptionCard(panel.transform, "Option_B", 0, -220, "Kucing", kucingSprite);
            GameObject optC = CreateQuizOptionCard(panel.transform, "Option_C", 300, -220, "Anjing", anjingSprite);

            // Action Buttons: Lanjut (Yellow) & Coba Lagi (Blue)
            GameObject btnLanjut = new GameObject("Button_Lanjut", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnLanjut.transform.SetParent(panel.transform, false);
            RectTransform lanjutRt = btnLanjut.GetComponent<RectTransform>();
            lanjutRt.anchoredPosition = new Vector2(0, -480);
            lanjutRt.sizeDelta = new Vector2(850, 110);
            Image imgLanjut = btnLanjut.GetComponent<Image>();
            imgLanjut.sprite = null;
            imgLanjut.color = new Color32(255, 204, 0, 255);

            GameObject lanjutTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            lanjutTxtGO.transform.SetParent(btnLanjut.transform, false);
            RectTransform lanjutTxtRt = lanjutTxtGO.GetComponent<RectTransform>();
            lanjutTxtRt.offsetMin = Vector2.zero; lanjutTxtRt.offsetMax = Vector2.zero;
            lanjutTxtRt.anchorMin = Vector2.zero; lanjutTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI lanjutTmp = lanjutTxtGO.GetComponent<TextMeshProUGUI>();
            lanjutTmp.text = "Lanjut";
            lanjutTmp.fontSize = 36;
            lanjutTmp.fontStyle = FontStyles.Bold;
            lanjutTmp.alignment = TextAlignmentOptions.Center;
            lanjutTmp.color = new Color32(20, 45, 75, 255);

            GameObject btnCobaLagi = new GameObject("Button_CobaLagi", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnCobaLagi.transform.SetParent(panel.transform, false);
            RectTransform cobaRt = btnCobaLagi.GetComponent<RectTransform>();
            cobaRt.anchoredPosition = new Vector2(0, -480);
            cobaRt.sizeDelta = new Vector2(850, 110);
            Image imgCoba = btnCobaLagi.GetComponent<Image>();
            imgCoba.sprite = null;
            imgCoba.color = new Color32(56, 182, 255, 255);

            GameObject cobaTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            cobaTxtGO.transform.SetParent(btnCobaLagi.transform, false);
            RectTransform cobaTxtRt = cobaTxtGO.GetComponent<RectTransform>();
            cobaTxtRt.offsetMin = Vector2.zero; cobaTxtRt.offsetMax = Vector2.zero;
            cobaTxtRt.anchorMin = Vector2.zero; cobaTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI cobaTmp = cobaTxtGO.GetComponent<TextMeshProUGUI>();
            cobaTmp.text = "Coba Lagi";
            cobaTmp.fontSize = 36;
            cobaTmp.fontStyle = FontStyles.Bold;
            cobaTmp.alignment = TextAlignmentOptions.Center;
            cobaTmp.color = Color.white;

            // Connect Option References to QuizController
            quizCtrl.imgOptionA = optA.GetComponent<Image>();
            quizCtrl.imgOptionB = optB.GetComponent<Image>();
            quizCtrl.imgOptionC = optC.GetComponent<Image>();

            quizCtrl.imgIconA = optA.transform.Find("Image_Icon")?.GetComponent<Image>();
            quizCtrl.imgIconB = optB.transform.Find("Image_Icon")?.GetComponent<Image>();
            quizCtrl.imgIconC = optC.transform.Find("Image_Icon")?.GetComponent<Image>();

            quizCtrl.txtTitleA = optA.transform.Find("Text_Title")?.GetComponent<TextMeshProUGUI>();
            quizCtrl.txtTitleB = optB.transform.Find("Text_Title")?.GetComponent<TextMeshProUGUI>();
            quizCtrl.txtTitleC = optC.transform.Find("Text_Title")?.GetComponent<TextMeshProUGUI>();

            quizCtrl.btnOptionA = optA.GetComponent<Button>();
            quizCtrl.btnOptionB = optB.GetComponent<Button>();
            quizCtrl.btnOptionC = optC.GetComponent<Button>();

            quizCtrl.btnLanjut = btnLanjut.GetComponent<Button>();
            quizCtrl.btnCobaLagi = btnCobaLagi.GetComponent<Button>();

            btnLanjut.SetActive(false);
            btnCobaLagi.SetActive(false);

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(quizCtrl);
#endif

            return panel;
        }

        private static GameObject CreateQuizOptionCard(Transform parent, string cardName, float posX, float posY, string title, Sprite iconSprite)
        {
            GameObject cardGO = new GameObject(cardName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            cardGO.transform.SetParent(parent, false);
            RectTransform cardRt = cardGO.GetComponent<RectTransform>();
            cardRt.anchoredPosition = new Vector2(posX, posY);
            cardRt.sizeDelta = new Vector2(270, 290);
            cardGO.GetComponent<Image>().color = Color.white;

            if (iconSprite != null)
            {
                GameObject iconGO = new GameObject("Image_Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(cardGO.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(0, 30);
                iconRt.sizeDelta = new Vector2(160, 160);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = iconSprite; img.preserveAspect = true;
            }

            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(cardGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, -90);
            titleRt.sizeDelta = new Vector2(250, 50);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = title;
            titleTmp.fontSize = 28;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color32(20, 45, 75, 255);

            return cardGO;
        }

        // --- 8. AR OVERLAY PANEL ---
        private static GameObject BuildAROverlayPanel(Transform parent, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_AROverlay", new Color32(10, 15, 25, 220));

            AROverlayController arCtrl = panel.AddComponent<AROverlayController>();

            GameObject closeGO = new GameObject("Button_Close", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            closeGO.transform.SetParent(panel.transform, false);
            RectTransform closeRt = closeGO.GetComponent<RectTransform>();
            closeRt.anchoredPosition = new Vector2(-420, 800);
            closeRt.sizeDelta = new Vector2(100, 100);
            Image closeImg = closeGO.GetComponent<Image>();
            closeImg.sprite = LoadSprite("back.png");
            closeImg.color = Color.white;
            closeImg.preserveAspect = true;
            AddButtonListener(closeGO.GetComponent<Button>(), uiManager.ShowWordList);
            arCtrl.btnClose = closeGO.GetComponent<Button>();

            GameObject pillGO = new GameObject("Pill_ARStatus", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            pillGO.transform.SetParent(panel.transform, false);
            RectTransform pillRt = pillGO.GetComponent<RectTransform>();
            pillRt.anchoredPosition = new Vector2(0, -700);
            pillRt.sizeDelta = new Vector2(850, 120);
            pillGO.GetComponent<Image>().color = new Color32(0, 0, 0, 180);

            GameObject pillTxtGO = new GameObject("Text_Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            pillTxtGO.transform.SetParent(pillGO.transform, false);
            RectTransform pillTxtRt = pillTxtGO.GetComponent<RectTransform>();
            pillTxtRt.offsetMin = Vector2.zero; pillTxtRt.offsetMax = Vector2.zero;
            pillTxtRt.anchorMin = Vector2.zero; pillTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI pillTmp = pillTxtGO.GetComponent<TextMeshProUGUI>();
            pillTmp.text = "Arahkan kamera ke Kartu Hewan!";
            pillTmp.fontSize = 32;
            pillTmp.fontStyle = FontStyles.Bold;
            pillTmp.alignment = TextAlignmentOptions.Center;
            pillTmp.color = Color.white;
            arCtrl.txtStatus = pillTmp;

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(arCtrl);
#endif

            return panel;
        }

        // --- 9. VIDEO DETAIL PANEL ---
        private static GameObject BuildVideoDetailPanel(Transform parent, Sprite catSprite, Sprite iconBeranda, Sprite iconProfil, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Panel_VideoDetail", new Color32(235, 245, 255, 255));

            VideoDetailController vidCtrl = panel.AddComponent<VideoDetailController>();

            // Header Bar
            GameObject headerGO = new GameObject("Header_TopBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            headerGO.transform.SetParent(panel.transform, false);
            RectTransform headerRt = headerGO.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0, 0.88f);
            headerRt.anchorMax = Vector2.one;
            headerRt.offsetMin = Vector2.zero; headerRt.offsetMax = Vector2.zero;
            headerGO.GetComponent<Image>().color = new Color32(56, 182, 255, 255);

            // Back Button
            GameObject backBtnGO = new GameObject("Button_Back", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            backBtnGO.transform.SetParent(headerGO.transform, false);
            RectTransform backRt = backBtnGO.GetComponent<RectTransform>();
            backRt.anchoredPosition = new Vector2(-420, 0);
            backRt.sizeDelta = new Vector2(80, 80);
            Image backImg = backBtnGO.GetComponent<Image>();
            backImg.sprite = LoadSprite("back.png");
            backImg.color = Color.white;
            backImg.preserveAspect = true;
            AddButtonListener(backBtnGO.GetComponent<Button>(), uiManager.ShowWordList);

            // Title Header
            GameObject titleGO = new GameObject("Text_Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGO.transform.SetParent(headerGO.transform, false);
            RectTransform titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchoredPosition = Vector2.zero;
            titleRt.sizeDelta = new Vector2(500, 60);
            TextMeshProUGUI titleTmp = titleGO.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Kucing";
            titleTmp.fontSize = 44;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = Color.white;
            vidCtrl.txtHeaderTitle = titleTmp;

            // Video Player Container Box (Identik dengan Quiz)
            GameObject videoBoxGO = new GameObject("VideoPlayer_Container", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(VideoPlayer));
            videoBoxGO.transform.SetParent(panel.transform, false);
            RectTransform videoRt = videoBoxGO.GetComponent<RectTransform>();
            videoRt.anchoredPosition = new Vector2(0, 360);
            videoRt.sizeDelta = new Vector2(920, 500);

            VideoPlayer vp = videoBoxGO.GetComponent<VideoPlayer>();
            RawImage rawImg = videoBoxGO.GetComponent<RawImage>();
            rawImg.color = Color.black;

            vidCtrl.videoPlayer = vp;
            vidCtrl.videoRawImage = rawImg;

            // Info Card
            GameObject infoCardGO = new GameObject("Card_WordInfo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            infoCardGO.transform.SetParent(panel.transform, false);
            RectTransform infoRt = infoCardGO.GetComponent<RectTransform>();
            infoRt.anchoredPosition = new Vector2(0, -100);
            infoRt.sizeDelta = new Vector2(920, 320);
            infoCardGO.GetComponent<Image>().color = Color.white;

            if (catSprite != null)
            {
                GameObject iconGO = new GameObject("Image_Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGO.transform.SetParent(infoCardGO.transform, false);
                RectTransform iconRt = iconGO.GetComponent<RectTransform>();
                iconRt.anchoredPosition = new Vector2(-320, 0);
                iconRt.sizeDelta = new Vector2(200, 200);
                Image img = iconGO.GetComponent<Image>();
                img.sprite = catSprite; img.preserveAspect = true;
                vidCtrl.imgWordIcon = img;
            }

            GameObject wordTitleGO = new GameObject("Text_WordTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            wordTitleGO.transform.SetParent(infoCardGO.transform, false);
            RectTransform wordTitleRt = wordTitleGO.GetComponent<RectTransform>();
            wordTitleRt.anchoredPosition = new Vector2(50, 70);
            wordTitleRt.sizeDelta = new Vector2(500, 60);
            TextMeshProUGUI wordTitleTmp = wordTitleGO.GetComponent<TextMeshProUGUI>();
            wordTitleTmp.text = "Kucing";
            wordTitleTmp.fontSize = 40;
            wordTitleTmp.fontStyle = FontStyles.Bold;
            wordTitleTmp.color = new Color32(20, 45, 75, 255);
            vidCtrl.txtWordTitle = wordTitleTmp;

            GameObject descGO = new GameObject("Text_Description", typeof(RectTransform), typeof(TextMeshProUGUI));
            descGO.transform.SetParent(infoCardGO.transform, false);
            RectTransform descRt = descGO.GetComponent<RectTransform>();
            descRt.anchoredPosition = new Vector2(50, -30);
            descRt.sizeDelta = new Vector2(500, 140);
            TextMeshProUGUI descTmp = descGO.GetComponent<TextMeshProUGUI>();
            descTmp.text = "Kucing adalah hewan peliharaan yang lucu. Gerakan isyaratnya memperagakan kumis kucing di pipi.";
            descTmp.fontSize = 26;
            descTmp.color = new Color32(100, 120, 140, 255);
            vidCtrl.txtDescription = descTmp;

            // Action Button: Lihat Model 3D (AR)
            GameObject btnAR = new GameObject("Button_LihatModelAR", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnAR.transform.SetParent(panel.transform, false);
            RectTransform arRt = btnAR.GetComponent<RectTransform>();
            arRt.anchoredPosition = new Vector2(0, -380);
            arRt.sizeDelta = new Vector2(920, 120);
            Image imgAR = btnAR.GetComponent<Image>();
            imgAR.sprite = null;
            imgAR.color = new Color32(56, 182, 255, 255);
            AddButtonListener(btnAR.GetComponent<Button>(), uiManager.ShowAROverlay);
            vidCtrl.btnViewAR = btnAR.GetComponent<Button>();

            GameObject arTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            arTxtGO.transform.SetParent(btnAR.transform, false);
            RectTransform arTxtRt = arTxtGO.GetComponent<RectTransform>();
            arTxtRt.offsetMin = Vector2.zero; arTxtRt.offsetMax = Vector2.zero;
            arTxtRt.anchorMin = Vector2.zero; arTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI arTmp = arTxtGO.GetComponent<TextMeshProUGUI>();
            arTmp.text = "Lihat Model 3D (AR)";
            arTmp.fontSize = 36;
            arTmp.fontStyle = FontStyles.Bold;
            arTmp.alignment = TextAlignmentOptions.Center;
            arTmp.color = Color.white;

            CreateBottomNavbar(panel.transform, iconBeranda, iconProfil, true, uiManager);

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(vidCtrl);
#endif

            return panel;
        }

        // --- 10. REWARD POPUP ---
        private static GameObject BuildRewardPopup(Transform parent, Sprite starSprite, Sprite confettiSprite, UIManager uiManager)
        {
            GameObject panel = CreateEmptyPanel(parent, "Popup_Reward", new Color32(0, 0, 0, 160));

            GameObject cardGO = new GameObject("Modal_Container", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            cardGO.transform.SetParent(panel.transform, false);
            RectTransform cardRt = cardGO.GetComponent<RectTransform>();
            cardRt.anchoredPosition = Vector2.zero;
            cardRt.sizeDelta = new Vector2(850, 750);
            cardGO.GetComponent<Image>().color = Color.white;

            if (starSprite != null)
            {
                GameObject starGO = new GameObject("Image_BigStar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                starGO.transform.SetParent(cardGO.transform, false);
                RectTransform starRt = starGO.GetComponent<RectTransform>();
                starRt.anchoredPosition = new Vector2(0, 180);
                starRt.sizeDelta = new Vector2(180, 180);
                Image img = starGO.GetComponent<Image>();
                img.sprite = starSprite; img.preserveAspect = true;
            }

            GameObject headGO = new GameObject("Text_Headline", typeof(RectTransform), typeof(TextMeshProUGUI));
            headGO.transform.SetParent(cardGO.transform, false);
            RectTransform headRt = headGO.GetComponent<RectTransform>();
            headRt.anchoredPosition = new Vector2(0, 40);
            headRt.sizeDelta = new Vector2(700, 70);
            TextMeshProUGUI headTmp = headGO.GetComponent<TextMeshProUGUI>();
            headTmp.text = "Hebat Sekali!";
            headTmp.fontSize = 48;
            headTmp.fontStyle = FontStyles.Bold;
            headTmp.alignment = TextAlignmentOptions.Center;
            headTmp.color = new Color32(20, 45, 75, 255);

            GameObject subGO = new GameObject("Text_Sub", typeof(RectTransform), typeof(TextMeshProUGUI));
            subGO.transform.SetParent(cardGO.transform, false);
            RectTransform subRt = subGO.GetComponent<RectTransform>();
            subRt.anchoredPosition = new Vector2(0, -20);
            subRt.sizeDelta = new Vector2(700, 50);
            TextMeshProUGUI subTmp = subGO.GetComponent<TextMeshProUGUI>();
            subTmp.text = "Kamu mendapatkan 1 bintang";
            subTmp.fontSize = 28;
            subTmp.alignment = TextAlignmentOptions.Center;
            subTmp.color = new Color32(100, 120, 140, 255);

            GameObject totalGO = new GameObject("Badge_TotalStars", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            totalGO.transform.SetParent(cardGO.transform, false);
            RectTransform totalRt = totalGO.GetComponent<RectTransform>();
            totalRt.anchoredPosition = new Vector2(0, -80);
            totalRt.sizeDelta = new Vector2(360, 60);
            totalGO.GetComponent<Image>().color = new Color32(235, 245, 255, 255);

            GameObject totalTxt = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            totalTxt.transform.SetParent(totalGO.transform, false);
            RectTransform totalTxtRt = totalTxt.GetComponent<RectTransform>();
            totalTxtRt.anchorMin = Vector2.zero; totalTxtRt.anchorMax = Vector2.one;
            totalTxtRt.offsetMin = Vector2.zero; totalTxtRt.offsetMax = Vector2.zero;
            TextMeshProUGUI totalTmp = totalTxt.GetComponent<TextMeshProUGUI>();
            totalTmp.text = "Total: 1 Bintang";
            totalTmp.fontSize = 26; totalTmp.fontStyle = FontStyles.Bold;
            totalTmp.alignment = TextAlignmentOptions.Center; totalTmp.color = new Color32(20, 45, 75, 255);

            GameObject btnLanjut = new GameObject("Button_Lanjut", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnLanjut.transform.SetParent(cardGO.transform, false);
            RectTransform lanjutRt = btnLanjut.GetComponent<RectTransform>();
            lanjutRt.anchoredPosition = new Vector2(0, -180);
            lanjutRt.sizeDelta = new Vector2(650, 100);
            Image imgLanjut = btnLanjut.GetComponent<Image>();
            imgLanjut.sprite = null;
            imgLanjut.color = new Color32(255, 204, 0, 255);
            AddButtonListener(btnLanjut.GetComponent<Button>(), uiManager.ShowHome);

            GameObject lanjutTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            lanjutTxtGO.transform.SetParent(btnLanjut.transform, false);
            RectTransform lanjutTxtRt = lanjutTxtGO.GetComponent<RectTransform>();
            lanjutTxtRt.offsetMin = Vector2.zero; lanjutTxtRt.offsetMax = Vector2.zero;
            lanjutTxtRt.anchorMin = Vector2.zero; lanjutTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI lanjutTmp = lanjutTxtGO.GetComponent<TextMeshProUGUI>();
            lanjutTmp.text = "Lanjut";
            lanjutTmp.fontSize = 32;
            lanjutTmp.fontStyle = FontStyles.Bold;
            lanjutTmp.alignment = TextAlignmentOptions.Center;
            lanjutTmp.color = new Color32(20, 45, 75, 255);

            GameObject btnHome = new GameObject("Button_KembaliBeranda", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnHome.transform.SetParent(cardGO.transform, false);
            RectTransform homeRt = btnHome.GetComponent<RectTransform>();
            homeRt.anchoredPosition = new Vector2(0, -290);
            homeRt.sizeDelta = new Vector2(650, 100);
            Image imgHome = btnHome.GetComponent<Image>();
            imgHome.sprite = null;
            imgHome.color = new Color32(56, 182, 255, 255);
            AddButtonListener(btnHome.GetComponent<Button>(), uiManager.ShowHome);

            GameObject homeTxtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            homeTxtGO.transform.SetParent(btnHome.transform, false);
            RectTransform homeTxtRt = homeTxtGO.GetComponent<RectTransform>();
            homeTxtRt.offsetMin = Vector2.zero; homeTxtRt.offsetMax = Vector2.zero;
            homeTxtRt.anchorMin = Vector2.zero; homeTxtRt.anchorMax = Vector2.one;
            TextMeshProUGUI homeTmp = homeTxtGO.GetComponent<TextMeshProUGUI>();
            homeTmp.text = "Kembali ke Beranda";
            homeTmp.fontSize = 32;
            homeTmp.fontStyle = FontStyles.Bold;
            homeTmp.alignment = TextAlignmentOptions.Center;
            homeTmp.color = Color.white;

            return panel;
        }
    }
}
#endif
