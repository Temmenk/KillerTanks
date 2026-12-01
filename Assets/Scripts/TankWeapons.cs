using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;
using TMPro;

public class TankWeapons : MonoBehaviourPun
{
    public TankCrew tankCrew;
    public Transform muzzlePoint;

    [Header("Weapon Settings")]
    public float reloadTime = 5f;
    private float nextFireTime;

    [Header("Gunner HUD")]
    public TMP_Text reloadIndicator;

    void Update()
    {
        if (!PhotonNetwork.InRoom) return;

        if (tankCrew.gunnerID != PhotonNetwork.LocalPlayer.ActorNumber)
            return;

        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame &&
            Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + reloadTime;
        }

        UpdateReloadIndicator();
    }

    void Fire()
    {
        PhotonNetwork.Instantiate("Sabot",
            muzzlePoint.position,
            muzzlePoint.rotation);

        Debug.Log("ON THE WAY!");
    }

    void UpdateReloadIndicator()
    {
        if (reloadIndicator == null) return;

        if (Time.time >= nextFireTime)
        {
            reloadIndicator.text = "UP!";
        }
        else
        {
            reloadIndicator.text = "RELOADING";
        }
    }
}