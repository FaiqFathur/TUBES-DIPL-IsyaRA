using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace IsyaRA.UI
{
    public class ProgressManager : MonoBehaviour
    {
        public static ProgressManager Instance { get; private set; }

        private const string KEY_QUIZ_COMPLETED = "IsyaRA_QuizCompletedCount"; // Max 5
        private const string KEY_AR_SCANNED = "IsyaRA_ARScannedCount";         // Max 6
        private const string KEY_TOTAL_STARS = "IsyaRA_TotalStars";

        [Header("Home Category Card Progress UI")]
        [SerializeField] public RectTransform fillBarHewan; // Inner Blue Fill Bar
        [SerializeField] public TextMeshProUGUI txtLevelHewan;
        [SerializeField] public TextMeshProUGUI txtHeaderStars;

        [Header("Profile Stats UI")]
        [SerializeField] public TextMeshProUGUI txtProfileLevels;
        [SerializeField] public TextMeshProUGUI txtProfileStars;
        [SerializeField] public TextMeshProUGUI txtProfileWords;
        [Header("Profile Progress Cards UI")]
        [SerializeField] public RectTransform fillBarProgHewan;
        [SerializeField] public TextMeshProUGUI txtProgHewanSub;
        [SerializeField] public Image imgProgHewanStatus;

        [SerializeField] public RectTransform fillBarProgBuah;
        [SerializeField] public TextMeshProUGUI txtProgBuahSub;
        [SerializeField] public Image imgProgBuahStatus;

        [SerializeField] public RectTransform fillBarProgAlat;
        [SerializeField] public TextMeshProUGUI txtProgAlatSub;
        [SerializeField] public Image imgProgAlatStatus;

        [SerializeField] public Sprite spriteTrophy;
        [SerializeField] public Sprite spriteStar;
        [SerializeField] public Sprite spriteLock;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            RefreshUI();
        }

        public int GetQuizCompletedCount()
        {
            return PlayerPrefs.GetInt(KEY_QUIZ_COMPLETED, 0);
        }

        public int GetARScannedCount()
        {
            return PlayerPrefs.GetInt(KEY_AR_SCANNED, 0);
        }

        public int GetTotalStars()
        {
            return PlayerPrefs.GetInt(KEY_TOTAL_STARS, 0);
        }

        public void AddQuizCompleted(int count = 1)
        {
            int current = GetQuizCompletedCount();
            int updated = Mathf.Clamp(current + count, 0, 5);
            PlayerPrefs.SetInt(KEY_QUIZ_COMPLETED, updated);

            // Reward 1 Star
            AddStars(1);

            RefreshUI();
        }

        public void AddARScanned(int count = 1)
        {
            int current = GetARScannedCount();
            int updated = Mathf.Clamp(current + count, 0, 6);
            PlayerPrefs.SetInt(KEY_AR_SCANNED, updated);

            RefreshUI();
        }

        public void AddStars(int stars)
        {
            int current = GetTotalStars();
            PlayerPrefs.SetInt(KEY_TOTAL_STARS, current + stars);
            RefreshUI();
        }

        public float CalculateHewanPercentage()
        {
            int quizDone = GetQuizCompletedCount(); // max 5
            int arDone = GetARScannedCount();       // max 6
            int totalDone = quizDone + arDone;     // max 11

            return (float)totalDone / 11f; // 0.0 to 1.0 (0% to 100%)
        }

        public void RefreshUI()
        {
            float fillRatio = CalculateHewanPercentage();
            int percentage = Mathf.RoundToInt(fillRatio * 100f);

            // Update Progress Bar Fill on Card_Hewan
            if (fillBarHewan != null)
            {
                fillBarHewan.anchorMax = new Vector2(fillRatio, 1f);
            }
            if (txtLevelHewan != null)
            {
                txtLevelHewan.text = $"Level 1 ({percentage}%)";
            }

            // Update Profile Progress Cards
            if (txtProgHewanSub != null)
            {
                if (percentage >= 100)
                {
                    txtProgHewanSub.text = "Level 1 Selesai";
                    txtProgHewanSub.color = new Color32(50, 200, 50, 255);
                    if (fillBarProgHewan != null) 
                    {
                        fillBarProgHewan.anchorMax = new Vector2(1f, 1f);
                        if (fillBarProgHewan.TryGetComponent<Image>(out var img)) img.color = new Color32(50, 200, 50, 255);
                    }
                    if (imgProgHewanStatus != null && spriteTrophy != null) { imgProgHewanStatus.sprite = spriteTrophy; imgProgHewanStatus.color = Color.white; }
                }
                else
                {
                    txtProgHewanSub.text = $"Level 1 ({percentage}%)";
                    txtProgHewanSub.color = new Color32(100, 120, 140, 255);
                    if (fillBarProgHewan != null) 
                    {
                        fillBarProgHewan.anchorMax = new Vector2(fillRatio, 1f);
                        if (fillBarProgHewan.TryGetComponent<Image>(out var img)) img.color = new Color32(255, 204, 0, 255);
                    }
                    if (imgProgHewanStatus != null && spriteStar != null) { imgProgHewanStatus.sprite = spriteStar; imgProgHewanStatus.color = Color.white; }
                }
            }

            if (txtProgBuahSub != null)
            {
                if (percentage >= 100)
                {
                    txtProgBuahSub.text = "Level 2 (0%)";
                    txtProgBuahSub.color = new Color32(100, 120, 140, 255);
                    if (fillBarProgBuah != null) 
                    {
                        fillBarProgBuah.anchorMax = new Vector2(0f, 1f);
                        if (fillBarProgBuah.TryGetComponent<Image>(out var img)) img.color = new Color32(255, 204, 0, 255);
                    }
                    if (imgProgBuahStatus != null && spriteStar != null) { imgProgBuahStatus.sprite = spriteStar; imgProgBuahStatus.color = Color.white; }
                }
                else
                {
                    txtProgBuahSub.text = "Terkunci";
                    txtProgBuahSub.color = new Color32(180, 180, 180, 255);
                    if (fillBarProgBuah != null) 
                    {
                        fillBarProgBuah.anchorMax = new Vector2(0f, 1f);
                        if (fillBarProgBuah.TryGetComponent<Image>(out var img)) img.color = new Color32(230, 230, 230, 255);
                    }
                    if (imgProgBuahStatus != null && spriteLock != null) { imgProgBuahStatus.sprite = spriteLock; imgProgBuahStatus.color = Color.white; }
                }
            }

            if (txtProgAlatSub != null)
            {
                txtProgAlatSub.text = "Terkunci";
                txtProgAlatSub.color = new Color32(180, 180, 180, 255);
                if (fillBarProgAlat != null) fillBarProgAlat.anchorMax = new Vector2(0f, 1f);
                if (imgProgAlatStatus != null && spriteLock != null) { imgProgAlatStatus.sprite = spriteLock; imgProgAlatStatus.color = Color.white; }
            }

            // Update Star Counts
            int stars = GetTotalStars();
            if (txtHeaderStars != null) txtHeaderStars.text = stars.ToString();

            // Update Profile Stats
            if (txtProfileStars != null) txtProfileStars.text = stars.ToString();

            int wordsLearned = GetARScannedCount() + GetQuizCompletedCount();
            if (txtProfileWords != null) txtProfileWords.text = wordsLearned.ToString();

            int levelsCompleted = (percentage >= 100) ? 1 : 0;
            if (txtProfileLevels != null) txtProfileLevels.text = levelsCompleted.ToString();
        }

        [ContextMenu("Reset All Progress")]
        public void ResetProgress()
        {
            PlayerPrefs.DeleteKey(KEY_QUIZ_COMPLETED);
            PlayerPrefs.DeleteKey(KEY_AR_SCANNED);
            PlayerPrefs.DeleteKey(KEY_TOTAL_STARS);
            RefreshUI();
        }
    }
}
