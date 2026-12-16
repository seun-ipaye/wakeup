using UnityEngine;
using TMPro;

/// <summary>
/// display the time of the GameClock on a UI element when the player interacts with it
/// </summary>
public class Clock : MonoBehaviour
{
    public GameObject timeDisplay;
    public TextMeshPro timeText;

    private CanvasGroup canvasGroup;
    private bool isVisible = false;
    private bool isPaused = false;

    private void Start()
    {
        canvasGroup = timeDisplay.GetComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
        timeDisplay.SetActive(false);
    }

    public void ShowTime()
    {
        if (GameClock.Instance == null || isPaused)
            return;

        timeText.text = GameClock.Instance.GetFormattedTime();

        isVisible = true;
        timeDisplay.SetActive(true);
    }

    public void HideTime()
    {
        isVisible = false;
        timeDisplay.SetActive(false);
    }

    /// <summary>
    /// fade out clock UI while paused
    /// </summary>
    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if (canvasGroup == null)
            return;

        if (isPaused && isVisible)
        {
            canvasGroup.alpha = 0.05f;
        }
        else
        {
            canvasGroup.alpha = 1f;
        }
    }
}
