using UnityEngine;

/// <summary>
/// control the Tub Monster anomaly
/// Adds a tubmonster behind the showcurtain in the bathroom when activated
/// </summary>

public class AlannaInShower : Anomaly
{
    public GameObject Alanna;

    /// <summary>
    /// hide when the game starts
    /// </summary>
    void Awake()
    {
        if (Alanna != null)
        {
            Alanna.SetActive(false);
        }
    }

    /// <summary>
    /// when selected, show Tub Monster
    /// </summary>
    public override void Activate()
    {
        if (Alanna != null)
        {
            Alanna.SetActive(true);
        }
    }

    ///when not selected, hide Tub Monster
    public override void Deactivate()
    {
        if (Alanna != null)
        {
            Alanna.SetActive(false);
        }
    }
}
