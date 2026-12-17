using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public float width = 0.9f;
    public float height = 0.12f;
    public float yOffset = 0.8f;
    public bool hideWhenFull = true;

    private Transform root;
    private SpriteRenderer bg;
    private SpriteRenderer fill;
    private SpriteRenderer owner;
    private static Sprite whiteSprite;

    static Sprite GetSprite()
    {
        if (whiteSprite == null)
        {
            Texture2D t = new Texture2D(1, 1);
            t.SetPixel(0, 0, Color.white);
            t.filterMode = FilterMode.Point;
            t.Apply();
            whiteSprite = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        }
        return whiteSprite;
    }

    void Awake()
    {
        owner = GetComponentInChildren<SpriteRenderer>();

        Vector3 s = transform.lossyScale;
        float sx = Mathf.Max(0.01f, Mathf.Abs(s.x));
        float sy = Mathf.Max(0.01f, Mathf.Abs(s.y));

        root = new GameObject("HealthBar").transform;
        root.SetParent(transform, false);
        root.localScale = new Vector3(1f / sx, 1f / sy, 1f);
        root.localPosition = new Vector3(0f, yOffset / sy, 0f);

        float border = 0.03f;
        bg = MakeBar("BG", new Color(0.1f, 0.1f, 0.1f, 0.9f));
        bg.transform.localPosition = new Vector3(-(width + border) / 2f, 0f, 0f);
        bg.transform.localScale = new Vector3(width + border, height + border, 1f);

        fill = MakeBar("Fill", Color.green);
        fill.transform.localPosition = new Vector3(-width / 2f, 0f, 0f);

        SetRatio(1f);
    }

    SpriteRenderer MakeBar(string barName, Color color)
    {
        GameObject go = new GameObject(barName);
        go.transform.SetParent(root, false);
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = GetSprite();
        r.color = color;
        return r;
    }

    public void SetRatio(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);
        fill.transform.localScale = new Vector3(width * ratio, height, 1f);
        fill.color = Color.Lerp(Color.red, Color.green, ratio);
        root.gameObject.SetActive(!(hideWhenFull && ratio >= 0.999f));
    }

    void LateUpdate()
    {
        if (owner == null) return;
        bg.sortingOrder = owner.sortingOrder + 1;
        fill.sortingOrder = owner.sortingOrder + 2;
    }
}