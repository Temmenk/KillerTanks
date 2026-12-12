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
            RequestFireRpc(selectedAmmo);
        }

        UpdateHUD();
    }

    [Rpc(SendTo.Server,
    InvokePermission = RpcInvokePermission.Everyone)]
    void RequestFireRpc(
    AmmoType requestedAmmo,
    RpcParams rpcParams = default)
    {
        if (tankCrew == null)
            return;

        if (rpcParams.Receive.SenderClientId !=
            tankCrew.gunnerID.Value)
            return;

        if (requestedAmmo != AmmoType.Sabot &&
            requestedAmmo != AmmoType.HEAT)
            return;

        double now = NetworkManager.ServerTime.Time;

        if (now < readyTime.Value)
            return;

        if (requestedAmmo == AmmoType.Sabot)
        {
            if (sabotAmmo.Value <= 0)
                return;

            sabotAmmo.Value--;
        }
        else
        {
            if (heatAmmo.Value <= 0)
                return;

            heatAmmo.Value--;
        }

        selectedAmmo = requestedAmmo;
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
        int remainingAmmo =
            selectedAmmo == AmmoType.Sabot
            ? sabotAmmo.Value
            : heatAmmo.Value;

        if (ammoIndicator != null)
        {
            ammoIndicator.text =
                $"{selectedAmmo}: {remainingAmmo}";
        }

        double remaining =
            readyTime.Value - NetworkManager.ServerTime.Time;

        if (reloadIndicator != null)
        {
            if (remaining > 0)
                reloadIndicator.text =
                    $"RELOADING: {remaining:F1}";
            else if (remainingAmmo <= 0)
                reloadIndicator.text = "EMPTY";
            else
                reloadIndicator.text = "READY";
        }
    }
    [Header("Ammunition")]
    public int startingSabot = 20;
    public int startingHEAT = 20;

    public NetworkVariable<int> sabotAmmo = new(0);
    public NetworkVariable<int> heatAmmo = new(0);

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;

        sabotAmmo.Value = startingSabot;
        heatAmmo.Value = startingHEAT;
    }
}