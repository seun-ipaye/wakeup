using UnityEngine;
using System.Collections;

[System.Serializable]
public class AnomalyDialogueLine
{
    public string speaker;

    [TextArea(2, 4)]
    public string text;

    public AudioClip audio;
}

public class RightBehindYou : Anomaly, InteractableInterface
{
    [Header("Anomaly Object")]
    public GameObject anomalyObject;

    [Header("Dialogue")]
    public AnomalyDialogueLine[] dialogueLines;

    public float dialogueDuration = 4f;

    [Header("Disappearance")]

    [Tooltip("Dialogue line where Alanna begins disappearing")]
    [SerializeField] private int fadeStartLine = 3;

    [Tooltip("How long Alanna takes to disappear")]
    [SerializeField] private float fadeDuration = 4f;

    private Renderer[] renderers;
    private MaterialPropertyBlock propertyBlock;

    public bool IsVisible => appeared;

    private bool appeared;
    private bool interacted;

    public string Prompt => "Talk with her";

    public bool CanInteract => appeared && !interacted;

    /// <summary>
    /// stores Alanna's materials and original colours
    /// </summary>
    void Awake()
    {
        renderers = anomalyObject.GetComponentsInChildren<Renderer>(true);

        propertyBlock = new MaterialPropertyBlock();

        var materials = new System.Collections.Generic.List<Material>();
    }

    /// <summary>
    /// changes the transparency of Alanna's body and clothing
    /// </summary>
    void SetTransparency(float alpha)
    {
        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
                continue;

            renderer.GetPropertyBlock(propertyBlock);
            Color colour = new Color(0f, 0f, 0f, alpha);
            propertyBlock.SetColor("_BaseColor", colour);
            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    /// <summary>
    /// Prepares the anomaly at the start of the morning
    /// </summary>
    public override void Activate()
    {
        appeared = false;
        interacted = false;

        //Restore Alanna's visibility
        SetTransparency(1f);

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
            AudioClip[] audioClips = new AudioClip[dialogueLines.Length];

            for (int i = 0; i < dialogueLines.Length; i++)
            {
                messages[i] = dialogueLines[i].text;
                audioClips[i] = dialogueLines[i].audio;

                if (!string.IsNullOrEmpty(dialogueLines[i].speaker))
                    messages[i] = dialogueLines[i].speaker + ": " + messages[i];
            }

            ThoughtUI.Instance.ShowDialogue(messages, dialogueDuration, true, audioClips);

            while (ThoughtUI.Instance.IsShowing && ThoughtUI.Instance.CurrentDialogueLine < fadeStartLine)
            {
                yield return null;
            }

            yield return FadeAway();

            while (ThoughtUI.Instance.IsShowing)
            {
                yield return null;
            }
        }

        anomalyObject.SetActive(false);
        appeared = false;
    }

    /// <summary>
    /// Slowly fades Alanna away
    /// </summary>
    IEnumerator FadeAway()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            float alpha = Mathf.SmoothStep(1f, 0f, progress);

            SetTransparency(alpha);

            yield return null;
        }

        SetTransparency(0f);

        anomalyObject.SetActive(false);
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
    }
}
