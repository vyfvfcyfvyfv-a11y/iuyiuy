using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public static HUD Instance { get; private set; }

    public Text healthText;
    public Text scoreText;
    public Text ammoText;
    public Text waveText;
    public Text gameOverText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateHealth(float current, float max)
    {
        if (healthText != null)
            healthText.text = "HP: " + Mathf.Ceil(current) + " / " + max;
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void UpdateAmmo(int current, int max)
    {
        if (ammoText != null)
            ammoText.text = current <= 0 ? "Reload..." : current + " / " + max;
    }

    public void UpdateWave(int wave)
    {
        if (waveText != null)
            waveText.text = "Wave " + wave;
    }

    public void ShowGameOver()
    {
        if (gameOverText != null)
            gameOverText.text = "GAME OVER\nPress R to restart";
    }
}
