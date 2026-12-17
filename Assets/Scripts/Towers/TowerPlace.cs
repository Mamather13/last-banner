using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TowerPlacer : MonoBehaviour
{
    public GameObject towerPrefab;
    public int towerCost = 50;
    public float checkRadius = 0.5f;
    public LayerMask blockedLayers;

    public Color validColor = new Color(0.4f, 1f, 0.4f, 0.75f);
    public Color invalidColor = new Color(1f, 0.3f, 0.3f, 0.75f);

    private GameObject ghost;
    private SpriteRenderer[] ghostRenderers;
    private bool placing;
    private bool canPlace;
    private Camera cam;
    private LineRenderer ghostRing;
    private Material ringMaterial;

    public bool IsPlacing => placing;

    void Awake()
    {
        cam = Camera.main;
    }

    public void BeginPlacement()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        CancelPlacement();

        ghost = Instantiate(towerPrefab);
        ghost.name = "TowerGhost";

        foreach (Tower t in ghost.GetComponentsInChildren<Tower>())
            t.enabled = false;
        foreach (Collider2D c in ghost.GetComponentsInChildren<Collider2D>())
            c.enabled = false;

        ghostRenderers = ghost.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer r in ghostRenderers)
            r.sortingOrder = 5000;

        BuildGhostRing();

        placing = true;
        UpdateGhost();
    }

    void BuildGhostRing()
    {
        Tower t = ghost.GetComponentInChildren<Tower>();
        float radius = t != null ? t.range : 3.5f;

        GameObject go = new GameObject("RangeRing");
        go.transform.SetParent(ghost.transform, false);

        ghostRing = go.AddComponent<LineRenderer>();
        ghostRing.useWorldSpace = false;
        ghostRing.loop = true;
        ghostRing.widthMultiplier = 0.06f;
        ghostRing.sortingOrder = 4999;

        const int n = 64;
        ghostRing.positionCount = n;
        for (int i = 0; i < n; i++)
        {
            float a = (i / (float)n) * Mathf.PI * 2f;
            ghostRing.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
        }

        if (ringMaterial == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            ringMaterial = new Material(shader);
        }
        ghostRing.material = ringMaterial;
    }

    public void EndPlacement()
    {
        if (!placing) return;

        UpdateGhost();

        if (canPlace && GameManager.Instance.SpendGold(towerCost))
        {
            GameObject placed = Instantiate(towerPrefab, ghost.transform.position, Quaternion.identity);
            Tower tower = placed.GetComponent<Tower>();
            if (tower != null) tower.invested = towerCost;
        }

        CancelPlacement();
    }

    public void CancelPlacement()
    {
        placing = false;
        if (ghost != null) Destroy(ghost);
        ghost = null;
    }

    void Update()
    {
        if (!placing) return;

        bool rightClick = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (rightClick || esc)
        {
            CancelPlacement();
            return;
        }

        UpdateGhost();
    }

    void UpdateGhost()
    {
        if (ghost == null || Mouse.current == null) return;

        Vector3 pos = MouseWorld();
        ghost.transform.position = pos;

        canPlace = IsValid(pos);

        Color tint = canPlace ? validColor : invalidColor;
        foreach (SpriteRenderer r in ghostRenderers)
            r.color = tint;

        if (ghostRing != null)
        {
            Color ringColor = canPlace ? new Color(0.4f, 1f, 0.4f, 0.9f) : new Color(1f, 0.3f, 0.3f, 0.9f);
            ghostRing.startColor = ghostRing.endColor = ringColor;
        }
    }

    Vector3 MouseWorld()
    {
        Vector2 sp = Mouse.current.position.ReadValue();
        Vector3 wp = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, -cam.transform.position.z));
        wp.z = 0f;
        return wp;
    }

    bool IsValid(Vector3 pos)
    {
        if (GameManager.Instance == null || GameManager.Instance.Gold < towerCost)
            return false;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return false;

        Vector3 vp = cam.WorldToViewportPoint(pos);
        if (vp.x < 0.02f || vp.x > 0.98f || vp.y < 0.02f || vp.y > 0.98f)
            return false;

        return Physics2D.OverlapCircle(pos, checkRadius, blockedLayers) == null;
    }

    void OnDrawGizmos()
    {
        if (!placing || ghost == null) return;
        Gizmos.color = canPlace ? Color.green : Color.red;
        Gizmos.DrawWireSphere(ghost.transform.position, checkRadius);
    }
}