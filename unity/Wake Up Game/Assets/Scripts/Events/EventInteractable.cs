using UnityEngine;

/// <summary>
/// makes any object something the player can press E on, so it can trigger a story event
/// (e.g. the TV, the remote, a plug). The object needs a collider.
/// </summary>
public class EventInteractable : MonoBehaviour, InteractableInterface
{
    [Tooltip("Text shown while looking at it, e.g. \"Turn off TV\"")]
    public string prompt = "Inspect";

    [Tooltip("Only allow pressing E once per morning")]
    public bool once = false;

    [Tooltip("Hide the E prompt (e.g. until an event turns this on)")]
    public bool interactable = true;

    private bool used;

    public string Prompt => prompt;

    public bool CanInteract => interactable && !(once && used);

    /// the Interactor tells EventManager about the press, so nothing else is needed here
    public void Interact()
    {
        used = true;
    }

    /// lets events turn the prompt on or off (e.g. from On Started)
    public void SetInteractable(bool value)
    {
        interactable = value;
    }
}
