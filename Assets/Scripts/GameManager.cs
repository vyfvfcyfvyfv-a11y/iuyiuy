using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int score;
    private bool isGameOver;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
            Restart();
    }

    public void AddScore(int amount)
    {
        score += amount;
        HUD.Instance.UpdateScore(score);
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        HUD.Instance.ShowGameOver();
    }

    void Restart()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
