using UnityEditor;
using UnityEngine;


/// <summary>
/// Decides each morning whether there is an anomaly and how subtle it is.
/// Handles the selection of anomalies for both Story and Hardcore modes, and tracks anomaly status
/// </summary>

///Configures Story Mode anomalies for each day
[System.Serializable]
public class StoryDayAnomalies
{
    public string dayName;

    //pool of anomalies available for selection
    public Anomaly[] anomalies;

    //the required anomaly (if any)
    public Anomaly requiredAnomaly;

    [Tooltip("Play anomalies in their listed order instead of randomly")]
    public bool useFixedOrder = false;

    [Tooltip("Optional anomaly after the fixed anomalies")]
    public Anomaly optionalAnomaly;

    [Tooltip("Chance of the optional anomaly occurring")]
    [Range(0f, 1f)]
    public float optionalAnomalyChance = 0.5f;
}


public class AnomalyManager : MonoBehaviour
{
    public static AnomalyManager Instance { get; private set; } //Singleton allows other scripts to access AnomalyManager.Instance

    ///Controls Anomaly probability in HardcoreMode
    public enum Mode { Random, ForceNormal, ForceAnomaly }

    [Header("Testing")]
    [Tooltip("Set before pressing Play. Random is the real game.")]
    public Mode mode = Mode.Random;

    [Header("Chance")]
    [Range(0f, 1f)] public float firstDayChance = 0.5f;
    [Range(0f, 1f)] public float lastDayChance = 0.8f;
    [Range(0f, 1f)] public float lowestChance = 0.2f;

    ///Maximum anomaly difficulty tier (1 = obvious, 3 = subtle)
    public const int MaxTier = 3;


    [Header("This morning (read only)")]
    public bool hasAnomaly; ///Tracks whether an anomaly exists this morning and its difficulty tier
    public int tier;

    [Header("Hardcore Anomalies")]
    public Anomaly[] anomalies; ///Pool of available Hardcore Mode anomalies
    public Anomaly selectedAnomaly; ///Reference to the currently selected anomaly

    ///keeps selected story mode anomaly across scene reloads
    private static int storySelectedAnomalyIndex = -1;
    private static int storySelectedDay = -1;

    //track available anomalies for current day
    private static System.Collections.Generic.List<int> storyAvailableAnomalies =  new System.Collections.Generic.List<int>();

    private static bool storyRequiredAnomalyCompleted;    //track if required anomaly is completed
    private static bool selectedRequiredAnomaly;    //track if current anomaly is required
    private static int storyPoolDay = -1;    //track which day the anomaly pool belongs to

    ///Remembers the optional anomaly across retries
    private static int optionalRollDay = -1;
    private static bool optionalSelected;


    ///Configures each day's available anomalies and min/max count
    [Header("Story Mode Anomalies")]
    public StoryDayAnomalies[] storyDayAnomalies;

    ///anomalies already used this week for hardcore mode
    private static System.Collections.Generic.List<Anomaly> usedAnomalies = new System.Collections.Generic.List<Anomaly>();
    private static System.Collections.Generic.List<Anomaly> usedStoryAnomalies = new System.Collections.Generic.List<Anomaly>();

    void Awake()
    {
        Instance = this;
    }

    ///Selects anomalies based on Story or Hardcore Mode
    ///Updates Daymanager with the morning's anomaly status
    void Start()
    {
        ///Sunday prologue never has an anomaly
        if (DayManager.IsPrologue)
        {
            hasAnomaly = false;
            tier = 0;
            DayManager.Instance.hasAnomaly = false;
            Debug.Log("Sunday prologue: no anomaly");
            return;
        }

        if (GameModeManager.Mode == GameMode.Story) {
            SelectStoryAnomaly();
        } else {
            hasAnomaly = RollAnomaly();
            tier = hasAnomaly ? PickTier() : 0;

            if (hasAnomaly)
            {
                SelectAnomaly();
            }
        }

        DayManager.Instance.hasAnomaly = hasAnomaly;

        Debug.Log(hasAnomaly
            ? $"Day {DayManager.CurrentDay}: anomaly (tier {tier})"
            : $"Day {DayManager.CurrentDay}: normal morning");
    }

    ///Determins whether an anomaly occurs using the selected testing mode
    bool RollAnomaly()
    {
        if (mode == Mode.ForceNormal) return false;
        if (mode == Mode.ForceAnomaly) return true;
        return Random.value < ChanceForToday();
    }

    /// 50% on day 1 rising to 80% on day 5, falling evenly to lowestChance
    /// by the last repeat roll, then guaranteed normal once repeats are used up
    float ChanceForToday()
    {
        if (DayManager.RepeatsUsed >= DayManager.MaxRepeats) return 0f;

        float progress = (DayManager.CurrentDay - 1) / (float)(DayManager.MaxDays - 1);
        float chance = Mathf.Lerp(firstDayChance, lastDayChance, progress);
        float repeats = DayManager.RepeatsUsed / (float)(DayManager.MaxRepeats - 1);
        return Mathf.Lerp(chance, lowestChance, repeats);
    }

    /// tier 1 = obvious, 3 = subtle; later days unlock subtler tiers
    int PickTier()
    {
        int highest = Mathf.Clamp(Mathf.CeilToInt(DayManager.CurrentDay / 2f), 1, MaxTier);
        return Random.Range(1, highest + 1);
    }

    ///select anomaly from the chosen tier
    void SelectAnomaly()
    {
        ///store anomalies that match day's tier
        System.Collections.Generic.List<Anomaly> available = new System.Collections.Generic.List<Anomaly>();

        foreach (Anomaly anomaly in anomalies){
            if (anomaly != null && anomaly.tier == tier && !usedAnomalies.Contains(anomaly)){
                available.Add(anomaly);
            }
        }

        ///make sure there at least 1 available anomaly
        if (available.Count == 0){
            Debug.LogWarning("No anomalies for tier " + tier);
            return;
        }

        ///randomly pick anomaly
        selectedAnomaly = available[Random.Range(0, available.Count)];

        ///mark anomaly as used this week
        usedAnomalies.Add(selectedAnomaly);

        ///activate selected anomaly
        selectedAnomaly.Activate();

        Debug.Log("Selected anomaly: " + selectedAnomaly.anomalyName);
    }

    ///checks if required anomaly has been completed
    bool StoryDayComplete()
    {
        return storyRequiredAnomalyCompleted;
    }

    ///Selects anomalies in their listed order, using the existing morning repeat counter
    void SelectFixedStoryAnomaly(StoryDayAnomalies day)
    {
        int index = DayManager.RepeatsUsed;
        selectedRequiredAnomaly = false;
        selectedAnomaly = null;

        int count = day.anomalies == null ? 0 : day.anomalies.Length;

        //required anomalies in order
        if (index < count)
        {
            optionalRollDay = -1;
            selectedAnomaly = day.anomalies[index];
        }

        //
        else if (index == count && day.optionalAnomaly != null)
        {
           if (optionalRollDay != DayManager.CurrentDay)
            {
                optionalRollDay = DayManager.CurrentDay;

                optionalSelected = day.optionalAnomalyChance >= 1f ||
                    Random.value < day.optionalAnomalyChance;
            }

            if (optionalSelected)
                selectedAnomaly = day.optionalAnomaly;

        }

        

        if (selectedAnomaly == null)
        { 
            hasAnomaly = false;
            tier = 0;
            Debug.Log("(Story Mode) Normal morning");
            return;
        }

        hasAnomaly = true;
        tier = selectedAnomaly.tier;
        selectedAnomaly.Activate();

        Debug.Log("(Story Mode)Fixed order: " + selectedAnomaly.anomalyName);
    }
    ///select anomaly from the story mode pool for current day
    void SelectStoryAnomaly()
    {

        int dayIndex = DayManager.CurrentDay - 1;

        ///check that current day has configured anomaly pool listed
        if (dayIndex < 0 || dayIndex >= storyDayAnomalies.Length)
        {
            Debug.LogWarning("No story mode anomaly pool for this day");
            return;
        }

        StoryDayAnomalies day = storyDayAnomalies[dayIndex];

        ///Only use fixed order when enabled for this day

        if (day.useFixedOrder)
        {
            SelectFixedStoryAnomaly(day);
            return;
        }



        ///make a new available pool when starting a new day
        if (storyPoolDay != DayManager.CurrentDay)
        {
            storyAvailableAnomalies.Clear();

            for (int i = 0; i < day.anomalies.Length; i++)
            {
                if (day.anomalies[i] != null)
                {
                    storyAvailableAnomalies.Add(i);
                }
            }

            storyPoolDay = DayManager.CurrentDay;
            storyRequiredAnomalyCompleted = false;
        }

        ///check if required anomaly is completed
        if (StoryDayComplete())
        {
            hasAnomaly = false;
            tier = 0;
            selectedAnomaly = null;

            Debug.Log("(Story Mode) Required anomaly completed. Normal morning");
            return;
        }

        ///retry same anomaly if on retry (second chance)
        if (storySelectedDay == DayManager.CurrentDay &&
            storySelectedAnomalyIndex >= 0 &&
            storySelectedAnomalyIndex < day.anomalies.Length &&
            day.anomalies[storySelectedAnomalyIndex] != null)
        {
            selectedAnomaly = day.anomalies[storySelectedAnomalyIndex];
            selectedRequiredAnomaly = selectedAnomaly == day.requiredAnomaly;
            hasAnomaly = true;
            tier = selectedAnomaly.tier;
            selectedAnomaly.Activate();

            Debug.Log("(Story Mode) Retrying anomaly: " + selectedAnomaly.anomalyName);
            return;
        }

        //no anomalies left
        if (storyAvailableAnomalies.Count == 0)
            {
                Debug.LogWarning("No anomalies left in story pool");
                hasAnomaly = false;
                tier = 0;
                return;
            }

        //randomly pick an available anomaly
        int randomPosition = Random.Range(0, storyAvailableAnomalies.Count);

        storySelectedAnomalyIndex = storyAvailableAnomalies[randomPosition];
        storySelectedDay = DayManager.CurrentDay;

        selectedAnomaly = day.anomalies[storySelectedAnomalyIndex];

        //remove selected anomaly so it can't be used again
        storyAvailableAnomalies.RemoveAt(randomPosition);

        

        if (selectedAnomaly == null)
        {
            Debug.LogWarning("Selected anomaly is missing");
            return;
        }

        ///check if selected anomaly is required
        selectedRequiredAnomaly = selectedAnomaly == day.requiredAnomaly;

        hasAnomaly = true;
        tier = selectedAnomaly.tier;

        selectedAnomaly.Activate();

        Debug.Log("(Story Mode) Selected anomaly: " + selectedAnomaly.anomalyName);

    }


    ///when player successfully finds anomaly
    public void FoundStoryAnomaly()
    {
        if (GameModeManager.Mode != GameMode.Story)
            return;

        ///check if selected anomaly was marked as required
        if (selectedRequiredAnomaly)
        {
            storyRequiredAnomalyCompleted = true;

            Debug.Log("(Story Mode) Required anomaly completed. Next morning will be normal.");
        }

        ///clear selected anomaly so another one can be selected
        storySelectedAnomalyIndex = -1;
        storySelectedDay = -1;

        selectedAnomaly = null;
        selectedRequiredAnomaly = false;

        Debug.Log("(Story Mode) Anomaly completed.");
    }


    ///clears all anomaly history, usable from the main menu where there is no AnomalyManager
    public static void ClearWeekHistory()
    {

        optionalRollDay = -1;
        optionalSelected = false;
        usedAnomalies.Clear();

        storySelectedAnomalyIndex = -1;
        storySelectedDay = -1;

        storyAvailableAnomalies.Clear();
        storyRequiredAnomalyCompleted = false;
        selectedRequiredAnomaly = false;
        storyPoolDay = -1;
    }

    ///reset anomaly history when new week starts
    public void ResetUsedAnomalies()
    {
        usedAnomalies.Clear();

        Debug.Log("Anomaly history reset for the new week");
    }

    ///reset saved story mode anomaly history
    public void ResetStorySelection()
    {
        storySelectedAnomalyIndex = -1;
        storySelectedDay = -1;
        usedStoryAnomalies.Clear();

        storyAvailableAnomalies.Clear();
        storyRequiredAnomalyCompleted = false;
        selectedRequiredAnomaly = false;
        storyPoolDay = -1;
    }
}