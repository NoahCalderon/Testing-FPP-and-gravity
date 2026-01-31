using UnityEngine;

/// <summary>
/// Handles physics-based movement execution
/// Separated from input and ground detection for modularity
/// </summary>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(GroundDetector))]
public class CharacterMotor : MonoBehaviour
{
    [SerializeField] private MovementConfig config;
    [SerializeField] private PlayerEvents events;

    private CharacterController controller;
    private GroundDetector groundDetector;
    private IMovementInput input;

    private Vector3 velocity;
    private Vector3 moveDirection;
    private bool wasGrounded;

    // Public properties for other systems to query
    public Vector3 Velocity => velocity;
    public bool IsMoving => velocity.magnitude > 0.1f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        groundDetector = GetComponent<GroundDetector>();

        // Find input provider (supports any IMovementInput implementation)
        input = GetComponent<IMovementInput>();

        if (input == null)
        {
            Debug.LogError("No IMovementInput component found! Add DesktopMovementInput or similar.");
        }

        if (events == null)
        {
            events = new PlayerEvents();
        }
    }

    void Update()
    {
        HandleMovement();
        HandleJumping();
        ApplyGravity();
        ExecuteMovement();
        CheckLanding();
    }

    private void HandleMovement()
    {
        Vector2 inputVector = input.MoveInput;

        // Calculate desired movement direction in world space
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 desiredMove = (forward * inputVector.y + right * inputVector.x).normalized;

        // Apply speed modifiers
        float targetSpeed = config.maxSpeed;
        if (input.SprintHeld)
        {
            targetSpeed *= 1.5f; // Sprint multiplier
        }

        Vector3 targetVelocity = desiredMove * targetSpeed;

        // Different acceleration based on ground state
        float accelRate = groundDetector.IsGrounded ? config.acceleration : config.acceleration * config.airControlFactor;

        // Smooth acceleration/deceleration
        if (desiredMove.magnitude > 0.01f)
        {
            // Accelerating
            moveDirection = Vector3.MoveTowards(moveDirection, targetVelocity, accelRate * Time.deltaTime);
        }
        else
        {
            // Decelerating
            moveDirection = Vector3.MoveTowards(moveDirection, Vector3.zero, config.deceleration * Time.deltaTime);
        }

        // Slope handling
        if (groundDetector.IsGrounded && groundDetector.CanWalkOnSlope())
        {
            // Project movement onto slope
            moveDirection = Vector3.ProjectOnPlane(moveDirection, groundDetector.GroundNormal).normalized * moveDirection.magnitude;
        }
    }

    private void HandleJumping()
    {
        if (input.JumpPressed && groundDetector.IsGrounded)
        {
            // Calculate jump velocity using kinematic equation: v = sqrt(2 * h * g)
            float jumpVelocity = Mathf.Sqrt(2f * config.jumpHeight * Mathf.Abs(config.gravity));
            velocity.y = jumpVelocity;

            events?.InvokeJump();
        }
    }

    private void ApplyGravity()
    {
        if (groundDetector.IsGrounded && velocity.y < 0)
        {
            // Small negative value to keep grounded
            velocity.y = -2f;
        }
        else
        {
            // Apply gravity with fall multiplier for better jump feel
            float gravityMultiplier = velocity.y < 0 ? config.fallGravityMultiplier : 1f;
            velocity.y += config.gravity * gravityMultiplier * Time.deltaTime;
        }
    }

    private void ExecuteMovement()
    {
        // Combine horizontal movement and vertical velocity
        Vector3 finalMovement = moveDirection + Vector3.up * velocity.y;

        // Apply movement
        controller.Move(finalMovement * Time.deltaTime);

        // Update actual velocity (includes collision response)
        velocity = finalMovement;

        // Emit movement event
        if (IsMoving)
        {
            events?.InvokeMove(velocity);
        }
    }

    private void CheckLanding()
    {
        if (groundDetector.JustLanded)
        {
            events?.InvokeLand();
        }

        if (groundDetector.JustLeftGround)
        {
            events?.InvokeAirborne();
        }
    }

    // Public method to apply external forces (e.g., explosions, wind)
    public void AddForce(Vector3 force)
    {
        velocity += force;
    }

    // Debug info
    void OnGUI()
    {
        if (!Application.isPlaying) return;

        GUILayout.Label($"Velocity: {velocity.magnitude:F2} m/s");
        GUILayout.Label($"Grounded: {groundDetector.IsGrounded}");
        GUILayout.Label($"Slope Angle: {groundDetector.GroundAngle:F1}°");
    }
}