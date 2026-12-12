using UnityEngine;
using Unity.Netcode;

public class TankProjectile : NetworkBehaviour
{
    public float lifetime = 10f;
    public TankWeapons.AmmoType ammoType;

    private ulong sourceTankID;
    private bool hasCollided;

    public void Initialize(ulong tankID,
        TankWeapons.AmmoType ammo)
    {
        sourceTankID = tankID;
        ammoType = ammo;
    }

    public override void OnNetworkSpawn()
    {
        hasCollided = false;

        if (IsServer)
            Invoke(nameof(Remove), lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!IsServer || !IsSpawned || hasCollided)
            return;

        hasCollided = true;

        EnemyHitbox hitbox =
            collision.collider.GetComponent<EnemyHitbox>();

        if (hitbox != null)
        {
            EnemyHealth enemy =
                hitbox.GetComponentInParent<EnemyHealth>();

            if (enemy != null && !enemy.destroyed)
            {
               
            }
        }

        Remove();
    }

    void Remove()
    {
        if (IsServer && IsSpawned)
            NetworkObject.Despawn();
    }

    public override void OnNetworkDespawn()
    {
        CancelInvoke();
    }
}