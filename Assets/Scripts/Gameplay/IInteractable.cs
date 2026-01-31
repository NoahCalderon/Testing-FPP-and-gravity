using UnityEngine;

/// <summary>
/// Interface for objects that can be interacted with
/// Supports both trigger and raycast interaction
/// </summary>
public interface IInteractable
{
    /// <summary>Called when player enters trigger or aims at object</summary>
    void OnInteractionEnter(GameObject interactor);

    /// <summary>Called when player exits trigger or looks away</summary>
    void OnInteractionExit(GameObject interactor);

    /// <summary>Called when player performs interaction (button press, etc.)</summary>
    void OnInteract(GameObject interactor);

    /// <summary>Can this object be interacted with right now?</summary>
    bool CanInteract { get; }

    /// <summary>Display text for UI prompts</summary>
    string InteractionPrompt { get; }
}