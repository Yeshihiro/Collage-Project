using UnityEngine;
using UnityEngine.InputSystem;

public class WindRunnerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.5f;
    [SerializeField] private LayerMask groundMask;

    [Header("Animator")]
    [SerializeField] private Animator animator;

    [SerializeField] private Rigidbody rigidbodyComponent;
    private Vector2 moveInput;
    private bool isSprinting;
    private bool isGrounded;
    private bool canJump = true;
    private bool jumpPressed;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    public bool IsMoving => moveInput.sqrMagnitude > 0.01f;
    public bool IsSprinting => isSprinting;
    public bool IsGrounded => isGrounded;
    public float VerticalVelocity => rigidbodyComponent != null ? rigidbodyComponent.linearVelocity.y : 0f;
    
    private void Update()
    {
        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        float targetSpeed = 0f;
        float animationSpeed = 0f;
        Vector3 moveDirection = Vector3.zero;

        if (isMoving)
        {
            moveDirection = rigidbodyComponent.transform.forward * moveInput.y + rigidbodyComponent.transform.right * moveInput.x;
            moveDirection.y = 0f;
            if (moveDirection.sqrMagnitude > 1f)
                moveDirection.Normalize();

            targetSpeed = isSprinting ? runSpeed : walkSpeed;
            animationSpeed = targetSpeed / runSpeed;
        }

        Vector3 velocity = rigidbodyComponent.linearVelocity;
        velocity.x = moveDirection.x * targetSpeed;
        velocity.z = moveDirection.z * targetSpeed;

        isGrounded = CheckGrounded();

        canJump = isGrounded && rigidbodyComponent.linearVelocity.y <= 0.01f;

        if (jumpPressed)
        {
            if (canJump)
            {
                velocity.y = jumpForce;
                canJump = false;
                isGrounded = false;
                animator.SetTrigger(JumpHash);
            }

            jumpPressed = false;
        }

        rigidbodyComponent.linearVelocity = velocity;

        animator.SetFloat(SpeedHash, animationSpeed, 0.1f, Time.fixedDeltaTime);
        animator.SetBool(IsGroundedHash, isGrounded);
    }

    private bool CheckGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
    }

    public void SetMoveInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void SetSprintInput(InputAction.CallbackContext context)
    {
        isSprinting = context.ReadValueAsButton();
    }

    public void SetJumpInput(InputAction.CallbackContext context)
    {
        if (context.performed)
            jumpPressed = true;
    }
}
