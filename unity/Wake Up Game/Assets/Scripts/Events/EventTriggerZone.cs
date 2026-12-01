using UnityEngine;

/// <summary>
/// an invisible area that triggers story events when the player walks into it.
/// put it on an object with a collider (a Box Collider works well). The collider is only used for its size.
/// </summary>
[RequireComponent(typeof(Collider))]
public class EventTriggerZone : MonoBehaviour
{
    private Collider zone;
    private Transform player;
    private bool playerInside;

    /// makes the collider a trigger automatically when the component is added, so it doesn't block the player
    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void Awake()
    {
        zone = GetComponent<Collider>();
        zone.isTrigger = true;
    }

    void Start()
    {
        PlayerController controller = FindFirstObjectByType<PlayerController>();
        if (controller != null)
            player = controller.transform;
        else
            Debug.LogWarning("EventTriggerZone couldn't find the player", this);
    }

    /// checks the player's position every frame instead of relying on physics trigger messages
    void Update()
    {
        if (player == null) return;

        //check around chest height so a zone sitting on the floor still works
        Vector3 point = player.position + Vector3.up * 0.9f;
        bool inside = zone.bounds.Contains(point) || zone.bounds.Contains(player.position);

        if (inside && !playerInside && EventManager.Instance != null)
            EventManager.Instance.NotifyEnteredArea(this);

        playerInside = inside;
    }

    /// shows the zone in the Scene view so it's easy to place
    void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Gizmos.color = new Color(1f, 0.5f, 0f, 0.25f);
        Gizmos.DrawCube(col.bounds.center, col.bounds.size);
    }
}
