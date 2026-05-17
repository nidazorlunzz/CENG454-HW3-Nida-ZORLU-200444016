using UnityEngine;

public interface IEnemyStrategy
{
    void Move(Transform enemy, Transform target, float speed);
}