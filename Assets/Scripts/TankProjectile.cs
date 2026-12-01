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
            enemy.photonView.RPC(
                nameof(EnemyHealth.Eliminate),
                RpcTarget.All);
        }

        DestroyRound();
    }

    void DestroyRound()
    {
        if (photonView.IsMine)
            PhotonNetwork.Destroy(gameObject);
    }
}