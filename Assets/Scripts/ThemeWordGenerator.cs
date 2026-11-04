using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Chooses two distinct building prompts from an editable local word bank.</summary>
public class ThemeWordGenerator : MonoBehaviour
{
    [SerializeField] private string[] words =
    {
        "Nature", "Space", "Ocean", "Forest", "Desert", "Mountain",
        "City", "Castle", "Temple", "Garden", "Bridge", "Tower",
        "Robot", "Animal", "Bird", "Dragon", "Machine", "Vehicle",
        "Music", "Adventure", "Mystery", "Magic", "Balance", "Chaos",
        "Friendship", "Celebration", "Dream", "Journey", "Shelter", "Discovery",
        "Ancient", "Future", "Floating", "Hidden", "Giant", "Tiny",
        "Broken", "Twisted", "Peaceful", "Wild", "Winter", "Fire"
    };

    public string FirstTheme { get; private set; }
    public string SecondTheme { get; private set; }

    private TextMeshProUGUI themeLabel;
    private GameObject display;

    private void Start()
    {
        CreateDisplay();
        GenerateThemes();
    }

    // Can also be called by a round manager or a Unity UI button.
    public void GenerateThemes()
    {
        var pool = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (words != null)
        {
            foreach (string entry in words)
            {
                string word = entry == null ? string.Empty : entry.Trim();
                if (word.Length > 0 && seen.Add(word)) pool.Add(word);
            }
        }

        if (pool.Count < 2)
        {
            FirstTheme = SecondTheme = string.Empty;
            if (themeLabel != null) themeLabel.text = "Add at least two unique words in the Inspector.";
            Debug.LogWarning("ThemeWordGenerator needs at least two unique, non-empty words.", this);
            return;
        }

        int first = UnityEngine.Random.Range(0, pool.Count);
        int second = UnityEngine.Random.Range(0, pool.Count - 1);
        if (second >= first) second++;
        FirstTheme = pool[first];
        SecondTheme = pool[second];
        if (themeLabel != null) themeLabel.text = FirstTheme + "  +  " + SecondTheme;
    }

    private void CreateDisplay()
    {
        display = new GameObject("Theme Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = display.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = display.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform panel = MakeRect("Theme Panel", display.transform, new Vector2(540, 150),
            new Vector2(0.5f, 1), new Vector2(0, -16));
        panel.gameObject.AddComponent<Image>().color = new Color(0.08f, 0.12f, 0.17f, 0.96f);
        MakeLabel("Heading", panel, "BUILD USING BOTH THEMES", 18,
            new Vector2(500, 24), new Vector2(0, -12));
        themeLabel = MakeLabel("Themes", panel, string.Empty, 30,
            new Vector2(500, 48), new Vector2(0, -40));

        RectTransform buttonRect = MakeRect("New Themes", panel, new Vector2(170, 36),
            new Vector2(0.5f, 1), new Vector2(0, -101));
        Image background = buttonRect.gameObject.AddComponent<Image>();
        background.color = new Color(0.18f, 0.45f, 0.47f);
        Button button = buttonRect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(GenerateThemes);
        MakeLabel("Label", buttonRect, "New themes", 20,
            new Vector2(160, 36), Vector2.zero);
    }

    private static RectTransform MakeRect(string objectName, Transform parent, Vector2 size,
        Vector2 anchor, Vector2 position)
    {
        var rect = new GameObject(objectName, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 1);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }

    private static TextMeshProUGUI MakeLabel(string objectName, Transform parent, string text,
        float fontSize, Vector2 size, Vector2 position)
    {
        RectTransform rect = MakeRect(objectName, parent, size, new Vector2(0.5f, 1), position);
        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.richText = false;
        label.fontSize = fontSize;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        label.fontSizeMax = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    private void OnDestroy()
    {
        if (display != null) Destroy(display);
    }
}
