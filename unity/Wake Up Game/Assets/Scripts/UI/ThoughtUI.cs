
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// controls display of inner thought dialogue
/// </summary>
public class ThoughtUI : MonoBehaviour
{
    public static ThoughtUI Instance { get; private set; }

    public int CurrentDialogueLine { get; private set; }

    [Header("UI References")]
    public Canvas thoughtCanvas;
    public CanvasGroup thoughtPanel;
    public Text thoughtText;
    public Camera playerCamera;

    [Header("Audio")]
    public AudioSource dialogueAudioSource;

    [Header("Timing")]
    public float fadeDuration = 0.3f;
    public float displayDuration = 4f;

    [Header("Camera Zoom")]
    public float zoomAmount = 5f;

    private Coroutine displayRoutine;
    private float originalFOV;

    public bool IsShowing { get; private set; }
    public bool LocksPlayer { get; private set; } = true;

    void Awake()
    {
        Instance = this;

        originalFOV = playerCamera.fieldOfView;

        thoughtPanel.alpha = 0f;
        thoughtCanvas.gameObject.SetActive(false);
    }

    /// <summary>
    /// Display a single thought
    /// </summary>
    public void ShowThought(string message, float duration, bool lockPlayer = true, AudioClip audioClip = null)
    {
        LocksPlayer = lockPlayer;

        if (displayRoutine == null)
            originalFOV = playerCamera.fieldOfView;

        ///stop previous thought if one is displaying
        if (displayRoutine != null)
            StopCoroutine(displayRoutine);

        if (dialogueAudioSource != null)
            dialogueAudioSource.Stop();

        displayRoutine = StartCoroutine(DisplayThought(message, duration, audioClip));
    }

    /// <summary>
    /// Displays multiple dialogue lines without repeating camera zoom
    /// </summary>
    public void ShowDialogue(string[] messages, float duration, bool lockPlayer = true, AudioClip[] audioClips = null)
    {
        LocksPlayer = lockPlayer;

        if (displayRoutine == null)
            originalFOV = playerCamera.fieldOfView;

        if (displayRoutine != null)
            StopCoroutine(displayRoutine);

        if (dialogueAudioSource != null)
            dialogueAudioSource.Stop();

        displayRoutine = StartCoroutine(DisplayDialogue(messages, duration, audioClips));
    }

    /// <summary>
    /// Handles displaying, fading and hiding thoughts
    /// </summary>
    IEnumerator DisplayThought(string message, float duration, AudioClip audioClip)
    {
        IsShowing = true;
        CurrentDialogueLine = 0;

        thoughtText.text = message;
        thoughtCanvas.gameObject.SetActive(true);
        thoughtPanel.alpha = 0f;

        float zoomedFOV = LocksPlayer ? originalFOV - zoomAmount : originalFOV;
        float timer = 0f;

        // Fade in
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

        // Play audio
        if (audioClip != null && dialogueAudioSource != null)
            dialogueAudioSource.PlayOneShot(audioClip, 2f);

        // Display thought until duration or audio finishes, unless E is pressed
        timer = 0f;

        while (timer < duration || (dialogueAudioSource != null && dialogueAudioSource.isPlaying))
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                break;

            timer += Time.deltaTime;
            yield return null;
        }

        if (dialogueAudioSource != null)
            dialogueAudioSource.Stop();

        // Fade out and restore camera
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

    /// <summary>
    /// Displays dialogue sequence with matching audio for each line
    /// </summary>
    IEnumerator DisplayDialogue(string[] messages, float duration, AudioClip[] audioClips)
    {
        IsShowing = true;

        thoughtText.text = messages != null && messages.Length > 0 ? messages[0] : "";
        thoughtCanvas.gameObject.SetActive(true);
        thoughtPanel.alpha = 0f;

        float zoomedFOV = LocksPlayer ? originalFOV - zoomAmount : originalFOV;
        float timer = 0f;

        // Fade in and zoom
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

        // Wait for E to be released
        while (Keyboard.current != null && Keyboard.current.eKey.isPressed)
            yield return null;

        // Display each dialogue line
        for (int i = 0; i < messages.Length; i++)
        {
            CurrentDialogueLine++;
            thoughtText.text = messages[i];

            // Play the matching audio clip
            if (dialogueAudioSource != null && audioClips != null &&
                i < audioClips.Length && audioClips[i] != null)
            {
                dialogueAudioSource.Stop();
                dialogueAudioSource.PlayOneShot(audioClips[i]);
            }

            timer = 0f;

            // Wait for both the text duration and audio to finish
            while (timer < duration ||
                   (dialogueAudioSource != null && dialogueAudioSource.isPlaying))
            {
                // E skips the current line and its audio
                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                    break;

                timer += Time.deltaTime;
                yield return null;
            }

            // Stop audio before moving to the next line
            if (dialogueAudioSource != null)
                dialogueAudioSource.Stop();

            // Wait for E to be released before checking the next line
            while (Keyboard.current != null && Keyboard.current.eKey.isPressed)
                yield return null;
        }

        // Fade out and restore camera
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
