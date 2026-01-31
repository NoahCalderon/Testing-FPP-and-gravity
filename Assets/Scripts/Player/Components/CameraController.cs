using UnityEngine;

/// <summary>
/// Handles camera rotation and positioning
/// Decoupled from movement logic
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Settings")]
    [SerializeField] private float verticalClamp = 90f;
    [SerializeField] private bool smoothRotation = false;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Camera Bob (Optional)")]
    [SerializeField] private bool enableCameraBob = false;
    [SerializeField] private float bobFrequency = 2f;
    [SerializeField] private float bobAmplitude = 0.05f;

    private IMovementInput input;
    private CharacterMotor motor;
    private float verticalRotation = 0f;
    private Vector3 cameraStartPosition;
    private float bobTime = 0f;

    void Awake()
    {
        input = GetComponent<IMovementInput>();
        motor = GetComponent<CharacterMotor>();

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        cameraStartPosition = cameraTransform.localPosition;
    }

    void LateUpdate()
    {
        HandleRotation();

        if (enableCameraBob)
        {
            HandleCameraBob();
        }
    }

    private void HandleRotation()
    {
        Vector2 lookInput = input.LookInput;

        // Horizontal rotation (player body)
        if (smoothRotation)
        {
            Quaternion targetRotation = transform.rotation * Quaternion.Euler(0, lookInput.x, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        else
        {
            transform.Rotate(Vector3.up, lookInput.x);
        }

        // Vertical rotation (camera)
        verticalRotation += lookInput.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalClamp, verticalClamp);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }

    private void HandleCameraBob()
    {
        if (motor != null && motor.IsMoving)
        {
            bobTime += Time.deltaTime * bobFrequency;
            float bobOffset = Mathf.Sin(bobTime) * bobAmplitude;
            cameraTransform.localPosition = cameraStartPosition + Vector3.up * bobOffset;
        }
        else
        {
            // Smoothly return to start position
            bobTime = 0f;
            cameraTransform.localPosition = Vector3.Lerp(
                cameraTransform.localPosition,
                cameraStartPosition,
                Time.deltaTime * 5f
            );
        }
    }
}