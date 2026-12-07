using UnityEngine;
using Photon.Pun;

public class TankProjectile : MonoBehaviourPun
{
    public float speed = 300f;
    public float lifetime = 10f;

    public TankWeapons.AmmoType ammoType;

   

    private int sourceTankID;
    private Rigidbody rb;
    private bool hasCollided = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        object[] data = photonView.InstantiationData;
        if (data != null && data.Length > 0 && data[0] is int id)
            sourceTankID = id;

        if (photonView.IsMine)
        {
            rb.linearVelocity = transform.forward * speed;

            Invoke(nameof(DestroyRound), lifetime);
        }
        else
        {
            rb.isKinematic = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!photonView.IsMine || hasCollided)
            return;

        hasCollided = true;

        EnemyHitbox hitbox =
            collision.gameObject.GetComponent<EnemyHitbox>();

        EnemyHealth enemy =
            collision.gameObject.GetComponentInParent<EnemyHealth>();

        if (enemy != null && hitbox != null)
        {
            enemy.photonView.RPC(
                nameof(EnemyHealth.ReceiveDamageEvent),
                RpcTarget.MasterClient,
                (int)hitbox.damageEvent,
                sourceTankID);
        }

        DestroyRound();
    }

    void DestroyRound()
    {
        if (photonView.IsMine)
        {
            PhotonNetwork.Destroy(gameObject);
        }
    }
}