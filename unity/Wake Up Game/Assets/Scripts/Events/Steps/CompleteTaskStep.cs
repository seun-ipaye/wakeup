using System.Collections;
using UnityEngine;

/// <summary>
/// completes one step of a task, for tasks that are done by an event instead of an object
/// (add the task to TaskManager's Event Tasks list first)
/// </summary>
public class CompleteTaskStep : EventStep
{
    [Tooltip("The task name, spelled like in TaskManager")]
    public string taskName;

    public override IEnumerator Run(StoryEvent owner)
    {
        if (TaskManager.Instance != null && !string.IsNullOrWhiteSpace(taskName))
            TaskManager.Instance.CompleteStep(taskName);

        yield break;
    }
}
