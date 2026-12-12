using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using TMPro;

public class TankWeapons : NetworkBehaviour
{
    public NetcodeTankCrew tankCrew;
    public Transform muzzlePoint;

    [Header("Weapon Settings")]
    public float reloadTime = 5f;

    public enum AmmoType
    {
        Sabot,
        HEAT
    }

    public AmmoType selectedAmmo = AmmoType.Sabot;

    [Header("HUD")]
    public TMP_Text ammoIndicator;
    public TMP_Text reloadIndicator;

    [Header("Visual Effects")]
    public ParticleSystem firingEffect;
    public AudioSource firingSound;

    private NetworkVariable<double> readyTime = new(0);

    void Update()
    {
        if (!IsSpawned || !IsClient || tankCrew == null)
            return;

        if (tankCrew.gunnerID.Value !=
            NetworkManager.LocalClientId)
            return;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                selectedAmmo = AmmoType.Sabot;

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                selectedAmmo = AmmoType.HEAT;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            RequestFireRpc();
        }

        UpdateHUD();
    }

    [Rpc(SendTo.Server,
        InvokePermission = RpcInvokePermission.Everyone)]
    void RequestFireRpc(RpcParams rpcParams = default)
    {
        ulong sender = rpcParams.Receive.SenderClientId;

        if (sender != tankCrew.gunnerID.Value)
            return;

        double now = NetworkManager.ServerTime.Time;

        if (now < readyTime.Value)
            return;

        readyTime.Value = now + reloadTime;

        PlayFiringEffectsRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    void PlayFiringEffectsRpc()
    {
        if (firingEffect != null)
            firingEffect.Play();

        if (firingSound != null)
            firingSound.Play();

        Debug.Log("Tank fired!");
    }

    void UpdateHUD()
    {
        if (ammoIndicator != null)
            ammoIndicator.text = selectedAmmo.ToString();

        double remaining = readyTime.Value -
            NetworkManager.ServerTime.Time;

        if (reloadIndicator != null)
        {
            reloadIndicator.text = remaining > 0
                ? $"RELOADING: {remaining:F1}"
                : "READY";
        }
    }
}