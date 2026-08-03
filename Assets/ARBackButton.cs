using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public class ARBackButton : MonoBehaviour
{
    [SerializeField] private string homeSceneName = "HomeScene";

    private const string ReturnFlag = "ReturnToCategory";

    void Start()
    {
        EnsureEventSystem();
        Canvas canvas = CreateDedicatedCanvas();
        CreateBackButton(canvas.transform);
    }

    Canvas CreateDedicatedCanvas()
    {
        // Pakai canvas khusus supaya tidak ketabrak Canvas lain / object lama.
        GameObject old = GameObject.Find("ARBackCanvas");
        if (old != null) Destroy(old);

        GameObject canvasGO = new GameObject("ARBackCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    void CreateBackButton(Transform parent)
    {
        GameObject btnGO = new GameObject("BtnBackAR", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGO.transform.SetParent(parent, false);

        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(36f, -42f);
        rt.sizeDelta = new Vector2(128f, 128f);

        Image img = btnGO.GetComponent<Image>();
        img.color = new Color32(8, 24, 50, 245);
        img.raycastTarget = true;

        Button btn = btnGO.GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(ReturnToCategory);

        GameObject labelGO = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(btnGO.transform, false);

        RectTransform labelRt = labelGO.GetComponent<RectTransform>();
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = Vector2.zero;
        labelRt.offsetMax = Vector2.zero;

        TextMeshProUGUI label = labelGO.GetComponent<TextMeshProUGUI>();
        label.text = "<";
        label.fontSize = 62;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    void ReturnToCategory()
    {
        PlayerPrefs.SetInt(ReturnFlag, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(homeSceneName);
    }

    void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;

        GameObject esGO = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        esGO.AddComponent<InputSystemUIInputModule>();
#else
        esGO.AddComponent<StandaloneInputModule>();
#endif
    }
}
