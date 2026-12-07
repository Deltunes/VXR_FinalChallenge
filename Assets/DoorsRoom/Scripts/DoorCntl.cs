using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpen = false;

    public void OpenDoor()
    {
        if (!isOpen)
        {
            StartCoroutine(OpenDoorAnimation());
        }
    }

    IEnumerator OpenDoorAnimation()
    {
        isOpen = true;

        Quaternion startRotation = transform.rotation;

        Quaternion endRotation = startRotation *
            Quaternion.Euler(0, openAngle, 0);

        float time = 0;

        while (time < 1)
        {
            time += Time.deltaTime * openSpeed;

            transform.rotation = Quaternion.Slerp(
                startRotation,
                endRotation,
                time
            );

            yield return null;
        }

        transform.rotation = endRotation;
    }
}
