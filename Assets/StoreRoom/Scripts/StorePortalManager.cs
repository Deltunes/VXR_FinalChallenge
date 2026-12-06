using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR;

// StorePortalManager.cs
// ONE instance in the scene. Every frame, just before the VR camera renders,
// it renders what each visible doorway should show (once per eye) into that doorway's textures.
public class StorePortalManager : MonoBehaviour
{
    public Camera portalCam;   // the single shared, disabled camera used to render portal views
    public StorePortal[] portals;   // every portal in the scene

    // StorePortal textures are a fraction of the eye resolution. Lower = faster, blurrier.
    [Range(0.3f, 1f)] public float resolutionScale = 0.7f;

    Camera mainCam; // the player's VR camera

    public RenderTextureFormat rtFormat = RenderTextureFormat.Default;
    public RenderTextureReadWrite rtColorSpace = RenderTextureReadWrite.Default;

    // Subscribe/unsubscribe to the "a camera is about to render" event.
    // Always pair these: it's a static event, so forgetting to unsubscribe causes errors.
    void OnEnable()  => RenderPipelineManager.beginCameraRendering += OnBeginCamera;
    void OnDisable() => RenderPipelineManager.beginCameraRendering -= OnBeginCamera;

    // Called by Unity right before ANY camera renders.
    void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
    {
        // Find the VR camera once (it's tagged MainCamera).
        if (mainCam == null) mainCam = Camera.main;

        // Ignore every camera except the player's. This also prevents infinite recursion,
        // because rendering the portal camera below triggers this same event.
        if (cam != mainCam || portalCam == null) return;

        foreach (var p in portals)
        {
            // Skip portals with no link, or that the player can't currently see.
            if (p == null || p.linkedPortal == null || p.surface == null ||
                Vector3.Dot(cam.transform.position - p.transform.position, p.transform.forward) <= 0 ||
                !IsVisible(cam, p)) continue;

            EnsureRTs(cam, p);

            // Render the view separately for each eye so parallax and depth are correct.
            RenderEye(cam, p, Camera.StereoscopicEye.Left,  p.leftRT);
            if (cam.stereoEnabled)
                RenderEye(cam, p, Camera.StereoscopicEye.Right, p.rightRT);
        }
    }

    // Is the doorway inside either eye's view frustum? If not, don't waste time rendering it.
    bool IsVisible(Camera cam, StorePortal p)
    {
        if (!cam.stereoEnabled)
            return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(cam), p.surface.bounds);

        foreach (var eye in new[] { Camera.StereoscopicEye.Left, Camera.StereoscopicEye.Right })
        {
            // Projection * view = the matrix that defines what this eye can see.
            // CalculateFrustumPlanes turns that into six planes forming the view volume.
            var planes = GeometryUtility.CalculateFrustumPlanes(
                cam.GetStereoProjectionMatrix(eye) * cam.GetStereoViewMatrix(eye));

            // Does the doorway's bounding box overlap that volume?
            if (GeometryUtility.TestPlanesAABB(planes, p.surface.bounds)) return true;
        }
        return false;
    }

    void EnsureRTs(Camera cam, StorePortal p)
    {
        if (p.leftRT != null) return;

        int w = Mathf.Max(1, Mathf.RoundToInt((cam.stereoEnabled ? XRSettings.eyeTextureWidth : cam.pixelWidth) * resolutionScale));
        int h = Mathf.Max(1, Mathf.RoundToInt((cam.stereoEnabled ? XRSettings.eyeTextureHeight : cam.pixelHeight) * resolutionScale));

        // Format and color space now come from the inspector so you can try combinations.
        p.leftRT = new RenderTexture(w, h, 24, rtFormat, rtColorSpace);
        if (cam.stereoEnabled) p.rightRT = new RenderTexture(w, h, 24, rtFormat, rtColorSpace);

        var properties = new MaterialPropertyBlock();
        p.surface.GetPropertyBlock(properties);
        properties.SetTexture("_LeftTex", p.leftRT);
        properties.SetTexture("_RightTex", p.rightRT != null ? p.rightRT : p.leftRT);
        p.surface.SetPropertyBlock(properties);
    }

    // Render the view through 'entry' for ONE eye into 'rt'.
    // The idea: place a virtual camera where this eye would be if the exit doorway were
    // the one being looked through, then render the world from there.
    void RenderEye(Camera main, StorePortal entry, Camera.StereoscopicEye eye, RenderTexture rt)
    {
        Transform en = entry.transform;
        Transform ex = entry.linkedPortal.transform;

        Matrix4x4 view = main.stereoEnabled ? main.GetStereoViewMatrix(eye) : main.worldToCameraMatrix;
        Matrix4x4 proj = main.stereoEnabled ? main.GetStereoProjectionMatrix(eye) : main.projectionMatrix;

        Matrix4x4 m = ex.localToWorldMatrix
                    * Matrix4x4.Rotate(Quaternion.Euler(0, 180, 0))
                    * en.worldToLocalMatrix;
        Matrix4x4 vv = view * m.inverse;

        // NEW: move the camera's Transform to where the virtual eye actually is,
        // so shadows, LOD and culling are computed from the right place.
        // A view matrix looks down -Z while a Unity transform looks down +Z, hence the Z flip.
        Matrix4x4 camToWorld = vv.inverse * Matrix4x4.Scale(new Vector3(1, 1, -1));
        portalCam.transform.SetPositionAndRotation(
            camToWorld.GetPosition(),
            Quaternion.LookRotation(camToWorld.GetColumn(2), camToWorld.GetColumn(1)));

        // Set the matrices AFTER moving the transform, so they aren't overwritten.
        portalCam.worldToCameraMatrix = vv;
        portalCam.projectionMatrix = proj;

        Vector3 pos = vv.MultiplyPoint(ex.position);
        Vector3 nrm = vv.MultiplyVector(ex.forward).normalized;
        var plane = new Vector4(nrm.x, nrm.y, nrm.z, -Vector3.Dot(pos, nrm));
        portalCam.projectionMatrix = portalCam.CalculateObliqueMatrix(plane);

        var req = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
        if (RenderPipeline.SupportsRenderRequest(portalCam, req))
            RenderPipeline.SubmitRenderRequest(portalCam, req);
    }
}
