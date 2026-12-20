using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Friday's required anomaly. Alanna appears and follows the exact path Chris walked,
/// a little behind him, so she gets up the stairs and through doors without a NavMesh.
/// Reach the bed to escape. If she catches him, the same morning restarts.
/// Started by a StoryEvent with this as its Story Anomaly (or a Show Anomaly step).
/// </summary>
public class AlannaChase : ScriptedAnomaly
{
    [Header("Alanna")]
    [Tooltip("Her model in the scene, e.g. a ShadowFigure. Starts hidden")]
    public GameObject alanna;

    [Tooltip("Where she appears. Leave empty to use where the model already is")]
    public Transform startPoint;

    [Header("Reveal")]
    [Tooltip("Turn Chris to look at her when she appears")]
    public bool turnPlayer = true;

    [Tooltip("Seconds the turn takes")]
    public float turnTime = 0.6f;

    [Tooltip("Height on her to look at (about her face)")]
    public float lookHeight = 1.5f;

    [Header("Chase")]
    [Tooltip("Her normal speed. Chris walks at 2.5")]
    public float speed = 2.2f;

    [Tooltip("Her speed when Chris gets too far ahead")]
    public float catchUpSpeed = 3.2f;

    [Tooltip("How far ahead Chris can get before she speeds up")]
    public float maxGap = 6f;

    [Tooltip("She catches him at this distance")]
    public float catchDistance = 1f;

    [Tooltip("Seconds after Chris can move again before she starts moving")]
    public float headStart = 1f;

    [Header("Caught")]
    [TextArea(2, 4)]
    public string caughtMessage = "Why didn't you drive me?";

    [Tooltip("Optional: loops while she chases (footsteps, breathing)")]
    public AudioSource chaseSound;

    ///points Chris walked through, oldest first. She walks them in order
    readonly Queue<Vector3> trail = new Queue<Vector3>();

    const float PointSpacing = 0.3f;

    Transform player;
    CharacterController playerBody;
    bool shown;
    bool caught;
    float waitTimer;
    Vector3 lastRecorded;

    public override void Activate()
    {
        hasTriggered = false;
        shown = false;
        caught = false;
        trail.Clear();

        if (alanna != null) alanna.SetActive(false);
        if (chaseSound != null) chaseSound.Stop();
    }

    /// called by the StoryEvent when it starts: she appears, and chases once Chris can move
    public override void TriggerSequence()
    {
        if (hasTriggered || alanna == null) return;
        hasTriggered = true;

        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc == null)
        {
            Debug.LogWarning("AlannaChase: no PlayerController in the scene");
            return;
        }

        player = pc.transform;
        playerBody = pc.GetComponent<CharacterController>();

        if (startPoint != null)
            alanna.transform.SetPositionAndRotation(startPoint.position, startPoint.rotation);

        alanna.SetActive(true);
        FacePlayer();

        ///turn Chris to see her, so the reveal lines make sense
        if (turnPlayer)
            pc.LookAt(alanna.transform.position + Vector3.up * lookHeight, turnTime);

        trail.Clear();
        waitTimer = headStart;
        shown = true;

        Debug.Log($"Scripted anomaly activated: {anomalyName}");
    }

    void Update()
    {
        if (!shown || caught || player == null) return;

        ///stop once Chris is in bed (or any fade starts)
        if (SleepFader.Busy)
        {
            if (chaseSound != null) chaseSound.Stop();
            return;
        }

        RecordTrail();

        ///wait while the reveal thought plays and the player is frozen
        if (EventManager.Instance != null && EventManager.Instance.PlayerFrozen) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        if (chaseSound != null && !chaseSound.isPlaying) chaseSound.Play();

        Chase();

        if (FlatDistance(alanna.transform.position, Feet()) <= catchDistance)
            Catch();
    }

    /// saves Chris's feet position every PointSpacing meters
    void RecordTrail()
    {
        Vector3 feet = Feet();
        Vector3 last = trail.Count > 0 ? lastRecorded : alanna.transform.position;

        if (Vector3.Distance(last, feet) >= PointSpacing)
        {
            trail.Enqueue(feet);
            lastRecorded = feet;
        }
    }

    void Chase()
    {
        Transform t = alanna.transform;
        float gap = FlatDistance(t.position, Feet());
        float step = (gap > maxGap ? catchUpSpeed : speed) * Time.deltaTime;

        ///walk the trail; when it runs out, go straight for him
        while (step > 0f)
        {
            Vector3 target = trail.Count > 0 ? trail.Peek() : Feet();
            float dist = Vector3.Distance(t.position, target);

            if (dist > step)
            {
                t.position = Vector3.MoveTowards(t.position, target, step);
                break;
            }

            t.position = target;
            step -= dist;

            if (trail.Count == 0) break;
            trail.Dequeue();
        }

        FacePlayer();
    }

    void Catch()
    {
        caught = true;
        if (chaseSound != null) chaseSound.Stop();
        Debug.Log("Alanna caught Chris");

        if (DayManager.Instance != null)
            DayManager.Instance.RestartMorning(caughtMessage);
    }

    void FacePlayer()
    {
        Vector3 look = Feet() - alanna.transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.001f)
            alanna.transform.rotation = Quaternion.LookRotation(look);
    }

    /// bottom of the player's capsule, so she walks on the floor
    Vector3 Feet()
    {
        if (playerBody == null) return player.position;
        return player.TransformPoint(playerBody.center) - Vector3.up * (playerBody.height * 0.5f);
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        ///different floors don't count as close
        if (Mathf.Abs(a.y - b.y) > 1.5f) return float.MaxValue;

        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    public override void Deactivate()
    {
        shown = false;
        if (alanna != null) alanna.SetActive(false);
        if (chaseSound != null) chaseSound.Stop();
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");
    }
}
