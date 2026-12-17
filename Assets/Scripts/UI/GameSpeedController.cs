using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Attach to the Canvas in the Game scene. Builds the 0.5x / 1x / 2x buttons on Play.
public class GameSpeedController : MonoBehaviour
{
    [Header("Position (from top-right corner)")]
    public Vector2 offset = new Vector2(-30f, -30f);
    public Vector2 buttonSize = new Vector2(110f, 70f);
    public float spacing = 10f;

    [Header("Colors")]
    public Color normalColor = new Color(0.15f, 0.15f, 0.2f, 0.85f);
    public Color selectedColor = new Color(0.95f, 0.7f, 0.2f, 1f);

    private readonly float[] speeds = { 0.5f, 1f, 2f };
    private readonly string[] labels = { "0.5x", "1x", "2x" };
    private Image[] buttonImages;

    void Start()
    {
        buttonImages = new Image[speeds.Length];

        for (int i = 0; i < speeds.Length; i++)
            buttonImages[i] = CreateButton(i);

        SetSpeed(1f);
    }

    public void SetSpeed(float speed)
    {
        // Keep the game frozen on the Game Over and Win screens
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        Time.timeScale = speed;

        for (int i = 0; i < speeds.Length; i++)
            buttonImages[i].color = Mathf.Approximately(speeds[i], speed) ? selectedColor : normalColor;
    }

    Image CreateButton(int index)
    {
        GameObject go = new GameObject("Speed " + labels[index],
            typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(transform, false);
        // Draw first so the Game Over and Win panels cover these buttons
        go.transform.SetSiblingIndex(index);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
        rect.sizeDelta = buttonSize;
        float fromRight = (speeds.Length - 1 - index) * (buttonSize.x + spacing);
        rect.anchoredPosition = offset + new Vector2(-fromRight, 0f);

        Image image = go.GetComponent<Image>();

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        float speed = speeds[index];
        button.onClick.AddListener(() => SetSpeed(speed));

        GameObject textObject = new GameObject("Label", typeof(RectTransform));
        textObject.transform.SetParent(go.transform, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = labels[index];
        text.fontSize = 32f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;

        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;

        return image;
    }
}