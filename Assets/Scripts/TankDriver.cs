using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankDriver : MonoBehaviourPun
{
    public TankCrew tankCrew;
    public Rigidbody rb;

    [Header("Driving Settings")]
    public float forwardSpeed = 15f;
    public float reverseSpeed = 5f;
    public float turnSpeed = 30f;

    private float moveInput;
    private float turnInput;

    private float nextSyncTime;
    private float lastInputTime;

    private int inputDriverID = -1;

    void Update()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (tankCrew.driverID !=
            PhotonNetwork.LocalPlayer.ActorNumber)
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

        if (photonView.IsMine)
        {
            moveInput = move;
            turnInput = turn;
            inputDriverID = tankCrew.driverID;
            lastInputTime = Time.time;
        }
        else if (Time.time >= nextSyncTime)
        {
            photonView.RPC(
                nameof(SyncDriverInput),
                photonView.Controller,
                move,
                turn
            );

            nextSyncTime = Time.time + 0.05f;
        }
    }

    [PunRPC]
    void SyncDriverInput(float move, float turn,
                         PhotonMessageInfo info)
    {
        if (!photonView.IsMine)
            return;

        // Only accept input from the assigned driver
        if (info.Sender.ActorNumber != tankCrew.driverID)
            return;

        moveInput = Mathf.Clamp(move, -1f, 1f);
        turnInput = Mathf.Clamp(turn, -1f, 1f);

        inputDriverID = info.Sender.ActorNumber;
        lastInputTime = Time.time;
    }

    void FixedUpdate()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (!photonView.IsMine)
            return;

        // Stop if the driver exits or changes
        if (tankCrew.driverID == -1 ||
            inputDriverID != tankCrew.driverID ||
            Time.time - lastInputTime > 0.5f)
        {
            moveInput = 0f;
            turnInput = 0f;
            return;
        }

        float speed;

        if (moveInput >= 0)
            speed = moveInput * forwardSpeed;
        else
            speed = moveInput * reverseSpeed;

        rb.MovePosition(
            rb.position +
            transform.forward * speed *
            Time.fixedDeltaTime
        );

        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(
                0,
                turnInput * turnSpeed *
                Time.fixedDeltaTime,
                0
            )
        );
    }
}