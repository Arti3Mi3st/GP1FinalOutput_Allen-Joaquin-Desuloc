using UnityEngine;

public class DamageManager : MonoBehaviour
{
    [Header("Damage Settings")]
    public PlayerHealth playerHealth;

    [Tooltip("Set how much damage will be dealt to the player when they collide")]
    [Min(1)]
    public int damageAmount = 1;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerHealth.TakeDamage(damageAmount);
        }
    }
}
