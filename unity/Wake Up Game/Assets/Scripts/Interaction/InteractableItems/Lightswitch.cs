using UnityEngine;

/// <summary>
/// A light switch the player can toggle with E
/// </summary>

public class LightSwitch : MonoBehaviour, InteractableInterface
{
    [Header("Lights")]
    [Tooltip("The lights this switch controls")]

    ///An array of what lights are controlled by this light switch
    public Light[] lights;
    
    /// Gives option to start with light on or off
    public bool startOn = false;
   

    public string Prompt => isOn() ? "Turn off light" : "Turn on light";

    void Start()
    {
        SetLights(startOn);
    }

    public void Interact()
    {
        SetLights(!isOn());
    }

    /// <summary>
    /// checks the actual on state of the lights helps with hallway switches
    /// </summary>
    /// 
    bool isOn()
    {
        foreach (var light in lights)
        {
            if (light != null)
            {
                return light.enabled;
            }
        }
        return false;
    } 
    void SetLights(bool on)
    { 
        foreach (var light in lights)
        {
            if (light != null) light.enabled = on;
        }
    }
}

