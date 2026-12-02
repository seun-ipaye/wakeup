using UnityEngine;

public class WindowKnocking : ScriptedAnomaly
{
    public override void Activate()
    {
        if (hasTriggered) return;
        hasTriggered = true;

        Debug.Log($"Scripted anomaly activated: {anomalyName}");
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
    }
}
