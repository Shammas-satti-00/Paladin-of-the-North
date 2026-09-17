//using UnityEngine;
//using System.Collections;

//public class EnemyHealth : MonoBehaviour
//{
//    [Header("Health Settings")]
//    public float maxHealth = 100f;
//    private float currentHealth;
//    private bool isDead;

//    private EnemyAIBlend ai;

//    void Awake()
//    {
//        ai = GetComponent<EnemyAIBlend>();
//        currentHealth = maxHealth;
//    }

//    public void TakeDamage(float damage)
//    {
//        // Prevent accessing destroyed objects
//        if (isDead || this == null || gameObject == null)
//            return;

//        currentHealth -= damage;

//        if (ai != null)
//            Debug.Log($"{name} took {damage} damage. HP left: {currentHealth}");

//        if (currentHealth <= 0)
//            StartCoroutine(DieRoutine());
//    }

//    IEnumerator DieRoutine()
//    {
//        if (isDead || this == null || gameObject == null)
//            yield break;

//        isDead = true;

//        if (ai != null)
//            yield return StartCoroutine(ai.DieRoutine());

//        // Optional small delay before disabling (lets animation finish)
//        yield return new WaitForSeconds(0.1f);

//        // Instead of destroying — disable for pooling
//        gameObject.SetActive(false);
//    }

//    public void ResetHealth()
//    {
//        isDead = false;
//        currentHealth = maxHealth;
//        gameObject.SetActive(true);
//    }
//}
