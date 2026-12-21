using UnityEngine;
using System.Collections;


/// <summary>
/// Moves an object between two positions during a story event
/// </summary>
public class MoveObjectStep : EventStep
{
    public Transform objectToMove;
    public Transform startPosition;
    public Transform endPosition;

    public float duration = 1f;
    public override IEnumerator Run(StoryEvent owner)
    {
        if (objectToMove == null ||
            startPosition == null ||
            endPosition == null)
            yield break;

        ///Places Object at starting position
        objectToMove.position = startPosition.position;
        objectToMove.gameObject.SetActive(true);

        float elapsed = 0f;

        ///Gradually moves object 
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / duration;

            objectToMove.position = Vector3.Lerp(
                startPosition.position,
                endPosition.position,
                progress);

            yield return null;
        }
        objectToMove.position = endPosition.position;
    }

   
     

}
