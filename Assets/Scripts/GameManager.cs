using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int Lives { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ResetGame();
    }

    public void AddScore(int points)
    {
        Score += points;
        Debug.Log($"Score: {Score}");
    }

    public void LoseLife()
    {
        Lives--;
        Debug.Log($"Lives: {Lives}");

        if (Lives <= 0)
        {
            GameOver();
        }
    }

    public void ResetGame()
    {
        Score = 0;
        Lives = 3;
        Debug.Log("Game Reset");
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");
        // Implement additional game over logic here
    }
}
