using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float gameTime = 120f;

    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded) return;

        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            gameEnded = true;
            Debug.Log("YOU WIN");
        }
    }

    void OnEnable()
    {
        CoreHealth.OnCoreDestroyed += LoseGame;
    }

    void OnDisable()
    {
        CoreHealth.OnCoreDestroyed -= LoseGame;
    }

    void LoseGame()
    {
        gameEnded = true;
        Debug.Log("YOU LOSE");
    }
}