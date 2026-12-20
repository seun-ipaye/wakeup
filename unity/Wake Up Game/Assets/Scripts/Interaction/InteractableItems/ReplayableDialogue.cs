using UnityEngine;

public class ReplayableDialogue : MonoBehaviour, InteractableInterface
{
    private string[] lines;
    private float secondsPerLine = 4f;
    private bool lockPlayer;
    private string prompt = "Read again";

    public string Prompt => prompt;

    public bool CanInteract
    {
        get
        {
            if (lines == null || lines.Length == 0) return false;
            if (EventManager.Instance != null && EventManager.Instance.Running != null) return false;

            foreach (EventInteractable e in GetComponents<EventInteractable>())
            {
                if (e.CanInteract) return false;
            }
            return true;
        }
    }

    public void Unlock(string[] newLines, float newSecondsPerLine, bool newLockPlayer, string newPrompt)
    {
        lines = newLines;
        secondsPerLine = newSecondsPerLine;
        lockPlayer = newLockPlayer;
        if (!string.IsNullOrWhiteSpace(newPrompt)) prompt = newPrompt;
    }

    public void Interact()
    {
        if (ThoughtUI.Instance == null || lines == null || lines.Length == 0) return;

        if (lines.Length == 1)
            ThoughtUI.Instance.ShowThought(lines[0], secondsPerLine, lockPlayer);
        else
            ThoughtUI.Instance.ShowDialogue(lines, secondsPerLine, lockPlayer);
    }
}
