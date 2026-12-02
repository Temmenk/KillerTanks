using UnityEngine;
using Photon.Pun;

public class EnemyHealth : MonoBehaviourPun
{
    private bool destroyed;

    
    [PunRPC]
    public void Eliminate()
    {
        Debug.Log("Eliminate RPC received!");

        if (!PhotonNetwork.IsMasterClient || destroyed)
            return;

        destroyed = true;

        Debug.Log("Destroying enemy!");

        PhotonNetwork.Destroy(gameObject);
    }
}