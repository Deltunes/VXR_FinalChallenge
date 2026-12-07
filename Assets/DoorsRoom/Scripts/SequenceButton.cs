using UnityEngine;

public class SequenceButton : MonoBehaviour
{
    public string buttonID;

    public PuzzleProg progression;

    public float pressDistance = 0.02f;

    private bool isPressed = false;

    private Vector3 originalPosition;

    private void Start()
    {
        originalPosition = transform.localPosition;
    }

    public void PressButton()
    {
        if (isPressed || progression == null)
        {
            return;
        }

        if (progression.ButtonPressed(buttonID))
        {
            isPressed = true;

            transform.localPosition =
                originalPosition + Vector3.down * pressDistance;

            Debug.Log("Button " + buttonID + " activated!");
        }
    }

    public void ResetButton()
    {
        isPressed = false;

        transform.localPosition = originalPosition;
    }
}