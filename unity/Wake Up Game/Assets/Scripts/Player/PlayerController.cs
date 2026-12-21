using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First person player controller. (W/A/S/D walk, no sprint or jump)
/// Requires a CharacterController for player movement and collision
///Uses Unity's Input System for keyboard and mouse controls
/// </summary>

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Walking speed in mps (target: 2.5 m/s)")]
    ///walking speed in meters per second
    public float walkSpeed = 2.5f;
    /// <summary>
    /// downward acceleration applied to the player
    /// </summary>
    public float gravity = -9.81f; 
 
    [Header("Look")]
    [Tooltip("The first-person camera")]
    ///Reference to the first-person camera
    public Camera playerCamera;
    ///controls how quickly the camera rotates with mouse movement
    public float mouseSensitivity = 0.1f; 
    [Tooltip("How far up/down the player can look")]
    ///maximum vertical camera angle to prevent looking too far up or down
    public float maxPitch = 80f; 
    [Tooltip("Camera field of view, set when the game starts")]
    ///camera field of view applied when the game starts
    public float fieldOfView = 60f; 
 
    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;

    private PauseMenuManager pauseMenu;

    /// <summary>
    /// References the CharacterController and finds the player camera if unassigned
    /// </summary>
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
    }
    
    ///Sets the camera FOV and locks the mouse cursor
    void Start()
    {
        pauseMenu = FindFirstObjectByType<PauseMenuManager>();

        playerCamera.fieldOfView = fieldOfView;
        LockCursor(true);
    }

    /// <summary>
    /// Handles player input, camera movement, and walking 
    /// pauses controls while ThoughtUI is displaying
    /// </summary>

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;
 
        if (pauseMenu != null && pauseMenu.IsPaused) {
            return;
        }

        // lock cursor after clicking
        if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor(true);
        }

        if (ThoughtUI.Instance != null && ThoughtUI.Instance.IsShowing && ThoughtUI.Instance.LocksPlayer) {
            return;
        }

        ///story events can freeze the player during a scripted sequence
        if (EventManager.Instance != null && EventManager.Instance.PlayerFrozen) {
            return;
        }

        ///don't fight LookAt with the mouse
        if (IsTurning) return;

        if (Cursor.lockState == CursorLockMode.Locked && !SleepFader.Busy)
            Look(mouse.delta.ReadValue());
 
        Move(keyboard, !SleepFader.Busy);
    }
    
    /// smoothly turns the player and camera to face a point, e.g. an anomaly appearing behind him
    public void LookAt(Vector3 point, float duration = 0.6f)
    {
        if (turning != null) StopCoroutine(turning);
        turning = null;

        ///already standing on the point, so there's no direction to turn
        Vector3 flat = point - transform.position;
        flat.y = 0f;
        if (flat.sqrMagnitude < 0.001f) return;

        turning = StartCoroutine(TurnTowards(point, duration));
    }

    private Coroutine turning;

    /// true while LookAt is turning the player
    public bool IsTurning => turning != null;

    System.Collections.IEnumerator TurnTowards(Vector3 point, float duration)
    {
        Vector3 flat = point - transform.position;
        flat.y = 0f;

        Quaternion startYaw = transform.rotation;
        Quaternion endYaw = Quaternion.LookRotation(flat);

        Vector3 fromCamera = point - playerCamera.transform.position;
        float startPitch = pitch;
        float endPitch = Mathf.Clamp(-Mathf.Atan2(fromCamera.y, flat.magnitude) * Mathf.Rad2Deg, -maxPitch, maxPitch);

        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(duration, 0.01f))
        {
            float s = Mathf.SmoothStep(0f, 1f, t);
            transform.rotation = Quaternion.Slerp(startYaw, endYaw, s);
            pitch = Mathf.Lerp(startPitch, endPitch, s);
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            yield return null;
        }

        transform.rotation = endYaw;
        pitch = endPitch;
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        turning = null;
    }

    ///Rotates the player horizontally and camera vertically based on mouse movement
    void Look(Vector2 delta)
    {
        transform.Rotate(Vector3.up, delta.x * mouseSensitivity);
        pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, -maxPitch, maxPitch);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
    
    ///Moves the player using WASD and applies gravity through CharacterController
    void Move(Keyboard keyboard, bool canWalk)
    {
        Vector2 input = Vector2.zero;
        if (canWalk)
        {
            if (keyboard.wKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed) input.x -= 1f;
            input = Vector2.ClampMagnitude(input, 1f);
        }
 
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * walkSpeed;
 
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
 
        controller.Move(move * Time.deltaTime);
    }
    
    ///Locks or unlocks the mouse cursor and controls its visibility
    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}