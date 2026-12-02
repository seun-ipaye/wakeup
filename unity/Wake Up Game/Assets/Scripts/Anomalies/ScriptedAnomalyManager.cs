using UnityEngine;

public class ScriptedAnomalyManager : MonoBehaviour
{
    [Tooltip("0 = Sunday, 1 = Monday, 2 = Tuesday, 3 = Wednesday, 4 = Thursday, 5 = Friday")]
    [SerializeField] private ScriptedAnomaly[] dailyAnomaly = new ScriptedAnomaly[6];   //5 days plus sunday
    private ScriptedAnomaly todaysAnomaly;


    //scripted anomaly per day of the week
    //when day is monday = set to 1
    //for all days through friday...

    void Start() { 
        pickDayAnomaly();
        if(todaysAnomaly == null) { return; }
        
        
        

        todaysAnomaly.Activate();
    }

    void pickDayAnomaly()
    {
        if (DayManager.CurrentDay <= 0 || DayManager.CurrentDay >= dailyAnomaly.Length)
        {
            if (DayManager.CurrentDay == DayManager.Prologue)
            {

                Debug.Log("Not a weekday");
                return;
            }
            Debug.Log("Not a valid day");
            return;
        }
        
        todaysAnomaly = dailyAnomaly[DayManager.CurrentDay]; 
    }
}
