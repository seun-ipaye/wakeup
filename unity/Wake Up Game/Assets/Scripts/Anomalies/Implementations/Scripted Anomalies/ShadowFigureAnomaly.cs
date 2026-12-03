using UnityEngine;

public class ShadowFigureAnomaly : ScriptedAnomaly
{
    [SerializeField] private GameObject shadowFigure;

    ///makes the shadow figure appear
    public override void Activate()
    {
        if (hasTriggered) return;

        hasTriggered = true;
        shadowFigure.SetActive(true);
    }

    ///called by the story event
    
    public override void TriggerSequence()
    {
        Activate();
    }

    ///Hides the shadow figure
    public override void Deactivate()
    {
        shadowFigure.SetActive(false);
        hasTriggered = false;
    }
}
