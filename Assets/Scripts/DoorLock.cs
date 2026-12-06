using UnityEngine;

public class DoorLock : MonoBehaviour
{
    [SerializeField] GameObject[] doorhinges;
    [SerializeField] bool LockByDefault;
    [SerializeField] AudioSource unlockSound;

    private void Start()
    {
        if (LockByDefault)
        {
            LockDoor();
        }
    }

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
            unlockSound.Play();
        }
    }
}
