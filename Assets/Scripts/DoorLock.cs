using UnityEngine;

public class DoorLock : MonoBehaviour
{
    [SerializeField] GameObject[] doorhinges;
    [SerializeField] bool LockByDefault;
    [SerializeField] AudioSource unlockSound;
    public bool locked;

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
            locked = true;
            hinge.SetActive(false);
        }
    }

    public void UnlockDoor()
    {
        foreach (GameObject hinge in doorhinges)
        {
            locked = false;
            hinge.SetActive(true);
            unlockSound.Play();
        }
    }
}
