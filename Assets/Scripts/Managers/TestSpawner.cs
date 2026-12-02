using UnityEngine;

public class TestSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float interval = 2f;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Instantiate(enemyPrefab, Waypoints.points[0].position, Quaternion.identity);
        }
    }
}