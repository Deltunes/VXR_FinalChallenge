using UnityEngine;
using UnityEngine.InputSystem;

public class handAnimator : MonoBehaviour
{
    [SerializeField] private InputActionProperty triggerAction;
    [SerializeField] private InputActionProperty gripAction;

    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        float triggerVal = triggerAction.action.ReadValue<float>();
        float gripVal = gripAction.action.ReadValue<float>();

        anim.SetFloat("Trigger", triggerVal);
        anim.SetFloat("Grip", gripVal);
    }
}
