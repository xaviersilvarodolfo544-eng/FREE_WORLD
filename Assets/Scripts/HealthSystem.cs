
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    public bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        Debug.Log("Vida: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        Debug.Log("Vida recuperada: " + currentHealth);
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Personagem derrotado!");
    }
}
