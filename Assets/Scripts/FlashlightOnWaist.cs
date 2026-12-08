using GLTFast.Schema;
using UnityEngine;

public class FlashlightOnWaist : MonoBehaviour
{
    [SerializeField] Transform flashlightPos;
    [SerializeField] GameObject theLight;
    public bool flashlightHeld;
    public bool flashlightFirstPickup;

    private void Start()
    {
        flashlightHeld = false;
        flashlightFirstPickup = false;
    }

    void Update()
    {
        if (!flashlightHeld && flashlightFirstPickup)
        {
            transform.position = flashlightPos.position;
            transform.rotation = flashlightPos.rotation;
        }
    }

    public void flashlightReleased()
    {
        print("flashlight released");
        flashlightHeld = false;
        theLight.SetActive(false);
    }

    public void flashlightGrabbed()
    {
        print("flashlight grabbed");
        if (!flashlightFirstPickup)
        {
            flashlightFirstPickup = !flashlightFirstPickup;
        }
        flashlightHeld = true;
        theLight.SetActive(true);
    }
}
