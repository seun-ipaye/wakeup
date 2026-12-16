using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// handles pause menu, settings, and returning to main menu
/// </summary>

public class PauseMenuManager : MonoBehaviour
{
    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;

    [Header("Settings")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;

    [Header("Main Menu")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Gameplay UI")]
    public CanvasGroup[] gameplayUI;

    private Interactor interactor;

    private float[] originalAlphas;

    private PlayerController player;

    public bool IsPaused { get; private set; }


    void Start()
    {
        // track original transparency of UI elements
        originalAlphas = new float[gameplayUI.Length];

        for (int i = 0; i < gameplayUI.Length; i++)
        {
            originalAlphas[i] = gameplayUI[i].alpha;
        }

        interactor = FindFirstObjectByType<Interactor>();

        player = FindFirstObjectByType<PlayerController>();

        pauseMenuPanel.SetActive(false);

        volumeSlider.value = AudioListener.volume;  //initial slider values

        if (player != null)
            sensitivitySlider.value = player.mouseSensitivity;

        volumeSlider.onValueChanged.AddListener(SetVolume);             //add a listener to the volume slider
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);   //add a listener to the sensitivity slider
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsPaused){
                ResumeGame();
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            } else {
                PauseGame();
            }
        }
    }

    /// <summary>
    /// pause game and display pause menu
    /// </summary>
    public void PauseGame()
    {
        IsPaused = true;

        pauseMenuPanel.SetActive(true);

        //fade out UI when paused
        for (int i = 0; i < gameplayUI.Length; i++)
        {
            gameplayUI[i].alpha = 0.05f;
        }

        //fade out interaction HUD when paused
        if (interactor != null)
            interactor.SetHUDAlpha(0.05f);

        //fade out clock UI
        if (HUDManager.Instance != null) {
            HUDManager.Instance.SetPaused(true);
        }

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// close pause menu and resume game
    /// </summary>
    public void ResumeGame()
    {
        IsPaused = false;

        pauseMenuPanel.SetActive(false);

        //fade in UI back to original
        for (int i = 0; i < gameplayUI.Length; i++)
        {
            gameplayUI[i].alpha = originalAlphas[i];
        }

        //fade in interaction HUD
        if (interactor != null) {
            interactor.SetHUDAlpha(1f);
        }

        //fade in clock UI
        if (HUDManager.Instance != null) {
            HUDManager.Instance.SetPaused(false);
        }

        Time.timeScale = 1f;

        //lock/hide mouse cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// change game volume in slider
    /// </summary>
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    /// <summary>
    /// change mouse sensitivity in slider
    /// </summary>
    public void SetSensitivity(float sensitivity)
    {
        if (player != null) {
            player.mouseSensitivity = sensitivity;
        }
    }

    /// <summary>
    /// returns to main menu for button
    /// </summary>
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        IsPaused = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);  //load main menu scene
    }
}
