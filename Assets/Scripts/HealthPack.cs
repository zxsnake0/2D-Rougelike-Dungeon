using UnityEngine;

public class HealthPack : MonoBehaviour
{
    [Header("Healing Settings")]
    [SerializeField] private int healthAmount = 2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerHealth playerHealth))
        {
            if (playerHealth.currentHealth < playerHealth.maxHealth)
            {
                playerHealth.Heal(healthAmount);
                Destroy(gameObject);
            }
        }
    }
}