using UnityEngine;

public class LockOtherDoorsOnOpen : MonoBehaviour
{
    private VRHingeDoor door;
    [SerializeField] DoorLock[] otherDoors;

    private void Start()
    {
        door = GetComponent<VRHingeDoor>();
    }

    // Update is called once per frame
    void Update()
    {
        if (door.IsHeld)
        {
            foreach (var otherDoor in otherDoors)
            {
                otherDoor.LockDoor();
            }
        }
    }
}
