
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

    [Header("Shield")]
    [SerializeField] private GameObject shieldBubble;

    private bool isDead;
    private bool hasShield;

    private void Start()
    {
        currentHealth = maxHealth;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        if (shieldBubble != null)
            shieldBubble.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        // Shield absorbs the hit and disappears.
        if (hasShield)
        {
            AudioManager.instance.PlaySFX("BubbleBreak");
            hasShield = false;
            shieldBubble.SetActive(false);
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }

    public void ActivateShield()
    {
        if (isDead || shieldBubble == null)
            return;

        hasShield = true;
        shieldBubble.SetActive(true);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        AudioManager.instance.PauseMusic();
        AudioManager.instance.PlaySFX("MarioDeath");

        StartCoroutine(ShowGameOver());
    }

    private IEnumerator ShowGameOver()
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(deathDelay);

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(true);
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        hasShield = false;

        if (shieldBubble != null)
            shieldBubble.SetActive(false);

        Time.timeScale = 1f;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        AudioManager.instance.ResumeMusic();
    }
}
