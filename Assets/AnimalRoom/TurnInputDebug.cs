using UnityEngine;
using UnityEngine.InputSystem;

// TurnInputDebug.cs
// Temporary. Logs whether the turn actions are enabled and what they read.
// Drag the same Input Action References the Continuous Turn Provider uses into left and right.
public class TurnInputDebug : MonoBehaviour
{
    public InputActionReference left, right;
    float nextLog;

    void Update()
    {
        if (Time.time < nextLog) return;
        nextLog = Time.time + 0.5f;   // twice a second so the Console isn't flooded
        Report("LEFT ", left);
        Report("RIGHT", right);
    }

    void Report(string label, InputActionReference r)
    {
        if (r == null) { Debug.Log(label + ": reference not assigned"); return; }
        InputAction a = r.action;
        Debug.Log($"{label}: {a.name} enabled={a.enabled} value={a.ReadValueAsObject()}");
    }
}
