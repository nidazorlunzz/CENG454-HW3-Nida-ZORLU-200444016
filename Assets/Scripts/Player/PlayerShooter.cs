using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public ObjectPool bulletPool;
    public float fireRate = 0.3f;

    private float fireTimer;

    void Update()
    {
        fireTimer -= Time.deltaTime;

        if (Input.GetKey(KeyCode.Space) && fireTimer <= 0)
        {
            Shoot();
            fireTimer = fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPool == null) return;

        GameObject bulletObject =
            bulletPool.GetObject();

        bulletObject.transform.position =
            transform.position + Vector3.right * 1.5f;

        Bullet bullet =
            bulletObject.GetComponent<Bullet>();

        bullet.Fire(Vector2.right);
    }
}