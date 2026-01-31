using UnityEngine;

[CreateAssetMenu(fileName = "MovementConfig", menuName = "Player/Movement Config")]
public class MovementConfig : ScriptableObject
{
    [Header("Movement")]
    [Tooltip("Maximum movement speed in m/s")]
    public float maxSpeed = 5f;

    [Tooltip("How quickly player reaches max speed")]
    public float acceleration = 10f;

    [Tooltip("How quickly player stops")]
    public float deceleration = 15f;

    [Header("Jumping")]
    public float jumpHeight = 2f;

    [Tooltip("Additional gravity multiplier when falling")]
    public float fallGravityMultiplier = 2f;

    [Header("Physics")]
    public float gravity = -9.81f;

    [Tooltip("Max slope angle player can walk on")]
    public float maxSlopeAngle = 45f;

    [Header("Ground Detection")]
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    [Header("Air Control")]
    [Range(0f, 1f)]
    [Tooltip("Movement control while in air (0 = none, 1 = full)")]
    public float airControlFactor = 0.3f;
}