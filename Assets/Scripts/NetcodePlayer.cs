using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;
using UnityEngine.InputSystem;
using StarterAssets;

public class NetcodePlayer : NetworkBehaviour
{
    public Transform cameraTarget;

    public NetworkVariable<bool> mounted = new(false);

    public bool IsMounted => mounted.Value;

    private NetcodeTankCrew currentTank;
    private Transform currentSeat;

    public override void OnNetworkSpawn()
    {
        mounted.OnValueChanged += OnMountedChanged;

        SetInfantryControls(IsOwner && !IsMounted);
        SetMeshVisibility(!IsMounted);

        if (!IsOwner)
            return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SetupCamera();
    }

    public override void OnNetworkDespawn()
    {
        mounted.OnValueChanged -= OnMountedChanged;
    }

    void Update()
    {
        if (!IsOwner || !IsMounted)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (currentTank != null)
                currentTank.RequestExit();
        }
    }

    void LateUpdate()
    {
        if (!IsOwner || !IsMounted || currentSeat == null)
            return;

        transform.position = currentSeat.position;
        transform.rotation = currentSeat.rotation;
    }

    public void MountPlayer(NetcodeTankCrew tank, int seat)
    {
        if (!IsServer)
            return;

        mounted.Value = true;

        MountClientRpc(
            new NetworkObjectReference(tank.NetworkObject),
            seat);
    }

    [Rpc(SendTo.Owner)]
    void MountClientRpc(
        NetworkObjectReference tankReference, int seat)
    {
        if (!tankReference.TryGet(out NetworkObject tankObject))
            return;

        currentTank =
            tankObject.GetComponent<NetcodeTankCrew>();

        currentSeat = currentTank.GetSeat(seat);

        SetInfantryControls(false);

        transform.position = currentSeat.position;
        transform.rotation = currentSeat.rotation;

        currentTank.EnableCrewCamera(seat);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void DismountPlayer(Vector3 exitPosition)
    {
        if (!IsServer)
            return;

        mounted.Value = false;

        DismountClientRpc(exitPosition);
    }

    [Rpc(SendTo.Owner)]
    void DismountClientRpc(Vector3 exitPosition)
    {
        SetInfantryControls(false);

        transform.position = exitPosition;

        if (currentTank != null)
            currentTank.EnableInfantryCamera();

        currentTank = null;
        currentSeat = null;

        SetInfantryControls(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnMountedChanged(bool previous, bool current)
    {
        SetMeshVisibility(!current);

        if (IsOwner && current)
            SetInfantryControls(false);
    }

    void SetupCamera()
    {
        CinemachineCamera followCamera =
            FindAnyObjectByType<CinemachineCamera>();

        if (followCamera != null)
            followCamera.Follow = cameraTarget;
    }

    void SetInfantryControls(bool state)
    {
        GetComponent<PlayerInput>().enabled = state;
        GetComponent<ThirdPersonController>().enabled = state;
        GetComponent<StarterAssetsInputs>().enabled = state;
        GetComponent<CharacterController>().enabled = state;
    }

    void SetMeshVisibility(bool visible)
    {
        foreach (SkinnedMeshRenderer mesh in
            GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            mesh.enabled = visible;
        }
    }
}