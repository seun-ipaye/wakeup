using UnityEngine;

/// <summary>
/// Replaces the regular letter with the anomaly letter
/// </summary>
public class LetterAnomaly : ScriptedAnomaly

{
    [SerializeField] private LetterInteract letter;

    //Activates the anomaly letter

    public override void Activate()
    {
        hasTriggered = false;
        letter.setAnomaly(false);

    }

    //changes the letter to the anomaly version
    public override void TriggerSequence()
    {
        if (hasTriggered) return;

        hasTriggered = true;
        letter.setAnomaly(true);
    }

    //restores the regular letter
    public override void Deactivate()
    {
        letter.setAnomaly(false);
        hasTriggered = false;
    }
}
