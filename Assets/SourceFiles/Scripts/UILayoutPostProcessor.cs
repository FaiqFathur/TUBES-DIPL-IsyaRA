using UnityEngine;

using UnityEngine.UI;

using TMPro;

using System.Collections;

using System.Collections.Generic;



/// <summary>

/// UILayoutPostProcessor: memperbaiki layout dan sprite setelah IsyaUIBuilder selesai generate.

/// Attach ke GameObject yang SAMA dengan IsyaUIBuilder.

/// </summary>

public class UILayoutPostProcessor : MonoBehaviour

{

    public IsyaUIBuilder builder;



    private List<(GameObject home, GameObject profile)> allNavTabs = new List<(GameObject, GameObject)>();



    void Start()

    {

        if (builder == null) builder = GetComponent<IsyaUIBuilder>();

        if (builder == null) { Debug.LogWarning("UILayoutPostProcessor: IsyaUIBuilder tidak ditemukan."); return; }

        StartCoroutine(ProcessAfterBuild());

    }



    IEnumerator ProcessAfterBuild()

    {

        yield return new WaitForEndOfFrame();

        var safeArea = GameObject.Find("__SafeArea");

        if (safeArea == null) yield break;



        FixHomePanel(safeArea);

        FixCategoryPanel(safeArea);

        FixProfilePanel(safeArea);
        FixQuizPanel(safeArea);
        FixAllBottomNavs(safeArea);
        ApplySprites(safeArea);

        SetupBottomNavState(safeArea);

    }



    // ─── HOME PANEL ─────────────────────────────────────────

    void FixHomePanel(GameObject root)

    {

        var panel = FindPanel(root, "Home");

        if (panel == null) return;

        float marginX = 40f;



        var header = panel.transform.Find("Header");

        if (header != null)

        {

            var r = header.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.sizeDelta = new Vector2(0, 330);

            r.anchoredPosition = Vector2.zero;

        }



        var greet = panel.transform.Find("Greeting");

        if (greet != null)

        {

            var r = greet.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0, 1);

            r.anchoredPosition = new Vector2(marginX, -90);

            r.sizeDelta = new Vector2(600, 60);

        }



        var sub = panel.transform.Find("SubGreeting");

        if (sub != null)

        {

            var r = sub.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0, 1);

            r.anchoredPosition = new Vector2(marginX, -145);

            r.sizeDelta = new Vector2(600, 50);

        }



        var badge = panel.transform.Find("StarBadge");

        if (badge != null)

        {

            var r = badge.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(1, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(1, 1);

            r.anchoredPosition = new Vector2(-marginX, -95);

            r.sizeDelta = new Vector2(140, 50);



            var img = badge.GetComponent<Image>();

            if (img != null) { img.sprite = null; img.color = new Color(1, 1, 1, 0.2f); }

            var starText = badge.transform.Find("StarText");

            if (starText != null)

            {

                var st = starText.GetComponent<TextMeshProUGUI>();

                if (st != null) st.color = new Color32(0xFF, 0xD7, 0x00, 0xFF);

            }

        }



        var sec = panel.transform.Find("SectionTitle");

        if (sec != null)

        {

            var r = sec.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0, 1);

            r.anchoredPosition = new Vector2(marginX, -370);

            r.sizeDelta = new Vector2(500, 60);

        }



        var list = panel.transform.Find("CategoryList");

        if (list != null)

        {

            var r = list.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.anchoredPosition = new Vector2(0, -450);

            r.sizeDelta = new Vector2(-80, 660);



            var vlg = list.GetComponent<VerticalLayoutGroup>();

            if (vlg != null)

            {

                vlg.spacing = 20;

                vlg.padding = new RectOffset(0, 0, 0, 0);

                vlg.childAlignment = TextAnchor.UpperCenter;

                vlg.childControlHeight = false;

                vlg.childForceExpandHeight = false;

                vlg.childControlWidth = true;

                vlg.childForceExpandWidth = true;

            }



            foreach (Transform child in list)

                FixHomeCard(child.gameObject);

        }

    }



    void FixHomeCard(GameObject card)

    {

        var r = card.GetComponent<RectTransform>();

        r.anchorMin = new Vector2(0, 0);

        r.anchorMax = new Vector2(1, 0);

        r.pivot = new Vector2(0.5f, 0);

        r.anchoredPosition = Vector2.zero;

        r.sizeDelta = new Vector2(0, 170);



        var icon = card.transform.Find("Icon");

        if (icon != null)

        {

            var ir = icon.GetComponent<RectTransform>();

            ir.anchorMin = new Vector2(0, 0.5f);

            ir.anchorMax = new Vector2(0, 0.5f);

            ir.pivot = new Vector2(0.5f, 0.5f);

            ir.anchoredPosition = new Vector2(75, 15);

            ir.sizeDelta = new Vector2(100, 100);

        }



        var title = card.transform.Find("Title");

        if (title != null)

        {

            var tr = title.GetComponent<RectTransform>();

            tr.anchorMin = new Vector2(0, 1);

            tr.anchorMax = new Vector2(0, 1);

            tr.pivot = new Vector2(0, 1);

            tr.anchoredPosition = new Vector2(155, -25);

            tr.sizeDelta = new Vector2(300, 50);

        }



        var badge = card.transform.Find("LevelBadge");

        if (badge != null)

        {

            var br = badge.GetComponent<RectTransform>();

            br.anchorMin = new Vector2(0, 1);

            br.anchorMax = new Vector2(0, 1);

            br.pivot = new Vector2(0, 1);

            br.anchoredPosition = new Vector2(460, -28);

            br.sizeDelta = new Vector2(110, 34);

        }



        var barBg = card.transform.Find("ProgressBg");

        if (barBg != null)

        {

            var br = barBg.GetComponent<RectTransform>();

            br.anchorMin = new Vector2(0, 0);

            br.anchorMax = new Vector2(1, 0);

            br.pivot = new Vector2(0.5f, 0);

            br.anchoredPosition = new Vector2(0, 16);

            br.sizeDelta = new Vector2(-170, 14);

            br.offsetMin = new Vector2(155, 0);

            br.offsetMax = new Vector2(-20, 0);

        }



        var lockIcon = card.transform.Find("LockIcon");

        if (lockIcon != null)

        {

            var lr = lockIcon.GetComponent<RectTransform>();

            lr.anchorMin = new Vector2(1, 0.5f);

            lr.anchorMax = new Vector2(1, 0.5f);

            lr.pivot = new Vector2(0.5f, 0.5f);

            lr.anchoredPosition = new Vector2(-25, 0);

            lr.sizeDelta = new Vector2(28, 28);

        }

    }



    // ─── CATEGORY PANEL ─────────────────────────────────────

    void FixCategoryPanel(GameObject root)

    {

        var panel = FindPanel(root, "Category");

        if (panel == null) return;



        var header = panel.transform.Find("Header");

        if (header != null)

        {

            var r = header.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.sizeDelta = new Vector2(0, 250);

            r.anchoredPosition = Vector2.zero;

        }



        var titleTr = panel.transform.Find("Title");

        if (titleTr != null)

        {

            var r = titleTr.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0, 1);

            r.anchoredPosition = new Vector2(130, -85);

            r.sizeDelta = new Vector2(300, 60);

        }



        var starBadge = panel.transform.Find("StarBadge");

        if (starBadge != null)

        {

            var r = starBadge.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(1, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(1, 1);

            r.anchoredPosition = new Vector2(-40, -88);

            r.sizeDelta = new Vector2(130, 46);



            var img = starBadge.GetComponent<Image>();

            if (img != null) { img.sprite = null; img.color = new Color(1, 1, 1, 0.2f); }

            var starText = starBadge.transform.Find("Stars");

            if (starText != null)

            {

                var st = starText.GetComponent<TextMeshProUGUI>();

                if (st != null) st.color = Color.white;

            }

        }



        var backBtn = panel.transform.Find("BackBtn");

        if (backBtn != null)

        {

            var r = backBtn.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.anchoredPosition = new Vector2(45, -88);

            r.sizeDelta = new Vector2(60, 60);

        }



        var arBtn = panel.transform.Find("BtnAR");

        if (arBtn != null)

        {

            var r = arBtn.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0, 1);

            r.anchoredPosition = new Vector2(40, -170);

            r.sizeDelta = new Vector2(460, 72);



            var arLabel = arBtn.transform.Find("Text")?.GetComponent<TextMeshProUGUI>();

            if (arLabel != null) arLabel.text = "  Kamera AR";

        }



        var qBtn = panel.transform.Find("BtnQuiz");

        if (qBtn != null)

        {

            var r = qBtn.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(1, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(1, 1);

            r.anchoredPosition = new Vector2(-40, -170);

            r.sizeDelta = new Vector2(460, 72);

        }



        var grid = panel.transform.Find("AnimalGrid");

        if (grid != null)

        {

            var r = grid.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 0);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 0.5f);

            r.offsetMin = new Vector2(40, 130);

            r.offsetMax = new Vector2(-40, -270);

        }

    }



    // ─── PROFILE PANEL ──────────────────────────────────────

    void FixProfilePanel(GameObject root)

    {

        var panel = FindPanel(root, "Profile");

        if (panel == null) return;



        var header = panel.transform.Find("Header");

        if (header != null)

        {

            var r = header.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.sizeDelta = new Vector2(0, 420);

            r.anchoredPosition = Vector2.zero;

        }



        var avatar = panel.transform.Find("Avatar");

        if (avatar != null)

        {

            var r = avatar.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0.5f, 1);

            r.anchorMax = new Vector2(0.5f, 1);

            r.pivot = new Vector2(0.5f, 0.5f);

            r.anchoredPosition = new Vector2(0, -135);

            r.sizeDelta = new Vector2(128, 128);



            var img = avatar.GetComponent<Image>();

            if (img != null) { img.sprite = builder.iconProfile; img.preserveAspect = true; img.color = Color.white; img.raycastTarget = false; }

        }



        var name = panel.transform.Find("Name");

        if (name != null)

        {

            var r = name.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0.5f, 1);

            r.anchorMax = new Vector2(0.5f, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.anchoredPosition = new Vector2(0, -215);

            r.sizeDelta = new Vector2(500, 58);

        }



        var badge = panel.transform.Find("StarBadge");

        if (badge != null)

        {

            var r = badge.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0.5f, 1);

            r.anchorMax = new Vector2(0.5f, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.anchoredPosition = new Vector2(0, -275);

            r.sizeDelta = new Vector2(260, 54);



            var img = badge.GetComponent<Image>();

            if (img != null) { img.sprite = null; img.color = new Color(1, 1, 1, 0.22f); }



            var starText = badge.transform.Find("StarText")?.GetComponent<TextMeshProUGUI>();

            if (starText != null) { starText.text = "12 Bintang"; starText.color = Color.white; starText.fontSize = 24; }

        }



        var stats = panel.transform.Find("StatsCard");

        if (stats != null)

        {

            var r = stats.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.anchoredPosition = new Vector2(0, -450);

            r.sizeDelta = new Vector2(-80, 160);



            var img = stats.GetComponent<Image>();

            if (img != null) img.color = new Color(1, 1, 1, 1);



            for (int i = 0; i < stats.childCount; i++)

            {

                var col = stats.GetChild(i);

                var cr = col.GetComponent<RectTransform>();

                if (cr != null)

                {

                    cr.anchorMin = new Vector2(i / 3f, 0);

                    cr.anchorMax = new Vector2((i + 1) / 3f, 1);

                    cr.offsetMin = Vector2.zero;

                    cr.offsetMax = Vector2.zero;

                }



                // Number di atas

                var number = col.Find("Number")?.GetComponent<TextMeshProUGUI>();

                if (number != null)

                {

                    var nr = number.GetComponent<RectTransform>();

                    nr.anchorMin = new Vector2(0, 0.55f);

                    nr.anchorMax = new Vector2(1, 0.95f);

                    nr.offsetMin = Vector2.zero;

                    nr.offsetMax = Vector2.zero;

                    nr.pivot = new Vector2(0.5f, 0.5f);

                    number.fontSize = 42;

                    number.alignment = TextAlignmentOptions.Center;

                }



                // Label di bawah

                var label = col.Find("Label")?.GetComponent<TextMeshProUGUI>();

                if (label != null)

                {

                    var lr = label.GetComponent<RectTransform>();

                    lr.anchorMin = new Vector2(0, 0.05f);

                    lr.anchorMax = new Vector2(1, 0.45f);

                    lr.offsetMin = Vector2.zero;

                    lr.offsetMax = Vector2.zero;

                    lr.pivot = new Vector2(0.5f, 0.5f);

                    label.fontSize = 17;

                    label.alignment = TextAlignmentOptions.Center;

                }

            }

        }



        var progTitle = panel.transform.Find("ProgTitle");

        if (progTitle != null)

        {

            var r = progTitle.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(0, 1);

            r.pivot = new Vector2(0, 1);

            r.anchoredPosition = new Vector2(40, -635);

            r.sizeDelta = new Vector2(500, 56);

        }



        var list = panel.transform.Find("ProgressList");

        if (list != null)

        {

            var r = list.GetComponent<RectTransform>();

            r.anchorMin = new Vector2(0, 1);

            r.anchorMax = new Vector2(1, 1);

            r.pivot = new Vector2(0.5f, 1);

            r.anchoredPosition = new Vector2(0, -710);

            r.sizeDelta = new Vector2(-80, 520);



            var vlg = list.GetComponent<VerticalLayoutGroup>();

            if (vlg != null)

            {

                vlg.spacing = 22;

                vlg.childControlHeight = false;

                vlg.childForceExpandHeight = false;

                vlg.childControlWidth = true;

                vlg.childForceExpandWidth = true;

            }



            foreach (Transform child in list)

                FixProfileProgressCard(child.gameObject);

        }

    }



    void FixProfileProgressCard(GameObject card)

    {

        var r = card.GetComponent<RectTransform>();

        if (r != null)

        {

            r.anchorMin = new Vector2(0, 0);

            r.anchorMax = new Vector2(1, 0);

            r.pivot = new Vector2(0.5f, 0);

            r.sizeDelta = new Vector2(0, 112);

        }



        var icon = card.transform.Find("Icon");

        if (icon != null)

        {

            var ir = icon.GetComponent<RectTransform>();

            ir.anchorMin = new Vector2(0, 0.5f);

            ir.anchorMax = new Vector2(0, 0.5f);

            ir.pivot = new Vector2(0.5f, 0.5f);

            ir.anchoredPosition = new Vector2(58, 0);

            ir.sizeDelta = new Vector2(70, 70);

        }



        var title = card.transform.Find("Title");

        if (title != null)

        {

            var tr = title.GetComponent<RectTransform>();

            tr.anchorMin = new Vector2(0, 1);

            tr.anchorMax = new Vector2(0, 1);

            tr.pivot = new Vector2(0, 1);

            tr.anchoredPosition = new Vector2(120, -18);

            tr.sizeDelta = new Vector2(360, 42);

        }



        var status = card.transform.Find("Status");

        if (status != null)

        {

            var sr = status.GetComponent<RectTransform>();

            sr.anchorMin = new Vector2(0, 1);

            sr.anchorMax = new Vector2(0, 1);

            sr.pivot = new Vector2(0, 1);

            sr.anchoredPosition = new Vector2(120, -55);

            sr.sizeDelta = new Vector2(360, 34);

        }



        var bar = card.transform.Find("BarBg");

        if (bar != null)

        {

            var br = bar.GetComponent<RectTransform>();

            br.anchorMin = new Vector2(0, 0);

            br.anchorMax = new Vector2(1, 0);

            br.pivot = new Vector2(0.5f, 0);

            br.anchoredPosition = new Vector2(0, 16);

            br.offsetMin = new Vector2(120, 0);

            br.offsetMax = new Vector2(-30, 0);

            br.sizeDelta = new Vector2(0, 14);

        }

    }




    // ─── QUIZ PANEL ─────────────────────────────────────────
    void FixQuizPanel(GameObject root)
    {
        var panel = FindPanel(root, "Quiz");
        if (panel == null) return;

        SetTopRect(panel.transform.Find("Header"), 0, 0, 1080, 190);
        SetTopRect(panel.transform.Find("BackBtn"), 35, -58, 64, 64);
        SetTopRect(panel.transform.Find("Title"), 125, -62, 430, 56);
        SetTopRect(panel.transform.Find("Progress"), 845, -65, 170, 50);

        var video = panel.transform.Find("VideoArea");
        if (video != null)
        {
            SetTopRect(video, 40, -225, 1000, 300);
            var image = video.GetComponent<Image>();
            if (image != null) image.color = new Color(0.05f, 0.12f, 0.20f, 1f);
            var hint = video.Find("Tebak");
            if (hint != null) SetTopRect(hint, 0, -18, 1000, 38);
        }

        SetTopRect(panel.transform.Find("Question"), 40, -555, 1000, 60);

        var answers = panel.transform.Find("Answers");
        if (answers != null)
        {
            SetTopRect(answers, 40, -635, 1000, 230);
            var layout = answers.GetComponent<HorizontalLayoutGroup>();
            if (layout != null) { layout.spacing = 20; layout.padding = new RectOffset(0, 0, 0, 0); }
            foreach (Transform answer in answers)
            {
                // Answer card harus bisa diklik: aktifkan raycast pada Image utama + tambah Button jika belum ada.
                var answerImg = answer.GetComponent<Image>();
                if (answerImg != null) answerImg.raycastTarget = true;
                var answerBtn = answer.GetComponent<Button>();
                if (answerBtn == null) answerBtn = answer.gameObject.AddComponent<Button>();
                answerBtn.transition = Selectable.Transition.ColorTint;

                var ar = answer.GetComponent<RectTransform>();
                if (ar != null) ar.sizeDelta = new Vector2(300, 220);
                var icon = answer.Find("Icon");
                if (icon != null)
                {
                    var ir = icon.GetComponent<RectTransform>();
                    ir.anchorMin = new Vector2(.12f, .30f); ir.anchorMax = new Vector2(.88f, .92f);
                    ir.offsetMin = Vector2.zero; ir.offsetMax = Vector2.zero;
                }
                var label = answer.Find("Label");
                if (label != null)
                {
                    var lr = label.GetComponent<RectTransform>();
                    lr.anchorMin = new Vector2(0, .04f); lr.anchorMax = new Vector2(1, .26f);
                    lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
                }
            }
        }

        SetBottomRect(panel.transform.Find("BtnAction"), 150, 38, 780, 92);
    }

    void SetTopRect(Transform target, float x, float y, float width, float height)
    {
        if (target == null) return;
        var r = target.GetComponent<RectTransform>();
        if (r == null) return;
        r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(0, 1);
        r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(width, height);
    }

    void SetBottomRect(Transform target, float x, float y, float width, float height)
    {
        if (target == null) return;
        var r = target.GetComponent<RectTransform>();
        if (r == null) return;
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.zero;
        r.pivot = Vector2.zero; r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(width, height);
    }

    // ─── BOTTOM NAV ─────────────────────────────────────────

    void FixAllBottomNavs(GameObject root)

    {

        foreach (var t in root.transform.GetComponentsInChildren<Transform>(true))

        {

            if (t.name == "BottomNav")

            {

                var r = t.GetComponent<RectTransform>();

                r.anchorMin = new Vector2(0, 0);

                r.anchorMax = new Vector2(1, 0);

                r.pivot = new Vector2(0.5f, 0);

                r.anchoredPosition = Vector2.zero;

                r.sizeDelta = new Vector2(0, 120);

                r.offsetMin = new Vector2(0, 0);

                r.offsetMax = new Vector2(0, 120);



                AddNavIcon(t.gameObject, "TabHome", builder.iconHome);

                AddNavIcon(t.gameObject, "TabProfile", builder.iconProfile);

            }

        }

    }



    void AddNavIcon(GameObject nav, string tabName, Sprite iconSprite)

    {

        var tab = nav.transform.Find(tabName);

        if (tab == null || iconSprite == null) return;



        var existing = tab.Find("NavIcon");

        if (existing != null) return;



        var iconGo = new GameObject("NavIcon", typeof(Image));

        iconGo.transform.SetParent(tab, false);

        var img = iconGo.GetComponent<Image>();

        img.sprite = iconSprite;

        img.preserveAspect = true;

        img.color = Color.white;

        img.raycastTarget = false;



        var ir = iconGo.GetComponent<RectTransform>();

        ir.anchorMin = new Vector2(0.5f, 0.6f);

        ir.anchorMax = new Vector2(0.5f, 0.85f);

        ir.pivot = new Vector2(0.5f, 0.5f);

        ir.sizeDelta = new Vector2(28, 28);

        ir.anchoredPosition = Vector2.zero;

    }



    void SetupBottomNavState(GameObject root)

    {

        allNavTabs.Clear();



        foreach (var bNav in root.transform.GetComponentsInChildren<Transform>(true))

        {

            if (bNav.name != "BottomNav") continue;



            var tabHome = bNav.Find("TabHome");

            var tabProfile = bNav.Find("TabProfile");

            if (tabHome == null || tabProfile == null) continue;



            allNavTabs.Add((tabHome.gameObject, tabProfile.gameObject));



            DisableChildRaycast(tabHome.gameObject);

            DisableChildRaycast(tabProfile.gameObject);



            var homeBtn = tabHome.GetComponent<Button>();

            var profileBtn = tabProfile.GetComponent<Button>();



            if (homeBtn != null)

            {

                homeBtn.onClick.RemoveAllListeners();

                homeBtn.onClick.AddListener(() =>

                {

                    builder.ShowPanel("Home");

                    SetAllTabsActive(true);

                });

            }



            if (profileBtn != null)

            {

                profileBtn.onClick.RemoveAllListeners();

                profileBtn.onClick.AddListener(() =>

                {

                    builder.ShowPanel("Profile");

                    SetAllTabsActive(false);

                });

            }

        }



        SetAllTabsActive(true);

    }



    void SetAllTabsActive(bool isHomeActive)

    {

        foreach (var pair in allNavTabs)

            SetTabActive(pair.home, pair.profile, isHomeActive);

    }



    void SetTabActive(GameObject tabHome, GameObject tabProfile, bool isHomeActive)

    {

        Color activeColor = builder != null ? builder.primaryBlue : new Color(0.18f, 0.50f, 0.93f, 1f);

        Color inactiveColor = new Color(0.56f, 0.63f, 0.69f, 1f);



        SetTextColor(tabHome, isHomeActive ? activeColor : inactiveColor);

        SetTextColor(tabProfile, isHomeActive ? inactiveColor : activeColor);



        SetImageColor(tabHome, isHomeActive ? Color.white : inactiveColor);

        SetImageColor(tabProfile, isHomeActive ? inactiveColor : Color.white);

    }



    void SetTextColor(GameObject parent, Color color)

    {

        var tmp = parent.GetComponent<TextMeshProUGUI>();

        if (tmp != null) { tmp.color = color; return; }

        var childTmp = parent.GetComponentInChildren<TextMeshProUGUI>();

        if (childTmp != null) childTmp.color = color;

    }



    void DisableChildRaycast(GameObject parent)

    {

        var graphics = parent.GetComponentsInChildren<Graphic>(true);

        foreach (var graphic in graphics)

        {

            if (graphic.gameObject == parent) continue;

            graphic.raycastTarget = false;

        }

    }



    void SetImageColor(GameObject parent, Color color)

    {

        var imgs = parent.GetComponentsInChildren<Image>();

        foreach (var img in imgs)

        {

            if (img.gameObject.name == "NavIcon")

                img.color = color;

        }

    }



    // ─── SPRITE PATCH ───────────────────────────────────────

    void ApplySprites(GameObject root)

    {

        if (builder == null) return;

        PatchHomeCards(root);

        PatchCategoryCards(root);

        PatchProgressCards(root);

        PatchQuizAnswers(root);

        PatchVideoCard(root);

    }



    void PatchHomeCards(GameObject root)

    {

        var panel = FindPanel(root, "Home");

        if (panel == null) return;

        var list = panel.transform.Find("CategoryList");

        if (list == null) return;



        foreach (Transform child in list)

        {

            var titleTmp = child.Find("Title")?.GetComponent<TextMeshProUGUI>();

            if (titleTmp == null) continue;

            Sprite s = null;

            if (titleTmp.text == "Hewan") s = builder.iconKucing;

            else if (titleTmp.text == "Buah") s = builder.iconApel;

            if (s == null) continue;



            var iconImg = child.Find("Icon")?.GetComponent<Image>();

            if (iconImg == null) continue;

            iconImg.sprite = s;

            iconImg.preserveAspect = true;

            iconImg.color = Color.white;

        }

    }



    void PatchCategoryCards(GameObject root)

    {

        var panel = FindPanel(root, "Category");

        if (panel == null) return;

        var grid = panel.transform.Find("AnimalGrid");

        if (grid == null) return;



        foreach (Transform child in grid)

        {

            var label = child.Find("Label")?.GetComponent<TextMeshProUGUI>();

            if (label == null) continue;

            Sprite s = GetAnimalSprite(label.text);

            if (s == null) continue;

            var img = child.Find("IconPlaceholder")?.GetComponent<Image>();

            if (img == null) continue;

            img.sprite = s;

            img.preserveAspect = true;

            img.color = Color.white;

        }

    }



    void PatchProgressCards(GameObject root)

    {

        var panel = FindPanel(root, "Profile");

        if (panel == null) return;

        var list = panel.transform.Find("ProgressList");

        if (list == null) return;



        foreach (Transform child in list)

        {

            var titleTmp = child.Find("Title")?.GetComponent<TextMeshProUGUI>();

            if (titleTmp == null) continue;

            Sprite s = titleTmp.text == "Buah" ? builder.iconApel : GetAnimalSprite(titleTmp.text);

            if (s == null) continue;

            var img = child.Find("Icon")?.GetComponent<Image>();

            if (img == null) continue;

            img.sprite = s;

            img.preserveAspect = true;

            img.color = Color.white;

        }

    }



    void PatchQuizAnswers(GameObject root)

    {

        var panel = FindPanel(root, "Quiz");

        if (panel == null) return;

        var answers = panel.transform.Find("Answers");

        if (answers == null) return;



        foreach (Transform child in answers)

        {

            var label = child.Find("Label")?.GetComponent<TextMeshProUGUI>();

            if (label == null) continue;

            Sprite s = GetAnimalSprite(label.text);

            if (s == null) continue;

            var img = child.Find("Icon")?.GetComponent<Image>();

            if (img == null) continue;

            img.sprite = s;

            img.preserveAspect = true;

            img.color = Color.white;

        }

    }



    void PatchVideoCard(GameObject root)

    {

        var panel = FindPanel(root, "Video");

        if (panel == null) return;

        var card = panel.transform.Find("ContentCard");

        if (card == null) return;

        var label = card.Find("Label")?.GetComponent<TextMeshProUGUI>();

        if (label == null) return;

        Sprite s = GetAnimalSprite(label.text);

        if (s == null) return;

        var img = card.Find("AnimalIcon")?.GetComponent<Image>();

        if (img == null) return;

        img.sprite = s;

        img.preserveAspect = true;

        img.color = Color.white;

    }



    Sprite GetAnimalSprite(string name)

    {

        if (builder == null || string.IsNullOrEmpty(name)) return null;



        switch (name.ToLower())

        {

            case "hewan":

            case "kucing":

                return builder.iconKucing;

            case "anjing":

                return builder.iconAnjing;

            case "ayam":

                return builder.iconAyam;

            case "rusa":

                return builder.iconRusa;

            case "harimau":

                return builder.iconHarimau;

            case "kuda":

                return builder.iconKuda;

            default:

                return null;

        }

    }



    GameObject FindPanel(GameObject root, string name)

    {

        var panel = root.transform.Find("Panel_" + name);

        if (panel != null) return panel.gameObject;

        foreach (Transform c in root.transform)

            if (c.name.Contains(name)) return c.gameObject;

        return null;

    }

}

