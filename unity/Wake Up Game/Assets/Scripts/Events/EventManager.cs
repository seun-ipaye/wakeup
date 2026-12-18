using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// listens to t he game (day start, tasks, interactions, areas) and runs matching StoryEvents.
/// events run one at a time, in the order they were triggered, and only once unless told otherwise.
/// lives in HouseScene, so everything resets when the morning reloads (retries replay events).
/// </summary>
public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    [Tooltip("Story events only happen in Story mode")]
    public bool storyModeOnly = true;

    [Tooltip("Print every trigger and event to the Console")]
    public bool debugLogs = true;

    /// the event currently running, or null
    public StoryEvent Running { get; private set; }

    /// other scripts can listen for these
    public event Action<StoryEvent> EventStarted;
    public event Action<StoryEvent> EventFinished;

    /// fired whenever the player presses E on something (used by WaitForInteractStep)
    public event Action<GameObject> Interacted;

    /// true while an event with Freeze Player ticked is running
    public bool PlayerFrozen => Running != null && Running.freezePlayer;

    /// true when every Required event that can happen today has finished.
    /// the front door and bed stay locked until then
    public bool RequiredEventsDone
    {
        get
        {
            if (!Active) return true;

            foreach (StoryEvent e in events)
            {
                if (e != null && e.isActiveAndEnabled && e.required && e.IsToday && e.AnomalyMatches && !e.IsComplete)
                    return false;
            }
            return true;
        }
    }

    /// safe check other scripts can use even when there is no EventManager in the scene
    public static bool CanLeaveRoom => Instance == null || Instance.RequiredEventsDone;

    private readonly List<StoryEvent> events = new List<StoryEvent>();
    private readonly Queue<StoryEvent> queue = new Queue<StoryEvent>();
    private bool processing;

    bool Active => !storyModeOnly || GameModeManager.Mode == GameMode.Story;

    void Awake()
    {
        Instance = this;

        //find every story event in the scene, including ones on hidden objects
        events.AddRange(FindObjectsByType<StoryEvent>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        events.Sort((a, b) => a.order.CompareTo(b.order));
    }

    void Start()
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.TaskCompleted += OnTaskCompleted;

        //every system has finished Awake by now, so the morning has started
        Fire(StoryTrigger.DayStart, null);
    }

    void OnDestroy()
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.TaskCompleted -= OnTaskCompleted;

        if (Instance == this) Instance = null;
    }

    void OnTaskCompleted(MorningTask task) => Fire(StoryTrigger.TaskCompleted, task);

    /// called by the Interactor after the player presses E on something
    public void NotifyInteracted(GameObject target)
    {
        Interacted?.Invoke(target);
        Fire(StoryTrigger.Interacted, target);
    }

    /// called by an EventTriggerZone when the player walks in
    public void NotifyEnteredArea(EventTriggerZone zone) => Fire(StoryTrigger.EnteredArea, zone);

    /// start an event from code (for Manual events, or to force one)
    public void Trigger(StoryEvent storyEvent)
    {
        if (storyEvent != null && Active)
            Enqueue(storyEvent);
    }

    /// true if the event has finished this morning
    public bool HasCompleted(StoryEvent storyEvent) => storyEvent != null && storyEvent.IsComplete;

    /// queue every event today that matches this trigger
    void Fire(StoryTrigger trigger, object source)
    {
        if (!Active) return;

        foreach (StoryEvent e in events)
        {
            if (e == null || !e.isActiveAndEnabled || !e.IsToday || !e.Matches(trigger, source))
                continue;

            //only trigger event if its anomaly was selected this day
            if (!e.AnomalyMatches)
                continue;

            Enqueue(e);
        }
    }

    /// debug helper: prints every Required event that is still stopping the player from leaving the room
    [ContextMenu("Log Blocking Events")]
    public void LogBlockingEvents()
    {
        Debug.Log($"[Events] Active={Active}, RequiredEventsDone={RequiredEventsDone}");

        foreach (StoryEvent e in events)
        {
            if (e == null || !e.required) continue;

            Debug.Log($"[Events] Required '{e.name}': enabled={e.isActiveAndEnabled}, today={e.IsToday}, " +
                      $"anomalyMatches={e.AnomalyMatches}, fired={e.HasFired}, complete={e.IsComplete}");
        }
    }

    void Enqueue(StoryEvent e)
    {
        //once-only events never fire twice, and an event is never queued twice at the same time
        if (e.once && e.HasFired) return;
        if (Running == e || queue.Contains(e)) return;

        e.HasFired = true;
        queue.Enqueue(e);
        Log($"Queued '{e.name}'");

        if (!processing)
            StartCoroutine(RunQueue());
    }

    /// runs queued events one after another so they never overlap
    IEnumerator RunQueue()
    {
        processing = true;

        while (queue.Count > 0)
        {
            Running = queue.Dequeue();

            if (Running.delay > 0f)
                yield return new WaitForSeconds(Running.delay);

            Log($"Started '{Running.name}'");
            EventStarted?.Invoke(Running);

            yield return Running.Run();

            StoryEvent finished = Running;
            finished.IsComplete = true;
            finished.onFinished.Invoke();
            Running = null;

            Log($"Finished '{finished.name}'");
            EventFinished?.Invoke(finished);

            //chained events go to the back of the queue, so order is kept
            Fire(StoryTrigger.AfterEvent, finished);
        }

        processing = false;
    }

    void Log(string message)
    {
        if (debugLogs) Debug.Log($"[Events] {message}");
    }
}
