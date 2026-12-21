using UnityEngine;

[DefaultExecutionOrder(100)]
public class WednesdayEventSetup : MonoBehaviour
{
    [Header("Wednesday Morning Events")]
    [SerializeField] private StoryEvent silhouetteMorning;
    [SerializeField] private StoryEvent laundryMorning;

    [Header("Wednesday Letter Events")]
    [SerializeField] private StoryEvent letterEvent;
    [SerializeField] private StoryEvent normalLetterEvent;
    [SerializeField] private StoryEvent clientEmailEvent;

    void Awake()
    {
        if (DayManager.CurrentDay != 3 ||
            GameModeManager.Mode != GameMode.Story)
            return;

        int repeats = DayManager.RepeatsUsed;

        Debug.Log($"[Wednesday] Repeats used: {repeats}");

        // Check Inspector references
        if (silhouetteMorning == null ||
            laundryMorning == null ||
            letterEvent == null ||
            normalLetterEvent == null ||
            clientEmailEvent == null)
        {
            Debug.LogError("[Wednesday] Missing Story Event reference!", this);
            return;
        }

        // Both morning events start at the beginning of the day
        silhouetteMorning.trigger = StoryTrigger.DayStart;
        laundryMorning.trigger = StoryTrigger.DayStart;

        // WednesdayEventSetup decides which morning is available
        silhouetteMorning.morningCondition = StoryEvent.MorningCondition.Any;
        laundryMorning.morningCondition = StoryEvent.MorningCondition.Any;

        // Prevent anomalies from activating during the opening routine
        silhouetteMorning.storyAnomaly = null;
        laundryMorning.storyAnomaly = null;

        // First morning
        silhouetteMorning.enabled = repeats == 0;

        // Remaining mornings
        laundryMorning.enabled = repeats >= 1;
        letterEvent.enabled = repeats >= 1;

        // Regular letter and client email
        normalLetterEvent.enabled = repeats >= 2;
        clientEmailEvent.enabled = repeats >= 2;

        // Letter arrives after laundry is finished
        letterEvent.trigger = StoryTrigger.AfterEvent;
        letterEvent.afterEvent = laundryMorning;
        letterEvent.morningCondition = StoryEvent.MorningCondition.Any;

        // Regular letter follows the letter sliding under the door
        normalLetterEvent.trigger = StoryTrigger.AfterEvent;
        normalLetterEvent.afterEvent = letterEvent;
        normalLetterEvent.morningCondition = StoryEvent.MorningCondition.Any;

        // Client email only starts after reading the regular letter
        clientEmailEvent.trigger = StoryTrigger.AfterEvent;
        clientEmailEvent.afterEvent = normalLetterEvent;
        clientEmailEvent.morningCondition = StoryEvent.MorningCondition.Any;

        Debug.Log($"[Wednesday] Silhouette enabled: {silhouetteMorning.isActiveAndEnabled}");
        Debug.Log($"[Wednesday] Laundry enabled: {laundryMorning.isActiveAndEnabled}");
        Debug.Log($"[Wednesday] Laundry name: {laundryMorning.name}");
        Debug.Log($"[Wednesday] Laundry scheduled today: {laundryMorning.IsToday}");
    }

    void Start()
    {
        if (DayManager.CurrentDay != 3 ||
            GameModeManager.Mode != GameMode.Story)
            return;

        if (AnomalyManager.Instance == null ||
            laundryMorning == null ||
            letterEvent == null ||
            normalLetterEvent == null ||
            clientEmailEvent == null ||
            silhouetteMorning == null)
            return;

        // Fast Fan allows immediate return to bed
        if (AnomalyManager.Instance.selectedAnomaly is FastFan)
        {
            laundryMorning.required = false;
            letterEvent.required = false;
            normalLetterEvent.required = false;
            clientEmailEvent.required = false;

            Debug.Log("[Wednesday] Fast Fan tasks are optional.");
        }

        Debug.Log($"[Wednesday] Laundry queued: {laundryMorning.HasFired}");
    }
}