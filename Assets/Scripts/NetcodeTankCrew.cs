using UnityEngine;
using Unity.Netcode;

public class NetcodeTankCrew : NetworkBehaviour
{
    public enum CrewPosition
    {
        Driver,
        Gunner,
        Commander
    }

    public const ulong EmptySeat = ulong.MaxValue;

    [Header("Crew Positions")]
    public Transform driverSeat;
    public Transform gunnerSeat;
    public Transform commanderSeat;
    public Transform exitPoint;

    [Header("Crew Cameras")]
    public Camera driverCamera;
    public Camera gunnerCamera;
    public Camera commanderCamera;
    public Camera infantryCamera;

    [Header("Crew UI")]
    public GameObject crewSelectionPanel;

    [Header("Interaction")]
    public float interactionDistance = 8f;

    public NetworkVariable<ulong> driverID = new(EmptySeat);
    public NetworkVariable<ulong> gunnerID = new(EmptySeat);
    public NetworkVariable<ulong> commanderID = new(EmptySeat);

    public override void OnNetworkSpawn()
    {
        DisableCrewCameras();

        if (IsServer)
        {
            NetworkManager.OnClientDisconnectCallback
                += ReleaseSeat;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager != null)
        {
            NetworkManager.OnClientDisconnectCallback
                -= ReleaseSeat;
        }
    }

    public bool IsSeatAvailable(CrewPosition seat)
    {
        switch (seat)
        {
            case CrewPosition.Driver:
                return driverID.Value == EmptySeat;

            case CrewPosition.Gunner:
                return gunnerID.Value == EmptySeat;

            case CrewPosition.Commander:
                return commanderID.Value == EmptySeat;

            default:
                return false;
        }
    }

    public void RequestSeat(int seat)
    {
        if (!IsSpawned)
            return;

        ReserveSeatRpc(seat);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void ReserveSeatRpc(int seat, RpcParams rpcParams = default)
    {
        ulong clientID = rpcParams.Receive.SenderClientId;

        if (!IsSeatAvailable((CrewPosition)seat))
            return;

        if (!NetworkManager.ConnectedClients
            .TryGetValue(clientID, out var client))
            return;

        if (client.PlayerObject == null)
            return;

        NetcodePlayer player =
            client.PlayerObject.GetComponent<NetcodePlayer>();

        if (player == null || player.IsMounted)
            return;

        if (Vector3.Distance(
            player.transform.position,
            transform.position) > interactionDistance)
            return;

        switch ((CrewPosition)seat)
        {
            case CrewPosition.Driver:
                driverID.Value = clientID;
                break;

            case CrewPosition.Gunner:
                gunnerID.Value = clientID;
                break;

            case CrewPosition.Commander:
                commanderID.Value = clientID;
                break;
        }

        player.MountPlayer(this, seat);
    }

    public void RequestExit()
    {
        ExitSeatRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void ExitSeatRpc(RpcParams rpcParams = default)
    {
        ulong clientID = rpcParams.Receive.SenderClientId;

        if (!HasCrewMember(clientID))
            return;

        ReleaseSeat(clientID);

        if (NetworkManager.ConnectedClients
            .TryGetValue(clientID, out var client))
        {
            if (client.PlayerObject != null)
            {
                NetcodePlayer player =
                    client.PlayerObject.GetComponent<NetcodePlayer>();

                if (player != null)
                    player.DismountPlayer(exitPoint.position);
            }
        }
    }

    public bool HasCrewMember(ulong clientID)
    {
        return driverID.Value == clientID ||
               gunnerID.Value == clientID ||
               commanderID.Value == clientID;
    }

    void ReleaseSeat(ulong clientID)
    {
        if (driverID.Value == clientID)
            driverID.Value = EmptySeat;

        if (gunnerID.Value == clientID)
            gunnerID.Value = EmptySeat;

        if (commanderID.Value == clientID)
            commanderID.Value = EmptySeat;
    }

    public Transform GetSeat(int seat)
    {
        switch ((CrewPosition)seat)
        {
            case CrewPosition.Driver:
                return driverSeat;

            case CrewPosition.Gunner:
                return gunnerSeat;

            case CrewPosition.Commander:
                return commanderSeat;

            default:
                return null;
        }
    }

    public void EnableCrewCamera(int seat)
    {
        DisableCrewCameras();

        infantryCamera.gameObject.SetActive(false);
        crewSelectionPanel.SetActive(false);

        switch ((CrewPosition)seat)
        {
            case CrewPosition.Driver:
                driverCamera.gameObject.SetActive(true);
                break;

            case CrewPosition.Gunner:
                gunnerCamera.gameObject.SetActive(true);
                break;

            case CrewPosition.Commander:
                commanderCamera.gameObject.SetActive(true);
                break;
        }
    }

    public void EnableInfantryCamera()
    {
        DisableCrewCameras();
        infantryCamera.gameObject.SetActive(true);
    }

    void DisableCrewCameras()
    {
        driverCamera.gameObject.SetActive(false);
        gunnerCamera.gameObject.SetActive(false);
        commanderCamera.gameObject.SetActive(false);
    }
}