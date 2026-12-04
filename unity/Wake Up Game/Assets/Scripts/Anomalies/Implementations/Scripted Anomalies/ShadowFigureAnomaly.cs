using UnityEngine;

public class ShadowFigureAnomaly : ScriptedAnomaly
{
    [SerializeField] private GameObject shadowFigure;

    ///prepares the anomaly without revealing it
    public override void Activate()
    {
        hasTriggered = false;
        shadowFigure.SetActive(false);
    }

    ///Makes the shadow appear during the story event
    
    public override void TriggerSequence()
    {
        if (hasTriggered) return;

        hasTriggered = true;
        shadowFigure.SetActive(true);
    }

    ///Hides the shadow figure
    public override void Deactivate()
    {
        shadowFigure.SetActive(false);
        hasTriggered = false;
    }
}
