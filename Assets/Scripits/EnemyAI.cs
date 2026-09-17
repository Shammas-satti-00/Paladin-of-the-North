using UnityEngine;
using UnityEngine.AI;
using System.Collections;


[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public HealthSystem health;
    private Animator anim;
    private NavMeshAgent agent;

    [Header("AI Settings")]
    public float detectionRange = 15f;
    public float attack = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    public bool enableDebug = true;

    private float lastAttackTime;
    private bool isDead = false;
    private bool isAttacking = false;

    private enum EnemyState { Idle, Chase, Attack, Die }
    private EnemyState currentState = EnemyState.Idle;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (health == null)
            health = GetComponent<HealthSystem>();

        if (player == null)
            Debug.LogError("⚠️ EnemyAI: No Player found in scene!");

        TransitionToState(EnemyState.Idle);
    }

    void Update()
    {
        // Prevent update if destroyed or dead
        if (this == null || gameObject == null) return;
        if (isDead) return;
        if (player == null)
        {
            Debug.LogWarning($"{name}: Player reference lost, stopping AI.");
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdle(distance);
                break;
            case EnemyState.Chase:
                HandleChase(distance);
                break;
            case EnemyState.Attack:
                HandleAttack(distance);
                break;
        }
    }

    // ================== STATE LOGIC ==================

    void HandleIdle(float distance)
    {
        agent.isStopped = true;
        anim.ResetTrigger("Run");
        anim.ResetTrigger("Walk");
        anim.SetTrigger("Idle");

        if (distance <= detectionRange)
            TransitionToState(EnemyState.Chase);
    }

    void HandleChase(float distance)
    {
        if (distance > detectionRange)
        {
            TransitionToState(EnemyState.Idle);
            return;
        }

        if (distance <= attackRange)
        {
            TransitionToState(EnemyState.Attack);
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);
        anim.ResetTrigger("Idle");
        anim.SetTrigger("Run");
    }

    void HandleAttack(float distance)
    {
        agent.isStopped = true;

        // Face the player
        Vector3 lookDir = (player.position - transform.position).normalized;
        lookDir.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);

        if (distance > attackRange + 1f)
        {
            TransitionToState(EnemyState.Chase);
            return;
        }

        if (Time.time - lastAttackTime > attackCooldown && !isAttacking)
        {
            StartCoroutine(PerformAttack());
        }
    }

    // ================== ATTACK LOGIC ==================

    System.Collections.IEnumerator PerformAttack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        anim.ResetTrigger("Run");
        anim.ResetTrigger("Idle");
        anim.SetTrigger("Attack");

        if (enableDebug) Debug.Log($"{name} ⚔️ Attack triggered");

        yield return new WaitForSeconds(0.8f); // Adjust timing to match animation event

        DealDamageToPlayer();

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    void DealDamageToPlayer()
    {
        if (player == null) return;

        HealthSystem playerHealth = player.GetComponent<HealthSystem>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(Mathf.RoundToInt(attack)); // ✅ FIXED float → int
            if (enableDebug) Debug.Log($"{name} dealt 10 damage to Player");
        }
    }

    // ================== HEALTH & DEATH ==================

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health.TakeDamage(Mathf.RoundToInt(amount)); // ✅ FIXED float → int

        if (health.GetHealthPercent() <= 0)
            TransitionToState(EnemyState.Die);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (anim != null)
            anim.SetTrigger("Die");

        Debug.Log($"⚔️ {name} has fallen in battle! Hail Paladin!");

        // Disable the collider so it’s no longer interactable
        Collider col = GetComponent<Collider>();
        if (col) col.enabled = false;

        // Destroy safely after animation
        StartCoroutine(DestroyAfterDelay());
    }

    IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(2.5f);
        if (this != null && gameObject != null)
            Destroy(gameObject);
    }

    // ================== HELPERS ==================

    void TransitionToState(EnemyState newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        if (enableDebug) Debug.Log($"{name} → State: {newState}");
    }
}
