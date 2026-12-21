using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

/// <summary>
/// allows the player to read a regualr or anomaly letter
/// </summary>

public class LetterInteract : MonoBehaviour, InteractableInterface
{
    [Header("Letter Interface")]

    [SerializeField] private GameObject letterPanel;
    [SerializeField] private Image letterImage;

    [Header("Letter Images")]

    [SerializeField] private Sprite normalLetter;
    [SerializeField] private Sprite anomalyLetter;

    [Header("Anomaly Settings")]

    [SerializeField] private bool isAnomaly;

    [SerializeField] private MonoBehaviour playerController;
    [SerializeField] private MonoBehaviour cameraController;
    private Interactor interactor;

    [Header("Letter Sounds")]

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;

    private bool isReading;
    private float previousTimeScale;
    private bool playerWasEnabled;
    private bool cameraWasEnabled;

    public static bool IsReading { get; private set; }

    public string Prompt => "Read Letter";
    public bool CanInteract => !isReading;

    ///Hides the letter when the game starts
    void Awake()
    {
        interactor = FindFirstObjectByType<Interactor>();
        if (letterPanel != null)
            letterPanel.SetActive(false);
    }

    
    public void Interact()
    {
        if (IsReading)
            return;

        OpenLetter();
    }
    
    void OpenLetter()
    {
        if (letterPanel == null || letterImage == null)
            return;

        isReading = true;
        IsReading = true;

        //Selects the regualr of anomaly letter
        letterImage.sprite = isAnomaly ? anomalyLetter : normalLetter;

        letterPanel.SetActive(true);

        //Hides the interaction HUD
        if (interactor != null)
            interactor.SetHUDAlpha(0f);

        //Disables player movement
        if (playerController != null)
        {
            playerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        //Disables camera movement
        if (cameraController != null && cameraController != playerController)
        {
            cameraWasEnabled = cameraController.enabled;
            cameraController.enabled = false;

        }

        //Pauses the game
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        //Plays paper opening sound
        if (audioSource != null && openSound != null)
            audioSource.PlayOneShot(openSound);

        openedFrame = Time.frameCount; //prevents from pressing E immediately closing the letter
    }

    private int openedFrame; 

    ///Checks whether the play wants to close the ltter
    
    void Update()
    {
        if (!isReading)
            return;

        if (Time.frameCount == openedFrame)
            return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            CloseLetter();
        }
    }

    ///Closes the letter and restores the player control
    void CloseLetter(bool notifyEvent = true)
    {
        isReading = false;
        IsReading = false;

        letterPanel.SetActive(false);

        //Restores game speed
        Time.timeScale = previousTimeScale;

        //restores player movement
        if (playerController != null)
            playerController.enabled = playerWasEnabled;

        //restores camera movement
        if (cameraController != null && cameraController != playerController)
        {
            cameraController.enabled = cameraWasEnabled;
        }

        //Restores interaction HUD
        if (interactor != null)
            interactor.SetHUDAlpha(1f);

        //Plays paper closing Sound
        if (audioSource != null && closeSound != null)
            audioSource.PlayOneShot(closeSound);

        LastClosedFrame = Time.frameCount;

        if (notifyEvent && EventManager.Instance != null)
        {
            EventManager.Instance.NotifyInteracted(gameObject);
        }
    }

    public static int LastClosedFrame { get; private set; } = -1;
    
    ///changes which letter will be displayed
    public void setAnomaly(bool active)
    {
        isAnomaly = active;
    }

    void OnDisable()
    {
        if (isReading)
            CloseLetter(false);
    }
}

