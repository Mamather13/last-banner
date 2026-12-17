using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

// Click a tower to see its range and upgrade/sell it.
// Add this to ONE empty GameObject in the Game scene. Everything else builds itself at runtime.
public class TowerSelector : MonoBehaviour
{
    public LayerMask towerLayers = ~0;
    public bool debugLogs = true;
    public Color rangeColor = new Color(0.3f, 0.9f, 1f, 0.9f);

    [Header("Panel (floats next to the selected tower)")]
    public Vector2 panelSize = new Vector2(460f, 270f);
    public float worldGap = 1.0f;        // distance from tower centre to panel edge, in world units
    public float screenMargin = 20f;     // keep this far from the screen edges
    public float bottomMargin = 160f;    // keep panel above the shop bar
    public float infoFontSize = 28f;
    public float buttonFontSize = 26f;
    public float buttonHeight = 76f;

    private Camera cam;
    private Tower selected;
    private LineRenderer ring;
    private float ringRadius = -1f;

    private Canvas canvas;
    private RectTransform panelRT;
    private GameObject panel;
    private TMP_Text infoText, upgradeLabel, sellLabel;
    private Button upgradeBtn, sellBtn;

    void Start()
    {
        cam = Camera.main;
        if (debugLogs) Debug.Log("TowerSelector: started.");
        BuildRing();
        BuildPanel();
        Deselect();
    }

    void Update()
    {
        if (panel == null) return;

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            Deselect();
            return;
        }
        HandleClick();

        if (selected != null) Refresh();
    }

    void LateUpdate()
    {
        if (panel != null && selected != null) PositionPanel();
    }

    void HandleClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        if (IsOverBlockingUI(out string uiName))
        {
            if (debugLogs) Debug.Log("TowerSelector: click ignored, UI in the way: " + uiName);
            return;
        }
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        foreach (TowerPlacer p in FindObjectsByType<TowerPlacer>(FindObjectsSortMode.None))
            if (p.IsPlacing) return;

        if (cam == null) cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("TowerSelector: no camera tagged MainCamera.");
            return;
        }

        Vector2 sp = Mouse.current.position.ReadValue();
        Vector3 wp = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, -cam.transform.position.z));

        Collider2D[] hits = Physics2D.OverlapPointAll(wp, towerLayers);
        if (debugLogs) Debug.Log("TowerSelector: click at " + wp + ", colliders under cursor: " + hits.Length);

        Tower best = null;
        foreach (Collider2D h in hits)
        {
            Tower t = h.GetComponentInParent<Tower>();
            if (t == null || !t.enabled) continue;
            // if towers overlap, pick the one drawn in front (lowest y)
            if (best == null || t.transform.position.y < best.transform.position.y) best = t;
        }

        if (best != null) Select(best);
        else Deselect();
    }

    // Only real UI (buttons, or our own panel) blocks world clicks.
    // Invisible full-screen panels/images no longer swallow them.
    bool IsOverBlockingUI(out string hitName)
    {
        hitName = null;
        if (EventSystem.current == null) return false;

        PointerEventData ped = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(ped, results);

        foreach (RaycastResult r in results)
        {
            GameObject go = r.gameObject;
            if (go.GetComponentInParent<Selectable>() != null ||
                (panel != null && go.transform.IsChildOf(panel.transform)))
            {
                hitName = go.name;
                return true;
            }
        }
        return false;
    }

    void Select(Tower t)
    {
        selected = t;
        ring.transform.position = t.transform.position;
        ring.gameObject.SetActive(true);
        ringRadius = -1f; // force redraw
        panel.SetActive(true);
        Refresh();
        PositionPanel();
    }

    void Deselect()
    {
        selected = null;
        if (ring != null) ring.gameObject.SetActive(false);
        if (panel != null) panel.SetActive(false);
    }

    void Refresh()
    {
        Tower t = selected;
        TowerUpgrade u = t.NextUpgrade;

        if (!Mathf.Approximately(ringRadius, t.range)) DrawRing(t.range);

        infoText.text =
            t.towerName + "  (Lv " + (t.Level + 1) + "/" + (t.upgrades.Length + 1) + ")\n" +
            Stat("Damage", t.damage, u != null ? (float?)u.damage : null) + "\n" +
            Stat("Range", t.range, u != null ? (float?)u.range : null) + "\n" +
            Stat("Fire rate", t.fireRate, u != null ? (float?)u.fireRate : null);

        if (u == null)
        {
            upgradeLabel.text = "MAX";
            upgradeBtn.interactable = false;
        }
        else
        {
            upgradeLabel.text = "Upgrade\n" + u.cost + "g";
            upgradeBtn.interactable = GameManager.Instance != null && GameManager.Instance.Gold >= u.cost;
        }

        sellLabel.text = "Sell\n+" + t.SellValue + "g";
    }

    static string Stat(string name, float cur, float? next)
    {
        string s = name + ": " + cur.ToString("0.##");
        if (next.HasValue && !Mathf.Approximately(next.Value, cur))
            s += "  ->  " + next.Value.ToString("0.##");
        return s;
    }

    void OnUpgradeClicked()
    {
        if (selected != null) selected.TryUpgrade();
    }

    void OnSellClicked()
    {
        if (selected == null) return;
        GameManager.Instance.AddGold(selected.SellValue);
        Destroy(selected.gameObject);
        Deselect();
    }

    // ---------- range ring ----------

    void BuildRing()
    {
        GameObject go = new GameObject("RangeRing");
        go.transform.SetParent(transform, false);

        ring = go.AddComponent<LineRenderer>();
        ring.useWorldSpace = false;
        ring.loop = true;
        ring.widthMultiplier = 0.06f;
        ring.positionCount = 64;
        ring.sortingOrder = 4000;

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        ring.material = new Material(shader);
        ring.startColor = ring.endColor = rangeColor;
    }

    void DrawRing(float radius)
    {
        ringRadius = radius;
        int n = ring.positionCount;
        for (int i = 0; i < n; i++)
        {
            float a = (i / (float)n) * Mathf.PI * 2f;
            ring.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
        }
    }

    // ---------- UI built in code ----------

    void BuildPanel()
    {
        Canvas found = FindFirstObjectByType<Canvas>();
        if (found == null)
        {
            Debug.LogError("TowerSelector: no Canvas found in the scene.");
            return;
        }
        canvas = found.rootCanvas;

        panel = new GameObject("TowerPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        panel.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 0.92f);

        panelRT = (RectTransform)panel.transform;
        panelRT.anchorMin = panelRT.anchorMax = new Vector2(0.5f, 0.5f);
        panelRT.pivot = new Vector2(0f, 0.5f);
        panelRT.sizeDelta = panelSize;

        // info text (top part)
        GameObject infoGO = new GameObject("Info", typeof(RectTransform));
        infoGO.transform.SetParent(panel.transform, false);
        infoText = infoGO.AddComponent<TextMeshProUGUI>();
        infoText.fontSize = infoFontSize;
        infoText.color = Color.white;
        infoText.alignment = TextAlignmentOptions.TopLeft;
        infoText.raycastTarget = false;
        RectTransform irt = (RectTransform)infoGO.transform;
        irt.anchorMin = Vector2.zero;
        irt.anchorMax = Vector2.one;
        irt.offsetMin = new Vector2(16f, buttonHeight + 24f);
        irt.offsetMax = new Vector2(-16f, -12f);

        // buttons (bottom part)
        float w = (panelSize.x - 48f) / 2f;
        upgradeBtn = MakeButton("UpgradeButton", new Vector2(16f, 12f), new Vector2(w, buttonHeight),
            new Color(0.2f, 0.6f, 0.25f), out upgradeLabel);
        sellBtn = MakeButton("SellButton", new Vector2(32f + w, 12f), new Vector2(w, buttonHeight),
            new Color(0.7f, 0.25f, 0.2f), out sellLabel);

        upgradeBtn.onClick.AddListener(OnUpgradeClicked);
        sellBtn.onClick.AddListener(OnSellClicked);
    }

    // Put the panel beside the selected tower; flip to the left side / clamp if it would leave the screen.
    void PositionPanel()
    {
        if (selected == null || panelRT == null) return;

        RectTransform crt = (RectTransform)canvas.transform;
        Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Rect r = crt.rect;
        Vector3 basePos = selected.transform.position;

        Vector2 pos = ToCanvas(basePos + Vector3.right * worldGap, uiCam, crt);
        Vector2 pivot = new Vector2(0f, 0.5f);

        if (pos.x + panelSize.x + screenMargin > r.xMax)
        {
            pos = ToCanvas(basePos + Vector3.left * worldGap, uiCam, crt);
            pivot = new Vector2(1f, 0.5f);
        }

        float halfH = panelSize.y * 0.5f;
        pos.y = Mathf.Clamp(pos.y, r.yMin + bottomMargin + halfH, r.yMax - screenMargin - halfH);
        pos.x = Mathf.Clamp(pos.x, r.xMin + screenMargin + (pivot.x > 0.5f ? panelSize.x : 0f),
                                   r.xMax - screenMargin - (pivot.x < 0.5f ? panelSize.x : 0f));

        panelRT.pivot = pivot;
        panelRT.anchoredPosition = pos;
    }

    Vector2 ToCanvas(Vector3 world, Camera uiCam, RectTransform crt)
    {
        Vector2 screen = cam.WorldToScreenPoint(world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(crt, screen, uiCam, out Vector2 local);
        return local;
    }

    Button MakeButton(string name, Vector2 pos, Vector2 size, Color color, out TMP_Text label)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(panel.transform, false);

        Image img = go.GetComponent<Image>();
        img.color = color;

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        GameObject lgo = new GameObject("Label", typeof(RectTransform));
        lgo.transform.SetParent(go.transform, false);
        TextMeshProUGUI tmp = lgo.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = buttonFontSize;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        RectTransform lrt = (RectTransform)lgo.transform;
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = lrt.offsetMax = Vector2.zero;

        label = tmp;
        return go.GetComponent<Button>();
    }
}