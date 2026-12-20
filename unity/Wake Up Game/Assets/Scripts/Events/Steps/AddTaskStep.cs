using System.Collections;
using UnityEngine;

/// <summary>
/// puts a new task on today's list partway through the morning (e.g. "Investigate sound" when the TV turns on).
/// the task only exists this morning, so it doesn't need to be in TaskManager's Day Overrides.
/// finish it later in the event with a Complete Task Step using the same name
/// </summary>
public class AddTaskStep : EventStep
{
    [Tooltip("The task name shown on the HUD")]
    public string taskName;

    [Tooltip("Put it before every unfinished task so the player does it next. Otherwise it goes at the end of the list")]
    public bool addFirst;

    public override IEnumerator Run(StoryEvent owner)
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.AddTask(taskName, addFirst);

        yield break;
    }
}
