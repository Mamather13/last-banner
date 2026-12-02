using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;

    [HideInInspector] public float slowFactor = 1f;

    private int index = 1;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        if (Waypoints.points == null || Waypoints.points.Length < 2)
        {
            Debug.LogError("No waypoints found. Is the Waypoints object in the scene?");
            enabled = false;
            return;
        }
        transform.position = Waypoints.points[0].position;
    }

    void Update()
    {
        Vector3 target = Waypoints.points[index].position;
        Vector3 dir = target - transform.position;

        if (sr != null && Mathf.Abs(dir.x) > 0.01f)
            sr.flipX = dir.x < 0;

        transform.position = Vector3.MoveTowards(
            transform.position, target, speed * slowFactor * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            index++;
            if (index >= Waypoints.points.Length)
            {
                ReachBase();
            }
        }
    }

    void ReachBase()
    {
        // later: GameManager.Instance.LoseLife();
        Destroy(gameObject);
    }
}