using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;                // event args
using UnityEngine.XR.Interaction.Toolkit.Interactables;  // XRSimpleInteractable (XRI 3.x)
using UnityEngine.XR.Interaction.Toolkit.Interactors;    // IXRSelectInteractor (XRI 3.x)

/// <summary>
/// Put this on the door's hinge pivot (an empty GameObject located at the hinge,
/// with the door mesh as its child). Assign the handles' XRSimpleInteractables.
/// The door only ever rotates around the pivot's local Y axis, so the bottom
/// face of the door always stays parallel to the floor.
///
/// This version has diagnostic logging. Filter the Console by "[Door]".
/// </summary>
public class VRHingeDoor : MonoBehaviour
{
    [Header("References")]
    [Tooltip("XRSimpleInteractable on each door handle (each needs a collider).")]
    public XRSimpleInteractable[] handles;

    [Header("Limits (degrees, relative to the starting rotation)")]
    public float minAngle = 0f;
    public float maxAngle = 100f;

    [Header("Feel")]
    [Tooltip("How quickly the door slows down after release (higher = stops sooner).")]
    public float damping = 1.5f;
    [Tooltip("Constant extra deceleration in deg/s^2, so the door actually comes to rest.")]
    public float friction = 10f;
    [Tooltip("How much speed is kept when the door hits a limit (0 = dead stop).")]
    [Range(0f, 1f)] public float bounce = 0.1f;
    [Tooltip("Smoothing of the measured hand velocity (higher = more responsive).")]
    public float velocitySmoothing = 25f;
    [Tooltip("Ignore the hand when it is closer than this to the hinge axis (meters).")]
    public float minHandDistance = 0.05f;

    [Header("Debug")]
    public bool debugLogs = true;
    [Tooltip("Seconds between HOLD log lines while a handle is held.")]
    public float holdLogInterval = 0.25f;

    Quaternion _restLocalRotation;
    float _angle;              // current door angle (deg), relative to rest rotation
    float _angularVelocity;    // deg/s

    IXRSelectInteractor _interactor;
    IXRSelectInteractable _activeHandle;

    float _grabHandAngle;
    float _grabDoorAngle;
    float _logTimer;

    public float OpenAngle => Mathf.Abs(_angle);
    public bool IsHeld => _interactor != null;

    public void StopSwing()
    {
        _angularVelocity = 0f;
    }

    public void CloseStep(float degrees)
    {
        if (IsHeld) return;

        StopSwing();
        _angle = Mathf.MoveTowards(_angle, 0f, degrees);
        ApplyAngle();
    }

    public void ResetClosed()
    {
        _interactor = null;
        _activeHandle = null;
        StopSwing();
        _angle = 0f;
        ApplyAngle();
    }

    void Log(string msg)
    {
        if (debugLogs) Debug.Log("[Door] " + msg, this);
    }

    void LogWarn(string msg)
    {
        if (debugLogs) Debug.LogWarning("[Door] " + msg, this);
    }

    void Awake()
    {
        _restLocalRotation = transform.localRotation;
        Log($"Awake: restLocalRotation={_restLocalRotation.eulerAngles}, localPosition={transform.localPosition}, parent={(transform.parent ? transform.parent.name : "none")}");
    }

    void OnEnable()
    {
        if (handles == null || handles.Length == 0)
        {
            LogWarn("OnEnable: Handles array is empty! Drag the handle XRSimpleInteractables into it.");
            return;
        }

        Log($"OnEnable: {handles.Length} handle slot(s)");
        for (int i = 0; i < handles.Length; i++)
        {
            var handle = handles[i];
            if (handle == null)
            {
                LogWarn($"  handle[{i}] is NULL (empty slot)");
                continue;
            }

            Log($"  handle[{i}] = {handle.name}");
            handle.hoverEntered.AddListener(OnHoverEnter);
            handle.hoverExited.AddListener(OnHoverExit);
            handle.selectEntered.AddListener(OnGrab);
            handle.selectExited.AddListener(OnRelease);
        }
    }

    void OnDisable()
    {
        if (handles == null) return;

        foreach (var handle in handles)
        {
            if (handle == null) continue;
            handle.hoverEntered.RemoveListener(OnHoverEnter);
            handle.hoverExited.RemoveListener(OnHoverExit);
            handle.selectEntered.RemoveListener(OnGrab);
            handle.selectExited.RemoveListener(OnRelease);
        }
    }

    void Start()
    {
        // By Start, XRI has registered the interactables, so these should be filled in.
        if (handles == null) return;
        foreach (var handle in handles)
        {
            if (handle == null) continue;
            Log($"Start: {handle.name} interactionManager={(handle.interactionManager ? handle.interactionManager.name : "NULL")}, colliders={handle.colliders.Count}");
            if (handle.interactionManager == null)
                LogWarn($"  {handle.name} has no XR Interaction Manager. Is there one in the scene?");
            if (handle.colliders.Count == 0)
                LogWarn($"  {handle.name} has no colliders registered. It needs a Collider on itself or a child.");
        }
    }

    void OnHoverEnter(HoverEnterEventArgs args)
    {
        Log($"HOVER ENTER: {args.interactorObject.transform.name} -> {args.interactableObject.transform.name}");
    }

    void OnHoverExit(HoverExitEventArgs args)
    {
        Log($"HOVER EXIT: {args.interactorObject.transform.name} -> {args.interactableObject.transform.name}");
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        Log($"GRAB: {args.interactorObject.transform.name} -> {args.interactableObject.transform.name}");

        // If a second hand grabs too, keep following the first one.
        if (_interactor != null)
        {
            Log("GRAB ignored: another hand is already holding the door");
            return;
        }

        _interactor = args.interactorObject;
        _activeHandle = args.interactableObject;
        _angularVelocity = 0f;
        _grabDoorAngle = _angle;
        _logTimer = 0f;

        if (!TryGetHandAngle(out _grabHandAngle))
        {
            LogWarn("GRAB cancelled: TryGetHandAngle failed (see the reason just above)");
            _interactor = null;
            _activeHandle = null;
        }
        else
        {
            Log($"GRAB OK: startHandAngle={_grabHandAngle:F1}, startDoorAngle={_grabDoorAngle:F1}");
        }
    }

    void OnRelease(SelectExitEventArgs args)
    {
        Log($"RELEASE: {args.interactorObject.transform.name}, velocity={_angularVelocity:F1} deg/s, matchesActive={args.interactorObject == _interactor}");

        if (args.interactorObject != _interactor) return;
        _interactor = null; // _angularVelocity is kept -> door keeps swinging
        _activeHandle = null;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        if (_interactor != null)
        {
            FollowHand(dt);
        }
        else
        {
            FreeSwing(dt);
        }

        ApplyAngle();
    }

    void ApplyAngle() => transform.localRotation = _restLocalRotation * Quaternion.Euler(0f, _angle, 0f);

    void FollowHand(float dt)
    {
        if (!TryGetHandAngle(out float handAngle)) return;

        float target = _grabDoorAngle + Mathf.DeltaAngle(_grabHandAngle, handAngle);
        float clamped = Mathf.Clamp(target, minAngle, maxAngle);

        // Measure velocity from how the door actually moved (so limits zero it out).
        float instantVelocity = (clamped - _angle) / dt;
        float t = 1f - Mathf.Exp(-velocitySmoothing * dt);
        _angularVelocity = Mathf.Lerp(_angularVelocity, instantVelocity, t);

        _angle = clamped;

        _logTimer += dt;
        if (_logTimer >= holdLogInterval)
        {
            _logTimer = 0f;
            string limitNote = !Mathf.Approximately(target, clamped) ? "  (CLAMPED by limits)" : "";
            Log($"HOLD: handAngle={handAngle:F1} target={target:F1} clamped={clamped:F1} vel={_angularVelocity:F1}{limitNote}");
        }
    }

    void FreeSwing(float dt)
    {
        if (Mathf.Approximately(_angularVelocity, 0f)) return;

        _angle += _angularVelocity * dt;

        // Exponential damping + constant friction.
        _angularVelocity *= Mathf.Exp(-damping * dt);
        float decel = friction * dt;
        _angularVelocity = Mathf.Abs(_angularVelocity) <= decel
            ? 0f
            : _angularVelocity - Mathf.Sign(_angularVelocity) * decel;

        // Limits
        if (_angle <= minAngle)
        {
            _angle = minAngle;
            _angularVelocity = Mathf.Abs(_angularVelocity) * bounce;
            if (_angularVelocity < 5f) _angularVelocity = 0f;
            Log("FREE SWING hit min limit");
        }
        else if (_angle >= maxAngle)
        {
            _angle = maxAngle;
            _angularVelocity = -Mathf.Abs(_angularVelocity) * bounce;
            if (Mathf.Abs(_angularVelocity) < 5f) _angularVelocity = 0f;
            Log("FREE SWING hit max limit");
        }
    }

    /// <summary>
    /// Angle of the hand around the hinge's vertical axis, measured in the
    /// hinge's parent space (so it is unaffected by the door's own rotation).
    /// Height is ignored, which is what keeps the door level.
    /// </summary>
    bool TryGetHandAngle(out float angle)
    {
        angle = 0f;
        if (_interactor == null || _activeHandle == null)
        {
            LogWarn("TryGetHandAngle: no interactor/handle");
            return false;
        }

        Transform attach = _interactor.GetAttachTransform(_activeHandle);
        if (attach == null)
        {
            LogWarn("TryGetHandAngle: attach transform is null");
            return false;
        }

        // The axis the door actually rotates around, in world space.
        Quaternion parentRot = transform.parent ? transform.parent.rotation : Quaternion.identity;
        Quaternion restWorldRot = parentRot * _restLocalRotation;
        Vector3 axis = restWorldRot * Vector3.up;
        Vector3 refDir = restWorldRot * Vector3.forward;   // any direction perpendicular to the axis

        // Hand position relative to the hinge, flattened onto the plane the door swings in.
        Vector3 d = Vector3.ProjectOnPlane(attach.position - transform.position, axis);

        if (d.magnitude < minHandDistance)
        {
            if (_logTimer == 0f || _logTimer >= holdLogInterval)
                LogWarn($"TryGetHandAngle: hand too close to hinge axis ({d.magnitude:F3} m < {minHandDistance})");
            return false;
        }

        angle = Vector3.SignedAngle(refDir, d, axis);
        return true;
    }
}
