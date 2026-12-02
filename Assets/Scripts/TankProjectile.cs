using UnityEngine;
using Photon.Pun;

public class TankProjectile : MonoBehaviourPun
{
    public float speed = 300f;
    public float lifetime = 10f;

    public TankWeapons.AmmoType ammoType;

    private int[,] penetrationMatrix =
    {
        {1, 1, 0}, // Sabot
        {1, 0, 1}  // HEAT
    };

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

        TestTarget target =
            collision.gameObject.GetComponent<TestTarget>();

        EnemyHitbox hitbox =
            collision.gameObject.GetComponent<EnemyHitbox>();

        if (target != null && hitbox != null)
        {
            bool penetrated = CanPenetrate((int)hitbox.zone);

            if (penetrated)
            {
                Debug.Log("Penetration successful");
                target.AcceptHit();
            }
            else
            {
                Debug.Log("Penetration rejected");
            }
        }
        else
        {
            EnemyHealth enemy =
                collision.gameObject.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.photonView.RPC(
                    nameof(EnemyHealth.Eliminate),
                    RpcTarget.AllViaServer);
            }
        }

        DestroyRound();
    }

    void DestroyRound()
    {
        if (photonView.IsMine)
            PhotonNetwork.Destroy(gameObject);
    }

    public bool CanPenetrate(int zone)
    {
        int ammo = (int)ammoType;

        if (zone < 0 || zone >= 3)
            return false;

        return penetrationMatrix[ammo, zone] == 1;
    }
}