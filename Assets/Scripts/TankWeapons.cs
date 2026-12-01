using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankWeapons : MonoBehaviourPun
{
    public TankCrew tankCrew;
    public Transform muzzlePoint;

    public float reloadTime = 5f;

    private float nextFireTime;

    void Update()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (tankCrew.gunnerID !=
            PhotonNetwork.LocalPlayer.ActorNumber)
            return;

        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame
            && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + reloadTime;
        }
    }

    void Fire()
    {
        PhotonNetwork.Instantiate(
            "Sabot",
            muzzlePoint.position,
            muzzlePoint.rotation
        );

        Debug.Log("ON THE WAY!");
    }
}