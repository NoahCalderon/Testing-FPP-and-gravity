using UnityEngine;

/// <summary>
/// Desktop (keyboard + mouse) input implementation
/// Implements IMovementInput interface
/// </summary>
public class DesktopMovementInput : MonoBehaviour, IMovementInput
{
    [Header("Mouse Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private bool invertY = false;

    [Header("Input Smoothing")]
    [SerializeField] private float movementSmoothing = 0.1f;

    private Vector2 currentMoveInput;
    private Vector2 moveInputVelocity;

    public Vector2 MoveInput
    {
        get
        {
            Vector2 targetInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

            // Smooth damping for more responsive but not instant movement
            currentMoveInput = Vector2.SmoothDamp(
                currentMoveInput,
                targetInput,
                ref moveInputVelocity,
                movementSmoothing
            );

            return currentMoveInput;
        }
    }

    public Vector2 LookInput
    {
        get
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * (invertY ? 1 : -1);
            return new Vector2(mouseX, mouseY);
        }
    }

    public bool JumpPressed => Input.GetButtonDown("Jump");
    public bool JumpHeld => Input.GetButton("Jump");
    public bool SprintHeld => Input.GetKey(KeyCode.LeftShift);

    void Start()
    {
        // Lock cursor for FPS controls
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Allow ESC to unlock cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Click to re-lock
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
