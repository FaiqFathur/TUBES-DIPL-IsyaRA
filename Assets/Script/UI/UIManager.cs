using UnityEngine;
using UnityEngine.SceneManagement;

namespace IsyaRA.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        public static bool isReturningFromAR = false;

        [Header("Panels Reference")]
        public GameObject panelSplash;
        public GameObject panelOnboarding1;
        public GameObject panelOnboarding2;
        public GameObject panelHome;
        public GameObject panelProfile;
        public GameObject panelWordList;
        public GameObject panelQuiz;
        public GameObject panelAROverlay;
        public GameObject panelVideoDetail;
        public GameObject popupReward;

        private Coroutine splashCoroutine;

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
            // Clear any old PlayerPrefs flags to avoid getting stuck
            PlayerPrefs.DeleteKey("ReturnToCategory");
            PlayerPrefs.Save();

            // Check if returning from AR Scene
            if (isReturningFromAR)
            {
                isReturningFromAR = false;
                ShowWordList();
            }
            else
            {
                ShowSplash();
            }
        }

        public void HideAllPanels()
        {
            if (splashCoroutine != null) StopCoroutine(splashCoroutine);
            if (panelSplash != null) panelSplash.SetActive(false);
            if (panelOnboarding1 != null) panelOnboarding1.SetActive(false);
            if (panelOnboarding2 != null) panelOnboarding2.SetActive(false);
            if (panelHome != null) panelHome.SetActive(false);
            if (panelProfile != null) panelProfile.SetActive(false);
            if (panelWordList != null) panelWordList.SetActive(false);
            if (panelQuiz != null) panelQuiz.SetActive(false);
            if (panelAROverlay != null) panelAROverlay.SetActive(false);
            if (panelVideoDetail != null) panelVideoDetail.SetActive(false);
            if (popupReward != null) popupReward.SetActive(false);
        }

        public void ShowSplash()
        {
            HideAllPanels();
            if (panelSplash != null)
            {
                panelSplash.SetActive(true);
                if (Application.isPlaying)
                {
                    splashCoroutine = StartCoroutine(AutoTransitionFromSplash(2.5f));
                }
            }
        }

        private System.Collections.IEnumerator AutoTransitionFromSplash(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (panelSplash != null && panelSplash.activeSelf)
            {
                ShowOnboarding1();
            }
        }

        public void ShowOnboarding1()
        {
            HideAllPanels();
            if (panelOnboarding1 != null) panelOnboarding1.SetActive(true);
        }

        public void ShowOnboarding2()
        {
            HideAllPanels();
            if (panelOnboarding2 != null) panelOnboarding2.SetActive(true);
        }

        public void ShowHome()
        {
            HideAllPanels();
            if (panelHome != null) panelHome.SetActive(true);
        }

        public void ShowProfile()
        {
            HideAllPanels();
            if (panelProfile != null) panelProfile.SetActive(true);
        }

        public void ShowWordList()
        {
            HideAllPanels();
            if (panelWordList != null) panelWordList.SetActive(true);
        }

        public void ShowQuiz()
        {
            HideAllPanels();
            if (panelQuiz != null) panelQuiz.SetActive(true);
        }

        public void ShowAROverlay()
        {
            if (ProgressManager.Instance != null)
            {
                ProgressManager.Instance.AddARScanned(1);
            }

            if (Application.CanStreamedLevelBeLoaded("ARScene"))
            {
                isReturningFromAR = true;  // Set true SEBELUM load scene agar saat kembali, Start() arahkan ke WordList
                SceneManager.LoadScene("ARScene");
            }
            else
            {
                HideAllPanels();
                if (panelAROverlay != null) panelAROverlay.SetActive(true);
            }
        }

        // ===== Data hewan: nama -> (videoFileName, deskripsi) =====
        private static readonly System.Collections.Generic.Dictionary<string, (string video, string desc)> AnimalData =
            new System.Collections.Generic.Dictionary<string, (string, string)>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "Kucing",   ("bisindo_kucing",   "Kucing adalah hewan peliharaan yang populer dan lucu. Isyarat kucing memperagakan kumis kucing di pipi.") },
            { "Anjing",   ("bisindo_anjing",   "Anjing adalah hewan peliharaan yang setia. Isyarat anjing memperagakan bentuk telinga dan moncong anjing.") },
            { "Rusa",     ("bisindo_rusa",     "Rusa adalah hewan bertanduk indah. Isyarat rusa memperagakan tanduk di atas kepala.") },
            { "Harimau",  ("bisindo_harimau",  "Harimau adalah hewan pemangsa yang gagah. Isyarat harimau memperagakan cakar dan loreng harimau.") },
            { "Kuda",     ("bisindo_kuda",     "Kuda adalah hewan tangguh dan lincah. Isyarat kuda memperagakan telinga kuda megepak.") },
            { "Ayam",     ("bisindo_ayam",     "Ayam adalah hewan unggas yang sering kita temui. Isyarat ayam memperagakan paruh ayam.") },
        };

        // Dipanggil dinamis dari WordList card (passing nama hewan)
        public void ShowVideoDetailByName(string animalName)
        {
            if (AnimalData.TryGetValue(animalName, out var data))
            {
                OpenVideoDetail(animalName, data.video, data.desc);
            }
            else
            {
                // Fallback: coba susun nama file otomatis jika hewan belum terdaftar
                string videoFile = "bisindo_" + animalName.ToLower().Trim();
                OpenVideoDetail(animalName, videoFile, "Isyarat BISINDO untuk " + animalName + ".");
            }
        }

        // === Shortcut per-hewan (backward compat dengan Inspector binding) ===
        public void ShowVideoDetail()         => ShowVideoDetailByName("Kucing");
        public void ShowVideoDetailKucing()   => ShowVideoDetailByName("Kucing");
        public void ShowVideoDetailAnjing()   => ShowVideoDetailByName("Anjing");
        public void ShowVideoDetailRusa()     => ShowVideoDetailByName("Rusa");
        public void ShowVideoDetailHarimau()  => ShowVideoDetailByName("Harimau");
        public void ShowVideoDetailKuda()     => ShowVideoDetailByName("Kuda");
        public void ShowVideoDetailAyam()     => ShowVideoDetailByName("Ayam");

        private void OpenVideoDetail(string wordName, string videoName, string description)
        {
            HideAllPanels();
            if (panelVideoDetail != null)
            {
                panelVideoDetail.SetActive(true);
                VideoDetailController vdc = panelVideoDetail.GetComponent<VideoDetailController>();
                if (vdc != null)
                {
                    vdc.ShowWordDetail(wordName, videoName, description);
                }
            }
        }

        // Back dari panel_videodetail -> kembali ke panel_wordlist
        public void BackFromVideoDetail()
        {
            HideAllPanels();
            if (panelWordList != null) panelWordList.SetActive(true);
        }

        public void BackFromAROverlay()
        {
            HideAllPanels();
            if (panelWordList != null) panelWordList.SetActive(true);
        }

        public void ShowRewardPopup(bool show)
        {
            if (popupReward != null)
            {
                popupReward.SetActive(show);
                if (show)
                {
                    var text = popupReward.transform.Find("Modal_Container/Badge_TotalStars/Text")?.GetComponent<TMPro.TextMeshProUGUI>();
                    if (text != null && ProgressManager.Instance != null)
                    {
                        text.text = $"Total: {ProgressManager.Instance.GetTotalStars()} Bintang";
                    }
                }
            }
        }

        public void ShowRewardPopupTrue()
        {
            ShowRewardPopup(true);
        }

        public void ShowRewardPopupFalse()
        {
            ShowRewardPopup(false);
        }
    }
}
