using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CategoryPanelController : MonoBehaviour
{
    [System.Serializable]
    public class AnimalCardData
    {
        [Header("Data")]
        public string animalName = "Kucing";
        public Sprite animalIcon;
        public bool isLocked = false;

        [Header("Navigation")]
        public bool openSceneOnClick = false;
        public string targetSceneName = "";
        public GameObject targetPanel;

        [Header("Colors")]
        public Color cardColor = Color.white;
        public Color titleColor = new Color(0.09f, 0.20f, 0.30f);
        public Color lockedTitleColor = new Color(0.45f, 0.55f, 0.65f);
    }

    [System.Serializable]
    public class AnimalCardView
    {
        [Header("Root")]
        public Button button;
        public Image background;

        [Header("Content")]
        public Image iconImage;
        public TMP_Text titleText;
        public GameObject lockIcon;
    }

    [Header("Header")]
    public TMP_Text titleText;
    public TMP_Text starCountText;
    public Button backButton;

    [Header("Top Buttons")]
    public Button kameraARButton;
    public Button mulaiKuisButton;

    [Header("Panels")]
    public GameObject homePanel;
    public GameObject categoryPanel;
    public GameObject videoPanel;
    public GameObject quizPanel;

    [Header("Scenes")]
    public string arSceneName = "ARScene";
    public string quizSceneName = "";
    public string homeSceneName = "HomeScene";
    public bool useSceneForQuiz = false;

    [Header("Category Data")]
    public string categoryName = "Hewan";
    public int totalStars = 12;

    [Header("Animal Cards")]
    public AnimalCardView kucingCard;
    public AnimalCardData kucingData = new AnimalCardData { animalName = "Kucing" };

    public AnimalCardView anjingCard;
    public AnimalCardData anjingData = new AnimalCardData { animalName = "Anjing" };

    public AnimalCardView rusaCard;
    public AnimalCardData rusaData = new AnimalCardData { animalName = "Rusa" };

    public AnimalCardView harimauCard;
    public AnimalCardData harimauData = new AnimalCardData { animalName = "Harimau" };

    public AnimalCardView kudaCard;
    public AnimalCardData kudaData = new AnimalCardData { animalName = "Kuda" };

    public AnimalCardView ayamCard;
    public AnimalCardData ayamData = new AnimalCardData { animalName = "Ayam" };

    public static string SelectedCategory { get; private set; }
    public static string SelectedAnimal { get; private set; }

    void Start()
    {
        RefreshCategory();
        RegisterButtons();
    }

    public void RefreshCategory()
    {
        SelectedCategory = categoryName;

        if (titleText != null)
            titleText.text = categoryName;

        if (starCountText != null)
            starCountText.text = totalStars.ToString();

        SetupAnimalCard(kucingCard, kucingData);
        SetupAnimalCard(anjingCard, anjingData);
        SetupAnimalCard(rusaCard, rusaData);
        SetupAnimalCard(harimauCard, harimauData);
        SetupAnimalCard(kudaCard, kudaData);
        SetupAnimalCard(ayamCard, ayamData);
    }

    void RegisterButtons()
    {
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(BackToHome);
        }

        if (kameraARButton != null)
        {
            kameraARButton.onClick.RemoveAllListeners();
            kameraARButton.onClick.AddListener(OpenARScene);
        }

        if (mulaiKuisButton != null)
        {
            mulaiKuisButton.onClick.RemoveAllListeners();
            mulaiKuisButton.onClick.AddListener(OpenQuiz);
        }
    }

    void SetupAnimalCard(AnimalCardView view, AnimalCardData data)
    {
        if (view == null || data == null) return;

        if (view.background != null)
            view.background.color = data.cardColor;

        if (view.iconImage != null)
        {
            view.iconImage.sprite = data.animalIcon;
            view.iconImage.enabled = data.animalIcon != null;
        }

        if (view.titleText != null)
        {
            view.titleText.text = data.animalName;
            view.titleText.color = data.isLocked ? data.lockedTitleColor : data.titleColor;
        }

        if (view.lockIcon != null)
            view.lockIcon.SetActive(data.isLocked);

        if (view.button != null)
        {
            view.button.onClick.RemoveAllListeners();
            view.button.interactable = !data.isLocked;

            if (!data.isLocked)
                view.button.onClick.AddListener(() => OpenAnimal(data));
        }
    }

    void OpenAnimal(AnimalCardData data)
    {
        SelectedCategory = categoryName;
        SelectedAnimal = data.animalName;

        if (data.openSceneOnClick && !string.IsNullOrEmpty(data.targetSceneName))
        {
            SceneManager.LoadScene(data.targetSceneName);
            return;
        }

        if (data.targetPanel != null)
        {
            if (categoryPanel != null) categoryPanel.SetActive(false);
            data.targetPanel.SetActive(true);
            return;
        }

        if (videoPanel != null)
        {
            if (categoryPanel != null) categoryPanel.SetActive(false);
            videoPanel.SetActive(true);
        }
    }

    public void OpenARScene()
    {
        SelectedCategory = categoryName;

        if (!string.IsNullOrEmpty(arSceneName))
            SceneManager.LoadScene(arSceneName);
    }

    public void OpenQuiz()
    {
        SelectedCategory = categoryName;

        if (useSceneForQuiz && !string.IsNullOrEmpty(quizSceneName))
        {
            SceneManager.LoadScene(quizSceneName);
            return;
        }

        if (quizPanel != null)
        {
            if (categoryPanel != null) categoryPanel.SetActive(false);
            quizPanel.SetActive(true);
        }
    }

    public void BackToHome()
    {
        if (homePanel != null && categoryPanel != null)
        {
            categoryPanel.SetActive(false);
            homePanel.SetActive(true);
            return;
        }

        if (!string.IsNullOrEmpty(homeSceneName))
            SceneManager.LoadScene(homeSceneName);
    }
}
