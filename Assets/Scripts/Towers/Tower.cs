using UnityEngine;

[System.Serializable]
public class TowerUpgrade
{
    public int cost;
    public float damage;
    public float range;
    public float fireRate;
}

public class Tower : MonoBehaviour
{
    public string towerName = "Archer Tower";
    public float range = 3.5f;
    public float fireRate = 1f;
    public float damage = 25f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Upgrades (stats AFTER buying each level)")]
    public TowerUpgrade[] upgrades = new TowerUpgrade[]
    {
        new TowerUpgrade { cost = 40,  damage = 35f, range = 4.0f, fireRate = 1.2f },
        new TowerUpgrade { cost = 75,  damage = 50f, range = 4.5f, fireRate = 1.5f },
        new TowerUpgrade { cost = 120, damage = 75f, range = 5.0f, fireRate = 1.8f },
    };

    [Header("Selling")]
    public float sellRefund = 0.7f;
    [HideInInspector] public int invested; // gold spent on this tower (set by TowerPlacer)

    public int Level { get; private set; }  // number of upgrades bought
    public bool IsMaxLevel => Level >= upgrades.Length;
    public TowerUpgrade NextUpgrade => IsMaxLevel ? null : upgrades[Level];
    public int SellValue => Mathf.RoundToInt(invested * sellRefund);

    private float cooldown;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    public bool TryUpgrade()
    {
        if (IsMaxLevel) return false;
        if (GameManager.Instance == null) return false;

        TowerUpgrade u = upgrades[Level];
        if (!GameManager.Instance.SpendGold(u.cost)) return false;

        damage = u.damage;
        range = u.range;
        fireRate = u.fireRate;
        invested += u.cost;
        Level++;
        return true;
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        Transform target = FindTarget();
        if (target != null)
        {
            Shoot(target);
            cooldown = 1f / fireRate;
        }
    }

    void LateUpdate()
    {
        if (sr != null)
            sr.sortingOrder = 1000 - Mathf.RoundToInt(transform.position.y * 10f);
    }

    Transform FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        Transform best = null;
        float bestDist = Mathf.Infinity;

        foreach (Collider2D h in hits)
        {
            if (!h.CompareTag("Enemy")) continue;

            float d = (h.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = h.transform;
            }
        }
        return best;
    }

    void Shoot(Transform target)
    {
        Vector3 spawn = firePoint != null ? firePoint.position : transform.position;
        GameObject go = Instantiate(projectilePrefab, spawn, Quaternion.identity);
        go.GetComponent<Projectile>().Seek(target, damage);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}