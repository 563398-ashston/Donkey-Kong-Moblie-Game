
using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.ActivateShield();

            AudioManager.instance.PlaySFX("BubbleEquip");


            Destroy(gameObject);
        }
    }
}
