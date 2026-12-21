
using System.Collections;
using UnityEngine;

/// <summary>
/// shows a thought or a few lines of dialogue through ThoughtUI.
/// one line = a thought, more than one = dialogue (E skips to the next line)
/// </summary>
public class ThoughtStep : EventStep
{
    [TextArea(2, 4)]
    [Tooltip("Lines to show in order. Put the speaker in the line if needed, e.g. \"Alanna: Why didn't you drive me?\"")]
    public string[] lines = { "" };

    [Tooltip("Audio clips matching each dialogue line")]
    public AudioClip[] lineAudio;

    [Tooltip("Seconds each line stays on screen")]
    [Min(0.5f)] public float secondsPerLine = 4f;

    [Tooltip("Wait for the lines to finish before the next step")]
    public bool waitUntilDone = true;

    [Tooltip("Stop the player moving and zoom the camera in while the lines show")]
    public bool lockPlayer = false;

    [Header("Replay (optional)")]
    public GameObject replayOn;

    public string replayPrompt = "Read again";

    public override IEnumerator Run(StoryEvent owner)
    {
        if (ThoughtUI.Instance == null || lines == null || lines.Length == 0)
            yield break;

        if (replayOn != null)
        {
            ReplayableDialogue replay = replayOn.GetComponent<ReplayableDialogue>();
            if (replay == null) replay = replayOn.AddComponent<ReplayableDialogue>();
            replay.Unlock(lines, secondsPerLine, lockPlayer, replayPrompt);
        }

        if (lines.Length == 1)
            ThoughtUI.Instance.ShowThought(lines[0], secondsPerLine, lockPlayer,
                lineAudio != null && lineAudio.Length > 0 ? lineAudio[0] : null);
        else
            ThoughtUI.Instance.ShowDialogue(lines, secondsPerLine, lockPlayer, lineAudio);

        if (!waitUntilDone)
            yield break;

        // Wait for the dialogue and its audio to finish
        yield return null;

        while (ThoughtUI.Instance != null && ThoughtUI.Instance.IsShowing)
            yield return null;
    }
}
