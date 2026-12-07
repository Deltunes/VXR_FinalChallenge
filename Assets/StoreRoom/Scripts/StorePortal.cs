using UnityEngine;
using Unity.XR.CoreUtils; // gives us the XROrigin component

// StorePortal.cs
// Put this on the ROOT object of each doorway (Portal_A, Portal_B).
// Convention: the object's forward (blue) arrow points OUT of the doorway,
// into the room the doorway sits in.
//
// Responsibilities:
//  - Knows which portal it is linked to.
//  - Holds the two per-eye RenderTextures (created by StorePortalManager).
//  - Detects the player's head crossing the doorway and teleports the XR rig.
public class StorePortal : MonoBehaviour
{
    // Leave the destination's link empty for a one-way doorway.
    public StorePortal linkedPortal;

    // The renderer of the child quad that displays the portal view.
    public Renderer surface;

    // Doorway width and height in metres, measured from the center of the doorway.
    // Used so we only teleport when the head passes through the opening, not the wall beside it.
    public Vector2 size = new Vector2(1f, 2f);

    [SerializeField] Transform doorHinge;
    Quaternion closedRotation;
    VRHingeDoor door;
    float previousOpenAngle;

    const float VisibleOpeningAngle = 0.25f;
    const float PlayerClearance = 0.25f;

    public bool IsOpen => door != null && door.OpenAngle >= VisibleOpeningAngle;
    public event System.Action PlayerTeleported;

    // The textures holding what the left and right eye see through this doorway.
    // StorePortalManager creates and fills these; HideInInspector keeps them out of the inspector.
    [HideInInspector] public RenderTexture leftRT, rightRT;

    Transform head;   // the VR camera (the player's head)
    Transform rig;    // the XR Origin; this is what we move to teleport the player
    float lastSide;   // which side of the doorway the head was on last frame (+1 front, -1 behind)

    void Awake()
    {
        if (doorHinge == null) return;

        closedRotation = doorHinge.localRotation;
        door = doorHinge.GetComponent<VRHingeDoor>();
    }

    public bool SampleOpening()
    {
        if (door == null) return false;

        float angle = door.OpenAngle;
        bool startedOpening = angle >= VisibleOpeningAngle &&
            (previousOpenAngle < VisibleOpeningAngle || (door.IsHeld && angle > previousOpenAngle + 0.01f));
        previousOpenAngle = angle;
        return startedOpening;
    }

    public void CloseWhenClear(float degrees)
    {
        if (door == null || door.OpenAngle == 0f || door.IsHeld) return;

        door.StopSwing();
        if (!FindPlayer()) return;

        // Use a conservative horizontal radius around the hinge to cover the door's swing.
        // Ignore head height so crouching in the doorway also keeps it open.
        Vector3 hinge = doorHinge.position;
        Vector3 halfWidth = transform.TransformVector(Vector3.right * (size.x * 0.5f));
        Vector3 center = transform.position - hinge;
        center.y = 0f;
        halfWidth.y = 0f;
        float radius = Mathf.Max((center + halfWidth).magnitude, (center - halfWidth).magnitude) + PlayerClearance;
        Vector3 playerOffset = head.position - hinge;
        playerOffset.y = 0f;
        if (playerOffset.sqrMagnitude <= radius * radius) return;

        door.CloseStep(degrees);
        previousOpenAngle = door.OpenAngle;
    }

    public void ResetDoorAfterTeleport()
    {
        if (door != null) door.ResetClosed();
        previousOpenAngle = 0f;
        if (FindPlayer()) lastSide = Side();
    }

    void OnDestroy()
    {
        if (leftRT != null) Destroy(leftRT);
        if (rightRT != null) Destroy(rightRT);
    }

    bool FindPlayer()
    {
        if (head != null && rig != null) return true;
        var origin = FindFirstObjectByType<XROrigin>();
        if (origin == null || origin.Camera == null) return false;
        rig = origin.transform;
        head = origin.Camera.transform;
        lastSide = Side();
        return true;
    }

    // Signed distance from the doorway plane.
    float Side() => Vector3.Dot(head.position - transform.position, transform.forward);

    // True if the head is within the doorway's width and height (ignoring depth).
    bool InsideDoorway()
    {
        // Convert the head position into the doorway's local space,
        // so x is "left/right of center" and y is "up/down from center".
        Vector3 l = transform.InverseTransformPoint(head.position);
        return Mathf.Abs(l.x) < size.x * 0.5f && Mathf.Abs(l.y) < size.y * 0.5f;
    }

    void Update()
    {
        if (linkedPortal == null || !FindPlayer()) return;
        float s = Side();

        // Teleport only if the head went from the front side to the back side this frame
        // AND it did so through the doorway opening.
        if (lastSide >= 0 && s < 0 && InsideDoorway() &&
            (doorHinge == null || Quaternion.Angle(closedRotation, doorHinge.localRotation) >= 25f))
            Teleport();
        else
            lastSide = s; // otherwise just remember the current side for next frame
    }

    void Teleport()
    {
        // Build the matrix "m" that maps any point near THIS portal to its twin near the LINKED portal.
        // Read it right to left, as steps applied to a point:
        //  1. worldToLocalMatrix : express the point relative to this doorway
        //  2. Rotate 180 on Y    : flip to the other side (walking into one door = walking out of the other)
        //  3. localToWorldMatrix : place it relative to the linked doorway, back in world space
        Matrix4x4 m = linkedPortal.transform.localToWorldMatrix
                    * Matrix4x4.Rotate(Quaternion.Euler(0, 180, 0))
                    * transform.worldToLocalMatrix;

        // The rig's current position/rotation as a matrix (scale ignored).
        Matrix4x4 rigM = Matrix4x4.TRS(rig.position, rig.rotation, Vector3.one);

        // Apply the portal transform to the whole rig. Because the head is a child of the rig,
        // it moves with the correct offsets, so the player doesn't appear to slide or jump.
        Matrix4x4 n = m * rigM;
        rig.SetPositionAndRotation(n.GetPosition(), n.rotation);

        // Reset the side tracking on both portals so we don't immediately detect a crossing
        // and teleport the player straight back.
        if (linkedPortal.FindPlayer()) linkedPortal.lastSide = linkedPortal.Side();
        lastSide = Side();
        PlayerTeleported?.Invoke();
    }
}
