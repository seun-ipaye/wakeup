using System.Collections;
using UnityEngine;

/// <summary>
/// starts a scripted anomaly's sequence (calls TriggerSequence on it)
/// </summary>
public class ShowAnomalyStep : EventStep
{
    public Anomaly anomaly;

    public override IEnumerator Run(StoryEvent owner)
    {
        if (anomaly != null)
            anomaly.TriggerSequence();

        yield break;
    }
}
