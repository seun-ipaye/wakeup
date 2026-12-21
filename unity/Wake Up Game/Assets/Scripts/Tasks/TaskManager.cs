using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// represents a morning task, including its name and required steps
/// completed steps, display order on the HUD
/// </summary>

public class MorningTask
{
    
    public string Name;            
    public int StepsRequired;   
    public int Steps;            
    public int HudOrder;
    public bool OnlyOnListedDays;
    public bool isRevealed = true; //determines when the task is available to the player
    /// <summary>
    /// true once this task was the active task and all its required steps were done
    /// </summary>
    public bool IsComplete { get; internal set; }
}

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    [Serializable]
    ///allows specific days to have different tasks instead of all available tasks
    public class DayOverride
    {   
        [Min(0)] public int day = 1; //0 = Sunday
        [Tooltip("Task names to use on this day, in the order the player does them")]
        public List<string> taskNames = new List<string>();

        [Tooltip("Tasks that remain hidden until revealed by a story event (leave empty if you dont want to control when tasks show)")]
        public List<string> manuallyRevealedTasks = new List<string>();
    }

    [Serializable]
    public class EventTask
    {
        public string taskName;
        [Tooltip("Position in the task order. Lower numbers come first")]
        public int hudOrder;
        [Tooltip("How many times CompleteStep has to be called for this task")]
        [Min(1)] public int steps = 1;
        [Tooltip("only use this task on days that list it in Day Overrides")]
        public bool onlyOnListedDays;

    }

    [Tooltip("Tasks completed by gameplay events instead of a TaskInteractable. Call CompleteStep with the task name, e.g. from a StoryEvent's On Finished")]
    public List<EventTask> eventTasks = new List<EventTask>();

    [Tooltip("Story Mode only: give a specific day its own tasks. Days not listed use every task in the house")]
    public List<DayOverride> dayOverrides = new List<DayOverride>();

    [Tooltip("K_r in the GDD: tasks needed before going to work. 0 = all of them")]

    ///Number of tasks required before the player can go to work, 0 means all of today's task must be completed
    [Min(0)] public int tasksRequired = 0;

    /// <summary>
    /// Read only list of tasks assigned to the current day
    /// </summary>
    public IReadOnlyList<MorningTask> Today => today;
    private readonly List<MorningTask> today = new List<MorningTask>();

    /// <summary>
    /// The task the player is doing now, or null when everything is done
    /// </summary>
    public MorningTask ActiveTask => today.Find(t => !t.IsComplete);

    /// <summary>
    /// Tasks still waiting behind the active one, in order
    /// </summary>
    public IReadOnlyList<MorningTask> RemainingTasks => today.FindAll(t => !t.IsComplete && t != ActiveTask);

    /// <summary>
    /// Event triggered whenever a task step is completed
    /// </summary>
    public event Action<MorningTask> TaskProgressed;

    /// <summary>
    /// Event triggered when an individual task is fully completed
    /// </summary>
    public event Action<MorningTask> TaskCompleted;
    /// <summary>
    /// Event triggered when all of today's tasks are completed
    /// </summary>
    public event Action AllTasksCompleted;

    void Awake()
    {
        Instance = this;
        ///finds task objects in the scene and counts their required steps
        Dictionary<string, MorningTask> allTasks = FindTasksInScene();

        PickTasksFor(DayManager.CurrentDay, allTasks);
        ///Find the settings for the current day 
        DayOverride entry = GameModeManager.Mode == GameMode.Story ? dayOverrides.Find(o => o.day == DayManager.CurrentDay) : null;

        ///Hide tasks that require a story event to reveal them
        if (entry != null)
        {
            foreach (MorningTask task in today)
            {
                task.isRevealed = !entry.manuallyRevealedTasks.Exists(
                    name => Key(name) == Key(task.Name));
            }
        }

        Debug.Log($"Today's tasks: {string.Join(", ", today.ConvertAll(t => t.Name))}");
    }

    Dictionary<string, MorningTask> FindTasksInScene()
    {
        var tasks = new Dictionary<string, MorningTask>();

        foreach (TaskInteractable obj in FindObjectsByType<TaskInteractable>(FindObjectsSortMode.None))
        {
            string key = Key(obj.taskName);
            if (key == "")
            {
                Debug.LogWarning($"TaskInteractable on '{obj.name}' has no task name", obj);
                continue;
            }

            if (!tasks.TryGetValue(key, out MorningTask task))
            {
                task = new MorningTask { Name = obj.taskName.Trim(), HudOrder = obj.hudOrder };
                tasks[key] = task;
            }

            task.StepsRequired++;
            task.OnlyOnListedDays |= obj.onlyOnListedDays;
            task.HudOrder = Mathf.Min(task.HudOrder, obj.hudOrder);
        }

        foreach (EventTask entry in eventTasks)
        {
            string key = Key(entry.taskName);
            if (key == "") continue;

            if (!tasks.TryGetValue(key, out MorningTask task))
            {
                task = new MorningTask { Name = entry.taskName.Trim(), HudOrder = entry.hudOrder };
                tasks[key] = task;
            }

            task.StepsRequired += Mathf.Max(1, entry.steps);
            task.OnlyOnListedDays |= entry.onlyOnListedDays;
        }

        return tasks;
    }

    ///Selects tasks for the current day using DayOverride
    void PickTasksFor(int day, Dictionary<string, MorningTask> allTasks)
    {
        today.Clear();

        DayOverride entry = GameModeManager.Mode == GameMode.Story ? dayOverrides.Find(o => o.day == day) : null;
        if (entry == null)
        {
            foreach (MorningTask task in allTasks.Values)
                if (!task.OnlyOnListedDays) today.Add(task);

            today.Sort((a, b) => a.HudOrder != b.HudOrder
                ? a.HudOrder.CompareTo(b.HudOrder)
                : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            foreach (string name in entry.taskNames)
            {
                if (allTasks.TryGetValue(Key(name), out MorningTask task))
                {
                    if (!today.Contains(task)) today.Add(task);
                }
                else
                    Debug.LogWarning($"Day {day} override lists '{name}' but no object has that task name");
            }
        }
    }

    ///converts a task name into a consistent key for matching 
    public static string Key(string taskName)
    {
        if (string.IsNullOrWhiteSpace(taskName)) return "";
        string[] words = taskName.Trim().ToLowerInvariant()
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", words);
    }

    ///Returns today's task matching the provided task name
    public MorningTask Get(string taskName)
    {
        string key = Key(taskName);
        return today.Find(t => Key(t.Name) == key);
    }

    ///Checks whether a task is assigned for today
    public bool IsToday(string taskName) => Get(taskName) != null;

    ///Checks whether a task is the one the player should be doing now
    public bool IsActive(string taskName) =>
          ActiveTask != null && ActiveTask.isRevealed && ActiveTask == Get(taskName);

    ///Completes one step of the specified task and triggers progression events
    ///Steps done early by gameplay events are saved, but the task only completes once it is active
    public void CompleteStep(string taskName)
    {
        MorningTask task = Get(taskName);
        if (task == null)
        {
            Debug.LogWarning($"'{taskName}' isn't one of today's tasks");
            return;
        }

        if (task.Steps >= task.StepsRequired) return;

        task.Steps++;
        TaskProgressed?.Invoke(task);
        AdvanceQueue();
    }

    void AdvanceQueue()
    {
        MorningTask task = ActiveTask;

        while (task != null && task.isRevealed && task.Steps >= task.StepsRequired)
        {
            task.IsComplete = true;
            bool wasLast = AllComplete;

            Debug.Log($"Task complete: {task.Name}");
            TaskCompleted?.Invoke(task);

            if (wasLast)
            {
                Debug.Log("All tasks complete");
                AllTasksCompleted?.Invoke();
            }

            task = ActiveTask;
        }
    }

    ///null = no override. "" = hide the objectives (e.g. while the "GO TO BED!" text is showing)
    private string objectiveOverride;

    ///true while something (like the "GO TO BED!" text) has replaced or hidden the objectives
    public bool HasObjectiveOverride => objectiveOverride != null;

    ///What the HUD shows after the last task: nothing, unless something has overridden it
    public string FinalObjective => objectiveOverride ?? "";

    ///Replace the objective for this morning. "" hides the objectives, null goes back to normal
    public void SetFinalObjective(string text)
    {
        objectiveOverride = text;
    }

    ///Adds a one-off task to today's list, e.g. "Unplug TV" during an anomaly. Only lasts for this morning.
    ///first = put it before every unfinished task (so it becomes the active one), otherwise it goes at the end.
    ///Does nothing if the task is already on the list
    public void AddTask(string taskName, bool first = false)
    {
        if (string.IsNullOrWhiteSpace(taskName) || Get(taskName) != null) return;

        MorningTask task = new MorningTask
        {
            Name = taskName.Trim(),
            StepsRequired = 1,
            HudOrder = today.Count
        };

        int index = first ? today.FindIndex(t => !t.IsComplete) : -1;
        if (index < 0) today.Add(task);
        else today.Insert(index, task);
    }

    public void RemoveTask(string taskName)
    {
        MorningTask task = Get(taskName);
        if (task == null || task.IsComplete) return;

        today.Remove(task);
        AdvanceQueue();
    }

    ///Reveals a task when called by a story event
    public void RevealedTask(string taskName)
    {
        MorningTask task = Get(taskName);

        if (task == null)
        {
            Debug.LogWarning("Task not found: " + taskName);
            return;
        }

        task.isRevealed = true;
        AdvanceQueue();
    }

    ///Returns the number of fully completed tasks today
    public int CompletedCount => today.FindAll(t => t.IsComplete).Count;

    ///Returns true when all tasks assigned for today are complete
    public bool AllComplete => CompletedCount >= today.Count;

    ///Returns true when the require number of tasks has been completed
    public bool RequiredTasksDone
    {
        get
        {
            int needed = tasksRequired > 0 ? Mathf.Min(tasksRequired, today.Count) : today.Count;
            return CompletedCount >= needed;
        }
    }
}
