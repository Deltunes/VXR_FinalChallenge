using UnityEngine;

public class SwapRooms : MonoBehaviour
{
    [SerializeField] GameObject[] oldRooms;
    [SerializeField] GameObject[] newRooms;

    private void OnTriggerEnter(Collider other)
    {
        foreach (GameObject oldRoom in oldRooms)
        {
            oldRoom.SetActive(false);
        }
        foreach (GameObject newRoom in newRooms)
        {
            newRoom.SetActive(true);
        }
    }
}
