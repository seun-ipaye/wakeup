/// <summary>
/// for an interactable object that takes time to complete
/// </summary>
public interface ProgressInteractable : InteractableInterface
{
    bool ShowProgress { get; }
    float InteractionDuration { get; }
}