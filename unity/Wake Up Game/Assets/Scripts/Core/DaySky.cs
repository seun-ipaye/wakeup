using UnityEngine;
using UnityEngine.Rendering;

public class DaySky : MonoBehaviour
{
    public Material nightSky;
    public Light sun;
    public Color nightLightColor = new Color(0.5f, 0.6f, 1f);
    public float nightLightIntensity = 0.3f;
    [Range(0f, 2f)] public float roomBrightness = 0.7f;

    void Start()
    {
        if (!DayManager.IsPrologue) return;

        RenderSettings.skybox = nightSky;
        sun.color = nightLightColor;
        sun.intensity = nightLightIntensity;
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.9f, 0.93f, 1f) * roomBrightness;
        DynamicGI.UpdateEnvironment();
    }
}