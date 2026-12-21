using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 
/// Tracks the work week and handles the go-to-work / go-to-bed decision
///Story Mode allows second chances and checkpoint restarts
///Hardcore Mode resets the entire week after losing </summary>

[DefaultExecutionOrder(-100)] ///added the following to fix initilization issue
public class DayManager : MonoBehaviour
{
    public static DayManager Instance { get; private set; }

    ///Sunday is the Story Mode prologue (day 0). Monday to Friday are days 1 to 5
    public const int Prologue = 0;

    ///Max number of days needed to win the game
    public const int MaxDays = 5;
    public const int MaxRepeats = 5; //Mac number of times the player can repeat a day by going to bed

    ///tracks the current day and number of repeats used
    /// static so these survive when the House scene reloads for a new morning
    public static int CurrentDay { get; private set; } = 1;
    public static int RepeatsUsed { get; private set; }

    ///stores the latest checkpoint day for Story Mode
    ///tracks the latest day reached in Story Mode --> flexibility to choose between a full week reset and a single day reset later
    public static int CheckpointDay { get; private set; } = 1;

    ///tracks if player has used their Story Mode second chance today
    public static bool SecondChanceUsed { get; private set; }


    /// blocks repeat calls once a new morning is loading
    static bool changing;

    /// true once a week has been set up (from the main menu or the first time HouseScene loads)
    static bool weekStarted;

    /// true on Sunday, the Story Mode prologue
    public static bool IsPrologue => CurrentDay == Prologue;

    ///added logic so that other scripts can now retrieve
    ///the current day using DayManager.CurrentDayName
    public static string CurrentDayName =>
        ((DayOfWeek)CurrentDay).ToString();

    /// the day a new week starts on: Sunday in Story Mode, Monday in Hardcore
    public static int FirstDay => GameModeManager.Mode == GameMode.Story ? Prologue : 1;

    [Header("Testing")]
    [Tooltip("Day to start on when pressing Play straight in HouseScene (0 = Sunday, 1 = Monday). Ignored when starting from the main menu")]
    [Range(0, MaxDays)] public int testStartDay = 1;

    /// set each morning by AnomalyManager
    [HideInInspector] public bool hasAnomaly;

    [Header("Message Audio")]
    public AudioClip prologueBedAudio;
    public AudioClip wonAudio;

    [Header("Win")]
    public string endCreditScene = "EndCredit";
    public float winScreenDelay = 4f; 

    [Header("Wake up clock")]
    public string clockFrom = "6:00 AM";
    public string clockTo = "7:00 AM";
    public string sundayClockFrom = "7:00 PM";
    public string sundayClockTo = "8:00 PM";

    [Header("Sunday messages")]
    [TextArea(3, 6)] public string prologueBedMessage =
        "You crawl back into bed.\n\nTomorrow is Monday. You can't be late again.";

    [Header("Front door messages")]
    [TextArea(3, 6)] public string wentToWorkMessage =
        "You went to work and had a long, stressful day.\n\nThat night you fell asleep the moment your head hit the pillow...\n\n...and woke up to your alarm again.";
    [TextArea(3, 6)] public string missedAnomalyMessage =
        "You slept through your alarm and missed work.\n\nWhat a dream...\n\nBack to Monday.";
    [TextArea(3, 6)] public string unfinishedTasksMessage =
        "You rushed out the door without finishing your morning routine.\n\nThe whole day fell apart from there.\n\nBack to Monday.";
    [TextArea(3, 6)] public string wonMessage =
        "You made it through the whole week.\n\nFinally, the weekend.";

    [Header("Bed messages")]
    [TextArea(3, 6)] public string escapedDreamMessage =
        "It was only a dream.\n\nYou drift off again...";
    [TextArea(3, 6)] public string sleptOnNormalMorningMessage =
        "You went back to sleep... but you weren't dreaming.\n\nYou overslept and missed work.\n\nBack to Monday.";
    [TextArea(3, 6)] public string outOfRepeatsMessage =
        "No matter how many times you close your eyes, you can't seem to wake up.\n\nBack to Monday.";

    [Header("Clock messages")]
    [TextArea(3, 6)] public string lateMessage =
        "You lost track of time and were late for work.\n\nBack to Monday.";

    /// other scripts (UI, anomalies) can listen for these
    ///Triggered when the day changes or resets. Passes the current day number.
    public static event Action<int> DayChanged;
    public static event Action Won; ///Triggered when the player successfully completes the five-day week
    public static event Action Lost; ///Triggered when the player loses, including when a second chance is available.

    void Awake()
    {
        Instance = this;
        changing = false;

        //pressing Play straight in HouseScene: start on the test day
        if (!weekStarted)
        {
            weekStarted = true;
            CurrentDay = testStartDay;
            CheckpointDay = testStartDay;
        }
    }

    /// called by the main menu to start a fresh week for the chosen mode
    public static void StartNewWeek()
    {
        weekStarted = true;
        CurrentDay = FirstDay;
        CheckpointDay = FirstDay;
        RepeatsUsed = 0;
        SecondChanceUsed = false;

        AnomalyManager.ClearWeekHistory();
        ThoughtInteractable.ResetThoughtHistory();
        TaskInteractable.ResetGoneObjects();

        Debug.Log($"New week started on day {CurrentDay}");
    }

    ///Starts the Morning clock 
    void Start()
    {
        SleepFader.WakeUp();

        ///no time limit on Sunday evening
        if (IsPrologue)
        {
            if (GameClock.Instance != null) GameClock.Instance.StartTutorial();
            Debug.Log("Sunday prologue: no time limit");
            return;
        }

        ///start clock when the game starts on the first day
        if (GameClock.Instance != null) {

            ///listen for clock reaching time limit
            GameClock.Instance.OnTimeUp += HandleTimeUp;

            GameClock.Instance.StartMorning();
            Debug.Log("DayManager started the morning clock");
        } else {
            Debug.LogError("GameClock instance not found");
        }
    }

    ///called when the clock reaches time limit in morning
    void HandleTimeUp()
    {
        Debug.Log("Time limit reached! The player is late for work.");

        if (SleepFader.Busy) return;
        SleepFader.Sleep(() =>
        {
            SleepFader.ShowMessage(lateMessage);
            Lose("Took too much time getting ready for work");
        });
    }

    ///destroy the clock event listener when the scene is reloaded
    void OnDestroy()
    {
        ///restart the clock when the scene is reloaded for a new morning
        if (GameClock.Instance != null){
            GameClock.Instance.OnTimeUp -= HandleTimeUp;
        }
    }

    /// called by the front door
    ///An anomaly causes a failed morning, unfinished tasks cause a loss, and completing Day 5 successfully triggers a win. Otherwise advances to next day.
    [ContextMenu("Go To Work")]
    public void GoToWork()
    {
        if (changing) return;

        ///no work on Sunday (the front door is locked, this is just a safety check)
        if (IsPrologue) return;

        if (hasAnomaly)
        {
            SleepFader.ShowMessage(missedAnomalyMessage);
            MissedAnomaly();
            return;
        }

        if (TaskManager.Instance != null && !TaskManager.Instance.RequiredTasksDone)
        {
            SleepFader.ShowMessage(unfinishedTasksMessage);
            Lose("Went to work without finishing the morning routine");
            return;
        }

        //End the Story Mode Demo after Monday
        //if (GameModeManager.Mode == GameMode.Story && CurrentDay == 1)
        //{
        //    SleepFader.ShowMessage("End of Demo", stayBlack: true);
        //    Win();
        //    return;
        //}

        if (CurrentDay >= MaxDays)
        {
            SleepFader.ShowMessage(wonMessage, true, wonAudio);
            Win();
            return;
        }

        SleepFader.ShowMessage(wentToWorkMessage);
        NextDay();
        StartMorning();
    }

    ///Gives one extra attempt in Story Mode when an anomaly is missed. Otherwise, triggers a loss.
    void MissedAnomaly()
    {
        SleepFader.MarkFailedTransition();

        if (GameModeManager.Mode == GameMode.Story && !SecondChanceUsed)
        {
            SecondChanceUsed = true;

            Debug.Log("(Story Mode) Second chance activated");
            StartMorning();
        }
        else
        {
            Lose("Went to work but something was wrong");
        }
    }

    /// called by the bed
    ///Going to bed will repeat the current day if an anomaly exists and repeats remain
    ///Sleeping on a normal morning or exceeding MaxRepeats causes a loss
    [ContextMenu("Go To Bed")]
    public void GoToBed()
    {
        if (changing) return;

        ///Sunday: going to bed ends the prologue and starts Monday
        if (IsPrologue)
        {
            SleepFader.ShowMessage(prologueBedMessage, false, prologueBedAudio);
            NextDay();
            StartMorning();
            return;
        }

        if (!hasAnomaly)
        {
            SleepFader.ShowMessage(sleptOnNormalMorningMessage);
            Lose("Went back to bed on a normal morning");
            return;
        }

        if (RepeatsUsed >= MaxRepeats)
        {
            SleepFader.ShowMessage(outOfRepeatsMessage);
            Lose("Out of repeats");
            return;
        }

        SleepFader.ShowMessage(escapedDreamMessage);

        if (GameModeManager.Mode == GameMode.Story) {
            AnomalyManager.Instance.FoundStoryAnomaly();
        }

        RepeatsUsed++;
        Debug.Log($"Repeating Day {CurrentDay} ({RepeatsUsed}/{MaxRepeats})");
        StartMorning();
    }

    ///Advances to the next day, resets repeats and second chance. Updates the Story Mode checkpoint and triggers DayChanged.
    public void NextDay()
    {

        CurrentDay++;
        RepeatsUsed = 0;
        SecondChanceUsed = false;

        ///if in story mode, update checkpoint day to current day
        if (GameModeManager.Mode == GameMode.Story) {
            CheckpointDay = CurrentDay;
            Debug.Log($"(Story Mode) Checkpoint updated to Day {CheckpointDay}");
        }

        Debug.Log($"Day {CurrentDay}");
        DayChanged?.Invoke(CurrentDay);
    }

    ///Resets the week to Day 1, clears repeat counts and anomaly histoy, and triggers DayChanged.
    public void ResetWeek()
    {
        CurrentDay = FirstDay;
        CheckpointDay = FirstDay;
        RepeatsUsed = 0;

        if (AnomalyManager.Instance != null)
        {
            AnomalyManager.Instance.ResetUsedAnomalies();
            AnomalyManager.Instance.ResetStorySelection();
        }

        ThoughtInteractable.ResetThoughtHistory();
        TaskInteractable.ResetGoneObjects();

        Debug.Log("Week reset to Day 1");
        DayChanged?.Invoke(CurrentDay);
    }

    ///Restarts from the saved Story Mode checkpoint
    ///resets repeats and thought history, and triggers DayChanged
    public void RestartFromCheckpoint()
    {
        CurrentDay = CheckpointDay;
        RepeatsUsed = 0;

        ThoughtInteractable.ResetThoughtHistory();

        Debug.Log($"Restarting from Day {CurrentDay}");
        DayChanged?.Invoke(CurrentDay);
    }

    ///Triggers the won event after successfully completing Day 5.
    void Win()
    {
        Debug.Log("You made it through the week!");
        Won?.Invoke();

        changing = true;
        if (GameClock.Instance != null) GameClock.Instance.EndMorning();

        ResetWeek();
        SecondChanceUsed = false;

        Invoke(nameof(LoadEndCredits), winScreenDelay);
    }

    void LoadEndCredits()
    {
        SleepFader.FadeInAfterNextLoad();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(endCreditScene);
    }

    ///Triggers the Lost Event; Story Mode checks for a second chance or returns to the checkpoint if used, Hardcore Mode resets the entire week
    void Lose(string reason)
    {
        SleepFader.MarkFailedTransition();

        Debug.Log($"Lost: {reason}");
        Lost?.Invoke();

        if (GameModeManager.Mode == GameMode.Story) {
            if (!SecondChanceUsed)
            {
                ///another attempt for player
                SecondChanceUsed = true;

                Debug.Log("(Story Mode) Second chance activated");
                StartMorning();
                return;
            } else {
                Debug.Log($"(Story Mode) Restarting from checkpoint Day {CheckpointDay}");
                RestartFromCheckpoint();
                SecondChanceUsed = false;
            }
        } else { 
            ResetWeek();
        }
        
        StartMorning();
    }

    /// fades out and replays the same morning without using a repeat (e.g. Alanna caught Chris)
    public void RestartMorning(string message)
    {
        if (changing || SleepFader.Busy) return;

        SleepFader.Sleep(() =>
        {
            SleepFader.MarkFailedTransition();
            SleepFader.ShowMessage(message);
            StartMorning();
        });
    }

    /// reload the house so every morning starts fresh
    void StartMorning()
    {
        changing = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}