using System.Collections;
using UnityEngine;

public class ShowTaskStep : EventStep
{
    [Tooltip("The task name from TaskManager")]
    public string taskName;

    public override IEnumerator Run(StoryEvent owner)
    {
        if(TaskManager.Instance != null)
        {
            TaskManager.Instance.RevealedTask(taskName);
        }

        yield break;
    }
}
