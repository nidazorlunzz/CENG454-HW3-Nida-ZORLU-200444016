using UnityEngine;

public class DirectChaseStrategy : IEnemyStrategy
{
    public void Move(Transform enemy, Transform target, float speed)
    {
        enemy.position = Vector2.MoveTowards(
            enemy.position,
            target.position,
            speed * Time.deltaTime
        );
    }
}