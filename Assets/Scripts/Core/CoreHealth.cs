using UnityEngine;
using System;

public class CoreHealth : MonoBehaviour, IDamageable
{
    public int health = 20;

    public static event Action<int> OnHealthChanged;
    public static event Action OnCoreDestroyed;

    public void TakeDamage(int damage)
    {
        health -= damage;

        OnHealthChanged?.Invoke(health);

        if (health <= 0)
        {
            OnCoreDestroyed?.Invoke();
            Destroy(gameObject);
        }
    }
}