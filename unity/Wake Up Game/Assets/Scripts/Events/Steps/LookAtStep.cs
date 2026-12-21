using System.Collections;
using UnityEngine;

/// <summary>
/// smoothly turns the player to face an object, e.g. Alanna standing by the front door.
/// the player can't move or look around until the turn finishes
/// </summary>
public class LookAtStep : EventStep
{
    [Tooltip("What the player turns to look at")]
    public Transform target;

    [Tooltip("Height above the target's position to look at. About 1.5 for a person's face")]
    public float lookHeight = 1.5f;

    [Tooltip("Seconds the turn takes")]
    [Min(0.05f)] public float turnTime = 0.8f;

    public override IEnumerator Run(StoryEvent owner)
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (target == null || player == null) yield break;

        player.LookAt(target.position + Vector3.up * lookHeight, turnTime);

        while (player != null && player.IsTurning)
            yield return null;
    }
}
