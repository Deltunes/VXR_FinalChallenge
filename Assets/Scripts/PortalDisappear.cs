using UnityEngine;

public class PortalDisappear : MonoBehaviour
{
    [SerializeField] GameObject[] portals;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            foreach (GameObject portal in portals)
            {
                portal.SetActive(false);
            }
        }
    }
}
