using System;
using UnityEngine;

/// <summary>
/// Centralized event system for player state changes
/// </summary>
public class PlayerEvents
{
    // Movement events
    public event Action<Vector3> OnMove;
    public event Action OnJump;
    public event Action OnLand;

    // State events
    public event Action OnGrounded;
    public event Action OnAirborne;

    // Collision events
    public event Action<Collision> OnCollisionDetected;

    // Methods to invoke events (null-safe)
    public void InvokeMove(Vector3 velocity) => OnMove?.Invoke(velocity);
    public void InvokeJump() => OnJump?.Invoke();
    public void InvokeLand() => OnLand?.Invoke();
    public void InvokeGrounded() => OnGrounded?.Invoke();
    public void InvokeAirborne() => OnAirborne?.Invoke();
    public void InvokeCollision(Collision collision) => OnCollisionDetected?.Invoke(collision);
}