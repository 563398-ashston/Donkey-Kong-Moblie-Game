using UnityEngine;

public class BarrelDestroyer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Barrel"))
        {
            Destroy(collision.gameObject);
            AudioManager.instance.PlaySFX("BarrelBreak");
        }
    }
}