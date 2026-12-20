using UnityEngine;

/// <summary>
/// while this object is showing, the HUD's objectives change. On the "GO TO BED!" text it's left
/// blank, which hides the objectives so they don't sit under the red text.
/// Goes back to normal when the object is hidden
/// </summary>
public class FinalObjectiveWhileActive : MonoBehaviour
{
    [Tooltip("What the objective says while this object is showing. Leave blank to hide the objectives")]
    public string objective = "";

    void OnEnable()
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.SetFinalObjective(objective ?? "");
    }

    void OnDisable()
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.SetFinalObjective(null);
    }
}
