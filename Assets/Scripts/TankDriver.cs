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

    [Header("Terrain Following")]
    public Transform frontLeft;
    public Transform frontRight;
    public Transform rearLeft;
    public Transform rearRight;

    [Header("Distributed Ground Detection")]
    public TankSuspension suspension;
    public float maxHullTilt = 45f;
    public float allowedCompression = 0.15f;

    private Vector3[] wheelOffsets;

    public LayerMask groundLayer;
    public float groundClearance = 0.2f;
    public float groundFollowSpeed = 8f;
    public float rotationSmoothness = 5f;

    private bool brakeInput;

    private float moveInput;
    private float turnInput;
    private float currentSpeed;

    private float nextSyncTime;
    private float lastInputTime;
    private float headingAngle;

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

        headingAngle += turnInput * turnSpeed *
     Time.fixedDeltaTime;

        Quaternion heading = Quaternion.Euler(
            0f, headingAngle, 0f);

        Vector3 direction = heading * Vector3.forward;

        Vector3 nextPosition = rb.position +
            direction * currentSpeed * Time.fixedDeltaTime;

        FollowTerrain(nextPosition, heading);
    }
    bool GetGroundPoint(Vector3 point, out Vector3 ground)
    {
        Vector3 origin = point + Vector3.up * 5f;

        if (Physics.Raycast(origin, Vector3.down,
            out RaycastHit hit, 15f, groundLayer))
        {
            ground = hit.point;
            return true;
        }

        ground = point;
        return false;
    }

    void FollowTerrain(Vector3 position, Quaternion rotation)
    {
        if (wheelOffsets == null || wheelOffsets.Length == 0)
            return;

        Vector3 normalSum = Vector3.zero;
        float highestRequiredHeight = float.NegativeInfinity;

        int contacts = 0;

        Quaternion heading = rotation;

        // Calculate the average terrain normal.
        foreach (Vector3 offset in wheelOffsets)
        {
            Vector3 sample = position + heading * offset;

            Vector3 origin = sample + Vector3.up * 5f;

            if (Physics.Raycast(origin, Vector3.down,
                out RaycastHit hit, 15f, groundLayer,
                QueryTriggerInteraction.Ignore))
            {
                normalSum += hit.normal;
                contacts++;
            }
        }

        if (contacts == 0)
            return;

        Vector3 normal = normalSum.normalized;

        normal = Vector3.RotateTowards(
            Vector3.up,
            normal,
            maxHullTilt * Mathf.Deg2Rad,
            0f);

        Vector3 forward = Vector3.ProjectOnPlane(
            heading * Vector3.forward, normal).normalized;

        Quaternion targetRotation =
            Quaternion.LookRotation(forward, normal);

        rotation = Quaternion.Slerp(
    rb.rotation,
    targetRotation,
    rotationSmoothness * Time.fixedDeltaTime);

        // Calculate the height required by each wheel.
        foreach (Vector3 offset in wheelOffsets)
        {
            Vector3 rotatedOffset = rotation * offset;

            Vector3 sample = position + rotatedOffset;

            if (Physics.Raycast(
                sample + Vector3.up * 5f,
                Vector3.down,
                out RaycastHit hit,
                15f,
                groundLayer,
                QueryTriggerInteraction.Ignore))
            {
                float requiredHeight =
                    hit.point.y +
                    suspension.wheelRadius -
                    rotatedOffset.y -
                    allowedCompression;

                highestRequiredHeight = Mathf.Max(
                    highestRequiredHeight,
                    requiredHeight);
            }
        }

        if (!float.IsNegativeInfinity(highestRequiredHeight))
        {
            position.y = Mathf.Lerp(
                rb.position.y,
                highestRequiredHeight,
                groundFollowSpeed * Time.fixedDeltaTime);
        }

        rb.MovePosition(position);
        rb.MoveRotation(rotation);
    }
    void Start()
    {
        headingAngle = rb.rotation.eulerAngles.y;
        int leftCount = suspension.leftWheels.Length;
        int rightCount = suspension.rightWheels.Length;

        wheelOffsets = new Vector3[leftCount + rightCount];

        int index = 0;

        foreach (Transform wheel in suspension.leftWheels)
        {
            wheelOffsets[index++] =
                Quaternion.Inverse(rb.rotation) *
                (wheel.position - rb.position);
        }

        foreach (Transform wheel in suspension.rightWheels)
        {
            wheelOffsets[index++] =
                Quaternion.Inverse(rb.rotation) *
                (wheel.position - rb.position);
        }
    }
}