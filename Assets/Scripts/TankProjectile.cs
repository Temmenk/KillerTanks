using UnityEngine;
using Photon.Pun;

public class TankProjectile : MonoBehaviourPun
{
    public float speed = 300f;
    public float lifetime = 10f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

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
        if (!photonView.IsMine)
            return;

        EnemyHealth enemy =
            collision.gameObject.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            EnemyHealth.DamageEvent damage =
                (EnemyHealth.DamageEvent)Random.Range(0, 3);

            enemy.photonView.RPC(
                nameof(EnemyHealth.ReceiveDamageEvent),
                RpcTarget.AllViaServer,
                (int)damage);

            Debug.Log("Damage event: " + damage);
        }

        DestroyRound();
    }

    void DestroyRound()
    {
        if (photonView.IsMine)
            PhotonNetwork.Destroy(gameObject);
    }
}