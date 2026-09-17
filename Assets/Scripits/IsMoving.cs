using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController_Strafe_Attack_Jump : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;
    public float mouseSensitivity = 150f;

    [Header("References")]
    public Transform cameraTransform;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isAttacking = false;

    private float xRotation = 0f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCameraRotation();

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isAttacking)
        {
            Jump();
        }

        // Attack
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            Attack();
        }

        if (!isAttacking)
        {
            HandleMovement();
        }

        ApplyGravity();
    }

    void HandleCameraRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -45f, 60f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move.Normalize();

        controller.Move(move * speed * Time.deltaTime);

        // Set IsMoving parameter for animations
        bool isMoving = move.magnitude > 0.1f;
        animator.SetBool("IsMoving", isMoving);

        Debug.Log($"Move Input: X={moveX}, Z={moveZ}, IsMoving={isMoving}");
    }

    void Jump()
    {
        velocity.y = jumpForce;
        animator.SetTrigger("Jump");
        Debug.Log("Jump triggered");
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Attack()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");
        Debug.Log("Attack triggered");
    }

    // Animation Event at end of attack animation
    public void EndAttack()
    {
        isAttacking = false;
        Debug.Log("Attack ended");
    }
}
