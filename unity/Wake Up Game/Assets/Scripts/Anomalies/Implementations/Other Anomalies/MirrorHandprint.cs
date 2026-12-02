using UnityEngine;

public class MirrorHandprint : Anomaly
{
    public GameObject mirrorHandprint;
    public override void Activate()
    {

        Debug.Log($"Scripted anomaly activated: {anomalyName}");
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
    }
}
