using System.Collections;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

/// <summary>
/// Manages the HUD of the player 
/// </summary>
public class HUDManager : MonoBehaviour
{
    /// <summary>
    /// Singleton allows other scripts to access HUDManager.Instance
    /// </summary>
    public static HUDManager Instance { get; private set; } 
    /// <summary>
    /// Awake when script is created
    /// </summary>
    [SerializeField] private DayManager dayManager;

    [Header("UI Visual Components")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private GameObject ObjectivesList;
    [SerializeField] private TextMeshProUGUI DayText;

    /// <summary>
    /// clock UI
    /// </summary>
    [Header("Clock UI")]
    [SerializeField] private GameObject ClockPanel;
    [SerializeField] private TextMeshProUGUI ClockTimeText;
    [SerializeField] private CanvasGroup ClockCanvasGroup;
    [SerializeField] private float fadeSpeed = 6f;

    private bool showClock = false;
    private bool isPaused = false;

    [Header("Objectives")]
    [Tooltip("Seconds a finished objective stays crossed out before hiding")]
    [SerializeField] private float objectiveHideDelay = 2f;

    [Tooltip("Shown when there's nothing left to do, so the player has to choose. Leave blank to show nothing")]
    [SerializeField] private string endOfDayObjective = "Go to work or bed";

    [Tooltip("Seconds with nothing to do before that message shows, so it doesn't flash between tasks")]
    [SerializeField] private float endOfDayDelay = 3f;

    private void Awake() {
        Instance = this;

        ClockPanel.SetActive(false);
    }



    /// <summary>
    /// Start is called once before the first execution of Update after the MonoBehaviour is created
    /// </summary>
    void Start()
    {
        updateDay();
        BuildObjectives();
    }

    /// <summary>
    /// Update is called once per frame
    /// </summary>
    void Update() {

        ///Updating day of the week
        updateDay();

        ///update the clock display
        UpdateClockUI();
    }

    ///show the clock UI when player looks at a clock object
    ///sets showClock to trigger the fade-in
    public void ShowClock()
    {
        showClock = true;
    }

    ///hide clock UI when player looks away from clock object
    ///Sets ShowClock to false to trigger the fade-out
    public void HideClock()
    {
        showClock = false;
    }

    /// <summary>
    /// gets the current formatted time from the GameClock singleton
    /// and updates the time that is displayed on the clock UI
    /// </summary>
    void UpdateClockUI()
    {
        if (ClockPanel.activeSelf && GameClock.Instance != null)
        {
            ClockTimeText.text = GameClock.Instance.GetFormattedTime();
        }

        UpdateClockFade();
    }

    /// <summary>
    /// fade the clock UI in and out when the player looks at a clock object
    /// </summary>
    void UpdateClockFade()
    {
        float targetAlpha = 0f;

        if (showClock)
            targetAlpha = isPaused ? 0.05f : 1f;

        ClockCanvasGroup.alpha = Mathf.MoveTowards(ClockCanvasGroup.alpha, targetAlpha, fadeSpeed * Time.unscaledDeltaTime);

        ClockCanvasGroup.interactable = showClock && !isPaused;
        ClockCanvasGroup.blocksRaycasts = showClock && !isPaused;

        ClockPanel.SetActive(ClockCanvasGroup.alpha > 0f);
    }

    void DisableObjective(GameObject objective)
    {
        objective.gameObject.SetActive(false);
    }
    void updateDay() {

        switch (DayManager.CurrentDay)
        {
            case 0:
                DayText.text = "SUNDAY";
                break;
            case 1:
                DayText.text = "MONDAY";
                break;
            case 2:
                DayText.text = "TUESDAY";
                break;
            case 3:
                DayText.text = "WEDNESDAY";
                break;
            case 4:
                DayText.text = "THURSDAY";
                break;
            case 5:
                DayText.text = "FRIDAY";
                break;
        }
    }
    /// <summary>
    /// the first text under ObjectivesList is the style template for the task line
    /// </summary>
    void BuildObjectives()
    {
        if (ObjectivesList == null || TaskManager.Instance == null) return;

        TextMeshProUGUI template = ObjectivesList.GetComponentInChildren<TextMeshProUGUI>(true);
        if (template == null)
        {
            Debug.LogWarning("ObjectivesList needs one text inside it to copy the style from");
            return;
        }

        foreach (Transform child in ObjectivesList.transform)
            child.gameObject.SetActive(false);

        TextMeshProUGUI row = Instantiate(template, ObjectivesList.transform);
        row.name = "Active Objective";
        StartCoroutine(ShowObjectives(row));
    }

    /// <summary>
    /// shows the task the player is on, crossing it out before moving on to the next.
    /// it follows TaskManager's active task, so tasks added mid-morning (AddTaskStep) show up too.
    /// while something like the "GO TO BED!" text is showing, the override replaces it
    /// </summary>
    IEnumerator ShowObjectives(TextMeshProUGUI row)
    {
        MorningTask shown = null;
        float idleTime = 0f;

        while (true)
        {
            if (ShowOverride(row))
            {
                idleTime = 0f;
                yield return null;
                continue;
            }

            ///cross out the task that was showing once it's done
            if (shown != null && shown.IsComplete)
            {
                row.text = ObjectiveText(shown);
                row.fontStyle |= FontStyles.Strikethrough;
                row.gameObject.SetActive(true);
                shown = null;
                yield return new WaitForSeconds(objectiveHideDelay);
                continue;
            }

            MorningTask active = TaskManager.Instance.ActiveTask;

            ///nothing to do, or the next task is still waiting to be revealed by a story event
            if (active == null || !active.isRevealed)
            {
                shown = null;
                idleTime = NothingLeftToDo() ? idleTime + Time.deltaTime : 0f;
                ShowPlain(row, idleTime >= endOfDayDelay ? endOfDayObjective : TaskManager.Instance.FinalObjective);
            }
            else
            {
                idleTime = 0f;
                shown = active;
                ShowPlain(row, ObjectiveText(active));
            }

            yield return null;
        }
    }

    /// true when the player has run out of things to do and has to choose between work and bed.
    /// on a normal morning with unfinished tasks it stays false, because leaving then fails the day
    static bool NothingLeftToDo()
    {
        if (DayManager.IsPrologue || DayManager.Instance == null) return false;
        if (TaskManager.Instance.CompletedCount == 0) return false;

        ///a story event is still playing, or a required one hasn't happened yet (door and bed are locked)
        if (EventManager.Instance != null && EventManager.Instance.Running != null) return false;
        if (!EventManager.CanLeaveRoom) return false;

        return DayManager.Instance.hasAnomaly || TaskManager.Instance.RequiredTasksDone;
    }

    /// shows the override objective (e.g. "Go to bed") if there is one. Returns true if it did
    bool ShowOverride(TextMeshProUGUI row)
    {
        if (!TaskManager.Instance.HasObjectiveOverride) return false;
        ShowPlain(row, TaskManager.Instance.FinalObjective);
        return true;
    }

    /// shows text without strikethrough, or hides the row if there's nothing to show
    static void ShowPlain(TextMeshProUGUI row, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            row.gameObject.SetActive(false);
            return;
        }

        row.fontStyle &= ~FontStyles.Strikethrough;
        row.text = text;
        row.gameObject.SetActive(true);
    }

    static string ObjectiveText(MorningTask task)
    {
        return task.StepsRequired > 1
            ? $"{task.Name}: {task.Steps}/{task.StepsRequired}"
            : task.Name;
    }

    /// <summary>
    /// control visibilty of clock UI when game is paused
    /// </summary>
    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }

}
