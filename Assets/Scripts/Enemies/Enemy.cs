using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int lifeDamage = 1;
    public float maxHealth = 100f;
    public int goldReward = 10;

    private float health;
    private bool dead = false;

    void Awake()
    {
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