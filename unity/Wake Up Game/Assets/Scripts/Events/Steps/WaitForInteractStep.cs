using System.Collections;
using UnityEngine;

/// <summary>
/// pauses the event until the player presses E on an object (the remote, the plug...).
/// if the object has an EventInteractable, its prompt is only shown while this step is waiting
/// </summary>
public class WaitForInteractStep : EventStep
{
    [Tooltip("The object the player has to press E on (or a part of it)")]
    public GameObject target;

    [Tooltip("Optional: change the E prompt while waiting, e.g. \"Unplug TV\"")]
    public string prompt;

    private bool done;

    public bool IsWaiting { get; private set; }

    public override IEnumerator Run(StoryEvent owner)
    {
        if (target == null || EventManager.Instance == null) yield break;

        EventInteractable interactable = target.GetComponentInParent<EventInteractable>();

        ///a target with nothing to press (e.g. just a mesh) would wait forever, so give it a prompt
        if (interactable == null && target.GetComponentInParent<InteractableInterface>() == null)
        {
            interactable = target.AddComponent<EventInteractable>();
            interactable.prompt = string.IsNullOrWhiteSpace(prompt) ? "Inspect" : prompt;
        }

        if (interactable != null)
        {
            if (!string.IsNullOrWhiteSpace(prompt)) interactable.prompt = prompt;
            interactable.SetInteractable(true);
        }

        done = false;
        IsWaiting = true;

        EventManager.Instance.Interacted += OnInteracted;

        while (!done)
            yield return null;

        IsWaiting = false;

        if (EventManager.Instance != null)
            EventManager.Instance.Interacted -= OnInteracted;

        if (interactable != null)
            interactable.SetInteractable(false);
    }

    void OnInteracted(GameObject interacted)
    {
        if (interacted == target
            || interacted.transform.IsChildOf(target.transform)
            || target.transform.IsChildOf(interacted.transform))
        {
            done = true;
        }
    }
}
