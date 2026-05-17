using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 5f;
    public int damage = 1;
    public float lifeTime = 2f;

    private Vector2 direction;
    private float timer;

    public void Fire(Vector2 fireDirection)
    {
        direction = fireDirection.normalized;
        timer = lifeTime;
        gameObject.SetActive(true);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            gameObject.SetActive(false);
        }
    }
}