using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class TankDriver : NetworkBehaviour
{
    public NetcodeTankCrew tankCrew;
    public Rigidbody rb;

    [Header("Driving Settings")]
    public float forwardSpeed = 15f;
    public float reverseSpeed = 5f;
    public float turnSpeed = 30f;
    public float acceleration = 3f;
    public float braking = 6f;
    public float brakeStrength = 20f;
    private bool brakeInput;

    private float moveInput;
    private float turnInput;
    private float currentSpeed;

    private float nextSyncTime;
    private float lastInputTime;

    private ulong inputDriverID = ulong.MaxValue;

    void Update()
    {
        if (!IsSpawned || !IsClient)
            return;

        if (tankCrew.driverID.Value !=
            NetworkManager.LocalClientId)
            return;

        if (Keyboard.current == null)
            return;

        float move = 0f;
        float turn = 0f;

        if (Keyboard.current.wKey.isPressed)
            move += 1f;

        if (Keyboard.current.sKey.isPressed)
            move -= 1f;

        if (Keyboard.current.aKey.isPressed)
            turn -= 1f;

        if (Keyboard.current.dKey.isPressed)
            turn += 1f;

        bool brake = Keyboard.current.spaceKey.isPressed;

        if (Time.time >= nextSyncTime)
        {
            SubmitInputRpc(move, turn, brake);
            nextSyncTime = Time.time + 0.05f;
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void SubmitInputRpc(float move, float turn,
                    bool brake,
                    RpcParams rpcParams = default)
    {
        ulong sender = rpcParams.Receive.SenderClientId;

        if (sender != tankCrew.driverID.Value)
            return;

        moveInput = Mathf.Clamp(move, -1f, 1f);
        turnInput = Mathf.Clamp(turn, -1f, 1f);
        brakeInput = brake;

        inputDriverID = sender;
        lastInputTime = Time.time;
    }

    void FixedUpdate()
    {
        if (!IsSpawned || !IsServer)
            return;

        if (tankCrew.driverID.Value == ulong.MaxValue ||
            inputDriverID != tankCrew.driverID.Value ||
            Time.time - lastInputTime > 0.5f)
        {
            moveInput = 0f;
            turnInput = 0f;
            brakeInput = false;
        }

        float targetSpeed = moveInput >= 0f
    ? moveInput * forwardSpeed
    : moveInput * reverseSpeed;

        float rate = moveInput == 0f
            ? braking
            : acceleration;

        if (brakeInput)
        {
            targetSpeed = 0f;
            rate = brakeStrength;
        }
        ;

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            rate * Time.fixedDeltaTime);

        rb.MovePosition(
            rb.position +
            transform.forward * currentSpeed *
            Time.fixedDeltaTime);

        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(
                0f,
                turnInput * turnSpeed *
                Time.fixedDeltaTime,
                0f));
    }
}