using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class HomePanelController : MonoBehaviour
{
    [System.Serializable]
    public class CategoryCardData
    {
        [Header("Data")]
        public string categoryName = "Hewan";
        public string levelLabel = "Level 1";
        [Range(0f, 1f)] public float progress = 0f;
        public bool isLocked = false;
        public Sprite icon;

        [Header("Navigation")]
        public bool openSceneOnClick = false;
        public string targetSceneName = "";
        public GameObject targetPanel;

        [Header("Colors")]
        public Color cardColor = Color.white;
        public Color titleColor = new Color(0.09f, 0.20f, 0.30f);
        public Color levelBadgeColor = new Color(0.20f, 0.55f, 1f);
        public Color levelTextColor = Color.white;
        public Color progressColor = new Color(1f, 0.83f, 0.20f);
    }

    [System.Serializable]
    public class CategoryCardView
    {
        [Header("Root")]
        public Button button;
        public Image background;

        [Header("Content")]
        public Image iconImage;
        public TMP_Text titleText;
        public TMP_Text levelText;
        public Image levelBadgeBackground;
        public Image progressFill;
        public GameObject lockIcon;
    }

    [Header("Greeting")]
    public TMP_Text greetingText;
    public TMP_Text subtitleText;
    public TMP_Text starCountText;

    [Header("Greeting Data")]
    public string userName = "Aisyah";
    public int totalStars = 12;

    [Header("Category Cards")]
    public CategoryCardView hewanCard;
    public CategoryCardData hewanData = new CategoryCardData
    {
        categoryName = "Hewan",
        levelLabel = "Level 2",
        progress = 0.45f,
        isLocked = false,
        cardColor = new Color(0.87f, 0.95f, 1f),
        levelBadgeColor = new Color(0.20f, 0.55f, 1f),
        progressColor = new Color(1f, 0.83f, 0.20f),
        openSceneOnClick = false
    };

    public CategoryCardView buahCard;
    public CategoryCardData buahData = new CategoryCardData
    {
        categoryName = "Buah",
        levelLabel = "Level 1",
        progress = 0.9f,
        isLocked = false,
        cardColor = new Color(1f, 0.89f, 0.94f),
        levelBadgeColor = new Color(0.27f, 0.79f, 0.49f),
        progressColor = new Color(0.27f, 0.79f, 0.49f),
        openSceneOnClick = false
    };

    public CategoryCardView alatCard;
    public CategoryCardData alatData = new CategoryCardData
    {
        categoryName = "Alat",
        levelLabel = "Terkunci",
        progress = 0f,
        isLocked = true,
        cardColor = new Color(1f, 0.96f, 0.83f),
        titleColor = new Color(0.45f, 0.55f, 0.65f),
        levelBadgeColor = new Color(0.82f, 0.82f, 0.82f),
        levelTextColor = new Color(0.45f, 0.55f, 0.65f),
        progressColor = new Color(0.82f, 0.82f, 0.82f),
        openSceneOnClick = false
    };

    [Header("Panel Navigation")]
    public GameObject homePanel;
    public GameObject categoryPanel;
    public string categorySceneName = "";

    void Start()
    {
        RefreshHome();
    }

    public void RefreshHome()
    {
        if (greetingText != null)
            greetingText.text = "Halo, " + userName + "!";

        if (subtitleText != null)
            subtitleText.text = "Ayo belajar isyarat hari ini!";

        if (starCountText != null)
            starCountText.text = totalStars.ToString();

        SetupCard(hewanCard, hewanData);
        SetupCard(buahCard, buahData);
        SetupCard(alatCard, alatData);
    }

    void SetupCard(CategoryCardView view, CategoryCardData data)
    {
        if (view == null || data == null) return;

        if (view.background != null)
            view.background.color = data.cardColor;

        if (view.iconImage != null)
        {
            view.iconImage.sprite = data.icon;
            view.iconImage.enabled = data.icon != null;
        }

        if (view.titleText != null)
        {
            view.titleText.text = data.categoryName;
            view.titleText.color = data.isLocked ? new Color(0.45f, 0.55f, 0.65f) : data.titleColor;
        }

        if (view.levelText != null)
        {
            view.levelText.text = data.levelLabel;
            view.levelText.color = data.levelTextColor;
        }

        if (view.levelBadgeBackground != null)
            view.levelBadgeBackground.color = data.levelBadgeColor;

        if (view.progressFill != null)
        {
            view.progressFill.fillAmount = data.progress;
            view.progressFill.color = data.progressColor;
        }

        if (view.lockIcon != null)
            view.lockIcon.SetActive(data.isLocked);

        if (view.button != null)
        {
            view.button.onClick.RemoveAllListeners();
            view.button.interactable = !data.isLocked;

            if (!data.isLocked)
                view.button.onClick.AddListener(() => OpenCategory(data));
        }
    }

    void OpenCategory(CategoryCardData data)
    {
        if (data.openSceneOnClick && !string.IsNullOrEmpty(data.targetSceneName))
        {
            SceneManager.LoadScene(data.targetSceneName);
            return;
        }

        if (data.targetPanel != null)
        {
            if (homePanel != null) homePanel.SetActive(false);
            data.targetPanel.SetActive(true);
            return;
        }

        if (!string.IsNullOrEmpty(categorySceneName))
        {
            SceneManager.LoadScene(categorySceneName);
            return;
        }

        if (homePanel != null && categoryPanel != null)
        {
            homePanel.SetActive(false);
            categoryPanel.SetActive(true);
        }
    }

    public void OpenARScene(string arSceneName)
    {
        if (!string.IsNullOrEmpty(arSceneName))
            SceneManager.LoadScene(arSceneName);
    }
}
