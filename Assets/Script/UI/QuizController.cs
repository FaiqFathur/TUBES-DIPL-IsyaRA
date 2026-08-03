using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

namespace IsyaRA.UI
{
    [System.Serializable]
    public class QuizQuestionData
    {
        public string videoName;
        public string questionText;
        public string optionAName;
        public Sprite optionASprite;
        public string optionBName;
        public Sprite optionBSprite;
        public string optionCName;
        public Sprite optionCSprite;
        public int correctOptionIndex; // 0 for A, 1 for B, 2 for C
    }

    public class QuizController : MonoBehaviour
    {
        [Header("UI Header Progress")]
        [SerializeField] public TextMeshProUGUI txtProgress;
        [SerializeField] public TextMeshProUGUI txtQuestion;

        [Header("Video Player")]
        [SerializeField] public VideoPlayer videoPlayer;
        [SerializeField] public RawImage videoRawImage;

        [Header("Options")]
        [SerializeField] public Button btnOptionA;
        [SerializeField] public Button btnOptionB;
        [SerializeField] public Button btnOptionC;

        [Header("Option Card Background Images")]
        [SerializeField] public Image imgOptionA;
        [SerializeField] public Image imgOptionB;
        [SerializeField] public Image imgOptionC;
        [SerializeField] public Image imgBorderOptionA;
        [SerializeField] public Image imgBorderOptionB;
        [SerializeField] public Image imgBorderOptionC;
        [SerializeField] public Image imgIconA;
        [SerializeField] public Image imgIconB;
        [SerializeField] public Image imgIconC;
        [SerializeField] public TextMeshProUGUI txtTitleA;
        [SerializeField] public TextMeshProUGUI txtTitleB;
        [SerializeField] public TextMeshProUGUI txtTitleC;

        [Header("Action Buttons")]
        [SerializeField] public Button btnLanjut;
        [SerializeField] public Button btnCobaLagi;

        [Header("Quiz Questions Sequence")]
        public List<QuizQuestionData> questions = new List<QuizQuestionData>();

        private int currentQuestionIndex = 0;
        private RenderTexture renderTexture;

        // Palet Figma (border/outline: normal / benar / salah)
        private Color _normalOutline = new Color32(217, 239, 255, 255); // #D9EFFF
        private Color _correctOutline = new Color32(76, 175, 80, 255);   // #4CAF50
        private Color _wrongOutline   = new Color32(255, 107, 138, 255); // #FF6B8A

        private Color colorNormalBg = Color.white;
        private Color colorNormalText = new Color32(26, 58, 92, 255);    // #1A3A5C

        private Color colorCorrectBg = new Color32(232, 245, 233, 255);  // #E8F5E9
        private Color colorCorrectText = new Color32(46, 125, 50, 255);  // #2E7D32

        private Color colorWrongBg = new Color32(255, 240, 243, 255);    // #FFF0F3
        private Color colorWrongText = new Color32(255, 107, 138, 255);  // #FF6B8A

        private void Start()
        {
            SetupButtonListeners();
        }

        private void OnEnable()
        {
            SetupButtonListeners();
            currentQuestionIndex = 0;
            LoadQuestion(currentQuestionIndex);
        }

        public void SetupButtonListeners()
        {
            if (btnOptionA != null) { btnOptionA.onClick.RemoveAllListeners(); btnOptionA.onClick.AddListener(() => OnOptionClicked(0)); }
            if (btnOptionB != null) { btnOptionB.onClick.RemoveAllListeners(); btnOptionB.onClick.AddListener(() => OnOptionClicked(1)); }
            if (btnOptionC != null) { btnOptionC.onClick.RemoveAllListeners(); btnOptionC.onClick.AddListener(() => OnOptionClicked(2)); }
            if (btnLanjut != null) { btnLanjut.onClick.RemoveAllListeners(); btnLanjut.onClick.AddListener(NextQuestion); }
            if (btnCobaLagi != null) { btnCobaLagi.onClick.RemoveAllListeners(); btnCobaLagi.onClick.AddListener(ResetQuizState); }
        }

        private void OnDisable()
        {
            if (videoPlayer != null)
            {
                videoPlayer.prepareCompleted -= OnVideoPrepared;
                if (videoPlayer.isPlaying)
                {
                    videoPlayer.Stop();
                }
            }
        }

        public void LoadQuestion(int index)
        {
            if (questions == null || questions.Count == 0) return;

            if (index < 0 || index >= questions.Count)
            {
                UIManager.Instance.ShowRewardPopup(true);
                return;
            }

            currentQuestionIndex = index;
            QuizQuestionData q = questions[currentQuestionIndex];

            if (txtProgress != null)
            {
                txtProgress.text = $"{currentQuestionIndex + 1} / {questions.Count}";
            }

            if (txtQuestion != null) txtQuestion.text = q.questionText;

            if (txtTitleA != null) txtTitleA.text = q.optionAName;
            if (txtTitleB != null) txtTitleB.text = q.optionBName;
            if (txtTitleC != null) txtTitleC.text = q.optionCName;

            if (imgIconA != null && q.optionASprite != null) imgIconA.sprite = q.optionASprite;
            if (imgIconB != null && q.optionBSprite != null) imgIconB.sprite = q.optionBSprite;
            if (imgIconC != null && q.optionCSprite != null) imgIconC.sprite = q.optionCSprite;

            ResetCardColors();

            if (btnLanjut != null) btnLanjut.gameObject.SetActive(false);
            if (btnCobaLagi != null) btnCobaLagi.gameObject.SetActive(false);

            EnableOptions(true);

            PlayVideo(q.videoName);
        }

        public void PlayVideo(string videoFileName)
        {
            if (videoPlayer == null) return;

            if (renderTexture == null)
            {
                renderTexture = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
                renderTexture.Create();
            }

            videoPlayer.Stop();
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = renderTexture;

            if (videoRawImage != null)
            {
                videoRawImage.texture = renderTexture;
                videoRawImage.color = Color.white;
            }

            VideoClip clip = Resources.Load<VideoClip>("Videos/" + videoFileName);
            if (clip != null)
            {
                videoPlayer.source = VideoSource.VideoClip;
                videoPlayer.clip = clip;
            }
            else
            {
                string fullPath = Path.Combine(Application.dataPath, "Resources/Videos/" + videoFileName + ".mp4");
                if (File.Exists(fullPath))
                {
                    videoPlayer.source = VideoSource.Url;
                    videoPlayer.url = "file://" + fullPath.Replace("\\", "/");
                }
                else
                {
                    Debug.LogError($"[Quiz] Video NOT found for: {videoFileName}");
                    return;
                }
            }

            videoPlayer.isLooping = true;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;

            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.Prepare();
        }

        private void OnVideoPrepared(VideoPlayer vp)
        {
            if (vp != null)
            {
                vp.Play();
            }
        }

        private void ResetCardColors()
        {
            SetCardState(0, colorNormalBg, colorNormalText);
            SetCardState(1, colorNormalBg, colorNormalText);
            SetCardState(2, colorNormalBg, colorNormalText);
        }

        public void ResetQuizState()
        {
            LoadQuestion(currentQuestionIndex);
        }

        private void EnableOptions(bool enable)
        {
            if (btnOptionA != null) btnOptionA.interactable = enable;
            if (btnOptionB != null) btnOptionB.interactable = enable;
            if (btnOptionC != null) btnOptionC.interactable = enable;
        }

        public void OnOptionClicked(int optionIndex)
        {
            QuizQuestionData q = questions[currentQuestionIndex];
            EnableOptions(false);

            if (optionIndex == q.correctOptionIndex)
            {
                SetCardState(optionIndex, colorCorrectBg, colorCorrectText);
                if (btnLanjut != null) btnLanjut.gameObject.SetActive(true);
                if (btnCobaLagi != null) btnCobaLagi.gameObject.SetActive(false);

                if (ProgressManager.Instance != null)
                {
                    ProgressManager.Instance.AddQuizCompleted(1);
                }
            }
            else
            {
                SetCardState(optionIndex, colorWrongBg, colorWrongText);
                SetCardState(q.correctOptionIndex, colorCorrectBg, colorCorrectText);
                if (btnCobaLagi != null) btnCobaLagi.gameObject.SetActive(true);
                if (btnLanjut != null) btnLanjut.gameObject.SetActive(false);
            }
        }

        public void NextQuestion()
        {
            if (currentQuestionIndex + 1 < questions.Count)
            {
                LoadQuestion(currentQuestionIndex + 1);
            }
            else
            {
                UIManager.Instance.ShowRewardPopup(true);
            }
        }

        private void SetCardState(int index, Color bgColor, Color textColor)
        {
            Image cardImg = index == 0 ? imgOptionA : (index == 1 ? imgOptionB : imgOptionC);
            TextMeshProUGUI txtTitle = index == 0 ? txtTitleA : (index == 1 ? txtTitleB : txtTitleC);
            Image borderImg = index == 0 ? imgBorderOptionA : (index == 1 ? imgBorderOptionB : imgBorderOptionC);

            if (cardImg != null)
            {
                cardImg.color = bgColor;
            }

            if (borderImg != null)
            {
                if (bgColor == colorCorrectBg) borderImg.color = _correctOutline;
                else if (bgColor == colorWrongBg) borderImg.color = _wrongOutline;
                else borderImg.color = _normalOutline;
            }

            if (txtTitle != null)
            {
                txtTitle.color = textColor;
            }
        }
    }
}