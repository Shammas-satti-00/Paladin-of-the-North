using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Assign the player's HealthSystem script here.")]
    public HealthSystem playerHealth;

    [Tooltip("Assign the UI Slider that shows player health.")]
    public Slider healthSlider;

    void Start()
    {
        if (playerHealth == null)
        {
            Debug.LogWarning("PlayerHealthUI: Player HealthSystem not assigned!");
            return;
        }

        if (healthSlider == null)
        {
            Debug.LogWarning("PlayerHealthUI: Slider not assigned!");
            return;
        }

        // Initialize
        healthSlider.value = playerHealth.GetHealthPercent();

        // Subscribe to event
        playerHealth.OnHealthChanged += UpdateBar;
    }

    void UpdateBar(float normalizedHealth)
    {
        if (healthSlider != null)
            healthSlider.value = normalizedHealth;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateBar;
    }
}
