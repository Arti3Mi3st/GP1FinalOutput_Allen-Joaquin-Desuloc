
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int health;
    public int maxHealth = 3;

    public static event Action OnPlayerDeath;

    public event Action<int, int> OnHealthChanged;

    public PlayerMovement playerMovement;
    public FirstPersonCamera firstPersonCamera;

    void Awake()
    {
        health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || health <= 0)
            return;

        health = Mathf.Max(0, health - amount);

        OnHealthChanged?.Invoke(health, maxHealth);

        if (health <= 0)
        {
            if (playerMovement != null)
                playerMovement.enabled = false;

            if (firstPersonCamera != null)
                firstPersonCamera.enabled = false;

            OnPlayerDeath?.Invoke();

            SceneManager.LoadScene("FeedbackScene");
        }
    }
}
