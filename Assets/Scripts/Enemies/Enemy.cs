using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static int AliveCount;

    public float maxHealth = 100f;
    public int goldReward = 10;
    public int lifeDamage = 1;

    private float health;
    private bool dead = false;

    void Awake()
    {
        health = maxHealth;
        AliveCount++;
    }

    void OnDestroy()
    {
        AliveCount = Mathf.Max(0, AliveCount - 1);
    }

    public void ScaleHealth(float multiplier)
    {
        maxHealth *= multiplier;
        health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;
        health -= amount;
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