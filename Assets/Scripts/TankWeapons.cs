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
    public enum AmmoType
    {
        Sabot,
        HEAT
    }

    public AmmoType selectedAmmo = AmmoType.Sabot;

    public TMP_Text ammoIndicator;

    [Header("Gunner HUD")]
    public TMP_Text reloadIndicator;

    void Update()
    {
        if (!PhotonNetwork.InRoom || TankScoreboard.MatchFinished) return;

        if (tankCrew.gunnerID != PhotonNetwork.LocalPlayer.ActorNumber)
            return;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                selectedAmmo = AmmoType.Sabot;

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                selectedAmmo = AmmoType.HEAT;
        }

        if (ammoIndicator != null)
        {
            ammoIndicator.text = selectedAmmo.ToString();
        }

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
        PhotonNetwork.Instantiate(
            selectedAmmo.ToString(),
            muzzlePoint.position,
            muzzlePoint.rotation,
            0, new object[] { tankCrew.photonView.ViewID });

        Debug.Log("ON THE WAY! " + selectedAmmo);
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