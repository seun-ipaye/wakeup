using System.Collections;
using UnityEngine;

public class SetObjectiveStep : EventStep
{
    [Tooltip("What the HUD objective says, e.g. \"Go to work\". Leave blank to hide the objectives")]
    public string objective = "Go to work";

    [Tooltip("Seconds to wait first, so the last finished task can show crossed out")]
    [Min(0f)] public float delay = 2f;

    public override IEnumerator Run(StoryEvent owner)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (TaskManager.Instance != null)
            TaskManager.Instance.SetFinalObjective(objective ?? "");
    }
}
