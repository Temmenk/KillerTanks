using UnityEngine;
using Unity.Netcode;

public class TankProjectile : NetworkBehaviour
{
    public float speed = 300f, lifetime = 10f;
    public TankWeapons.AmmoType ammoType;
    public override void OnNetworkSpawn()
    {
        if (IsServer) Invoke(nameof(Remove), lifetime);
    }
    void Remove()
    {
        if (IsServer && IsSpawned) NetworkObject.Despawn();
    }
    public override void OnNetworkDespawn() { CancelInvoke(); }
}
