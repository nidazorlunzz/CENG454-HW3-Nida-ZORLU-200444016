using UnityEngine;

public class WeaponDecorator : MonoBehaviour
{
    public PlayerShooter shooter;

    void Start()
    {
        if (shooter != null)
        {
            shooter.fireRate = 0.1f;
        }
    }
}