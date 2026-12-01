using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankTurret : MonoBehaviourPun
{
    public TankCrew tankCrew;

    [Header("Turret Components")]
    public Transform turret;
    public Transform gunPivot;

    [Header("Turret Settings")]
    public float traverseSpeed = 90f;
    public float elevationSpeed = 30f;

    public float minElevation = -10f;
    public float maxElevation = 20f;

    [Header("Virtual Joystick")]
    public float mouseSensitivity = 0.01f;
    public float deadzone = 0.05f;

    [Header("Network Settings")]
    public float syncRate = 0.05f;

    private Vector2 joystick;

    private float turretAngle;
    private float gunAngle;

    private Quaternion turretStart;
    private Quaternion gunStart;

    private float nextSyncTime;

    void Start()
    {
        turretStart = turret.localRotation;
        gunStart = gunPivot.localRotation;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (tankCrew.gunnerID ==
            PhotonNetwork.LocalPlayer.ActorNumber)
        {
            HandleInput();
        }
        else
        {
            joystick = Vector2.zero;
        }

        
    }
    void LateUpdate()
    {
        if (!PhotonNetwork.InRoom)
            return;

        ApplyRotation();
    }

    void HandleInput()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        // Move the virtual joystick
        joystick += mouse * mouseSensitivity;

        joystick.x = Mathf.Clamp(joystick.x, -1f, 1f);
        joystick.y = Mathf.Clamp(joystick.y, -1f, 1f);

        // Recenter joystick
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            joystick = Vector2.zero;
        }

        float horizontal = joystick.x;
        float vertical = joystick.y;

        // Ignore small inputs
        if (Mathf.Abs(horizontal) < deadzone)
            horizontal = 0f;

        if (Mathf.Abs(vertical) < deadzone)
            vertical = 0f;

        // Rotate based on joystick position
        turretAngle += horizontal *
            traverseSpeed * Time.deltaTime;

        gunAngle -= vertical *
            elevationSpeed * Time.deltaTime;

        turretAngle = Mathf.Repeat(turretAngle, 360f);

        gunAngle = Mathf.Clamp(
            gunAngle, -maxElevation, -minElevation
        );

        // Multiplayer synchronization
        if (Time.time >= nextSyncTime)
        {
            photonView.RPC(
                nameof(SyncTurret),
                RpcTarget.Others,
                turretAngle,
                gunAngle
            );

            nextSyncTime = Time.time + syncRate;
        }
    }

    [PunRPC]
    void SyncTurret(float traverse, float elevation,
                    PhotonMessageInfo info)
    {
        if (info.Sender.ActorNumber != tankCrew.gunnerID)
            return;

        turretAngle = traverse;

        gunAngle = Mathf.Clamp(
            elevation, -maxElevation, -minElevation
        );
    }

    void ApplyRotation()
    {
        turret.localRotation = turretStart *
            Quaternion.Euler(0, turretAngle, 0);

        gunPivot.localRotation = gunStart *
            Quaternion.Euler(gunAngle, 0, 0);
    }
}