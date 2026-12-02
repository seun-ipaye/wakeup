using System.Collections;
using UnityEngine;

/// <summary>
/// plays a sound (voicemail, knock, car horn...)
/// </summary>
public class SoundStep : EventStep
{
    [Tooltip("The sound to play")]
    public AudioClip clip;

    [Tooltip("Optional: play through this AudioSource (e.g. on the phone so it sounds like it comes from there). Leave empty to play at Play At")]
    public AudioSource source;

    [Tooltip("Where the sound comes from when there's no AudioSource. Leave empty to play at the player")]
    public Transform playAt;

    [Range(0f, 1f)] public float volume = 1f;

    [Tooltip("Wait for the sound to finish before the next step")]
    public bool waitUntilDone = false;

    public override IEnumerator Run(StoryEvent owner)
    {
        if (clip == null) yield break;

        if (source != null)
        {
            source.PlayOneShot(clip, volume);
        }
        else
        {
            Vector3 position = playAt != null ? playAt.position
                : Camera.main != null ? Camera.main.transform.position
                : owner.transform.position;

            AudioSource.PlayClipAtPoint(clip, position, volume);
        }

        if (waitUntilDone)
            yield return new WaitForSeconds(clip.length);
    }
}
