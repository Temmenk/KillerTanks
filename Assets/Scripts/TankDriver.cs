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

    void FixedUpdate()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (!photonView.IsMine)
            return;

        if (tankCrew.driverID != PhotonNetwork.LocalPlayer.ActorNumber)
            return;

        if (Keyboard.current == null)
            return;

        float move = 0f;
        float turn = 0f;

        if (Keyboard.current.wKey.isPressed)
            move = forwardSpeed;

        if (Keyboard.current.sKey.isPressed)
            move = -reverseSpeed;

        if (Keyboard.current.aKey.isPressed)
            turn = -turnSpeed;

        if (Keyboard.current.dKey.isPressed)
            turn = turnSpeed;

        rb.MovePosition(rb.position +
            transform.forward * move * Time.fixedDeltaTime);

        rb.MoveRotation(rb.rotation *
            Quaternion.Euler(0, turn * Time.fixedDeltaTime, 0));
    }
}