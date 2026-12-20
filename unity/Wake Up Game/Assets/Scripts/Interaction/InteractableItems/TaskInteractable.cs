using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Makes a task interactable
/// </summary>

public class TaskInteractable : MonoBehaviour, InteractableInterface, ProgressInteractable
{
    [Tooltip("The task this object completes, e.g. \"Brush teeth\". Shown on the HUD")]
    public string taskName;

    [Tooltip("Shown while looking at it. Leave blank to use the task name")]
    public string prompt;

    [Tooltip("True if the task should show a progress circle")]
    [SerializeField] private bool showProgress = false;

    [Tooltip("How long the task interaction should take")]
    [SerializeField] private float interactionDuration = 5f;

    public bool ShowProgress => showProgress;
    public float InteractionDuration => interactionDuration;

    [Tooltip("Position in the task order. Lower numbers come first")]
    public int hudOrder;

    [Tooltip("Hide this object once used, e.g. picking up the keys")]
    public bool hideWhenUsed;

    [Tooltip("Once used, stay hidden on all later days. Comes back if the same day restarts. The object needs a unique name")]
    public bool goneForTheWeek;

    [Tooltip("Only use this task on days that list it in TaskManager's Day Overrides (never in Hardcore)")]
    public bool onlyOnListedDays;

    [Tooltip("Pick this up and carry it to the StorageBox. It only counts once it is in the box")]
    public bool putInBox;

    [Tooltip("Optional: something the player has to pick up first, e.g. the mug before making coffee. Only needed on the item's own days")]
    public PickupItem requiredItem;

    [Tooltip("Extra things to happen when used: play a sound, start an animation, turn on a tap")]
    public UnityEvent onUsed;



    private bool used;
    private static readonly Dictionary<string, int> goneObjects = new Dictionary<string, int>();

    void Awake()
    {
        //only gone on later days, so restarting the same day brings it back with its task
        if (goneForTheWeek && goneObjects.TryGetValue(name, out int dayUsed) && dayUsed < DayManager.CurrentDay)
            gameObject.SetActive(false);
    }

    public static void ResetGoneObjects()
    {
        goneObjects.Clear();
    }

    public string Prompt => string.IsNullOrWhiteSpace(prompt) ? taskName : prompt;

    public bool CanInteract => !used && HasRequiredItem && TaskManager.Instance != null && TaskManager.Instance.IsActive(taskName);

    /// true if there's nothing to pick up first today, or the player already has it
    bool HasRequiredItem => requiredItem == null || !requiredItem.IsToday || requiredItem.PickedUp;

    public void Interact()
    {
        if (!CanInteract) return;
        used = true;

        if (putInBox && StorageBox.Instance != null)
            StorageBox.Instance.PickUp(taskName);
        else
            TaskManager.Instance.CompleteStep(taskName);

        onUsed.Invoke();

        if (goneForTheWeek)
            goneObjects[name] = DayManager.CurrentDay;

        if (hideWhenUsed || goneForTheWeek)
            gameObject.SetActive(false);
    }
}
