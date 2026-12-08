using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects the settings sliders in a menu to saved gameplay settings.
/// Name the slider objects "slider_sensitivity" and "slider_zoom".
/// </summary>
public class SettingsMenuController : MonoBehaviour
{
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider zoomSlider;

    private void Awake()
    {
        if (sensitivitySlider == null)
            sensitivitySlider = FindSlider("slider_sensitivity");

        if (zoomSlider == null)
            zoomSlider = FindSlider("slider_zoom");
    }

    private void OnEnable()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.minValue = GameplaySettings.MinAimSensitivity;
            sensitivitySlider.maxValue = GameplaySettings.MaxAimSensitivity;
            sensitivitySlider.SetValueWithoutNotify(GameplaySettings.AimSensitivity);
            sensitivitySlider.onValueChanged.AddListener(
                GameplaySettings.SaveAimSensitivity);
        }

        if (zoomSlider != null)
        {
            zoomSlider.minValue = GameplaySettings.MinCameraZoom;
            zoomSlider.maxValue = GameplaySettings.MaxCameraZoom;
            zoomSlider.SetValueWithoutNotify(GameplaySettings.CameraZoom);
            zoomSlider.onValueChanged.AddListener(SetCameraZoom);
        }
    }

    private void OnDisable()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.onValueChanged.RemoveListener(
                GameplaySettings.SaveAimSensitivity);
        }

        if (zoomSlider != null)
            zoomSlider.onValueChanged.RemoveListener(SetCameraZoom);
    }

    private Slider FindSlider(string objectName)
    {
        Slider[] sliders = GetComponentsInChildren<Slider>(true);

        foreach (Slider slider in sliders)
        {
            if (slider.gameObject.name == objectName)
                return slider;
        }

        return null;
    }

    private void SetCameraZoom(float value)
    {
        CameraZoomSettings cameraSettings =
            FindAnyObjectByType<CameraZoomSettings>();

        if (cameraSettings != null)
            cameraSettings.SetZoom(value);
        else
            GameplaySettings.SaveCameraZoom(value);
    }
}
