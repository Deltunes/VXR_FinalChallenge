using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;

// RecenterVROrigin.cs
// Places the player's HEAD at the spawn target (not just the XR Origin), once the headset is tracking.
// Put on the XR Origin (or anywhere, and assign xrOrigin).
public class RecenterVROrigin : MonoBehaviour
{
    [Tooltip("Empty Transform marking the exact spawn position and forward direction. Its Y is the floor height.")]
    public Transform spawnTarget;

    public XROrigin xrOrigin;

    [Header("Timing")]
    [Tooltip("Stop waiting for tracking after this many seconds (covers flat-screen testing).")]
    public float trackingTimeout = 3f;
    [Tooltip("After placing, keep checking for this long and re-place if the head drifts (tracking settling).")]
    public float settleTime = 1f;
    [Tooltip("Re-place if the head is more than this many metres from the spawn during the settle window.")]
    public float tolerance = 0.05f;

    void Start()
    {
        if (xrOrigin == null) xrOrigin = GetComponent<XROrigin>();
        if (xrOrigin == null) xrOrigin = FindFirstObjectByType<XROrigin>();
        StartCoroutine(PlaceRoutine());
        InvokeRepeating(nameof(LogTracking), 3f, 2f);   // temporary
    }

    void LogTracking()
    {
        Debug.Log($"mode={xrOrigin.CurrentTrackingOriginMode} requested={xrOrigin.RequestedTrackingOriginMode} camLocalY={xrOrigin.Camera.transform.localPosition.y:F2}");
    }

    IEnumerator PlaceRoutine()
    {
        if (spawnTarget == null || xrOrigin == null || xrOrigin.Camera == null) yield break;

        // Wait until the camera has a real tracked position, instead of just one frame.
        float start = Time.unscaledTime;
        while (xrOrigin.Camera.transform.localPosition == Vector3.zero &&
               Time.unscaledTime - start < trackingTimeout)
            yield return null;

        yield return null; // one more frame so other startup scripts settle

        Recenter();

        // Tracking can still shift for a moment after it starts. Re-place if the head moved away.
        float end = Time.unscaledTime + settleTime;
        while (Time.unscaledTime < end)
        {
            yield return null;
            if (HeadDistanceFromSpawn() > tolerance) Recenter();
        }
    }

    // Public so you can call it again later (a respawn, an out-of-bounds trigger, etc.).
    public void Recenter()
    {
        if (spawnTarget == null || xrOrigin == null) return;

        // A CharacterController caches its own position and can undo a direct transform change.
        var cc = xrOrigin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // 1. Face the spawn's forward direction. Rotating swings the head around the origin,
        //    so do this BEFORE measuring where the head is.
        xrOrigin.MatchOriginUpCameraForward(spawnTarget.up, spawnTarget.forward);

        // 2. Where is the head relative to the origin, on the floor plane?
        Vector3 headOffset = xrOrigin.Camera.transform.position - xrOrigin.transform.position;
        headOffset.y = 0f;

        // 3. Move the origin so the HEAD lands on the spawn point.
        //    The origin's Y goes on the spawn's Y (the floor), so the head's height comes from the headset.
        //    This assumes the XR Origin's Tracking Origin Mode is Floor.
        xrOrigin.transform.position = spawnTarget.position - headOffset;

        if (cc != null) cc.enabled = true;
    }

    float HeadDistanceFromSpawn()
    {
        Vector3 d = xrOrigin.Camera.transform.position - spawnTarget.position;
        d.y = 0f;
        return d.magnitude;
    }


}