using UnityEngine;

/// <summary>
/// Simple collectible that implements IInteractable
/// Works in both desktop (trigger) and VR (raycast) modes
/// </summary>
[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour, IInteractable
{
    [SerializeField] private int pointValue = 10;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private GameObject collectEffect;

    private bool collected = false;

    public bool CanInteract => !collected;
    public string InteractionPrompt => $"Collect (+{pointValue} points)";

    void Start()
    {
        // Ensure trigger is set
        GetComponent<Collider>().isTrigger = true;
    }

    public void OnInteractionEnter(GameObject interactor)
    {
        // Visual feedback: highlight, scale up, etc.
        transform.localScale = Vector3.one * 1.2f;
    }

    public void OnInteractionExit(GameObject interactor)
    {
        // Remove feedback
        transform.localScale = Vector3.one;
    }

    public void OnInteract(GameObject interactor)
    {
        if (!CanInteract) return;

        Collect();
    }

    // Also support direct trigger collection
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnInteract(other.gameObject);
        }
    }

    private void Collect()
    {
        collected = true;

        // Add score
        GameManager.Instance.AddScore(pointValue);

        // Visual/audio feedback
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        // Destroy or return to pool
        Destroy(gameObject);
    }
}
