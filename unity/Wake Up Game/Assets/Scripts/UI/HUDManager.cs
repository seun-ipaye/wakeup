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
    /// shows one task at a time, crossing it out before moving on to the next
    /// </summary>
    IEnumerator ShowObjectives(TextMeshProUGUI row)
    {
        row.gameObject.SetActive(true);

        foreach (MorningTask task in TaskManager.Instance.Today)
        {
            if (task.IsComplete) continue;

            ///Hide the objective while waiting for it to be revealed
            row.gameObject.SetActive(false);

            while (!task.isRevealed && !task.IsComplete)
            {
                yield return null;
            }

            if (task.IsComplete) continue;

            row.fontStyle &= ~FontStyles.Strikethrough;
            row.text = ObjectiveText(task);
            row.gameObject.SetActive(true);

            ///Update teh objective until completed
            while (!task.IsComplete)
            {
                row.text = ObjectiveText(task);
                yield return null;
            }

            ///cross out the completed objective
            row.text = ObjectiveText(task);
            row.fontStyle |= FontStyles.Strikethrough;
            yield return new WaitForSeconds(objectiveHideDelay);
        }

        row.gameObject.SetActive(false);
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
