using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankCrew : MonoBehaviourPun
{
    public enum CrewPosition
    {
        Driver,
        Gunner,
        Commander
    }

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

    [Header("Seat Occupancy")]
    public int driverID = -1;
    public int gunnerID = -1;
    public int commanderID = -1;

    private bool insideTank = false;
    private NetworkPlayer localPlayer;

    void Update()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (!insideTank)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            photonView.RPC(
                nameof(RequestExit),
                RpcTarget.MasterClient
            );
        }
    }

    // Check whether a crew position is available
    public bool IsSeatAvailable(CrewPosition seat)
    {
        switch (seat)
        {
            case CrewPosition.Driver:
                return driverID == -1;

            case CrewPosition.Gunner:
                return gunnerID == -1;

            case CrewPosition.Commander:
                return commanderID == -1;

            default:
                return false;
        }
    }

    // Called by the crew selection buttons
    public void RequestSeat(int seat)
    {
        if (!PhotonNetwork.InRoom)
            return;

        photonView.RPC(
            nameof(ReserveSeat),
            RpcTarget.MasterClient,
            seat
        );
    }

    // Master client reserves the requested seat
    [PunRPC]
    void ReserveSeat(int seat, PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (!IsSeatAvailable((CrewPosition)seat))
            return;

        int playerID = info.Sender.ActorNumber;

        // Check every tank for this player
        TankCrew[] tanks = FindObjectsByType<TankCrew>(
            FindObjectsSortMode.None);

        foreach (TankCrew tank in tanks)
        {
            if (tank.driverID == playerID ||
                tank.gunnerID == playerID ||
                tank.commanderID == playerID)
                return;
        }

        UpdateSeat(seat, playerID);

        photonView.RPC(
            nameof(UpdateSeat),
            RpcTarget.Others,
            seat,
            playerID
        );
    }

    // Synchronize seat occupancy
    [PunRPC]
    void UpdateSeat(int seat, int playerID)
    {
        switch ((CrewPosition)seat)
        {
            case CrewPosition.Driver:
                driverID = playerID;
                break;

            case CrewPosition.Gunner:
                gunnerID = playerID;
                break;

            case CrewPosition.Commander:
                commanderID = playerID;
                break;
        }

        Debug.Log("Seat " + (CrewPosition)seat +
                  " occupied by player " + playerID);

        if (playerID == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            EnterSeat((CrewPosition)seat);
        }
    }

    // Enter the selected crew position
    void EnterSeat(CrewPosition seat)
    {
        NetworkPlayer[] players =
            FindObjectsByType<NetworkPlayer>(
                FindObjectsSortMode.None);

        foreach (NetworkPlayer player in players)
        {
            if (player.photonView.IsMine)
            {
                localPlayer = player;
                break;
            }
        }

        if (localPlayer == null)
        {
            Debug.LogError("Local player not found!");
            return;
        }

        insideTank = true;

        crewSelectionPanel.SetActive(false);
        infantryCamera.gameObject.SetActive(false);

        DisableCrewCameras();

        switch (seat)
        {
            case CrewPosition.Driver:
                localPlayer.MountTank(driverSeat);
                driverCamera.gameObject.SetActive(true);
                break;

            case CrewPosition.Gunner:
                localPlayer.MountTank(gunnerSeat);
                gunnerCamera.gameObject.SetActive(true);
                break;

            case CrewPosition.Commander:
                localPlayer.MountTank(commanderSeat);
                commanderCamera.gameObject.SetActive(true);
                break;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Entering " + seat);
    }

    // Request permission to exit the tank
    [PunRPC]
    void RequestExit(PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        int playerID = info.Sender.ActorNumber;

        if (driverID != playerID &&
            gunnerID != playerID &&
            commanderID != playerID)
            return;

        ReleaseSeat(playerID);

        photonView.RPC(
            nameof(ReleaseSeat),
            RpcTarget.Others,
            playerID
        );
    }

    // Release the occupied crew position
    [PunRPC]
    void ReleaseSeat(int playerID)
    {
        if (driverID == playerID)
            driverID = -1;

        if (gunnerID == playerID)
            gunnerID = -1;

        if (commanderID == playerID)
            commanderID = -1;

        if (playerID == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            ExitTank();
        }
    }

    // Return to infantry
    void ExitTank()
    {
        insideTank = false;

        if (localPlayer != null)
        {
            localPlayer.DismountTank(exitPoint);
            localPlayer = null;
        }

        DisableCrewCameras();

        infantryCamera.gameObject.SetActive(true);
        crewSelectionPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Exited tank");
    }

    // Disable all tank cameras
    void DisableCrewCameras()
    {
        driverCamera.gameObject.SetActive(false);
        gunnerCamera.gameObject.SetActive(false);
        commanderCamera.gameObject.SetActive(false);
    }
}