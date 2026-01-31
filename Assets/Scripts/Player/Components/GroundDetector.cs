using UnityEngine;

/// <summary>
/// Handles ground detection using sphere casting
/// Single Responsibility: Only concerned with ground detection
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class GroundDetector : MonoBehaviour
{
    [SerializeField] private MovementConfig config;
    [SerializeField] private Transform groundCheckOrigin;
    [SerializeField] private float checkRadius = 0.3f;

    private CharacterController controller;
    private bool wasGroundedLastFrame;

    public bool IsGrounded { get; private set; }
    public bool JustLanded { get; private set; }
    public bool JustLeftGround { get; private set; }
    public Vector3 GroundNormal { get; private set; }
    public float GroundAngle { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (groundCheckOrigin == null)
        {
            // Create ground check point slightly below controller center
            GameObject checkPoint = new GameObject("GroundCheckOrigin");
            checkPoint.transform.SetParent(transform);
            checkPoint.transform.localPosition = new Vector3(0, -controller.height / 2, 0);
            groundCheckOrigin = checkPoint.transform;
        }
    }

    void Update()
    {
        CheckGround();
        DetectTransitions();
    }

    private void CheckGround()
    {
        // Use SphereCast for more reliable ground detection than simple raycast
        Vector3 origin = groundCheckOrigin.position;
        float distance = config.groundCheckDistance;

        if (Physics.SphereCast(origin, checkRadius, Vector3.down, out RaycastHit hit,
            distance, config.groundLayer, QueryTriggerInteraction.Ignore))
        {
            IsGrounded = true;
            GroundNormal = hit.normal;
            GroundAngle = Vector3.Angle(hit.normal, Vector3.up);
        }
        else
        {
            IsGrounded = controller.isGrounded; // Fallback to controller's detection
            GroundNormal = Vector3.up;
            GroundAngle = 0f;
        }
    }

    private void DetectTransitions()
    {
        JustLanded = IsGrounded && !wasGroundedLastFrame;
        JustLeftGround = !IsGrounded && wasGroundedLastFrame;
        wasGroundedLastFrame = IsGrounded;
    }

    public bool CanWalkOnSlope()
    {
        return GroundAngle <= config.maxSlopeAngle;
    }

    // Debug visualization
    void OnDrawGizmosSelected()
    {
        if (groundCheckOrigin == null) return;

        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheckOrigin.position, checkRadius);

        if (IsGrounded)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(groundCheckOrigin.position, GroundNormal * 0.5f);
        }
    }
}