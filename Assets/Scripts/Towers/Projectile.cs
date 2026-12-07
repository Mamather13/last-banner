using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;

    private Transform target;
    private float damage;

    public void Seek(Transform newTarget, float newDamage)
    {
        target = newTarget;
        damage = newDamage;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dir = target.position - transform.position;
        float step = speed * Time.deltaTime;

        if (dir.magnitude <= step)
        {
            Hit();
            return;
        }

        transform.Translate(dir.normalized * step, Space.World);

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void Hit()
    {
        Enemy e = target.GetComponent<Enemy>();
        if (e != null) e.TakeDamage(damage);
        Destroy(gameObject);
    }
}