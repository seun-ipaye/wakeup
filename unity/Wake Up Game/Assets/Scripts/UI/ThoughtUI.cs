using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// controls display of inner thought dialogue
/// </summary>

public class ThoughtUI : MonoBehaviour
{
    /// <summary>
    /// allows other scripts to access the ThoughtUI
    /// </summary>
    public static ThoughtUI Instance { get; private set; }

    /// <summary>
    /// Tracks the dialogue line current bring displayed
    /// </summary>
    public int CurrentDialogueLine { get; private set; }

    [Header("UI References")]

    ///Canvas cointaining the thought UI
    public Canvas thoughtCanvas;

    ///controls the transparency of the thought panel
    public CanvasGroup thoughtPanel;

    ///text component that displays the thought message
    public Text thoughtText;

    ///access the players camera that will zoom in on the thought
    public Camera playerCamera;

    ///fadeDuration is the time it takes for the thought fade in and out, displayyDuration is the time setting for displaying thoughts
    [Header("Timing")]
    public float fadeDuration = 0.3f;
    public float displayDuration = 4f;

    ///controls the camera's zoom effect by reducing the field of view
    [Header("Camera Zoom")]
    public float zoomAmount = 5f;

    ///stores the currently running thought coroutine
    private Coroutine displayRoutine;
    ///stores the camera's original field of view
    private float originalFOV;

    ///checks if a thought is currently displaying 
    public bool IsShowing { get; private set; }

    ///true if the current thought stops the player moving (inspect thoughts do, passing story thoughts don't)
    public bool LocksPlayer { get; private set; } = true;



    void Awake()
    {   ///set this object as the ThoughtUI instance
        Instance = this;

        ///save the camera's original field of view
        originalFOV = playerCamera.fieldOfView;

        ///hide UI when scene starts
        thoughtPanel.alpha = 0f;
        thoughtCanvas.gameObject.SetActive(false);
    }

    ///display thought
    public void ShowThought(string message, float duration, bool lockPlayer = true)
    {
        LocksPlayer = lockPlayer;

        if (displayRoutine == null)
            originalFOV = playerCamera.fieldOfView;

        ///stop previous thought if one is displaying
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
        }

        ///start the coroutine that displays the new thought
        displayRoutine = StartCoroutine(DisplayThought(message, duration));
    }

    /// <summary>
    /// displays multiple dialogue lines without repeating camera zoom
    /// </summary>
    public void ShowDialogue(string[] messages, float duration, bool lockPlayer = true)
    {
        LocksPlayer = lockPlayer;

        if (displayRoutine == null)
            originalFOV = playerCamera.fieldOfView;

        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
        }

        displayRoutine = StartCoroutine(DisplayDialogue(messages, duration));
    }

    ///handles displaying, fading and hiding thoughts
    IEnumerator DisplayThought(string message, float duration)
    {
        IsShowing = true;
        CurrentDialogueLine = 0;

        thoughtText.text = message;
        thoughtCanvas.gameObject.SetActive(true);
        thoughtPanel.alpha = 0f;

        ///only zoom in when the player is locked, zooming while walking feels off
        float zoomedFOV = LocksPlayer ? originalFOV - zoomAmount : originalFOV;

        ///fade in
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / fadeDuration);

            thoughtPanel.alpha = progress;
            playerCamera.fieldOfView = Mathf.Lerp(originalFOV, zoomedFOV, progress);

            yield return null;
        }

        thoughtPanel.alpha = 1f;
        playerCamera.fieldOfView = zoomedFOV;

        ///display thought until duration or E is pressed
        timer = 0f;

        while (timer < duration)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                break;

            timer += Time.deltaTime;
            yield return null;
        }

        ///fade out and restore camera zoom
        timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / fadeDuration);

            thoughtPanel.alpha = 1f - progress;
            playerCamera.fieldOfView = Mathf.Lerp(zoomedFOV, originalFOV, progress);

            yield return null;
        }

        ///Rest UI and active state
        thoughtPanel.alpha = 0f;
        playerCamera.fieldOfView = originalFOV;
        thoughtCanvas.gameObject.SetActive(false);
        thoughtText.text = "";

        IsShowing = false;
        displayRoutine = null;
    }


    /// <summary>
    /// display dialogue sequence (one fade and zoom for multiple lines)
    /// </summary>
    IEnumerator DisplayDialogue(string[] messages, float duration)
    {
        IsShowing = true;

        //show the first line during the fade in, so the previous thought doesn't flash up
        thoughtText.text = messages != null && messages.Length > 0 ? messages[0] : "";
        thoughtCanvas.gameObject.SetActive(true);
        thoughtPanel.alpha = 0f;

        ///only zoom in when the player is locked, zooming while walking feels off
        float zoomedFOV = LocksPlayer ? originalFOV - zoomAmount : originalFOV;
        float timer = 0f;

        //fade in and zoom
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / fadeDuration);

            thoughtPanel.alpha = progress;
            playerCamera.fieldOfView = Mathf.Lerp(originalFOV, zoomedFOV, progress);

            yield return null;
        }

        thoughtPanel.alpha = 1f;
        playerCamera.fieldOfView = zoomedFOV;

        //wait for E press that opened the dialogue to be released
        while (Keyboard.current != null && Keyboard.current.eKey.isPressed)
            yield return null;

        //display each dialogue line
        foreach (string message in messages)
        {
            CurrentDialogueLine++;
            thoughtText.text = message;
            timer = 0f;

            while (timer < duration)
            {
                //pressing E skips to the next line
                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    break;
                }

                timer += Time.deltaTime;
                yield return null;
            }

            //wait for E to be released before checking the next line
            while (Keyboard.current != null && Keyboard.current.eKey.isPressed)
            {
                yield return null;
            }
        }

        //fade out and restore camera
        timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / fadeDuration);

            thoughtPanel.alpha = 1f - progress;
            playerCamera.fieldOfView = Mathf.Lerp(zoomedFOV, originalFOV, progress);

            yield return null;
        }

        thoughtPanel.alpha = 0f;
        playerCamera.fieldOfView = originalFOV;
        thoughtCanvas.gameObject.SetActive(false);
        thoughtText.text = "";

        IsShowing = false;
        displayRoutine = null;
    }

}