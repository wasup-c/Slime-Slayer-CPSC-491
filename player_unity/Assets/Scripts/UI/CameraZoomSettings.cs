using Unity.Cinemachine;
using UnityEngine;

public class CameraZoomSettings : MonoBehaviour
{
    [Header("Camera")]
    [Tooltip("Assign the Cinemachine camera on this object when the scene uses Cinemachine.")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [Tooltip("Used when the scene does not use a Cinemachine camera.")]
    [SerializeField] private Camera targetCamera;

    private void Awake()
    {
        if (virtualCamera == null)
            virtualCamera = GetComponent<CinemachineCamera>();

        if (targetCamera == null)
            targetCamera = GetComponent<Camera>();
    }

    private void Start()
    {
        SetZoom(GameplaySettings.CameraZoom, saveSetting: false);
    }

    public void SetZoom(float zoom)
    {
        SetZoom(zoom, saveSetting: true);
    }

    private void SetZoom(float zoom, bool saveSetting)
    {
        zoom = Mathf.Clamp(
            zoom,
            GameplaySettings.MinCameraZoom,
            GameplaySettings.MaxCameraZoom);

        if (saveSetting)
            GameplaySettings.SaveCameraZoom(zoom);

        if (virtualCamera != null)
        {
            LensSettings lens = virtualCamera.Lens;
            lens.OrthographicSize = zoom;
            virtualCamera.Lens = lens;
            return;
        }

        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null)
            targetCamera.orthographicSize = zoom;
    }
}
