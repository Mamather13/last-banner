using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;

    [HideInInspector] public float slowFactor = 1f;

    private int index = 1;
    private SpriteRenderer sr;
    private Vector3 offset;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        if (Waypoints.points == null || Waypoints.points.Length < 2)
        {
            Debug.LogError("No waypoints found.");
            enabled = false;
            return;
        }

        offset = new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), 0f);
        transform.position = Waypoints.points[0].position + offset;
    }

    void Update()
    {
        Vector3 target = Waypoints.points[index].position + offset;
        Vector3 dir = target - transform.position;

        if (sr != null && Mathf.Abs(dir.x) > 0.1f)
            sr.flipX = dir.x < 0f;

        transform.position = Vector3.MoveTowards(
            transform.position, target, speed * slowFactor * Time.deltaTime);

        if ((transform.position - target).sqrMagnitude < 0.0025f)
        {
            index++;
            if (index >= Waypoints.points.Length)
                ReachBase();
        }
    }

    void LateUpdate()
    {
        if (sr != null)
            sr.sortingOrder = 1000 - Mathf.RoundToInt(transform.position.y * 10f);
    }

    void ReachBase()
    {
    int damage = 1;
    Enemy e = GetComponent<Enemy>();
    if (e != null) damage = e.lifeDamage;

    if (GameManager.Instance != null)
        GameManager.Instance.LoseLife(damage);

    Destroy(gameObject);
    }
}