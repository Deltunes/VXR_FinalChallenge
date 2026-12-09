using System.Collections;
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
        StartCoroutine(SpawnNewRooms());
    }

    IEnumerator SpawnNewRooms()
    {
        foreach (GameObject newRoom in newRooms)
        {
            newRoom.SetActive(true);
            yield return new WaitForSeconds(1f);
        }
    }
}
