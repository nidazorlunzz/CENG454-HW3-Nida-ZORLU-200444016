using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;

    private Transform target;
    private IEnemyStrategy strategy;

    void Start()
    {
        GameObject core = GameObject.FindGameObjectWithTag("Core");

        if (core != null)
        {
            target = core.transform;
        }
        strategy = new DirectChaseStrategy();
    }

    void Update()
   {
    if (target == null) return;

    strategy.Move(transform, target, speed);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        IDamageable damageable =
            collision.gameObject.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(1);
        }

        Destroy(gameObject);
    }
}