
using UnityEngine;

public class XProjectile : MonoBehaviour
{
    private float speed;
    private float lifeTime;
    private int damage;
    private Vector2 direction;

    public void Initialize(
        Vector2 shotDirection,
        int shotDamage,
        float shotSpeed,
        float projectileLifeTime,
        float projectileScale)
    {
        direction = shotDirection.normalized;
        damage = shotDamage;
        speed = shotSpeed;
        lifeTime = projectileLifeTime;

        transform.localScale *= projectileScale;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy =
                other.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
                enemy.TakeDamage(damage);

            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
