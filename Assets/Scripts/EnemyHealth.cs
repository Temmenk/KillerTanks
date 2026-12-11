using UnityEngine;
using Unity.Netcode;
using UnityEngine.AI;
using System.Collections;

public class EnemyHealth : NetworkBehaviour
{
    public enum DamageEvent { MovementDisabled, FirepowerDisabled, Destroyed }
    public bool canMove = true, canFire = true, destroyed;
    public Transform mobilityVisuals, firepowerVisuals;
    public Color damagedColor = Color.red, destroyedColor = Color.black;
    public float despawnDelay = 5f;
    public NetworkVariable<int> health = new(100);
    public override void OnNetworkSpawn()
    {
        health.OnValueChanged += HealthChanged;
        HealthChanged(health.Value, health.Value);
    }
    public override void OnNetworkDespawn() { health.OnValueChanged -= HealthChanged; }
    public void ApplyArcadeDamage(int amount, ulong tankID)
    {
        if (!IsServer || !IsSpawned || health.Value <= 0 || amount <= 0) return;
        health.Value = Mathf.Max(0, health.Value - Mathf.Min(amount, 100));
        if (health.Value == 0)
        {
            if (TankScoreboard.Instance != null) TankScoreboard.Instance.AwardKill(tankID);
            StartCoroutine(RemoveWreck());
        }
    }
    void HealthChanged(int previous, int current)
    {
        destroyed = current <= 0;
        canMove = canFire = !destroyed;
        if (!destroyed) return;
        var agent = GetComponent<NavMeshAgent>();
        if (IsServer && agent != null && agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            foreach (var material in renderer.materials)
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", destroyedColor);
                else if (material.HasProperty("_Color")) material.SetColor("_Color", destroyedColor);
    }
    IEnumerator RemoveWreck()
    {
        yield return new WaitForSeconds(despawnDelay);
        if (IsServer && IsSpawned) NetworkObject.Despawn();
    }
}
