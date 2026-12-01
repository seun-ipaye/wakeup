using UnityEngine;

/// <summary>
/// The front door: leave for work
/// </summary>
public class FrontDoor : MonoBehaviour, InteractableInterface
{
    public string Prompt => "Go to work";

    ///no work on Sunday, so the door can't be used during the prologue
    public bool CanInteract => !DayManager.IsPrologue;

    public void Interact()
    {
        if (SleepFader.Busy) return;
        SleepFader.Sleep(() => DayManager.Instance.GoToWork());
    }
}