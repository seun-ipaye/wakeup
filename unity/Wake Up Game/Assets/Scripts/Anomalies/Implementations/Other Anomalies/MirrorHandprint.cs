using UnityEngine;

public class MirrorHandprint : Anomaly
{
    public GameObject mirrorHandprint;
  
    /// <summary>
    /// hide when the game starts
    /// </summary>
    void Awake()
    {
        if (mirrorHandprint != null)
        {
            mirrorHandprint.SetActive(false);
        }
    }

    /// <summary>
    /// when selected, show handprints
    /// </summary>
    public override void Activate()
    {
        if (mirrorHandprint != null)
        {
            mirrorHandprint.SetActive(true);
        }
    }

    ///when not selected, hide handprints
    public override void Deactivate()
    {
        if (mirrorHandprint != null)
        {
            mirrorHandprint.SetActive(false);
        }
    }




}
