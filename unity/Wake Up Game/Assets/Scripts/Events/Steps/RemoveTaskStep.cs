using System.Collections;
using UnityEngine;

public class RemoveTaskStep : EventStep
{
    [Tooltip("The task to take off today's list, e.g. a task that only belongs to another kind of morning")]
    public string taskName;

    public override IEnumerator Run(StoryEvent owner)
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.RemoveTask(taskName);

        yield break;
    }
}
