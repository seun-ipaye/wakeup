using UnityEngine;
/// <summary>
/// Move the hands of an anolog clock object based on the current time of the GameClock
/// </summary>


public class AnalogClock : MonoBehaviour
{   
    ///references to the clock's hour and minute hand objects
    public Transform hourHand;
    public Transform minuteHand;

    ///a vector that determines how the hands rotate around, depending on model orientation
    public Vector3 rotationAxis = Vector3.forward;

    ///When true the clock hands should move backwards (anomaly)
    public bool reverseHands = false;

    ///menu clock settings
    public int menuStartHour = 6;
    public int menuStartMinute = 59;
    public float secondsPerGameMinute = 4f;

    ///tracks the menu clock time
    private float menuTime;

    private void Start()
    {
        menuTime = menuStartHour * 60f + menuStartMinute;
    }

    private void Update()
    {
        float hour;
        float minute;

        ///use the gameclock singleton if it exists
        if (GameClock.Instance != null)
        {
            hour = GameClock.Instance.CurrentHour;
            minute = GameClock.Instance.CurrentMinute;
        }
        else
        {
            ///move the clock when the main menu is active
            menuTime += Time.deltaTime / secondsPerGameMinute;

            hour = Mathf.Floor(menuTime / 60f) % 24;
            minute = menuTime % 60f;
        }

        ///calculate hand rotation based on hours and minutes
        ///minute hand moves 6 degrees per minute
        float minuteAngle = minute * 6f;

        ///hour hand moves 30 degrees per hour plus 0.5 degrees for each minute
        float hourAngle = (hour % 12) * 30f + minute * 0.5f;

        ///reverse the rotation of hands when anomaly is active
        if (reverseHands)
        {
            minuteAngle = -minuteAngle;
            hourAngle = -hourAngle;
        }

        ///rotate the hands
        minuteHand.localRotation = Quaternion.AngleAxis(minuteAngle, rotationAxis);
        hourHand.localRotation = Quaternion.AngleAxis(hourAngle, rotationAxis);
    }
}
