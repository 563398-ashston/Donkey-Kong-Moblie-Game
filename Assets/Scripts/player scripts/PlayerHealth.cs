
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private float deathDelay = 3f;

    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Pause the background music.
        AudioManager.instance.PauseMusic();

        // Play the death sound.
        AudioManager.instance.PlaySFX("MarioDeath");

        // Wait before displaying the Game Over canvas.
        StartCoroutine(ShowGameOver());
    }

    private IEnumerator ShowGameOver()
    {   
        Time.timeScale = 0f;
        
        yield return new WaitForSecondsRealtime(deathDelay);

        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(true);
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;

        Time.timeScale = 1f;

        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(false);
        }

        AudioManager.instance.ResumeMusic();
    }
}
