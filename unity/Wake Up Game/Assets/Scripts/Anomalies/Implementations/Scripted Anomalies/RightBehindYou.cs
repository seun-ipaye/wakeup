using UnityEngine;
using System.Collections;

[System.Serializable]
public class AnomalyDialogueLine
{
    public string speaker;

    [TextArea(2, 4)]
    public string text;
}

public class RightBehindYou : Anomaly, InteractableInterface
{
    [Header("Anomaly Object")]
    public GameObject anomalyObject;

    [Header("Dialogue")]
    public AnomalyDialogueLine[] dialogueLines;

    public float dialogueDuration = 4f;

    private bool appeared;
    private bool interacted;

    public string Prompt => "Talk with her";

    public bool CanInteract => appeared && !interacted;

    /// <summary>
    /// Prepares the anomaly at the start of the morning
    /// </summary>
    public override void Activate()
    {
        appeared = false;
        interacted = false;

        anomalyObject.SetActive(false);
    }

    /// called by StoryEvent / ShowAnomalyStep when its event runs
    public override void TriggerSequence() => ShowAnomaly();

    /// <summary>
    /// makes anomaly appear after the task is completed
    /// </summary>
    public void ShowAnomaly()
    {
        if (appeared) return;

        appeared = true;
        anomalyObject.SetActive(true);
        Debug.Log($"Scripted anomaly activated: {anomalyName}");
    }

    /// <summary>
    /// when player presses E on anomaly
    /// </summary>
    public void Interact()
    {
        if (!CanInteract) return;

        interacted = true;
        StartCoroutine(PlayDialogue());
    }

    /// <summary>
    /// display dialogue lines and hide anomaly after
    /// </summary>
    IEnumerator PlayDialogue()
    {
        if (ThoughtUI.Instance != null)
        {
            string[] messages = new string[dialogueLines.Length];

            for (int i = 0; i < dialogueLines.Length; i++)
            {
                messages[i] = dialogueLines[i].text;

                if (!string.IsNullOrEmpty(dialogueLines[i].speaker))
                    messages[i] = dialogueLines[i].speaker + ": " + messages[i];
            }

            ThoughtUI.Instance.ShowDialogue(messages, dialogueDuration);

            while (ThoughtUI.Instance.IsShowing)
                yield return null;
        }

        anomalyObject.SetActive(false);
        appeared = false;
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
    }
}
