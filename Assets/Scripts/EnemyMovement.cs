using UnityEngine;
using UnityEngine.AI;
using Photon.Pun;

public class EnemyMovement : MonoBehaviourPun
{
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.enabled = PhotonNetwork.IsMasterClient;

        if (!agent.enabled)
            return;

        GameObject destination =
            GameObject.FindGameObjectWithTag("NPCInterest");

        if (destination != null && agent.isOnNavMesh)
        {
            agent.SetDestination(destination.transform.position);
        }
    }
}