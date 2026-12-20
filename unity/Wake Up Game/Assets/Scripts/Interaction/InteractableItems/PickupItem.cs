using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// a small object the player has to pick up before a task can be done (e.g. the mug before making coffee).
/// put it in a TaskInteractable's Required Item slot. The object needs a collider
/// </summary>
public class PickupItem : MonoBehaviour, InteractableInterface
{
    [Tooltip("Shown while looking at it")]
    public string prompt = "Take mug";

    [Tooltip("Days this item is needed on (0 = Sunday, 1 = Monday ... 5 = Friday). On other days it hides itself and isn't needed. Leave empty for every day")]
    public List<int> days = new List<int>();

    /// true once the player has picked it up this morning
    public bool PickedUp { get; private set; }

    [Tooltip("Only needed in Story Mode. In Hardcore it hides itself")]
    public bool storyModeOnly = true;

    /// true if this item is needed today
    public bool IsToday => (!storyModeOnly || GameModeManager.Mode == GameMode.Story)
        && (days == null || days.Count == 0 || days.Contains(DayManager.CurrentDay));

    void Awake()
    {
        if (!IsToday)
            gameObject.SetActive(false);
    }

    public string Prompt => prompt;

    public bool CanInteract => !PickedUp;

    public void Interact()
    {
        PickedUp = true;
        gameObject.SetActive(false);
    }
}
