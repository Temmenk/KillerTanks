using UnityEngine;
using Photon.Pun;

public class EnemyHealth : MonoBehaviourPun
{
    private bool destroyed;

    [PunRPC]
    public void Eliminate()
    {
        if (!PhotonNetwork.IsMasterClient || destroyed)
            return;

        destroyed = true;

        PhotonNetwork.Destroy(gameObject);
    }
}