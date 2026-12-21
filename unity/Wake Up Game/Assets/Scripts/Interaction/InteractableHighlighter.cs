using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;


/// <summary>
/// Script that highlights interactable objects for the player
/// </summary>

public class InteractableHighlighter : MonoBehaviour
{
    [Header("Highlight Settings")]

    [SerializeField]
    private float highlightDistance = 3f;

    [SerializeField]
    private Transform player;
    private uint outlineLayer;

    [SerializeField]
    private float refreshInterval = 0.5f;

    ///Stores original material properties
    private HashSet<Renderer> highlightedObjects = new();

    ///starts automatically scanning for interactables
    void OnEnable()
    {
        outlineLayer = RenderingLayerMask.GetMask("InteractableOutline");
        InvokeRepeating(
            nameof(RefreshHighlights),
            0f,
            Mathf.Max(0.1f, refreshInterval)
            );
    }

    ///Method that finds all currently available interactables
    void RefreshHighlights()
    {
        HashSet<Renderer> availableObjects = new();

        MonoBehaviour[] objects = FindObjectsByType<MonoBehaviour>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None);

        // check task targets
        foreach (MonoBehaviour obj in objects)
        {
            if (obj.isActiveAndEnabled &&
                obj is InteractableInterface interactable &&
                obj is TaskInteractable taskObject &&
                interactable.CanInteract &&
                TaskManager.Instance != null &&
                TaskManager.Instance.IsActive(taskObject.taskName))
            {
                AddTargetRenderers(obj.gameObject, availableObjects);
            }
            else if (obj.isActiveAndEnabled &&
                     obj is PickupItem pickupItem &&
                     pickupItem.CanInteract)
            {
                AddTargetRenderers(obj.gameObject, availableObjects);
            }
        }

        // check event targets currently waiting for interaction
        WaitForInteractStep[] eventSteps =
            FindObjectsByType<WaitForInteractStep>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);

        foreach (WaitForInteractStep step in eventSteps)
        {
            if (step.IsWaiting && step.target != null)
            {
                AddTargetRenderers(step.target, availableObjects);
            }
        }

        // get objects that are no longer available
        List<Renderer> removeList = new();

        foreach (Renderer renderer in highlightedObjects)
        {
            if (renderer == null ||
                !availableObjects.Contains(renderer))
            {
                RestoreHighlight(renderer);
                removeList.Add(renderer);
            }
        }

        // remove unavailable objects from list
        foreach (Renderer renderer in removeList)
        {
            highlightedObjects.Remove(renderer);
        }
    }

    ///Adds renderers of a target if within highlighting distance
    void AddTargetRenderers(GameObject target, HashSet<Renderer> availableObjects)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            // ignore objects outside highlight distance
            if (renderer.bounds.SqrDistance(player.position) > highlightDistance * highlightDistance)
                continue;

            availableObjects.Add(renderer);

            if (!highlightedObjects.Contains(renderer))
            {
                ApplyHighlight(renderer);
            }
        }
    }

    ///Adds the interactable outline rendering layer
    void ApplyHighlight(Renderer renderer)
    {
        renderer.renderingLayerMask |= outlineLayer;

        highlightedObjects.Add(renderer);
    }

    //Removes the interactable outline rendering layer
    void RestoreHighlight(Renderer renderer)
    {
        if (renderer == null)
            return;
        renderer.renderingLayerMask &= ~outlineLayer;
    }

    ///stope scanning and removes highlights
    void OnDisable()
    {
        CancelInvoke(nameof(RefreshHighlights));

        foreach (Renderer renderer in highlightedObjects)
        {
            RestoreHighlight(renderer);
        }

        highlightedObjects.Clear();

    }

}

  
