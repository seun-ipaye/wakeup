using UnityEngine;

/// <summary>
/// Plays audio while an interaction is in progress
/// </summary>
public class ProgressSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void StartSound()
    {
        if (audioSource != null)
            audioSource.Play();
    }

    public void StopSound()
    {
        if (audioSource != null)
            audioSource.Stop();
    }

    void OnDisable()
    {
        StopSound();
    }
}