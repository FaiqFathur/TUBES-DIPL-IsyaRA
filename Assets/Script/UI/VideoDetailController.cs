using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

namespace IsyaRA.UI
{
    public class VideoDetailController : MonoBehaviour
    {
        public static VideoDetailController Instance { get; private set; }

        [Header("Header UI")]
        [SerializeField] public TextMeshProUGUI txtHeaderTitle;
        [SerializeField] public Button btnBack;

        [Header("Video Player Components")]
        [SerializeField] public VideoPlayer videoPlayer;
        [SerializeField] public RawImage videoRawImage;

        [Header("Info Card Components")]
        [SerializeField] public TextMeshProUGUI txtWordTitle;
        [SerializeField] public TextMeshProUGUI txtDescription;
        [SerializeField] public Image imgWordIcon;

        [Header("Action Buttons")]
        [SerializeField] public Button btnViewAR; // Dipakai jadi tombol "Putar Ulang"

        private RenderTexture renderTexture;
        private string currentVideoFileName;

        private void Awake()
        {
            if (Instance == null) Instance = this;

            // Auto-cari VideoPlayer: di diri sendiri dulu, lalu ke children
            if (videoPlayer == null)
                videoPlayer = GetComponent<VideoPlayer>();
            if (videoPlayer == null)
                videoPlayer = GetComponentInChildren<VideoPlayer>(true);
            // Kalau masih null, buat baru di GameObject ini
            if (videoPlayer == null)
            {
                videoPlayer = gameObject.AddComponent<VideoPlayer>();
                Debug.Log("[VideoDetailController] VideoPlayer tidak ditemukan, otomatis dibuat.");
            }

            // Auto-cari RawImage untuk output video
            if (videoRawImage == null)
                videoRawImage = GetComponentInChildren<RawImage>(true);

            // Fallback bindings if references were lost during scene save
            if (txtHeaderTitle == null)
            {
                var tr = transform.Find("Header_TopBar/Text_Title");
                if (tr != null) txtHeaderTitle = tr.GetComponent<TextMeshProUGUI>();
            }
            if (txtWordTitle == null)
            {
                var tr = transform.Find("Card_WordInfo/Text_WordTitle");
                if (tr != null) txtWordTitle = tr.GetComponent<TextMeshProUGUI>();
            }
            if (txtDescription == null)
            {
                var tr = transform.Find("Card_WordInfo/Text_Description");
                if (tr != null) txtDescription = tr.GetComponent<TextMeshProUGUI>();
            }
            if (imgWordIcon == null)
            {
                var tr = transform.Find("Card_WordInfo/Image_Icon");
                if (tr != null) imgWordIcon = tr.GetComponent<Image>();
            }
        }

        private void Start()
        {
            // Auto-wire btnBack ke BackFromVideoDetail di UIManager
            if (btnBack != null)
            {
                btnBack.onClick.RemoveAllListeners();
                btnBack.onClick.AddListener(() =>
                {
                    if (UIManager.Instance != null)
                        UIManager.Instance.BackFromVideoDetail();
                    else
                        Debug.LogWarning("[VideoDetailController] UIManager.Instance null saat back diklik!");
                });
            }

            // Auto-wire tombol "Putar Ulang" (menggantikan Lihat Model 3D/AR)
            if (btnViewAR != null)
            {
                btnViewAR.onClick.RemoveAllListeners();
                btnViewAR.onClick.AddListener(ReplayVideo);
            }
        }

        /// <summary>Putar ulang video isyarat yang sedang tampil (Figma: "Putar Ulang").</summary>
        public void ReplayVideo()
        {
            if (!string.IsNullOrEmpty(currentVideoFileName))
            {
                PlayVideo(currentVideoFileName);
            }
            else if (txtWordTitle != null)
            {
                PlayVideo("bisindo_" + txtWordTitle.text.ToLower().Trim());
            }
        }

        private void OnDisable()
        {
            if (videoPlayer != null && videoPlayer.isPlaying)
            {
                videoPlayer.Stop();
            }
        }

        public void ShowWordDetail(string wordName, string videoFileName, string description)
        {
            if (txtHeaderTitle != null) txtHeaderTitle.text = wordName;
            if (txtWordTitle != null) txtWordTitle.text = wordName;
            if (txtDescription != null) txtDescription.text = description;

            // Load Icon Sprite
            Sprite icon = LoadSpriteForWord(wordName);
            if (imgWordIcon != null && icon != null)
            {
                imgWordIcon.sprite = icon;
                imgWordIcon.preserveAspect = true;
            }

            PlayVideo(videoFileName);
        }

        public void PlayVideo(string videoFileName)
        {
            if (videoPlayer == null)
            {
                Debug.LogError("[VideoDetailController] videoPlayer tidak ter-assign di Inspector!");
                return;
            }

            currentVideoFileName = videoFileName;

            // Buat/recreate RenderTexture biar video lama tidak kepakai
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }
            renderTexture = new RenderTexture(920, 500, 16, RenderTextureFormat.ARGB32);
            renderTexture.Create();

            videoPlayer.Stop();
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = renderTexture;

            if (videoRawImage != null)
            {
                videoRawImage.texture = renderTexture;
                videoRawImage.color = Color.white;
            }

            // Coba load dari Resources/Videos/ dulu
            VideoClip clip = Resources.Load<VideoClip>("Videos/" + videoFileName);
            if (clip != null)
            {
                Debug.Log($"[VideoDetailController] clip ditemukan: Videos/{videoFileName}");
                videoPlayer.source = VideoSource.VideoClip;
                videoPlayer.clip = clip;
                videoPlayer.isLooping = true;

                videoPlayer.prepareCompleted -= OnVideoPrepared;
                videoPlayer.prepareCompleted += OnVideoPrepared;
                videoPlayer.Prepare();
            }
            else
            {
                // Tidak ditemukan — pastikan file ada di: Assets/Resources/Videos/<videoFileName>.mp4
                Debug.LogError($"[VideoDetailController] ❌ Video tidak ditemukan: Assets/Resources/Videos/{videoFileName}.mp4\n" +
                               $"Pastikan file .mp4 ada di folder tersebut dan ter-import sebagai VideoClip.");
            }
        }

        private void OnVideoPrepared(VideoPlayer vp)
        {
            Debug.Log($"[VideoDetailController] 🎬 Video siap, mulai play: {currentVideoFileName}");
            vp.Play();
        }

        private Sprite LoadSpriteForWord(string wordName)
        {
            string lowerName = wordName.ToLower();
#if UNITY_EDITOR
            // Fallback path folder Assets/UI/Sprites/ (editor only)
            string path = "Assets/UI/Sprites/" + lowerName + ".png";
            Sprite editorSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (editorSprite != null) return editorSprite;
#endif
            // Runtime: sprite wajib di Assets/Resources/AnimalIcons/<nama>.png
            return Resources.Load<Sprite>("AnimalIcons/" + lowerName);
        }
    }
}