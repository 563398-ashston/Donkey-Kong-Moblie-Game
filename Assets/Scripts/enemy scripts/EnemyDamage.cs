using UnityEditor;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 100;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            PlayerHealth health = collision.gameObject.GetComponentInParent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
            else
            {
                Debug.LogWarning("cant find player health script btw");
            }
        }
    }
}

