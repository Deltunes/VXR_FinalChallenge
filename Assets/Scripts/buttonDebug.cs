using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class buttonDebug : MonoBehaviour
{
    public XRSimpleInteractable button;

    void Reset() => button = GetComponent<XRSimpleInteractable>();

    void OnEnable()
    {
        button.hoverEntered.AddListener(a => Log("HOVER   ", a.interactorObject));
        button.hoverExited.AddListener(a => Log("UNHOVER ", a.interactorObject));
        button.selectEntered.AddListener(a => Log("SELECT  ", a.interactorObject));
        button.selectExited.AddListener(a => Log("DESELECT", a.interactorObject));
    }

    void OnDisable()
    {
        button.hoverEntered.RemoveAllListeners();
        button.hoverExited.RemoveAllListeners();
        button.selectEntered.RemoveAllListeners();
        button.selectExited.RemoveAllListeners();
    }

    void Log(string evt, UnityEngine.XR.Interaction.Toolkit.Interactors.IXRInteractor who) => Debug.Log($"[{Time.time:F2}] {evt} by {who.transform.name}");
}
