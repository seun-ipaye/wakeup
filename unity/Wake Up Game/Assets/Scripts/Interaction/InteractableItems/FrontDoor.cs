using UnityEngine;

/// <summary>
/// The front door: leave for work
/// </summary>
public class FrontDoor : MonoBehaviour, InteractableInterface
{
    public string Prompt => "Go to work";

    ///no work on Sunday, so the door can't be used during the prologue
    ///also locked until today's required story events are finished
    public bool CanInteract => !DayManager.IsPrologue && EventManager.CanLeaveRoom;

    public void Interact()
    {
        if (SleepFader.Busy) return;
        SleepFader.Sleep(() => DayManager.Instance.GoToWork());
    }
}