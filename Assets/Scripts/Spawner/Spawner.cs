using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float spawnRate = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
    }

    void SpawnEnemy()
    {
        Vector2 spawnPos = Random.insideUnitCircle * 8f;

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}