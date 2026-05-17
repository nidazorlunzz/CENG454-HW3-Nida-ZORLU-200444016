using UnityEngine;

public class ZigZagStrategy : IEnemyStrategy
{
    public void Move(Transform enemy, Transform target, float speed)
    {
        Vector2 direction = (target.position - enemy.position).normalized;

        Vector2 zigzag = new Vector2(
            Mathf.Sin(Time.time * 5f),
            Mathf.Cos(Time.time * 5f)
        ) * 0.3f;

        enemy.position += (Vector3)(direction + zigzag).normalized * speed * Time.deltaTime;
    }
}