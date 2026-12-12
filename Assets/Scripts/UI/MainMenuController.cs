using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public sealed partial class MainMenuController : MonoBehaviour
{
    private const string Root = "BrotatoMenu/";
    [SerializeField] private string gameplayScene = "Assets/Scenes/BalancingTest.unity";
    private const string Preferences = "Brotato.MainMenu.";
    private static readonly Color Gold = ColorOf("#FFD575");
    private static readonly Color Ink = ColorOf("#FFF2DF");
    private static readonly Color Muted = ColorOf("#D5C8DA");
    private static readonly Color Plate = ColorOf("#392A44");
    private static readonly Color Edge = ColorOf("#705471");
    private static readonly Color Deep = ColorOf("#241B31");

    [SerializeField] private Canvas canvas;
    [SerializeField] private EventSystem eventSystem;

    private RectTransform frame, art, modal, window;
    private RawImage[] streaks;
    private RectTransform[] streakRects;
    private MainMenuHomeButton[] homeButtons;
    private RawImage resumeArtwork;
    private Text resumeStatus;
    private Texture2D resumeLocked, resumeAvailable;
    private CanvasScaler scaler;
    private Font font;
    private AudioSource music;
    private AudioClip confirmSound;
    private GameObject previousFocus;
    private bool loading, motionEnabled;
    private Vector2 lastScreen;

    [Serializable] private class HomeLayout { public HomeItem[] items; }
    [Serializable] private class HomeItem { public string name; public int x, y, width, height; }

    private void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        canvas.pixelPerfect = true;
        scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        music = GetComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>(Root + "Home/Music");
        confirmSound = Resources.Load<AudioClip>(Root + "Home/Confirm");
        music.loop = true;
        music.playOnAwake = false;
        music.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(Preferences + "Volume", .58f));
        music.mute = PlayerPrefs.GetInt(Preferences + "Music", 1) == 0;
        motionEnabled = PlayerPrefs.GetInt(Preferences + "Motion", 1) == 1;
        catalog = Read<Catalog>("Guide");

        frame = Rect("Khung 16:9", canvas.transform, 0, 0, 1920, 1080);
        frame.anchorMin = frame.anchorMax = new Vector2(.5f, .5f);
        frame.pivot = new Vector2(.5f, .5f);
        frame.anchoredPosition = Vector2.zero;
        frame.gameObject.AddComponent<RectMask2D>();
        BuildHome();
        ScaleFrame();
    }

    private void Start()
    {
        Canvas.ForceUpdateCanvases();
        ScaleFrame();
        if (music.clip != null) music.Play();
        Focus(homeButtons[0]);
    }

    private void Update()
    {
        if (lastScreen.x != Screen.width || lastScreen.y != Screen.height) ScaleFrame();
        if (loading) return;
        UpdateBackdrop();
        AnimatePortrait();
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            if (modal != null) CloseWindow();
            else OpenExit();
        }
    }

    private void ScaleFrame()
    {
        lastScreen = new Vector2(Screen.width, Screen.height);
        float scale = Mathf.Max(.01f, Mathf.Min(Screen.width / 1920f, Screen.height / 1080f));
        scaler.scaleFactor = scale;
        canvas.scaleFactor = scale;
    }

    private void BuildHome()
    {
        art = Picture(frame, "Chiến trường", "Home/Battlefield", -24, -14, 1968, 1108).rectTransform;
        Picture(frame, "Lớp tương phản", "Home/Scrim", 0, 0, 1920, 1080);
        streaks = new RawImage[6];
        streakRects = new RectTransform[streaks.Length];
        for (int i = 0; i < streaks.Length; i++)
        {
            var glow = Picture(frame, "Tia lửa", null, 0, 0, 60 - i * 5, 2);
            glow.texture = Texture2D.whiteTexture;
            glow.rectTransform.localRotation = Quaternion.Euler(0, 0, i % 2 == 0 ? -7 : 12);
            streaks[i] = glow;
            streakRects[i] = glow.rectTransform;
        }

        var home = Read<HomeLayout>("Home/Layout");
        var labels = new[] { "Bắt đầu", "Chơi tiếp", "Chọn màn", "Hướng dẫn", "Cài đặt", "Thoát" };
        var actions = new Action[] { OpenStart, OpenContinue, () => OpenStages(0), OpenGuide, OpenSettings, OpenExit };
        homeButtons = new MainMenuHomeButton[labels.Length + 1];
        var logo = home.items[0];
        Picture(frame, "Logo BROTATO 2D", "Home/" + logo.name, logo.x, logo.y, logo.width, logo.height);
        for (int i = 0; i < labels.Length; i++)
        {
            var item = home.items[i + 1];
            homeButtons[i] = HomeCommand(labels[i], item, actions[i]);
        }
        resumeArtwork = (RawImage)homeButtons[1].targetGraphic;
        resumeLocked = (Texture2D)resumeArtwork.texture;
        resumeAvailable = Resources.Load<Texture2D>(Root + "Home/continue-ready");
        resumeStatus = Label(resumeArtwork.transform, "", 21, 101, 50, 183, 31, Ink, true, TextAnchor.MiddleLeft);

        var history = new HomeItem { name = "history", x = 1580, y = 847, width = 262, height = 68 };
        homeButtons[6] = HomeCommand("Lịch sử chơi", history, () => OpenHistory(0));
        Label(homeButtons[6].targetGraphic.transform, "Lịch sử chơi", 28, 63, 0, 180, 62, Ink, true, TextAnchor.MiddleLeft);
        RefreshHomeButtons();
    }

    private MainMenuHomeButton HomeCommand(string label, HomeItem item, Action action)
    {
        var hitArea = Box(frame, label, item.x, item.y, item.width, item.height, Color.clear);
        hitArea.raycastTarget = true;
        var face = Picture(hitArea.transform, "Mặt nút", "Home/" + item.name, 0, 0, item.width, item.height);
        face.rectTransform.anchorMin = face.rectTransform.anchorMax = face.rectTransform.pivot = new Vector2(.5f, .5f);
        face.rectTransform.anchoredPosition = Vector2.zero;
        var button = hitArea.gameObject.AddComponent<MainMenuHomeButton>();
        BindButton(button, face, action, Color.white);
        var colors = button.colors;
        colors.highlightedColor = Color.white;
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(.76f, .76f, .76f);
        colors.colorMultiplier = 1.15f;
        colors.normalColor = new Color(.87f, .87f, .87f);
        button.colors = colors;
        var focusOutline = face.gameObject.AddComponent<Outline>();
        focusOutline.effectColor = new Color(1f, .85f, .54f, .9f);
        focusOutline.effectDistance = new Vector2(2, -2);
        focusOutline.enabled = false;
        button.FocusOutline = focusOutline;
        button.MotionEnabled = motionEnabled;
        return button;
    }

    private void RefreshHomeButtons()
    {
        var checkpoint = BalancingRunSave.Checkpoint();
        bool saved = checkpoint != null;
        resumeArtwork.texture = saved ? resumeAvailable : resumeLocked;
        resumeStatus.gameObject.SetActive(saved);
        if (saved) resumeStatus.text = BalancingRunSave.MapName(checkpoint.map) + " · Đầu bản đồ";
        for (int i = 0; i < homeButtons.Length; i++)
        {
            homeButtons[i].interactable = i != 1 || saved;
            homeButtons[i].MotionEnabled = motionEnabled;
        }
        var order = new System.Collections.Generic.List<Button>(homeButtons);
        if (!saved) order.Remove(homeButtons[1]);
        for (int i = 0; i < order.Count; i++)
        {
            var previous = order[(i + order.Count - 1) % order.Count];
            var next = order[(i + 1) % order.Count];
            order[i].navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit, selectOnLeft = previous, selectOnRight = next,
                selectOnUp = previous, selectOnDown = next
            };
        }
    }

    private void UpdateBackdrop()
    {
        bool moving = motionEnabled && modal == null;
        Vector2 offset = Vector2.zero;
        if (moving && Mouse.current != null)
        {
            Vector2 cursor = Mouse.current.position.ReadValue();
            offset = new Vector2(cursor.x / Mathf.Max(1, Screen.width) - .5f,
                cursor.y / Mathf.Max(1, Screen.height) - .5f) * 15f;
        }
        art.anchoredPosition = Vector2.Lerp(art.anchoredPosition, new Vector2(-24, 14) + offset,
            Mathf.Min(1f, Time.unscaledDeltaTime * 8f));

        float seconds = Time.unscaledTime;
        for (int i = 0; i < streaks.Length; i++)
        {
            streaks[i].enabled = moving;
            if (!moving) continue;
            float phase = Mathf.Repeat(seconds * (.39f + i * .024f) + i * .18f, 1f);
            streakRects[i].anchoredPosition = new Vector2(650 + phase * 420, -518 - i * 14 + phase * 64);
            streaks[i].color = new Color(1f, i % 2 == 0 ? .84f : .58f, .35f, Mathf.Sin(phase * Mathf.PI) * .63f);
        }
    }

    private void OpenStart()
    {
        OpenWindow("Bắt đầu", 680, 285);
        string detail = BalancingRunSave.Checkpoint() == null ? "Forest · Hành trình mới"
            : "Bắt đầu mới sẽ thay điểm lưu hiện tại.";
        Label(window, detail, 29, 45, 112, 590, 56, Ink);
        WindowAction("Vào game", 422, 205, 215, LoadGame);
    }

    private void OpenStages(int index)
    {
        OpenWindow("Chọn màn", 1030, 665);
        var biome = catalog.maps[index];
        for (int i = 0; i < catalog.maps.Length; i++)
        {
            int next = i;
            Control(window, catalog.maps[i].name, 40 + i * 239, 104, 231, 56, () => OpenStages(next), i == index);
        }
        Picture(window, biome.name, "Maps/" + biome.name.ToLowerInvariant(), 40, 186, 520, 312);
        Label(window, biome.name, 37, 588, 205, 390, 56, Gold, true);
        Label(window, biome.lead, 24, 588, 275, 386, 68, Ink, true);
        Label(window, biome.story, 22, 588, 352, 386, 125, Muted);
        Label(window, index == 0 ? "Có thể vào màn" : "Đang khóa", 21, 40, 526, 505, 40, Muted, true);
        WindowAction("Vào màn", 770, 591, 213, index == 0 ? OpenStart : null);
    }

    private void OpenSettings()
    {
        OpenWindow("Cài đặt", 820, 495);
        Label(window, "Âm lượng menu", 24, 42, 110, 340, 40, Ink, true);
        var value = Label(window, Mathf.RoundToInt(music.volume * 100) + "%", 24, 657, 110, 112, 40, Gold, true);
        var sliderObject = Rect("Thanh âm lượng", window, 45, 164, 730, 45);
        var sliderHitArea = Box(sliderObject, "Vùng kéo âm lượng", 0, 0, 730, 45, Color.clear);
        sliderHitArea.raycastTarget = true;
        Box(sliderObject, "Rãnh", 0, 13, 730, 17, Edge);
        var handle = Box(sliderObject, "Tay kéo", 0, 1, 24, 41, Gold);
        handle.rectTransform.anchorMin = new Vector2(0, 1);
        handle.rectTransform.anchorMax = new Vector2(0, 1);
        var slider = sliderObject.gameObject.AddComponent<Slider>();
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.value = music.volume;
        slider.onValueChanged.AddListener(amount =>
        {
            music.volume = amount;
            value.text = Mathf.RoundToInt(amount * 100f) + "%";
            PlayerPrefs.SetFloat(Preferences + "Volume", amount);
        });
        Control(window, music.mute ? "Bật nhạc nền" : "Tắt nhạc nền", 45, 235, 730, 55, () =>
        {
            music.mute = !music.mute;
            PlayerPrefs.SetInt(Preferences + "Music", music.mute ? 0 : 1);
            OpenSettings();
        });
        Control(window, motionEnabled ? "Giảm chuyển động chiến trường" : "Bật chuyển động chiến trường",
            45, 306, 730, 55, () =>
            {
                motionEnabled = !motionEnabled;
                PlayerPrefs.SetInt(Preferences + "Motion", motionEnabled ? 1 : 0);
                OpenSettings();
            });
    }

    private void OpenExit()
    {
        OpenWindow("Thoát trò chơi?", 700, 300);
        Label(window, "Bạn muốn đóng BROTATO 2D?", 29, 45, 115, 570, 55, Ink);
        WindowAction("Thoát game", 432, 220, 224, Application.Quit);
    }

    private void OpenContinue()
    {
        var save = BalancingRunSave.Checkpoint();
        if (save == null) return;
        OpenWindow("Chơi tiếp", 810, 300);
        Label(window, $"Đầu map {BalancingRunSave.MapName(save.map)}", 32, 45, 101, 700, 45, Gold, true);
        Label(window, $"{save.character} · Cấp {save.level} · {save.gold} xu", 26, 45, 153, 700, 42, Ink);
        WindowAction("Chơi tiếp", 548, 220, 215, () => OpenGameplay(true));
    }

    private void OpenHistory(int page)
    {
        const int pageSize = 6;
        var entries = BalancingRunSave.History();
        OpenWindow("Lịch sử chơi", 1180, 720);
        if (entries.Length == 0)
        {
            Label(window, "Chưa có lượt chơi đã kết thúc.", 29, 44, 110, 1060, 56, Ink);
            return;
        }
        for (int i = 0; i < pageSize && page * pageSize + i < entries.Length; i++)
        {
            var entry = entries[page * pageSize + i];
            float y = 98 + i * 83;
            Box(window, "Lượt chơi", 31, y, 1118, 72, Plate);
            string when = DateTimeOffset.FromUnixTimeSeconds(entry.timestamp).ToLocalTime().ToString("dd/MM/yyyy HH:mm");
            Label(window, entry.result, 24, 52, y + 9, 230, 45,
                entry.result == "Chiến thắng" ? Gold : Ink, true);
            Label(window, $"{BalancingRunSave.MapName(entry.map)} · {entry.character} · Cấp {entry.level} · {entry.gold} xu",
                23, 298, y + 9, 650, 53, Ink);
            Label(window, when, 22, 922, y + 9, 205, 50, Muted, false, TextAnchor.UpperRight);
        }
        Control(window, "Trang trước", 696, 650, 208, 46, page > 0 ? () => OpenHistory(page - 1) : null);
        Control(window, "Trang sau", 918, 650, 231, 46,
            (page + 1) * pageSize < entries.Length ? () => OpenHistory(page + 1) : null);
    }

    private void LoadGame() => OpenGameplay(false);

    private void OpenGameplay(bool resume)
    {
        if (loading) return;
        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            OpenWindow("Chưa mở được Forest", 780, 305);
            Label(window, "Scene đích cần có trong Scene List của Build Profiles.", 24, 45, 116, 685, 74, Ink);
            return;
        }
        var checkpoint = resume ? BalancingRunSave.Checkpoint() : null;
        if (resume && checkpoint == null) return;
        if (!resume) BalancingRunSave.Abandon();
        BalancingRunSave.ResumeRequested = resume;
        loading = true;
        Time.timeScale = 1f;
        StartCoroutine(LoadWithConceptBScreen(resume, BalancingRunSave.MapName(checkpoint?.map ?? 0)));
    }

    private void OpenWindow(string heading, float width, float height)
    {
        if (modal == null) previousFocus = eventSystem.currentSelectedGameObject;
        foreach (var button in homeButtons) button.interactable = false;
        DiscardModal();
        modal = Box(frame, "Modal", 0, 0, 1920, 1080, new Color(.06f, .035f, .08f, .83f)).rectTransform;
        modal.GetComponent<Image>().raycastTarget = true;
        window = Box(modal, heading, (1920 - width) / 2, (1080 - height) / 2, width, height, Edge).rectTransform;
        Box(window, "Nền panel", 2, 2, width - 4, height - 4, Deep);
        Box(window, "Thanh tiêu đề", 2, 2, width - 4, 78, Plate);
        Label(window, heading.ToUpperInvariant(), 43, 31, 13, width - 120, 59, Gold, true);
        Control(window, "×", width - 79, 16, 53, 45, CloseWindow);
        Focus(Control(window, "Quay lại", 30, height - 66, 168, 46, CloseWindow));
    }

    private void CloseWindow()
    {
        DiscardModal();
        RefreshHomeButtons();
        PlayerPrefs.Save();
        eventSystem.SetSelectedGameObject(previousFocus != null ? previousFocus : homeButtons[0].gameObject);
        previousFocus = null;
    }

    private void DiscardModal()
    {
        idlePortrait = null;
        if (modal == null) return;
        modal.gameObject.SetActive(false);
        Destroy(modal.gameObject);
        modal = null;
    }

    private void WindowAction(string label, float x, float y, float w, Action command) =>
        Control(window, label, x, y, w, 54, command, true);

    private void Focus(Button button) => eventSystem.SetSelectedGameObject(button.gameObject);
    private static Color ColorOf(string hex) => ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.white;

    private static T Read<T>(string path) => JsonUtility.FromJson<T>(Resources.Load<TextAsset>(Root + path).text);

    internal static RectTransform Rect(string name, Transform parent, float x, float y, float w, float h)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    internal static Image Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var image = Rect(name, parent, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    internal static RawImage Picture(Transform parent, string name, string path, float x, float y, float w, float h)
    {
        var image = Rect(name, parent, x, y, w, h).gameObject.AddComponent<RawImage>();
        if (path != null) image.texture = Resources.Load<Texture2D>(Root + path);
        image.raycastTarget = false;
        return image;
    }

    private Text Label(Transform parent, string text, int size, float x, float y, float w, float h,
        Color color, bool bold = false, TextAnchor anchor = TextAnchor.UpperLeft)
    {
        var view = Rect(text, parent, x, y, w, h).gameObject.AddComponent<Text>();
        view.font = font;
        view.color = color;
        view.fontSize = Mathf.Max(21, size);
        view.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        view.alignment = anchor;
        view.text = text;
        view.raycastTarget = false;
        return view;
    }

    private Button Control(Transform root, string label, float x, float y, float width, float height, Action click, bool primary = false)
    {
        var color = primary ? Gold : ColorOf("#5C435D");
        var image = Box(root, label, x, y, width, height, color);
        image.raycastTarget = true;
        Label(image.transform, label, height >= 70 ? 32 : 24, 4, 1, width - 8, height - 2, primary ? Deep : Ink, true, TextAnchor.MiddleCenter);
        return AttachButton(image, click, Color.white);
    }

    private Button AttachButton(Graphic graphic, Action click, Color normal)
    {
        var button = graphic.gameObject.AddComponent<Button>();
        BindButton(button, graphic, click, normal);
        return button;
    }

    private void BindButton(Button button, Graphic graphic, Action click, Color normal)
    {
        button.targetGraphic = graphic;
        button.interactable = click != null;
        button.colors = new ColorBlock
        {
            normalColor = normal, highlightedColor = new Color(.91f, .96f, 1f),
            selectedColor = new Color(.81f, .91f, 1f), pressedColor = new Color(.67f, .70f, .76f),
            disabledColor = new Color(.88f, .88f, .88f), colorMultiplier = 1, fadeDuration = .09f
        };
        if (click != null) button.onClick.AddListener(() =>
        {
            if (!music.mute && confirmSound != null) music.PlayOneShot(confirmSound, .8f);
            click();
        });
    }
}
