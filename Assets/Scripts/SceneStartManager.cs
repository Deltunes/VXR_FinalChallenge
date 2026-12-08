using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Unity.XR.CoreUtils; // XROrigin

// SceneStartManager.cs
// Put on one object in the scene. On start it waits until the headset is tracking,
// then places the player's HEAD at the spawn point so they never begin out of bounds.
// Call RespawnPlayer() from anywhere to place them again (e.g. an out-of-bounds trigger).
public class SceneStartManager : MonoBehaviour
{
    [Header("References")]
    public Transform spawnPoint;            // where the player's head should start. Its forward is the facing direction.
    public XROrigin origin;                 // leave empty to find it automatically

    [Header("Settings")]
    public float trackingTimeout = 3f;      // give up waiting after this many seconds (covers flat-screen testing)
    public bool placeOnStart = true;

    public UnityEvent onPlayerPlaced;       // fires after the player has been moved

    IEnumerator Start()
    {
        if (origin == null) origin = FindFirstObjectByType<XROrigin>();
        if (!placeOnStart || origin == null || spawnPoint == null) yield break;

        // Wait until the camera has a real tracked position (the headset reports it a few frames after start).
        float startTime = Time.unscaledTime;
        while (origin.Camera.transform.localPosition == Vector3.zero &&
               Time.unscaledTime - startTime < trackingTimeout)
            yield return null;

        // One more frame so every other startup script has settled.
        yield return null;

        RespawnPlayer();
    }

    public void RespawnPlayer()
    {
        if (origin == null || spawnPoint == null) return;

        // A CharacterController caches its own position and can undo a direct transform change,
        // so switch it off while we move the rig.
        var cc = origin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Rotate first, so the head faces the spawn's forward direction.
        // Rotating swings the head around the origin, so do this before measuring the offset.
        origin.MatchOriginUpCameraForward(spawnPoint.up, spawnPoint.forward);

        // Where is the head relative to the rig origin, on the floor plane only?
        Vector3 headOffset = origin.Camera.transform.position - origin.transform.position;
        headOffset.y = 0f;

        // Move the origin so the HEAD (not the origin) lands on the spawn point.
        origin.transform.position = spawnPoint.position - headOffset;

        if (cc != null) cc.enabled = true;

        onPlayerPlaced.Invoke();
    }
}
