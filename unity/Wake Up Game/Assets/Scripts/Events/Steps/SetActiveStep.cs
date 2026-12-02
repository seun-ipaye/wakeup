using System.Collections;
using UnityEngine;

/// <summary>
/// shows or hides objects (the letter, a silhouette, TV static...)
/// </summary>
public class SetActiveStep : EventStep
{
    public GameObject[] objects;

    [Tooltip("Ticked = show them, unticked = hide them")]
    public bool active = true;

    public override IEnumerator Run(StoryEvent owner)
    {
        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
        yield break;
    }
}
