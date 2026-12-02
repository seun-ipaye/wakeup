using System.Collections;
using UnityEngine;

/// <summary>
/// one thing a story event does (show a thought, play a sound, wait...).
/// add steps as components on the same object as the StoryEvent.
/// they run top to bottom, in the order they appear in the Inspector.
/// untick a step to skip it.
/// </summary>
public abstract class EventStep : MonoBehaviour
{
    /// runs the step. The event waits until this finishes before starting the next step
    public abstract IEnumerator Run(StoryEvent owner);

    /// having Start lets Unity show the enable tick box, so steps can be switched off
    protected virtual void Start() { }
}
