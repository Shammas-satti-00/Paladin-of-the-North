using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
 public int damage = 25;       // Damage value set from player
public GameObject owner;      // The player

    private void OnTriggerEnter(Collider other)
    {
        // Ignore self-collision
        if (other.gameObject == owner) return;

        HealthSystem target = other.GetComponentInParent<HealthSystem>();
        if (target != null)
        {
            target.TakeDamage(damage);
            Debug.Log($"💥 {owner.name} hit {other.name} for {damage} damage!");
        }
    }
}
