using UnityEngine;
using System.Collections;

public class StoryInteraction : MonoBehaviour
{
    public ImageTrackingHandler trackingHandler;

    public void NarrateAction()
    {
        trackingHandler.PlayAudio();
    }

    // 🔥 NEW FUNCTION (Rotate Button)
    public void RotateAction()
    {
        GameObject obj = trackingHandler.GetCurrentObject();

        if (obj != null)
        {
            StopAllCoroutines(); // prevent stacking rotations
            StartCoroutine(RotateObject(obj)); // 👈 USE your coroutine
            Debug.Log("Rotating smoothly");
        }
    }

    IEnumerator RotateObject(GameObject obj)
    {
        float duration = 1.5f; // time for full rotation
        float elapsed = 0f;

        Quaternion startRotation = obj.transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0, 180, 0);

        while (elapsed < duration)
        {
            obj.transform.rotation = Quaternion.Slerp(startRotation, endRotation, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        obj.transform.rotation = endRotation;
    }
}