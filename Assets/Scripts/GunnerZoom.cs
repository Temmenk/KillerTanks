using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GunnerZoom : MonoBehaviour
{
    [Header("Optical Zoom")]
    public float wideFocalLength = 68f;
    public float narrowFocalLength = 227f;

    [Header("HUD")]
    public TMP_Text zoomIndicator;

    private Camera gunnerCamera;
    private bool zoomedIn = false;

    void Awake()
    {
        gunnerCamera = GetComponent<Camera>();
        gunnerCamera.usePhysicalProperties = true;

        UpdateZoom();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            zoomedIn = !zoomedIn;
            UpdateZoom();
        }
    }

    void UpdateZoom()
    {
        gunnerCamera.focalLength = zoomedIn
            ? narrowFocalLength : wideFocalLength;

        if (zoomIndicator != null)
        {
            zoomIndicator.text = zoomedIn ? "10X" : "3X";
        }
    }
}