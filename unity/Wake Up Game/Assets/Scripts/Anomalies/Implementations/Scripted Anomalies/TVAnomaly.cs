using UnityEngine;

public class TVAnomaly : ScriptedAnomaly
{
    [SerializeField] private GameObject TV;

    public override void Activate()
    {
        if (hasTriggered) return;
        hasTriggered = true;

        Debug.Log($"Scripted anomaly activated: {anomalyName}");

        //play tv static sound
        //turn on tv screen
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
        //turn off TV
    }
}
