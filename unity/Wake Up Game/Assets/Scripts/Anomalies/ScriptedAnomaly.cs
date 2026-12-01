using System;
using UnityEngine;

public abstract class ScriptedAnomaly : Anomaly
{
    [Header("Scripted Anomaly State")]
    [SerializeField] protected Boolean hasTriggered = false;    //player has already triggered this anomaly

    public override void Activate()
    {
        if (hasTriggered) { return; }   //if already happened

    }
    public override void Deactivate()
    {
        

    }

}
