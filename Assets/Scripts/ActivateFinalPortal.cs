using UnityEngine;

public class ActivateFinalPortal : MonoBehaviour
{
    [SerializeField] GameObject finalPortal;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            finalPortal.SetActive(true);
        }
    }
}
