using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class TankCommander : NetworkBehaviour
{
    public NetcodeTankCrew tankCrew;

    [Header("Camera Components")]
    public Transform citv;
    public Camera citvCamera;

    [Header("Camera Settings")]
    public float mouseSensitivity = 0.15f;
    public float minElevation = -15f;
    public float maxElevation = 45f;

    [Header("Zoom Settings")]
    public float wideFOV = 60f;
    public float narrowFOV = 15f;
    public float zoomSpeed = 5f;

    private float yaw;
    private float pitch;

    private Quaternion citvStart;
    private Quaternion cameraStart;

    void Start()
    {
        citvStart = citv.localRotation;
        cameraStart = citvCamera.transform.localRotation;
    }

    void Update()
    {
        if (!IsSpawned || !IsClient)
            return;

        if (tankCrew.commanderID.Value !=
            NetworkManager.LocalClientId)
            return;

        if (Mouse.current == null)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        yaw += mouse.x * mouseSensitivity;
        pitch -= mouse.y * mouseSensitivity;

        pitch = Mathf.Clamp(
            pitch, -maxElevation, -minElevation);

        citv.localRotation = citvStart *
            Quaternion.Euler(0, yaw, 0);

        citvCamera.transform.localRotation = cameraStart *
            Quaternion.Euler(pitch, 0, 0);

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0)
        {
            citvCamera.fieldOfView = Mathf.Clamp(
                citvCamera.fieldOfView -
                Mathf.Sign(scroll) * zoomSpeed,
                narrowFOV,
                wideFOV);
        }
    }
}