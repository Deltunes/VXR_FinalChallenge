using UnityEngine;

public class DoorLock : MonoBehaviour
{
    [SerializeField] GameObject[] doorhinges;

    public void LockDoor()
    {
        foreach (GameObject hinge in doorhinges)
        {
            hinge.SetActive(false);
        }
    }

    public void UnlockDoor()
    {
        foreach (GameObject hinge in doorhinges)
        {
            hinge.SetActive(true);
        }
    }
}
