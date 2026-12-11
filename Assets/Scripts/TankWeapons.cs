using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using TMPro;

public class TankWeapons : NetworkBehaviour
{
    public NetcodeTankCrew tankCrew;
    public Transform muzzlePoint;
    public float reloadTime = 5f;
    public enum AmmoType { Sabot, HEAT }
    public AmmoType selectedAmmo = AmmoType.Sabot;
    public TMP_Text ammoIndicator, reloadIndicator;
    void Update()
    {
        if (!IsSpawned || !IsClient || tankCrew == null || tankCrew.gunnerID.Value != NetworkManager.LocalClientId) return;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) selectedAmmo = AmmoType.Sabot;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) selectedAmmo = AmmoType.HEAT;
        }
        if (ammoIndicator != null) ammoIndicator.text = selectedAmmo.ToString();
        if (reloadIndicator != null) reloadIndicator.text = "OFFLINE";
    }
}
