using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;

    private float currentHealth;

    void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        HUD.Instance.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth <= 0f)
            GameManager.Instance.GameOver();
    }
}
