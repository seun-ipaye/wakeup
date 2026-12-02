using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// what makes a story event start
/// </summary>
public enum StoryTrigger
{
    DayStart,       //as soon as the morning begins
    TaskCompleted,  //when a task (by name) is fully completed
    Interacted,     //when the player presses E on a specific object
    EnteredArea,    //when the player walks into an EventTriggerZone
    AfterEvent,     //when another story event finishes
    Manual          //only when code calls EventManager.Instance.Trigger(...)
}

/// <summary>
/// a scripted story event placed in the scene (e.g. "TV turns on", "letter slides under door").
/// EventManager decides when it runs, based on its trigger.
/// </summary>
public class StoryEvent : MonoBehaviour
{
    [Header("When")]
    [Tooltip("Days this event can happen on (0 = Sunday, 1 = Monday ... 5 = Friday). Leave empty for every day")]
    public List<int> days = new List<int>();

    public StoryTrigger trigger = StoryTrigger.DayStart;

    [Tooltip("TaskCompleted: the task name, spelled like on the task objects")]
    public string taskName;

    [Tooltip("Interacted: the object the player presses E on (or its parent)")]
    public GameObject interactTarget;

    [Tooltip("EnteredArea: the zone the player walks into")]
    public EventTriggerZone area;

    [Tooltip("AfterEvent: the event that must finish first")]
    public StoryEvent afterEvent;

    [Tooltip("Seconds to wait after triggering before the event starts")]
    [Min(0f)] public float delay;

    [Tooltip("The anomaly this event belongs to (leave empty if regular story events)")]
    public Anomaly storyAnomaly;

    [Header("Rules")]
    [Tooltip("Only happen once per morning. Untick for events that can repeat")]
    public bool once = true;

    [Tooltip("If several events trigger at the same moment, lower numbers run first")]
    public int order;

    [Header("What happens")]
    [Tooltip("Called when the event starts. Steps (thoughts, sounds, tasks) will be added on top of this")]
    public UnityEvent onStarted;

    [Tooltip("Called when the event finishes")]
    public UnityEvent onFinished;

    /// true once the event has been queued this morning
    public bool HasFired { get; internal set; }

    /// true once the event has fully finished this morning
    public bool IsComplete { get; internal set; }

    /// true if this event is allowed to happen today
    public bool IsToday => days == null || days.Count == 0 || days.Contains(DayManager.CurrentDay);

    /// checks if a trigger from the game matches this event's settings
    public bool Matches(StoryTrigger fired, object source)
    {
        if (fired != trigger) return false;

        switch (trigger)
        {
            case StoryTrigger.DayStart:
                return true;

            case StoryTrigger.TaskCompleted:
                return source is MorningTask task && TaskManager.Key(task.Name) == TaskManager.Key(taskName);

            case StoryTrigger.Interacted:
                //match whether the target is the interactable object, its parent, or a part inside it (e.g. a door's mesh)
                return interactTarget != null && source is GameObject go
                    && (go == interactTarget
                        || go.transform.IsChildOf(interactTarget.transform)
                        || interactTarget.transform.IsChildOf(go.transform));

            case StoryTrigger.EnteredArea:
                return area != null && ReferenceEquals(source, area);

            case StoryTrigger.AfterEvent:
                return afterEvent != null && ReferenceEquals(source, afterEvent);

            default:
                return false;
        }
    }

    /// what the event does. For now it just calls onStarted; the step system will run here later
    public virtual IEnumerator Run()
    {
        //show anomaly when event is triggered
        if (storyAnomaly is RightBehindYou rightBehindYouAnomaly)
        {
            rightBehindYouAnomaly.ShowAnomaly();
        }

        onStarted.Invoke();
        yield break;
    }
}
