using System.Collections;
using UnityEngine;

/// <summary>
/// waits a few seconds before the next step
/// </summary>
public class WaitStep : EventStep
{
    [Min(0f)] public float seconds = 1f;

    public override IEnumerator Run(StoryEvent owner)
    {
        yield return new WaitForSeconds(seconds);
    }
}
