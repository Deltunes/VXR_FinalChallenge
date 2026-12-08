
using UnityEngine;
using System.Collections;

public class DoorSlide : MonoBehaviour
{
    //This allows me to set the distance the door slides within the editor to keep from having to change numbers within code
    public float slideDist = 3f;

    //Allows me to adjust slide speed in editor
    public float slideSpeed = 2f;

    public ParticleSystem ElectricalEffect;

    //get position of door when closed which is its resting position
    private Vector3 closed;

    //Holds calulation for door opening
    private Vector3 open;

    //flag for door being open set to false since resting is closed
    private bool isOpen = false;

    void Start()
    {
        //Get local position for closed position
        closed = transform.localPosition;

        //Calculate the open position desired
        open = closed +
            Vector3.forward * slideDist;
    }

    public void OpenDoor() //Function to check if door is actually open and if it isnt it forces open
    {
        if (isOpen) return;

        isOpen = true;

        if (ElectricalEffect != null)
        {
            ElectricalEffect.Play();
        }
        StartCoroutine(SlideOpen());
    }

    IEnumerator SlideOpen() //Function that handles the actual sliding of the door
    {
        while (Vector3.Distance(
            transform.localPosition, open) > 0.01f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                open,
                slideSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.localPosition = open;
    }
}
