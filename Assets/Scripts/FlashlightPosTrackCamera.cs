using UnityEngine;

public class FlashlightPosTrackCamera : MonoBehaviour
{
    [SerializeField] Camera mainCamera;
    [SerializeField] Transform rig;               // the XR Origin root (its Y is the floor)
    [SerializeField] Vector3 offset = new Vector3(0.25f, 0f, 0.1f); // right hip, slightly forward (metres, in the body's frame)
    [SerializeField, Range(0.3f, 0.8f)] float waistHeightFraction = 0.55f; // waist height as a fraction of head height
    [SerializeField] float yawSmoothing = 6f;     // higher = follows head turns faster

    float smoothedYaw;

    void Start()
    {
        smoothedYaw = mainCamera.transform.eulerAngles.y;
    }

    void LateUpdate()   // after head tracking has updated for this frame
    {
        Transform cam = mainCamera.transform;

        // Yaw only: flatten the view direction onto the floor, so looking up/down is ignored.
        Vector3 flatForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
        if (flatForward.sqrMagnitude > 0.01f)   // when looking nearly straight up/down, keep the last yaw
        {
            float targetYaw = Quaternion.LookRotation(flatForward).eulerAngles.y;

            // Smooth it so the flashlight doesn't swing around with every small head movement.
            smoothedYaw = Mathf.LerpAngle(smoothedYaw, targetYaw,
                                          1f - Mathf.Exp(-yawSmoothing * Time.deltaTime));
        }
        Quaternion yaw = Quaternion.Euler(0f, smoothedYaw, 0f);

        // Waist height as a fraction of how tall the player's head is above the floor.
        float floorY = rig.position.y;
        float waistY = floorY + (cam.position.y - floorY) * waistHeightFraction;

        // Directly under the head horizontally, at waist height, plus the offset rotated by yaw.
        Vector3 basePos = new Vector3(cam.position.x, waistY, cam.position.z);
        transform.SetPositionAndRotation(basePos + yaw * offset, yaw);
    }
}