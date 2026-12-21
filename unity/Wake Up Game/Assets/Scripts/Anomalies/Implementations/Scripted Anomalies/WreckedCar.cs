
using System.Collections;
using UnityEngine;

public class WreckedCar : ScriptedAnomaly
{
    [Header("Cars and Objects")]
    public GameObject chrisCar;
    public GameObject wreckedCar;
    public GameObject carAlarm;
    public GameObject carLockSound;
    public GameObject alannaKeys;
    public GameObject chrisKeys;

    [Header("Alarm State")]
    public GameObject alarmState;

    [Header("Headlights")]
    public Renderer carRenderer;
    public Material normalHeadlights;
    public Material flashingHeadlights;
    public GameObject Headlights;
    public float flashInterval = 0.5f;
    public float carLockDelay = 1.0f;

    // Headlights are in Element 3 of the Mesh Renderer
    private int headlightsIndex = 3;

    private Material[] originalMaterials;

    public override void Activate()
    {
        if (hasTriggered) return;
        hasTriggered = true;

        Debug.Log($"Scripted anomaly activated: {anomalyName}");

        // Change the cars and objects
        wreckedCar.SetActive(true);
        alannaKeys.SetActive(true);
        chrisCar.SetActive(false);
        chrisKeys.SetActive(false);

        // Activate alarm state
        alarmState.SetActive(true);
        carAlarm.SetActive(true);

        // Save the original materials
        originalMaterials = carRenderer.sharedMaterials;

        // Start flashing headlights
        StartCoroutine(FlashHeadlights());
    }

    private IEnumerator FlashHeadlights()
    {
        bool lightsOn = false;

        while (alarmState.activeSelf)
        {
            lightsOn = !lightsOn;

            // Toggle Headlights GameObject
            Headlights.SetActive(lightsOn);

            // Get current materials
            Material[] materials = carRenderer.sharedMaterials;

            // Switch Headlights material (Element 3)
            materials[headlightsIndex] = lightsOn
                ? flashingHeadlights
                : normalHeadlights;

            carRenderer.sharedMaterials = materials;

            yield return new WaitForSeconds(flashInterval);
        }

        // Turn off headlights
        Headlights.SetActive(false);

        // Restore normal headlights material
        Material[] finalMaterials = carRenderer.sharedMaterials;
        finalMaterials[headlightsIndex] = normalHeadlights;
        carRenderer.sharedMaterials = finalMaterials;

        // Turn off car alarm
        carAlarm.SetActive(false);

        carLockSound.SetActive(true);
    }

    public override void Deactivate()
    {
        Debug.Log($"Scripted anomaly deactivated: {anomalyName}");

        StopAllCoroutines();

        // Restore cars and objects
        chrisCar.SetActive(true);
        chrisKeys.SetActive(true);
        wreckedCar.SetActive(false);
        alannaKeys.SetActive(false);

        // Turn off alarm state and headlights
        alarmState.SetActive(false);
        Headlights.SetActive(false);
        carAlarm.SetActive(false);

        // Restore original materials
        if (originalMaterials != null)
        {
            carRenderer.sharedMaterials = originalMaterials;
        }

        // Activate car lock sound
        
    }
}
