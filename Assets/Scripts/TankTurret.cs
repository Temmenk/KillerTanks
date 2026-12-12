using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class TankTurret : NetworkBehaviour
{
    [Header("References")]
    public NetcodeTankCrew tankCrew;
    public Transform gunnerSight;
    public Transform turret;
    public Transform gunPivot;

    [Header("Animation Settings")]
    public float minElevation = -10f;
    public float maxElevation = 20f;
    public float animationSpeed = 60f;
    public float smoothSpeed = 10f;
    public float syncRate = 0.05f;

    private Quaternion turretStart;
    private Quaternion gunStart;

    private float nextSyncTime;

    private NetworkVariable<float> traverse = new(0f);
    private NetworkVariable<float> elevation = new(0f);

    void Awake()
    {
        if (turret != null)
            turretStart = turret.localRotation;

        if (gunPivot != null)
            gunStart = gunPivot.localRotation;
    }

    void Update()
    {
        if (!IsSpawned)
            return;

        if (IsClient && tankCrew != null &&
            tankCrew.gunnerID.Value ==
            NetworkManager.LocalClientId)
        {
            ReadAnimationInput();
        }

        SetAnimationPose(
            traverse.Value,
            elevation.Value);
    }

    void ReadAnimationInput()
    {
        if (Keyboard.current == null)
            return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
            horizontal -= 1f;

        if (Keyboard.current.rightArrowKey.isPressed)
            horizontal += 1f;

        if (Keyboard.current.upArrowKey.isPressed)
            vertical += 1f;

        if (Keyboard.current.downArrowKey.isPressed)
            vertical -= 1f;

        if (Time.time >= nextSyncTime)
        {
            UpdateAnimationRpc(horizontal, vertical);
            nextSyncTime = Time.time + syncRate;
        }
    }

    [Rpc(SendTo.Server,
        InvokePermission = RpcInvokePermission.Everyone)]
    void UpdateAnimationRpc(
        float horizontal,
        float vertical,
        RpcParams rpcParams = default)
    {
        if (tankCrew == null ||
            rpcParams.Receive.SenderClientId !=
            tankCrew.gunnerID.Value)
            return;

        traverse.Value = Mathf.Repeat(
            traverse.Value +
            Mathf.Clamp(horizontal, -1f, 1f) *
            animationSpeed * syncRate,
            360f);

        elevation.Value = Mathf.Clamp(
            elevation.Value +
            Mathf.Clamp(vertical, -1f, 1f) *
            animationSpeed * syncRate,
            minElevation,
            maxElevation);
    }

    public void SetAnimationPose(
        float traverseAngle,
        float elevationAngle)
    {
        if (turret != null)
        {
            Quaternion target =
                turretStart *
                Quaternion.Euler(0f, traverseAngle, 0f);

            turret.localRotation = Quaternion.Slerp(
                turret.localRotation,
                target,
                smoothSpeed * Time.deltaTime);
        }

        if (gunPivot != null)
        {
            Quaternion target =
                gunStart *
                Quaternion.Euler(-elevationAngle, 0f, 0f);

            gunPivot.localRotation = Quaternion.Slerp(
                gunPivot.localRotation,
                target,
                smoothSpeed * Time.deltaTime);
        }
    }
}