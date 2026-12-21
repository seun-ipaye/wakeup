using UnityEngine;

/// <summary>
/// the Fast Fan anomaly, makes the ceiling fan(s) spin much faster than normal
/// and shakes the rod so it looks like it's struggling
/// </summary>
public class FastFan : Anomaly
{
    ///the fans this anomaly speeds up (drag them in from the scene)
    public CeilingFan[] fans;

    ///how many times faster the fans spin while the anomaly is active
    public float speedMultiplier = 9f;

    [Header("Fan Audio")]

    [Tooltip("Audio scources belonging to the ceiling fans")]
    public AudioSource[] fanSounds;

    [Tooltip("Sound played when the fast fan anomaly is active")]
    public AudioClip anomalySound;

    private AudioClip[] normalSounds;
    

    [Header("Shake")]
    ///parts that wobble while the fan spins fast (e.g. the rod). Leave empty for no shake
    public Transform[] shakeParts;

    ///how far the parts tilt, in degrees
    public float shakeAngle = 5f;

    ///how fast the wobble is
    public float shakeSpeed = 30f;

    private float[] normalSpeeds;
    private Quaternion[] normalRotations;
    private bool active;

    ///remember each fan's normal speed and each part's rotation so they can be restored
    void Awake()
    {   
        normalSpeeds = new float[fans.Length];
        for (int i = 0; i < fans.Length; i++)
        {
            if (fans[i] != null)
                normalSpeeds[i] = fans[i].rotationspeed;
        }

        normalRotations = new Quaternion[shakeParts.Length];
        for (int i = 0; i < shakeParts.Length; i++)
        {
            if (shakeParts[i] != null)
                normalRotations[i] = shakeParts[i].localRotation;
        }

        normalSounds = new AudioClip[fanSounds.Length];

        for (int i=0; i < fanSounds.Length; i++)
        {
            if (fanSounds[i] != null)
                normalSounds[i] = fanSounds[i].clip;
        }
    }

    ///if selected, spin the fans faster and start shaking
    public override void Activate()
    {
        active = true;
        for (int i = 0; i < fans.Length; i++)
        {
            if (fans[i] != null)
                fans[i].rotationspeed = normalSpeeds[i] * speedMultiplier;
        }

        //changes the fan sounds to anomaly sound
        for (int i =0; i < fanSounds.Length; i++)
        {
            if (fanSounds[i] != null && anomalySound != null)
            {
                fanSounds[i].Stop();
                fanSounds[i].clip = anomalySound;
                fanSounds[i].Play();
            }
        }
    }

    ///if not selected, return the fans to normal and stop shaking
    public override void Deactivate()
    {
        active = false;
        for (int i = 0; i < fans.Length; i++)
        {
            if (fans[i] != null)
                fans[i].rotationspeed = normalSpeeds[i];
        }
        for (int i = 0; i < shakeParts.Length; i++)
        {
            if (shakeParts[i] != null)
                shakeParts[i].localRotation = normalRotations[i];
        }

        for (int i = 0; i < fanSounds.Length; i++)
        {
            if (fanSounds[i] != null)
            {
                fanSounds[i].Stop();
                fanSounds[i].clip = normalSounds[i];

                if (normalSounds[i] != null)
                    fanSounds[i].Play();
            }
        }
    }

    ///wobble each part with a little noise so it looks uneven, not like a perfect swing
    void Update()
    {
        if (!active) return;

        //apply the speed every frame so changing Speed Multiplier in Play mode shows right away
        for (int i = 0; i < fans.Length; i++)
        {
            if (fans[i] != null)
                fans[i].rotationspeed = normalSpeeds[i] * speedMultiplier;
        }

        for (int i = 0; i < shakeParts.Length; i++)
        {
            if (shakeParts[i] == null) continue;

            float t = Time.time * shakeSpeed + i * 10f;
            float x = (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f * shakeAngle;
            float z = (Mathf.PerlinNoise(0f, t) - 0.5f) * 2f * shakeAngle;

            shakeParts[i].localRotation = normalRotations[i] * Quaternion.Euler(x, 0f, z);
        }
    }
}
