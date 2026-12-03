using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The box the player puts picked up items into. Each item counts as one step of its task
/// </summary>
public class StorageBox : MonoBehaviour, InteractableInterface
{
    public static StorageBox Instance { get; private set; }

    public string prompt = "Put away";

    private readonly List<string> carriedTasks = new List<string>();

    public string Prompt => prompt;
    public bool CanInteract => carriedTasks.Count > 0;

    void Awake()
    {
        Instance = this;
    }

    public void PickUp(string taskName)
    {
        carriedTasks.Add(taskName);
    }

    public void Interact()
    {
        foreach (string taskName in carriedTasks)
            TaskManager.Instance.CompleteStep(taskName);

        carriedTasks.Clear();
    }
}
