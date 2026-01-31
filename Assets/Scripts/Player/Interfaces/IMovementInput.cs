using UnityEngine;

/// <summary>
/// Interface for input providers (keyboard, gamepad, VR, AI)
/// Strategy pattern: different input implementations can be swapped
/// </summary>
public interface IMovementInput
{
    Vector2 MoveInput { get; }
    Vector2 LookInput { get; }
    bool JumpPressed { get; }
    bool JumpHeld { get; }
    bool SprintHeld { get; }
}
