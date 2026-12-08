using UnityEngine;
using UnityEngine.InputSystem;

// ActionDisableTracer.cs
// Temporary. Logs a warning (with a stack trace) whenever a Turn action, or any action map,
// is disabled. The stack trace shows which script caused it.
// Put on any GameObject that is active when the scene starts.
public class ActionDisableTracer : MonoBehaviour
{
    void OnEnable()  => InputSystem.onActionChange += OnChange;
    void OnDisable() => InputSystem.onActionChange -= OnChange;

    void OnChange(object obj, InputActionChange change)
    {
        if (change != InputActionChange.ActionDisabled &&
            change != InputActionChange.ActionMapDisabled) return;

        string name;
        if (obj is InputAction a)
        {
            name = a.actionMap != null ? a.actionMap.name + "/" + a.name : a.name;
            if (!name.Contains("Turn")) return;   // only care about the Turn actions
        }
        else if (obj is InputActionMap m) name = "MAP " + m.name;
        else name = obj.ToString();

        // Click this entry in the Console and read the stack trace at the bottom.
        Debug.LogWarning($"DISABLED: {name} ({change}) at t={Time.time:F2}");
    }
}
