using UnityEngine;
using System.Collections;

/// <summary>
/// Speed zone that toggles on/off using coroutines
/// Demonstrates coroutine usage for time-based behaviors
/// </summary>
public class TimedSpeedZone : MonoBehaviour
{
    [SerializeField] private float activeTime = 3f;
    [SerializeField] private float inactiveTime = 2f;
    [SerializeField] private float speedMultiplier = 2f;
    [SerializeField] private Material activeMaterial;
    [SerializeField] private Material inactiveMaterial;

    private Renderer zoneRenderer;
    private Collider zoneCollider;
    private bool isActive = true;

    void Start()
    {
        zoneRenderer = GetComponent<Renderer>();
        zoneCollider = GetComponent<Collider>();

        // Start toggle coroutine
        StartCoroutine(ToggleZone());
    }

    private IEnumerator ToggleZone()
    {
        while (true)
        {
            // Active phase
            isActive = true;
            zoneCollider.enabled = true;
            if (activeMaterial != null)
                zoneRenderer.material = activeMaterial;

            yield return new WaitForSeconds(activeTime);

            // Inactive phase
            isActive = false;
            zoneCollider.enabled = false;
            if (inactiveMaterial != null)
                zoneRenderer.material = inactiveMaterial;

            yield return new WaitForSeconds(inactiveTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        var motor = other.GetComponent<CharacterMotor>();
        if (motor != null)
        {
            // Apply speed boost via temporary power-up
            StartCoroutine(ApplyTemporaryBoost(motor));
        }
    }

    private IEnumerator ApplyTemporaryBoost(CharacterMotor motor)
    {
        // Store original speed (simplified - use MovementConfig in real implementation)
        // Apply boost
        Debug.Log("Speed boost applied!");

        // Wait while in zone
        yield return new WaitWhile(() => isActive);

        // Remove boost
        Debug.Log("Speed boost removed!");
    }
}