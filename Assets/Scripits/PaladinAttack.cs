using UnityEngine;

public class PaladinAttack : MonoBehaviour
{
    [Header("References")]
    public Animator animator;                 // Paladin Animator
    public ParticleSystem fireEffectPrefab;   // Assign fire/smoke prefab in Inspector
    public Transform spawnPoint;              // Optional: point where fire spawns (e.g., hand or sword tip)

    [Header("Settings")]
    public float effectDuration = 1f;         // Auto-destroy delay

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left click = attack
        {
            animator.SetTrigger("Attack");
            PlayFireEffect();
        }
    }

    void PlayFireEffect()
    {
        if (fireEffectPrefab == null)
        {
            Debug.LogWarning("No Fire Effect prefab assigned!");
            return;
        }

        // Determine spawn position
        Vector3 spawnPos;
        if (spawnPoint != null)
            spawnPos = spawnPoint.position;
        else
            spawnPos = transform.position + transform.forward * 1.2f + Vector3.up * 1.0f;
        // roughly in front of player if no spawn point set

        // Spawn the effect
        ParticleSystem fx = Instantiate(fireEffectPrefab, spawnPos, Quaternion.identity);

        // Optional: rotate effect to match player facing
        fx.transform.forward = transform.forward;

        // Auto-destroy after short delay
        Destroy(fx.gameObject, effectDuration);
    }
}
