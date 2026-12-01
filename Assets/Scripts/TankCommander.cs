using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankCommander : MonoBehaviourPun
{
    public TankCrew tankCrew;

    [Header("CITV Components")]
    public Transform citv;
    public Camera citvCamera;

    [Header("CITV Settings")]
    public float traverseSpeed = 60f;
    public float elevationSpeed = 30f;
    public float mouseSensitivity = 0.15f;

    public float minElevation = -15f;
    public float maxElevation = 45f;

    [Header("Zoom Settings")]
    public float wideFOV = 60f;
    public float narrowFOV = 15f;
    public float zoomSpeed = 5f;

    [Header("Network Settings")]
    public float syncRate = 0.05f;

    private float traverseAngle;
    private float elevationAngle;
    private float nextSyncTime;

    private Quaternion citvStart;
    private Quaternion cameraStart;

    void Start()
    {
        citvStart = citv.localRotation;
        cameraStart = citvCamera.transform.localRotation;
    }

    void Update()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (tankCrew.commanderID ==
            PhotonNetwork.LocalPlayer.ActorNumber)
        {
            HandleInput();
        }

        ApplyRotation();
    }

    void HandleInput()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        float maxTraverse = traverseSpeed * Time.deltaTime;
        float maxElevate = elevationSpeed * Time.deltaTime;

        traverseAngle += Mathf.Clamp(
            mouse.x * mouseSensitivity,
            -maxTraverse,
            maxTraverse
        );

        elevationAngle += Mathf.Clamp(
            -mouse.y * mouseSensitivity,
            -maxElevate,
            maxElevate
        );

        traverseAngle = Mathf.Repeat(traverseAngle, 360f);

        elevationAngle = Mathf.Clamp(
            elevationAngle,
            -maxElevation,
            -minElevation
        );

        // Mouse wheel zoom
        float scroll = Mouse.current.scroll.ReadValue().y;

        citvCamera.fieldOfView = Mathf.Clamp(
            citvCamera.fieldOfView -
            Mathf.Sign(scroll) * zoomSpeed *
            (scroll != 0 ? 1f : 0f),
            narrowFOV,
            wideFOV
        );

        // Synchronize CITV rotation
        if (Time.time >= nextSyncTime)
        {
            photonView.RPC(
                nameof(SyncCITV),
                RpcTarget.Others,
                traverseAngle,
                elevationAngle
            );

            nextSyncTime = Time.time + syncRate;
        }
    }

    [PunRPC]
    void SyncCITV(float traverse, float elevation,
                  PhotonMessageInfo info)
    {
        if (info.Sender.ActorNumber != tankCrew.commanderID)
            return;

        traverseAngle = traverse;

        elevationAngle = Mathf.Clamp(
            elevation,
            -maxElevation,
            -minElevation
        );
    }

    void ApplyRotation()
    {
        citv.localRotation = citvStart *
            Quaternion.Euler(0, traverseAngle, 0);

        citvCamera.transform.localRotation = cameraStart *
            Quaternion.Euler(elevationAngle, 0, 0);
    }
}