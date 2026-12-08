using UnityEngine;

/// <summary>
/// Stores player-facing settings that must survive scene changes and restarts.
/// </summary>
public static class GameplaySettings
{
    private const string CameraZoomKey = "CameraZoom";
    private const string AimSensitivityKey = "AimSensitivity";

    public const float MinCameraZoom = 3f;
    public const float MaxCameraZoom = 8f;
    public const float DefaultCameraZoom = 5f;

    public const float MinAimSensitivity = 0.25f;
    public const float MaxAimSensitivity = 2f;
    public const float DefaultAimSensitivity = 1f;

    public static float CameraZoom => Mathf.Clamp(
        PlayerPrefs.GetFloat(CameraZoomKey, DefaultCameraZoom),
        MinCameraZoom,
        MaxCameraZoom);

    public static float AimSensitivity => Mathf.Clamp(
        PlayerPrefs.GetFloat(AimSensitivityKey, DefaultAimSensitivity),
        MinAimSensitivity,
        MaxAimSensitivity);

    public static void SaveCameraZoom(float value)
    {
        PlayerPrefs.SetFloat(
            CameraZoomKey,
            Mathf.Clamp(value, MinCameraZoom, MaxCameraZoom));
        PlayerPrefs.Save();
    }

    public static void SaveAimSensitivity(float value)
    {
        PlayerPrefs.SetFloat(
            AimSensitivityKey,
            Mathf.Clamp(value, MinAimSensitivity, MaxAimSensitivity));
        PlayerPrefs.Save();
    }
}
