using UnityEngine;

public class Tower : MonoBehaviour
{
    public float range = 3.5f;
    public float fireRate = 1f;
    public float damage = 25f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    private float cooldown;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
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