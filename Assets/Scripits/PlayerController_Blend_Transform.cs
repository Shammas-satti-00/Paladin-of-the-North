using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class PlayerController_StateBased : MonoBehaviour
{
    public enum PlayerState
    {
        Idle,
        Moving,
        Jumping,
        Falling,
        Attacking,
        Dying
    }
    [Header("Combat References")]
    public Collider attackCollider;   // The sword collider
    public int attackDamage = 25;     // How much damage per hit


    [Header("Movement Settings")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6f;
    public float rotationSmoothTime = 0.1f;
    public float jumpHeight = 2f;
    public float gravity = -9.8f;
    public bool enableDebug = true;

    [Header("Combat Settings")]
    [Tooltip("Duration of attack animation in seconds")]
    public float attackDuration = 1.2f;

    [Header("References")]
    public Transform cameraTransform;

    private Animator anim;
    private CharacterController controller;
    private float turnSmoothVelocity;
    private float verticalVelocity;
    private bool isGrounded;
    private PlayerState currentState;

    void Awake()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
            cameraTransform = Camera.main?.transform;

        currentState = PlayerState.Idle;
    }

    void Update()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                HandleIdle();
                break;
            case PlayerState.Moving:
                HandleMovement();
                break;
            case PlayerState.Jumping:
            case PlayerState.Falling:
                HandleAirMovement();
                break;
            case PlayerState.Attacking:
                // Attack animation is handled by coroutine
                break;
        }
    }

    // -------------------- STATES --------------------

    void HandleIdle()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (Input.GetMouseButtonDown(0))
        {
            TransitionToState(PlayerState.Attacking);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TransitionToState(PlayerState.Jumping);
            return;
        }

        if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f)
        {
            TransitionToState(PlayerState.Moving);
            return;
        }

        anim.ResetTrigger("Walk");
        anim.ResetTrigger("Run");
        anim.SetTrigger("Idle");
    }

    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool running = Input.GetKey(KeyCode.LeftShift);
        bool hasInput = Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f;

        if (Input.GetMouseButtonDown(0))
        {
            TransitionToState(PlayerState.Attacking);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TransitionToState(PlayerState.Jumping);
            return;
        }

        if (!hasInput)
        {
            TransitionToState(PlayerState.Idle);
            return;
        }

        // --- Direction relative to camera ---
        Vector3 direction = new Vector3(h, 0, v).normalized;
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

        // --- Smoothly rotate player (Elden Ring style) ---
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * (1f / rotationSmoothTime));

        // --- Smooth move speed blend ---
        float targetSpeed = running ? runSpeed : walkSpeed;
        Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

        controller.Move(moveDir.normalized * targetSpeed * Time.deltaTime);

        // --- Animation handling ---
        if (running)
            anim.SetTrigger("Run");
        else
            anim.SetTrigger("Walk");

        ApplyGravity();
    }

    void HandleAirMovement()
    {
        // Apply gravity
        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

        if (verticalVelocity < 0 && currentState != PlayerState.Falling)
        {
            anim.ResetTrigger("Jump");
            StartCoroutine(DelayedTrigger("Fall"));
            if (enableDebug) Debug.Log("🪂 Fall Trigger Sent to Animator");
            currentState = PlayerState.Falling;
        }

        // Allow movement while jumping/falling
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f)
        {
            Vector3 direction = new Vector3(h, 0, v).normalized;
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * walkSpeed * Time.deltaTime);
        }

        // Detect landing
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
            anim.ResetTrigger("Fall");
            StartCoroutine(DelayedTrigger("Land"));
            if (enableDebug) Debug.Log("🏃 Land Trigger Sent to Animator");
            TransitionToState(PlayerState.Idle);
        }
    }

    void HandleAttack()
    {
        anim.SetTrigger("Attack");
        if (enableDebug) Debug.Log("⚔️ Player Attack started");

        // Enable sword collider for a short duration
        if (attackCollider != null)
            attackCollider.enabled = true;
        else
            Debug.LogWarning("⚠️ No Attack Collider assigned to Player!");

        // End attack after animation duration
        Invoke(nameof(EndAttack), attackDuration);
    }



    void HandleDie()
    {
        anim.SetTrigger("Die");
        if (enableDebug) Debug.Log("💀 Player died");
    }

    // -------------------- HELPERS --------------------

    void TransitionToState(PlayerState newState)
    {
        if (enableDebug) Debug.Log($"🔄 Transition: {currentState} → {newState}");
        currentState = newState;

        switch (newState)
        {
            case PlayerState.Jumping:
                StartJump();
                break;
            case PlayerState.Attacking:
                HandleAttack();
                break;
            case PlayerState.Dying:
                HandleDie();
                break;
        }
    }

    void StartJump()
    {
        if (controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            StartCoroutine(DelayedTrigger("Jump"));
            if (enableDebug) Debug.Log("🟩 Jump Trigger Sent to Animator");
        }
    }

    IEnumerator DelayedTrigger(string triggerName)
    {
        yield return null; // Wait one frame to ensure Animator is ready
        anim.SetTrigger(triggerName);
    }

    void EndAttack()
    {
        if (attackCollider != null)
            attackCollider.enabled = false;

        if (enableDebug) Debug.Log("✅ Attack ended, collider disabled");
        TransitionToState(PlayerState.Idle);
    }


    void ApplyGravity()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}
