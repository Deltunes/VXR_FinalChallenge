using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public sealed class StorePlayerSetup : MonoBehaviour
{
    [SerializeField] GameObject rigPrefab;
    [SerializeField] GameObject previewCamera;

    void Awake()
    {
        if (FindFirstObjectByType<XRInteractionManager>() == null)
            new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();

        XROrigin[] origins = FindObjectsByType<XROrigin>(FindObjectsSortMode.None);
        foreach (var origin in origins)
        {
            if (origin.Camera == null || !origin.Camera.isActiveAndEnabled) continue;
            previewCamera.SetActive(false);
            return;
        }

        Instantiate(rigPrefab, transform.position, transform.rotation);
        previewCamera.SetActive(false);
    }
}
