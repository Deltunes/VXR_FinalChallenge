using UnityEngine;

public class UnlockDoorsOnTeleport : MonoBehaviour
{
    [SerializeField] DoorLock[] lockedDoors;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            foreach (var door in lockedDoors)
            {
                if (door.locked)
                {
                    door.UnlockDoor();
                }
            }
        }
    }
}
