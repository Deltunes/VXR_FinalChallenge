using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;

[RequireComponent(typeof(XROrigin))]
public class RecenterVROrigin : MonoBehaviour
{
    [Tooltip("Empty Transform marking the exact spawn position and forward direction.")]
    public Transform spawnTarget;

    private XROrigin xrOrigin;

    private void Start()
    {
        xrOrigin = GetComponent<XROrigin>();
        // Wait one frame for OpenXR headset tracking to initialize
        StartCoroutine(RecenterAfterTrackingInit());
    }

    private IEnumerator RecenterAfterTrackingInit()
    {
        yield return null;

        if (spawnTarget == null || xrOrigin == null) yield break;

        // Match the forward facing direction (Y-axis rotation only)
        xrOrigin.MatchOriginUpCameraForward(spawnTarget.up, spawnTarget.forward);

        // Move the rig so the camera lands directly on the spawnTarget
        Vector3 targetCameraPos = spawnTarget.position;
        targetCameraPos.y += xrOrigin.CameraInOriginSpaceHeight;
        xrOrigin.MoveCameraToWorldLocation(targetCameraPos);
    }
}