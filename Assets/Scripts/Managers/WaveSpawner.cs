using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject gruntPrefab;
    public GameObject fastPrefab;
    public GameObject brutePrefab;
    public GameObject bossPrefab;

    [Header("Waves")]
    public int totalWaves = 10;
    public float firstWaveDelay = 10f;
    public float timeBetweenWaves = 15f;
    public float healthGrowthPerWave = 0.15f;

    [Header("UI")]
    public TMP_Text waveText;
    public TMP_Text countdownText;

    public int CurrentWave { get; private set; }

    private bool skipRequested;

    void Start()
    {
        Enemy.AliveCount = 0;
        UpdateWaveText();
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        yield return Countdown(firstWaveDelay);

        for (int w = 1; w <= totalWaves; w++)
        {
            CurrentWave = w;
            UpdateWaveText();
            yield return SpawnWave(w);

            if (w < totalWaves)
                yield return Countdown(timeBetweenWaves);
        }

        if (countdownText != null) countdownText.text = "Defeat the last orcs!";

        while (CountAliveEnemies() > 0)
        {
            if (GameManager.Instance.IsGameOver) yield break;
            yield return null;
        }

        if (countdownText != null) countdownText.text = "";
        GameManager.Instance.Win();
    }

    IEnumerator Countdown(float seconds)
    {
        skipRequested = false;
        float t = seconds;

        while (t > 0f && !skipRequested)
        {
            if (countdownText != null)
                countdownText.text = "Next wave in " + Mathf.CeilToInt(t);
            t -= Time.deltaTime;
            yield return null;
        }

        if (countdownText != null) countdownText.text = "";
    }

    public void SkipCountdown()
    {
        skipRequested = true;
    }

    IEnumerator SpawnWave(int w)
    {
        List<GameObject> queue = new List<GameObject>();
        bool bossWave = (w == totalWaves);

        int grunts = bossWave ? 6 : 4 + w * 2;
        int fast = w >= 3 ? (w - 1) / 2 + 1 : 0;
        int brutes = w >= 5 ? (w - 3) / 2 : 0;

        for (int i = 0; i < grunts; i++) queue.Add(gruntPrefab);
        for (int i = 0; i < fast; i++) if (fastPrefab != null) queue.Add(fastPrefab);
        for (int i = 0; i < brutes; i++) if (brutePrefab != null) queue.Add(brutePrefab);

        for (int i = queue.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            GameObject tmp = queue[i];
            queue[i] = queue[j];
            queue[j] = tmp;
        }

        float multiplier = 1f + healthGrowthPerWave * (w - 1);
        float interval = Mathf.Max(0.4f, 1.2f - 0.05f * w);

        foreach (GameObject prefab in queue)
        {
            Spawn(prefab, multiplier);
            yield return new WaitForSeconds(interval);
        }

        if (bossWave && bossPrefab != null)
        {
            yield return new WaitForSeconds(1.5f);
            Spawn(bossPrefab, 1f);
        }
    }

    void Spawn(GameObject prefab, float healthMultiplier)
    {
        GameObject go = Instantiate(prefab, Waypoints.points[0].position, Quaternion.identity);
        Enemy e = go.GetComponent<Enemy>();
        if (e != null) e.ScaleHealth(healthMultiplier);
    }

    void UpdateWaveText()
    {
        if (waveText != null)
            waveText.text = "Wave: " + CurrentWave + "/" + totalWaves;
    }
    int CountAliveEnemies()
    {
    return FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
    }
}