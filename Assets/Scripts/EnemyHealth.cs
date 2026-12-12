using UnityEngine;
using Unity.Netcode;
using UnityEngine.AI;
using System.Collections;

public class EnemyHealth : NetworkBehaviour
{
    public enum DamageEvent
    {
        MovementDisabled,
        FirepowerDisabled,
        Destroyed
    }

    [Header("Damage States")]
    public NetworkVariable<bool> mobilityDisabled = new(false);
    public NetworkVariable<bool> firepowerDisabled = new(false);
    public NetworkVariable<bool> vehicleDestroyed = new(false);

    public bool destroyed => vehicleDestroyed.Value;

    public bool canMove =>
        !destroyed && !mobilityDisabled.Value;

    public bool canFire =>
        !destroyed && !firepowerDisabled.Value;

    [Header("Damage Visuals")]
    public Transform mobilityVisuals;
    public Transform firepowerVisuals;

    public Color damagedColor = Color.red;
    public Color destroyedColor = Color.black;

    public float despawnDelay = 5f;

    private NavMeshAgent agent;

    public override void OnNetworkSpawn()
    {
        agent = GetComponent<NavMeshAgent>();

        mobilityDisabled.OnValueChanged += StateChanged;
        firepowerDisabled.OnValueChanged += StateChanged;
        vehicleDestroyed.OnValueChanged += StateChanged;

        UpdateVehicleState();
    }

    public override void OnNetworkDespawn()
    {
        mobilityDisabled.OnValueChanged -= StateChanged;
        firepowerDisabled.OnValueChanged -= StateChanged;
        vehicleDestroyed.OnValueChanged -= StateChanged;
    }

    public void ApplyDamageEvent(
        DamageEvent damageEvent, ulong tankID)
    {
        if (!IsServer || !IsSpawned || destroyed)
            return;

        switch (damageEvent)
        {
            case DamageEvent.MovementDisabled:
                mobilityDisabled.Value = true;
                break;

            case DamageEvent.FirepowerDisabled:
                firepowerDisabled.Value = true;
                break;

            case DamageEvent.Destroyed:
                DestroyVehicle(tankID);
                return;
        }

        if (!canMove && !canFire)
            DestroyVehicle(tankID);
    }

    void DestroyVehicle(ulong tankID)
    {
        if (destroyed)
            return;

        vehicleDestroyed.Value = true;

        if (TankScoreboard.Instance != null)
            TankScoreboard.Instance.AwardKill(tankID);

        StartCoroutine(RemoveWreck());
    }

    void StateChanged(bool previous, bool current)
    {
        UpdateVehicleState();
    }

    void UpdateVehicleState()
    {
        if (IsServer && agent != null &&
            agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = !canMove;
        }

        if (destroyed)
        {
            SetVisualColor(transform, destroyedColor);
            return;
        }

        if (mobilityDisabled.Value)
            SetVisualColor(mobilityVisuals, damagedColor);

        if (firepowerDisabled.Value)
            SetVisualColor(firepowerVisuals, damagedColor);
    }

    void SetVisualColor(Transform group, Color color)
    {
        if (group == null)
            return;

        foreach (Renderer mesh in
            group.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in mesh.materials)
            {
                if (material.HasProperty("_BaseColor"))
                    material.SetColor("_BaseColor", color);

                else if (material.HasProperty("_Color"))
                    material.SetColor("_Color", color);
            }
        }
    }

    IEnumerator RemoveWreck()
    {
        yield return new WaitForSeconds(despawnDelay);

        if (IsServer && IsSpawned)
            NetworkObject.Despawn(true);
    }
}