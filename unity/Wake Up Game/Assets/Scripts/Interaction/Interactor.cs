using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


/// <summary>
/// Detects interactable objects in front of the player using raycasting
/// Requires colliders on objects and InteractableInterface for interactions
/// </summary>

public class Interactor : MonoBehaviour
{   
    /// <summary>
    /// Max distance in Unity units the player can interact with objects
    /// </summary>
    public float interactDistance = 2f;

    /// <summary>
    /// References the currently detected interactable object and clock
    /// </summary>
    private InteractableInterface current;
    private ClockInteractable currentClock;
    private float hover;

    /// <summary>
    /// Tracks the interactable currently being completed
    /// </summary>
    private ProgressInteractable progressTarget;
    private float progressTimer;
    private ProgressSound progressSound;

    private Image ring;
    private Image progressImage;
    private CanvasGroup prompt;
    private Text label;
    private RectTransform key;

    private CanvasGroup hudGroup;

    ///Creates the interaction prompt and crosshair UI when the game starts
    void Start()
    {
        BuildHud();
    }

    
    void Update()
    {
        current = null;
        currentClock = null;

        ///prevents interactions while reading a letter
        if (LetterInteract.IsReading || LetterInteract.LastClosedFrame == Time.frameCount)
            return;

        //if time is paused, don't allow interactions
        if (Time.timeScale == 0f) {
            return;
        }

        ///Casts a ray forward to find an object within interaction distance
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            current = FirstUsable(hit.collider); //Selects the object's InteractableInterface if interaction is allowed
            currentClock = hit.collider.GetComponentInParent<ClockInteractable>();
        }

        ///show/hide the clock UI
        if (HUDManager.Instance != null)
        {
            if (currentClock != null && !SleepFader.Busy)

            {
                HUDManager.Instance.ShowClock();

                ///Completes the clock task during the Sunday Prologue
                if (DayManager.IsPrologue && TaskManager.Instance != null && TaskManager.Instance.IsActive("Check the time"))
                {
                    TaskManager.Instance.CompleteStep("Check the time");
                }
            }
            else
            {
                HUDManager.Instance.HideClock();
            }
        }

        ///Disables interactions during sleep transitions or active thoughts
        bool interactionBlocked = SleepFader.Busy;

        if (ThoughtUI.Instance != null && ThoughtUI.Instance.IsShowing)
            interactionBlocked = true;


        ///Cancel progress if the player looks away or interaction is blocked
        if (progressTarget != null)
        {
            if (current != progressTarget || interactionBlocked)
            {
                CancelProgress();
            }
            else
            {
                ///Continue filling the progress circle
                progressTimer += Time.deltaTime;

                progressImage.fillAmount = Mathf.Clamp01(
                    progressTimer / progressTarget.InteractionDuration
                );

                ///Complete the interaction when the timer finishes
                if (progressTimer >= progressTarget.InteractionDuration)
                {
                    InteractableInterface completed = progressTarget;

                    CancelProgress();
                    CompleteInteraction(completed);
                }
            }
        }

        ///Pressing E interacts with the selected object
        if (current != null && !interactionBlocked && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ///Do not start another interaction while progress is active
            if (progressTarget != null)
                return;

            ///Start a timed interaction if the object requires progress
            if (current is ProgressInteractable timed && timed.ShowProgress && timed.InteractionDuration > 0f)
            {
                progressTarget = timed;
                progressTimer = 0f;

                progressImage.fillAmount = 0f;
                progressImage.enabled = true;

                // Starts the interaction sound
                if (timed is Component component)
                {
                    progressSound = component.GetComponent<ProgressSound>();

                    if (progressSound != null)
                        progressSound.StartSound();
                }
            }
            else
            {
                ///Complete quick interactions immediately
                CompleteInteraction(current);
            }
        }

        ///update the interaction prompt
        if (current != null)
        {
            label.text = current.Prompt;
            key.anchoredPosition = new Vector2(-label.preferredWidth / 2f - 6f, 0f);
        }

        ///Disables interactions during sleep transitions of active thoughts
        bool show = current != null && !SleepFader.Busy;
        hover = Mathf.MoveTowards(hover, show ? 1f : 0f, 8f * Time.deltaTime);
        ring.color = new Color(1f, 1f, 1f, hover);
        prompt.alpha = hover;
    }

    /// <summary>
    /// the first interactable on the hit object (or its parents) that can be used right now.
    /// lets one object do different things on different days, e.g. the fridge (drink on Sunday, lunch on Tuesday)
    /// </summary>
    static InteractableInterface FirstUsable(Collider collider)
    {
        foreach (InteractableInterface interactable in collider.GetComponentsInParent<InteractableInterface>())
        {
            if (interactable.CanInteract)
                return interactable;
        }
        return null;
    }

    /// <summary>
    /// completes an interaction and notifies story events
    /// </summary>
    void CompleteInteraction(InteractableInterface interactable)
    {
        interactable.Interact();

        //Letters notify the event manager when closed
        if (interactable is LetterInteract)
            return;

        ///let story events know what the player interacted with
        if (EventManager.Instance != null && interactable is Component interacted)
            EventManager.Instance.NotifyInteracted(interacted.gameObject);
    }

    /// <summary>
    /// resets progress circle and timed interaction
    /// </summary>
    void CancelProgress()
    {
        // Stops the interaction sound
        if (progressSound != null)
        {
            progressSound.StopSound();
            progressSound = null;
        }

        progressTarget = null;
        progressTimer = 0f;

        if (progressImage != null)
        {
            progressImage.fillAmount = 0f;
            progressImage.enabled = false;
        }
    }

    /// <summary>
    /// Creates the interaction HUD, including the crosshair and E-key prompt
    /// </summary>
    void BuildHud()
    {
        var canvas = new GameObject("InteractionHUD").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        //add CanvasGroup component to control HUD visibility when game is paused
        hudGroup = canvas.gameObject.AddComponent<CanvasGroup>();

        var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        CreateImage("Dot", canvas.transform, 6f).sprite = CircleSprite(0f);
        ring = CreateImage("Ring", canvas.transform, 26f);
        ring.sprite = CircleSprite(5f);

        ///creates progress circle
        progressImage = CreateImage("Progress", canvas.transform, 42f);
        progressImage.sprite = CircleSprite(5f);
        progressImage.type = Image.Type.Filled;
        progressImage.fillMethod = Image.FillMethod.Radial360;
        progressImage.fillOrigin = (int)Image.Origin360.Top;
        progressImage.fillClockwise = true;
        progressImage.fillAmount = 0f;
        progressImage.enabled = false;

        prompt = new GameObject("Prompt", typeof(RectTransform)).AddComponent<CanvasGroup>();
        prompt.transform.SetParent(canvas.transform, false);
        ((RectTransform)prompt.transform).anchoredPosition = new Vector2(0f, -60f);

        label = CreateText("Label", prompt.transform, 24);
        label.rectTransform.anchoredPosition = new Vector2(24f, 0f);

        var keyBox = CreateImage("Key", prompt.transform, 36f);
        keyBox.color = new Color(0f, 0f, 0f, 0.55f);
        keyBox.gameObject.AddComponent<Outline>().effectColor = Color.white;
        key = keyBox.rectTransform;
        CreateText("E", key, 20).text = "E";
    }

    Image CreateImage(string name, Transform parent, float size)
    {
        var image = new GameObject(name).AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.rectTransform.sizeDelta = new Vector2(size, size);
        return image;
    }

    Text CreateText(string name, Transform parent, int fontSize)
    {
        var text = new GameObject(name).AddComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.gameObject.AddComponent<Shadow>();
        return text;
    }

    static Sprite CircleSprite(float ringWidth)
    {
        const int size = 64;
        var texture = new Texture2D(size, size);
        float c = (size - 1) / 2f;
        float r = size / 2f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                float a = Mathf.Clamp01(r - d + 0.5f);
                if (ringWidth > 0f)
                    a *= Mathf.Clamp01(d - (r - ringWidth) + 0.5f);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    /// <summary>
    /// changes visibility of interaction HUD
    /// </summary>
    public void SetHUDAlpha(float alpha)
    {
        if (hudGroup != null){
            hudGroup.alpha = alpha;
        }
    }
}