using UnityEngine;

public class WritingOnTheWall : Anomaly
{
    public GameObject writingOnWall;
    public override void Activate()
    {

        Debug.Log($"Scripted anomaly activated: {anomalyName}");
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
    }
}
