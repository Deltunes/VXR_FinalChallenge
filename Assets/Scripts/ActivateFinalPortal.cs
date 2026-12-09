using UnityEngine;

public class ActivateFinalPortal : MonoBehaviour
{
    [SerializeField] GameObject finalPortal;
    [SerializeField] GameObject lights;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            finalPortal.SetActive(true);
            lights.SetActive(false);
        }
    }
}
