using UnityEngine;
using Unity.XR.CoreUtils; // gives us the XROrigin component

// Portal.cs
// Put this on the ROOT object of each doorway (Portal_A, Portal_B).
// Convention: the object's forward (blue) arrow points OUT of the doorway,
// into the room the doorway sits in.
//
// Responsibilities:
//  - Knows which portal it is linked to.
//  - Holds the two per-eye RenderTextures (created by PortalManager).
//  - Detects the player's head crossing the doorway and teleports the XR rig.
public class Portal : MonoBehaviour
{
    // The portal this one leads to. Set A -> B and B -> A in the inspector.
    public Portal linkedPortal;

    // The renderer of the child quad that displays the portal view.
    public Renderer surface;

    // Doorway width and height in metres, measured from the center of the doorway.
    // Used so we only teleport when the head passes through the opening, not the wall beside it.
    public Vector2 size = new Vector2(1f, 2f);

    // The textures holding what the left and right eye see through this doorway.
    // PortalManager creates and fills these; HideInInspector keeps them out of the inspector.
    [HideInInspector] public RenderTexture leftRT, rightRT;

    Transform head;   // the VR camera (the player's head)
    Transform rig;    // the XR Origin; this is what we move to teleport the player
    float lastSide;   // which side of the doorway the head was on last frame (+1 front, -1 behind)

    void Start()
    {
        // Find the XR Origin in the scene and remember the rig and head transforms.
        var origin = FindFirstObjectByType<XROrigin>();
        rig = origin.transform;
        head = origin.Camera.transform;

        // Record which side of the doorway the head starts on.
        lastSide = Side();
    }

    void OnEnable()
    {
        if (head != null) lastSide = Side();   // head is set in Start; skip on the very first enable
    }

    // Returns +1 if the head is in front of the doorway (the side it faces), -1 if behind.
    // Dot product of "door -> head" with the door's forward direction tells us the side.
    float Side() => Mathf.Sign(Vector3.Dot(head.position - transform.position, transform.forward));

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
        float s = Side();

        // Teleport only if the head went from the front side to the back side this frame
        // AND it did so through the doorway opening.
        if (lastSide > 0 && s < 0 && InsideDoorway())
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
        linkedPortal.lastSide = linkedPortal.Side();
        lastSide = Side();
    }
}
