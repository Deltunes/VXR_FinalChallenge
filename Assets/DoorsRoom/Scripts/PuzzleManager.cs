using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    public int puzzleNumber;

    public PuzzleProg progression;
    public DoorLock door;

    // Buttons required to solve this puzzle
    public string[] requiredButtons;

    // Physical buttons that need to be reset
    public SequenceButton[] puzzleButtons;

    private List<string> pressedButtons = new List<string>();

    private bool puzzleActive = false;
    private bool puzzleSolved = false;

    public void ActivatePuzzle()
    {
        puzzleActive = true;
        puzzleSolved = false;

        pressedButtons.Clear();

        Debug.Log("Puzzle " + puzzleNumber + " activated!");
    }

    public bool TryPressButton(string buttonID)
    {
        if (!puzzleActive || puzzleSolved)
        {
            return false;
        }

        // Check whether this button is required
        if (System.Array.IndexOf(requiredButtons, buttonID) < 0)
        {
            Debug.Log("Button not required!");
            return false;
        }

        // Prevent duplicate button presses
        if (pressedButtons.Contains(buttonID))
        {
            return false;
        }

        pressedButtons.Add(buttonID);

        Debug.Log("Progress: " + pressedButtons.Count +
                  "/" + requiredButtons.Length);

        // Check if puzzle is complete
        if (pressedButtons.Count >= requiredButtons.Length)
        {
            StartCoroutine(CompletePuzzle());
        }

        return true;
    }

    IEnumerator CompletePuzzle()
    {
        puzzleSolved = true;
        puzzleActive = false;

        Debug.Log("Puzzle " + puzzleNumber + " solved!");

        // Open the door
        if (door != null)
        {
            door.UnlockDoor();
        }

        // Give the player time to see the pressed buttons
        yield return new WaitForSeconds(1.5f);

        // Reset all physical buttons
        foreach (SequenceButton button in puzzleButtons)
        {
            if (button != null)
            {
                button.ResetButton();
            }
        }

        // Clear temporary button tracking
        pressedButtons.Clear();

        // Record completion and activate the next puzzle
        if (progression != null)
        {
            progression.CompletePuzzle(puzzleNumber);
        }
    }
}
