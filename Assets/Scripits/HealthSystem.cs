using UnityEngine;
using System;
using System.Collections;
public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;
    public event Action<float> OnHealthChanged; // Normalized health (0–1)
    public event Action OnDeath;
    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(GetHealthPercent());
        Debug.Log($"[HealthSystem] Initialized → {gameObject.name} | Health: {currentHealth}/{maxHealth}");
    }
    public void TakeDamage(int amount)
    {
        // 🔍 Check for invalid states
        if (isDead)
        {
            Debug.LogWarning($"[HealthSystem] {gameObject.name} is already dead. Ignoring damage.");
            return;
        }
        if (this == null || gameObject == null)
        {
            Debug.LogError($"[HealthSystem] Invalid reference on TakeDamage call!");
            return;
        }
        // 💥 Apply damage
        Debug.Log($"💥 [HealthSystem] {gameObject.name} took {amount} damage!");
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChanged?.Invoke(GetHealthPercent());
        Debug.Log($"❤️ [HealthSystem] {gameObject.name} Health updated → {currentHealth}/{maxHealth} ({GetHealthPercent() * 100:F1}%)");
        if (currentHealth <= 0)
        {
            Debug.Log($"☠️ [HealthSystem] {gameObject.name} reached 0 health. Triggering death.");
            Die();
        }
    }
    public float GetHealthPercent()
    {
        return (float)currentHealth / maxHealth;
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;
        // 🧾 Identify who died (player or enemy)
        string lowerName = gameObject.name.ToLower();

        if (lowerName.Contains("enemy") || lowerName.Contains("paladin"))
        {
            Debug.Log($"⚔️ Paladin Enemy Die — Hail Paladin!!");
        }
        else if (lowerName.Contains("player") || lowerName.Contains("guardian"))
        {
            Debug.Log($"💀 AH Snap! The Guardian of the Paladin died! 🛡️");
        }
        else
        {
            Debug.Log($"☠️ {gameObject.name} has died.");
        }
        OnDeath?.Invoke();
        StartCoroutine(DestroySafely());
    }
    private IEnumerator DestroySafely()
    {
        Debug.Log($"🕒 [HealthSystem] {gameObject.name} will be destroyed in 2.5 seconds...");
        yield return new WaitForSeconds(2.5f);
        if (this != null && gameObject != null)
        {
            Debug.Log($"🧹 [HealthSystem] Destroying object: {gameObject.name}");
            Destroy(gameObject);
        }
    }
}
