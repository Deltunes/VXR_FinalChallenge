using UnityEngine;

public class PuzzleProg : MonoBehaviour
{
    public PuzzleManager[] puzzles;

    public bool[] completedPuzzles;

    private PuzzleManager activePuzzle;

    private void Awake()
    {
        completedPuzzles = new bool[puzzles.Length];
    }

    private void Start()
    {
        if (puzzles.Length > 0)
        {
            activePuzzle = puzzles[0];
            activePuzzle.ActivatePuzzle();
        }
    }

    public bool ButtonPressed(string buttonID)
    {
        if (activePuzzle == null)
        {
            return false;
        }

        return activePuzzle.TryPressButton(buttonID);
    }

    public void CompletePuzzle(int puzzleNumber)
    {
        int index = puzzleNumber - 1;

        if (index < 0 || index >= puzzles.Length)
        {
            return;
        }

        completedPuzzles[index] = true;

        Debug.Log("Puzzle " + puzzleNumber + " completed!");

        int nextPuzzle = index + 1;

        if (nextPuzzle < puzzles.Length)
        {
            activePuzzle = puzzles[nextPuzzle];
            activePuzzle.ActivatePuzzle();
        }
        else
        {
            activePuzzle = null;
            Debug.Log("All puzzles completed!");
        }
    }

    public bool IsPuzzleCompleted(int puzzleNumber)
    {
        int index = puzzleNumber - 1;

        if (index < 0 || index >= completedPuzzles.Length)
        {
            return false;
        }

        return completedPuzzles[index];
    }
}