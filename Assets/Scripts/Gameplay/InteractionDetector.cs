using UnityEngine;

/// <summary>
/// Detects interactable objects via raycast
/// Useful for VR controller pointing
/// </summary>
public class InteractionDetector : MonoBehaviour
{
    [SerializeField] private float rayDistance = 3f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private Transform rayOrigin; // Controller position in VR

    private IInteractable currentInteractable;
    private IMovementInput input;

    void Awake()
    {
        input = GetComponent<IMovementInput>();

        if (rayOrigin == null)
        {
            rayOrigin = Camera.main.transform;
        }
    }

    void Update()
    {
        DetectInteractable();
        HandleInteraction();
    }

    private void DetectInteractable()
    {
        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayer))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.CanInteract)
            {
                if (currentInteractable != interactable)
                {
                    // New object
                    currentInteractable?.OnInteractionExit(gameObject);
                    currentInteractable = interactable;
                    currentInteractable.OnInteractionEnter(gameObject);
                }
            }
            else
            {
                ClearCurrentInteractable();
            }
        }
        else
        {
            ClearCurrentInteractable();
        }
    }

    private void HandleInteraction()
    {
        // Desktop: E key, VR: trigger button
        bool interactPressed = Input.GetKeyDown(KeyCode.E);

        if (interactPressed && currentInteractable != null)
        {
            currentInteractable.OnInteract(gameObject);
        }
    }

    private void ClearCurrentInteractable()
    {
        if (currentInteractable != null)
        {
            currentInteractable.OnInteractionExit(gameObject);
            currentInteractable = null;
        }
    }

    void OnDrawGizmos()
    {
        if (rayOrigin == null) return;

        Gizmos.color = currentInteractable != null ? Color.green : Color.red;
        Gizmos.DrawRay(rayOrigin.position, rayOrigin.forward * rayDistance);
    }
}