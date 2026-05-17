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
        GameObject bulletObject = bulletPool.GetObject();
        bulletObject.transform.position = transform.position;

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        bullet.Fire(Vector2.up);
    }
}