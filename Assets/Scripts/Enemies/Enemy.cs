using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static int AliveCount;

    public float maxHealth = 100f;
    public int goldReward = 10;
    public int lifeDamage = 1;

    private float health;
    private bool dead = false;
    private HealthBar bar;

    void Awake()
    {
        health = maxHealth;
        AliveCount++;

        bar = GetComponent<HealthBar>();
        if (bar == null) bar = gameObject.AddComponent<HealthBar>();
    }

    void OnDestroy()
    {
        AliveCount = Mathf.Max(0, AliveCount - 1);
    }

    public void ScaleHealth(float multiplier)
    {
        maxHealth *= multiplier;
        health = maxHealth;
        if (bar != null) bar.SetRatio(1f);
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;

        health -= amount;
        DamagePopup.Create(transform.position + new Vector3(0f, 0.9f, 0f), amount);
        if (bar != null) bar.SetRatio(health / maxHealth);

        if (health <= 0f) Die();
    }

    void Die()
    {
        dead = true;
        if (GameManager.Instance != null)
            GameManager.Instance.AddGold(goldReward);
        Destroy(gameObject);
    }
}