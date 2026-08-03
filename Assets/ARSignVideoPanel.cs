using TMPro;

using UnityEngine;

using UnityEngine.UI;

using UnityEngine.Video;



// Panel video isyarat BISINDO untuk mode AR (2 tahap):

// 1. Kartu kecil pojok kiri-bawah dengan tombol PLAY saat kartu ke-scan.

// 2. Klik PLAY -> layar penuh "Video Isyarat" muter videonya + tombol balik.

// Video di-load dari Resources/Videos/bisindo_<nama>.mp4 (pola sama kayak Quiz).

public class ARSignVideoPanel : MonoBehaviour

{

    [Tooltip("Ukuran kartu kecil saat muncul (width).")]

    public float panelWidth = 460f;

    [Tooltip("Ukuran kartu kecil saat muncul (height).")]

    public float panelHeight = 340f;



    // --- Kartu kecil (AR view) ---

    private GameObject panelRoot;

    private TextMeshProUGUI titleText;

    private TextMeshProUGUI hintText;

    private Button playButton;

    private Image playButtonImage;



    // --- Layar penuh "Video Isyarat" ---

    private GameObject fullscreenRoot;

    private RawImage videoOutput;

    private TextMeshProUGUI fullscreenTitle;

    private Image animalIcon;
    private TextMeshProUGUI nameText;
    private TextMeshProUGUI videoNameText;



    private VideoPlayer videoPlayer;

    private RenderTexture videoRenderTexture;

    private bool panelCreated = false;

    private string currentAnimal = "";



    void Start()

    {

        EnsurePanel();

        StopSignVideo();

    }



    void OnDestroy()

    {

        if (videoRenderTexture != null)

        {

            videoRenderTexture.Release();

            Destroy(videoRenderTexture);

        }

    }



    // Dipanggil dari ARImageSpawner saat kartu ke-detect.

    // Cuma nampilin kartu + tombol play (video gak langsung muter).

    public void PlaySignVideo(string animalName)

    {

        EnsurePanel();



        if (string.IsNullOrEmpty(animalName))

        {

            StopSignVideo();

            return;

        }



        currentAnimal = animalName;

        titleText.text = "Isyarat: " + animalName;

        hintText.text = "Klik play untuk lihat video isyarat";



        bool hasVideo = LoadClip(animalName) != null;

        if (hasVideo)

        {

            hintText.gameObject.SetActive(true);

            playButton.interactable = true;

            playButtonImage.color = new Color32(60, 180, 90, 255);

        }

        else

        {

            hintText.gameObject.SetActive(true);

            hintText.text = "Video belum tersedia";

            playButton.interactable = false;

            playButtonImage.color = new Color32(90, 90, 90, 255);

        }



        panelRoot.SetActive(true);

    }



    // Sembunyiin semua (kartu kecil + layar penuh), stop video.

    public void StopSignVideo()

    {

        if (videoPlayer != null)

            videoPlayer.Stop();



        if (panelRoot != null)

            panelRoot.SetActive(false);



        if (fullscreenRoot != null)

            fullscreenRoot.SetActive(false);

    }



    // ====== Layar penuh ======



    void OnPlayButtonClicked()

    {

        if (string.IsNullOrEmpty(currentAnimal)) return;

        if (LoadClip(currentAnimal) == null) return;



        EnsureVideoPlayer();

        OpenFullscreen();

        PlayCurrentVideo();

    }



    void OpenFullscreen()

    {

        if (videoOutput != null)

            videoOutput.texture = videoRenderTexture;



        fullscreenTitle.text = "Video Isyarat - " + currentAnimal;

        // Icon + info di bawah video
        string key = currentAnimal.ToLower().Trim();
        Sprite icon = Resources.Load<Sprite>("AnimalIcons/" + key);
        if (animalIcon != null)
        {
            if (icon != null)
            {
                animalIcon.sprite = icon;
                animalIcon.gameObject.SetActive(true);
            }
            else animalIcon.gameObject.SetActive(false);
        }
        if (nameText != null) nameText.text = currentAnimal;
        // (nama file video gak ditampilkan lagi)

        fullscreenRoot.SetActive(true);

    }



    void CloseFullscreen()

    {

        fullscreenRoot.SetActive(false);

        if (videoPlayer != null)

            videoPlayer.Stop();

    }



    void PlayCurrentVideo()

    {

        VideoClip clip = LoadClip(currentAnimal);

        if (clip == null) return;



        videoPlayer.clip = clip;

        videoPlayer.isLooping = true;

        videoPlayer.source = VideoSource.VideoClip;

        videoPlayer.Stop();

        videoPlayer.prepareCompleted -= OnVideoPrepared;

        videoPlayer.prepareCompleted += OnVideoPrepared;

        videoPlayer.Prepare();

    }



    void OnVideoPrepared(VideoPlayer vp)

    {

        vp.Play();

    }

    void OnVideoError(VideoPlayer vp, string message)
    {
        UnityEngine.Debug.LogError("[ARSignVideoPanel] Video error: " + message);
    }



    VideoClip LoadClip(string animalName)

    {

        string key = animalName.ToLower().Trim();

        VideoClip clip = Resources.Load<VideoClip>("Videos/bisindo_" + key);

        if (clip == null)

            clip = Resources.Load<VideoClip>("bisindo_" + key);

        return clip;

    }



    // ====== Setup UI ======



    void EnsurePanel()

    {

        if (panelCreated) return;

        panelCreated = true;



        EnsureMiniCard();

        EnsureFullscreen();

    }



    void EnsureMiniCard()

    {

        // Canvas khusus, biar gak ketabrak canvas lain di scene AR.

        GameObject old = GameObject.Find("ARSignVideoCanvas");

        if (old != null) Destroy(old);



        GameObject canvasGO = new GameObject("ARSignVideoCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = canvasGO.GetComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = 4990; // di bawah tombol back (5000)



        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1080, 1920);

        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        scaler.matchWidthOrHeight = 0.5f;



        // === Kartu kecil: pojok kiri-bawah ===

        panelRoot = new GameObject("SignVideoPanel", typeof(RectTransform), typeof(Image));

        panelRoot.transform.SetParent(canvasGO.transform, false);



        RectTransform prt = panelRoot.GetComponent<RectTransform>();

        prt.anchorMin = new Vector2(0.03f, 0.06f);

        prt.anchorMax = new Vector2(0.03f, 0.06f);

        prt.pivot = new Vector2(0f, 0f);

        prt.sizeDelta = new Vector2(panelWidth, panelHeight);



        Image pImg = panelRoot.GetComponent<Image>();

        pImg.color = new Color32(8, 24, 50, 235);

        pImg.raycastTarget = true;



        // === Title bar ===

        GameObject titleGO = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));

        titleGO.transform.SetParent(panelRoot.transform, false);



        RectTransform trt = titleGO.GetComponent<RectTransform>();

        trt.anchorMin = new Vector2(0f, 1f);

        trt.anchorMax = new Vector2(1f, 1f);

        trt.pivot = new Vector2(0.5f, 1f);

        trt.sizeDelta = new Vector2(0f, 40f);



        titleText = titleGO.GetComponent<TextMeshProUGUI>();

        titleText.text = "Isyarat BISINDO";

        titleText.fontSize = 26;

        titleText.fontStyle = FontStyles.Bold;

        titleText.color = new Color32(255, 220, 100, 255);

        titleText.alignment = TextAlignmentOptions.Center;

        titleText.raycastTarget = false;



        // === Tombol play (bulat, di tengah) ===

        GameObject playGO = new GameObject("PlayButton", typeof(RectTransform), typeof(Image), typeof(Button));

        playGO.transform.SetParent(panelRoot.transform, false);



        RectTransform prt2 = playGO.GetComponent<RectTransform>();

        prt2.anchorMin = new Vector2(0.5f, 0.48f);

        prt2.anchorMax = new Vector2(0.5f, 0.48f);

        prt2.pivot = new Vector2(0.5f, 0.5f);

        prt2.sizeDelta = new Vector2(150f, 150f);



        playButtonImage = playGO.GetComponent<Image>();

        playButtonImage.color = new Color32(60, 180, 90, 255);

        playButtonImage.raycastTarget = true;



        playButton = playGO.GetComponent<Button>();

        playButton.onClick.RemoveAllListeners();

        playButton.onClick.AddListener(OnPlayButtonClicked);



        GameObject playTxtGO = new GameObject("PlayIcon", typeof(RectTransform), typeof(TextMeshProUGUI));

        playTxtGO.transform.SetParent(playGO.transform, false);



        RectTransform ptxtRt = playTxtGO.GetComponent<RectTransform>();

        ptxtRt.anchorMin = Vector2.zero;

        ptxtRt.anchorMax = Vector2.one;

        ptxtRt.offsetMin = Vector2.zero;

        ptxtRt.offsetMax = Vector2.zero;



        TextMeshProUGUI playTxt = playTxtGO.GetComponent<TextMeshProUGUI>();

        playTxt.text = "▶";

        playTxt.fontSize = 80;

        playTxt.color = Color.white;

        playTxt.alignment = TextAlignmentOptions.Center;

        playTxt.raycastTarget = false;



        // === Hint text (di bawah tombol play) ===

        GameObject hintGO = new GameObject("Hint", typeof(RectTransform), typeof(TextMeshProUGUI));

        hintGO.transform.SetParent(panelRoot.transform, false);



        RectTransform hrt = hintGO.GetComponent<RectTransform>();

        hrt.anchorMin = new Vector2(0f, 0f);

        hrt.anchorMax = new Vector2(1f, 0f);

        hrt.pivot = new Vector2(0.5f, 0f);

        hrt.sizeDelta = new Vector2(0f, 34f);

        hrt.anchoredPosition = new Vector2(0f, 10f);



        hintText = hintGO.GetComponent<TextMeshProUGUI>();

        hintText.text = "Klik play untuk lihat video isyarat";

        hintText.fontSize = 20;

        hintText.color = new Color32(200, 220, 255, 255);

        hintText.alignment = TextAlignmentOptions.Center;

        hintText.raycastTarget = false;

    }



    void EnsureFullscreen()

    {

        // Canvas terpisah dengan sorting lebih tinggi biar nutup semua (termasuk tombol back AR).

        GameObject old = GameObject.Find("ARFullscreenVideoCanvas");

        if (old != null) Destroy(old);



        GameObject canvasGO = new GameObject("ARFullscreenVideoCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = canvasGO.GetComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = 5001;



        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1080, 1920);

        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        scaler.matchWidthOrHeight = 0.5f;



        // === Background fullscreen ===

        fullscreenRoot = new GameObject("FullscreenVideo", typeof(RectTransform), typeof(Image));

        fullscreenRoot.transform.SetParent(canvasGO.transform, false);



        RectTransform frt = fullscreenRoot.GetComponent<RectTransform>();

        frt.anchorMin = Vector2.zero;

        frt.anchorMax = Vector2.one;

        frt.offsetMin = Vector2.zero;

        frt.offsetMax = Vector2.zero;



        Image fImg = fullscreenRoot.GetComponent<Image>();

        fImg.color = new Color32(4, 12, 28, 255);

        fImg.raycastTarget = true;



        // === Title atas ===

        GameObject titleGO = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));

        titleGO.transform.SetParent(fullscreenRoot.transform, false);



        RectTransform trt = titleGO.GetComponent<RectTransform>();

        trt.anchorMin = new Vector2(0f, 1f);

        trt.anchorMax = new Vector2(1f, 1f);

        trt.pivot = new Vector2(0.5f, 1f);

        trt.anchoredPosition = new Vector2(0f, -36f);

        trt.sizeDelta = new Vector2(0f, 90f);



        fullscreenTitle = titleGO.GetComponent<TextMeshProUGUI>();

        fullscreenTitle.text = "Video Isyarat";

        fullscreenTitle.fontSize = 46;

        fullscreenTitle.fontStyle = FontStyles.Bold;

        fullscreenTitle.color = new Color32(255, 220, 100, 255);

        fullscreenTitle.alignment = TextAlignmentOptions.Center;

        fullscreenTitle.raycastTarget = false;



        // === Area video ===

        GameObject videoGO = new GameObject("VideoOutput", typeof(RectTransform), typeof(RawImage));

        videoGO.transform.SetParent(fullscreenRoot.transform, false);



        RectTransform vrt = videoGO.GetComponent<RectTransform>();

        vrt.anchorMin = new Vector2(0.04f, 0.24f);

        vrt.anchorMax = new Vector2(0.96f, 0.86f);

        vrt.offsetMin = Vector2.zero;

        vrt.offsetMax = Vector2.zero;



        videoOutput = videoGO.GetComponent<RawImage>();
        // PENTING: RawImage.color itu TINT (pengali) — harus putih biar video gak gelap!
        videoOutput.color = Color.white;
        videoOutput.raycastTarget = false;


        // === Hint (video belum tersedia) ===

        GameObject hintGO = new GameObject("Hint", typeof(RectTransform), typeof(TextMeshProUGUI));

        hintGO.transform.SetParent(videoGO.transform, false);



        RectTransform hrt = hintGO.GetComponent<RectTransform>();

        hrt.anchorMin = Vector2.zero;

        hrt.anchorMax = Vector2.one;

        hrt.offsetMin = Vector2.zero;

        hrt.offsetMax = Vector2.zero;



        TextMeshProUGUI hintText2 = hintGO.GetComponent<TextMeshProUGUI>();

        hintText2.text = "Video belum tersedia";

        hintText2.fontSize = 34;

        hintText2.color = new Color32(255, 140, 140, 255);

        hintText2.alignment = TextAlignmentOptions.Center;

        hintText2.raycastTarget = false;

        hintText2.gameObject.SetActive(false);



        // === Tombol balik (✕) pojok kiri-atas ===

        GameObject closeGO = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));

        closeGO.transform.SetParent(fullscreenRoot.transform, false);



        RectTransform crt = closeGO.GetComponent<RectTransform>();

        crt.anchorMin = new Vector2(0f, 1f);

        crt.anchorMax = new Vector2(0f, 1f);

        crt.pivot = new Vector2(0f, 1f);

        crt.anchoredPosition = new Vector2(30f, -30f);

        crt.sizeDelta = new Vector2(96f, 96f);



        Image cImg = closeGO.GetComponent<Image>();

        cImg.color = new Color32(200, 60, 60, 255);

        cImg.raycastTarget = true;



        Button cBtn = closeGO.GetComponent<Button>();

        cBtn.onClick.RemoveAllListeners();

        cBtn.onClick.AddListener(CloseFullscreen);



        GameObject xGO = new GameObject("X", typeof(RectTransform), typeof(TextMeshProUGUI));

        xGO.transform.SetParent(closeGO.transform, false);



        RectTransform xrt = xGO.GetComponent<RectTransform>();

        xrt.anchorMin = Vector2.zero;

        xrt.anchorMax = Vector2.one;

        xrt.offsetMin = Vector2.zero;

        xrt.offsetMax = Vector2.zero;



        TextMeshProUGUI xTxt = xGO.GetComponent<TextMeshProUGUI>();

        xTxt.text = "✕";

        xTxt.fontSize = 52;

        xTxt.color = Color.white;

        xTxt.alignment = TextAlignmentOptions.Center;

        xTxt.raycastTarget = false;




        // === Info bar bawah (icon + nama + nama video) ===
        GameObject infoGO = new GameObject("InfoBar", typeof(RectTransform), typeof(Image));
        infoGO.transform.SetParent(fullscreenRoot.transform, false);

        RectTransform irt = infoGO.GetComponent<RectTransform>();
        irt.anchorMin = new Vector2(0.04f, 0.03f);
        irt.anchorMax = new Vector2(0.96f, 0.22f);
        irt.offsetMin = Vector2.zero;
        irt.offsetMax = Vector2.zero;

        Image iImg = infoGO.GetComponent<Image>();
        iImg.color = new Color32(8, 24, 50, 235);
        iImg.raycastTarget = false;

        // Icon hewan
        GameObject iconGO = new GameObject("AnimalIcon", typeof(RectTransform), typeof(Image));
        iconGO.transform.SetParent(infoGO.transform, false);

        RectTransform icRt = iconGO.GetComponent<RectTransform>();
        icRt.anchorMin = new Vector2(0.5f, 0.5f);
        icRt.anchorMax = new Vector2(0.5f, 0.5f);
        icRt.pivot = new Vector2(0.5f, 0.5f);
        icRt.anchoredPosition = new Vector2(-190f, 0f);
        icRt.sizeDelta = new Vector2(120f, 120f);

        animalIcon = iconGO.GetComponent<Image>();
        animalIcon.color = Color.white;
        animalIcon.raycastTarget = false;

        // Nama hewan
        GameObject nameGO = new GameObject("AnimalName", typeof(RectTransform), typeof(TextMeshProUGUI));
        nameGO.transform.SetParent(infoGO.transform, false);

        RectTransform nmRt = nameGO.GetComponent<RectTransform>();
        nmRt.anchorMin = new Vector2(0.5f, 0.5f);
        nmRt.anchorMax = new Vector2(0.5f, 0.5f);
        nmRt.pivot = new Vector2(0f, 1f);
        nmRt.anchoredPosition = new Vector2(-60f, 12f);
        nmRt.sizeDelta = new Vector2(520f, 56f);

        nameText = nameGO.GetComponent<TextMeshProUGUI>();
        nameText.fontSize = 40;
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Left;
        nameText.raycastTarget = false;

        // Nama file video
        GameObject vidGO = new GameObject("VideoName", typeof(RectTransform), typeof(TextMeshProUGUI));
        vidGO.transform.SetParent(infoGO.transform, false);

        RectTransform vdRt = vidGO.GetComponent<RectTransform>();
        vdRt.anchorMin = new Vector2(0.5f, 0.5f);
        vdRt.anchorMax = new Vector2(0.5f, 0.5f);
        vdRt.pivot = new Vector2(0f, 0f);
        vdRt.anchoredPosition = new Vector2(-60f, -12f);
        vdRt.sizeDelta = new Vector2(520f, 40f);

        videoNameText = vidGO.GetComponent<TextMeshProUGUI>();
        videoNameText.fontSize = 24;
        videoNameText.color = new Color32(180, 200, 230, 255);
        videoNameText.alignment = TextAlignmentOptions.Left;
        videoNameText.raycastTarget = false;

        // File video gak ditampilkan (user minta cuma nama hewan aja).
        vidGO.SetActive(false);
        fullscreenRoot.SetActive(false);

    }



    void EnsureVideoPlayer()

    {

        if (videoPlayer != null) return;



        GameObject vpGO = new GameObject("SignVideoPlayer");

        vpGO.transform.SetParent(transform, false);



        videoPlayer = vpGO.AddComponent<VideoPlayer>();
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.playOnAwake = false;

        videoPlayer.renderMode = VideoRenderMode.RenderTexture;

        videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;

        videoPlayer.isLooping = true;

        videoPlayer.source = VideoSource.VideoClip;

        videoPlayer.waitForFirstFrame = true;



        if (videoRenderTexture == null)

            videoRenderTexture = new RenderTexture(1024, 576, 0, RenderTextureFormat.ARGB32);



        videoPlayer.targetTexture = videoRenderTexture;



        if (videoOutput != null)

            videoOutput.texture = videoRenderTexture;

    }

}

