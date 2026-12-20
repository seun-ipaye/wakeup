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

        foreach (MonoBehaviour obj in objects)
        {
            if (obj.isActiveAndEnabled &&
                obj is InteractableInterface interactable &&
                interactable.CanInteract)

            {
                Renderer[] renderers =
                    obj.GetComponentsInChildren<Renderer>();

                foreach (Renderer renderer in renderers)
                {
                    //Ignore Objest outside the highlight distance
                    if (renderer.bounds.SqrDistance(player.position)
                        > highlightDistance * highlightDistance)
                        continue;
                    availableObjects.Add(renderer);

                    if (!highlightedObjects.Contains(renderer))
                    {
                        ApplyHighlight(renderer);
                    }
                }
            }
        }

        ///Find objects that are no longer interactable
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

        ///Remove unavailable objects from the dictionary
        foreach (Renderer renderer in removeList)
        {
            highlightedObjects.Remove(renderer);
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

  
