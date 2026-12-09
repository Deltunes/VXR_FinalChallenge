using UnityEngine;

public class moveGasStation : MonoBehaviour
{
    [SerializeField] GameObject gasStation;
    [SerializeField] Transform gasStationStartPos;
    [SerializeField] Transform gasStationMovePos;
    public bool removeTrue;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if (removeTrue)
            {
                gasStation.transform.position = gasStationStartPos.position;
            }
            else
            {
                gasStation.transform.position = gasStationMovePos.position;
            }
        }
    }
}
