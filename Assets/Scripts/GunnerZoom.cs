using UnityEngine;
using UnityEngine.InputSystem;

public class GunnerZoom : MonoBehaviour
{
    [Header("Optical Zoom")]
    public float wideFocalLength = 68f;
    public float narrowFocalLength = 227f;

    private Camera gunnerCamera;
    private bool zoomedIn = false;

    void Awake()
    {
        gunnerCamera = GetComponent<Camera>();

        gunnerCamera.usePhysicalProperties = true;
        gunnerCamera.focalLength = wideFocalLength;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            zoomedIn = !zoomedIn;

            gunnerCamera.focalLength = zoomedIn
                ? narrowFocalLength
                : wideFocalLength;
        }
    }
}