using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

public class EnemyMovement : NetworkBehaviour
{
    private NavMeshAgent agent;
    private Transform destination;

    public override void OnNetworkSpawn()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = IsServer;

        if (!IsServer)
            return;

        GameObject target =
            GameObject.FindGameObjectWithTag("NPCInterest");

        if (target != null)
        {
            destination = target.transform;
        }
        else
        {
            Debug.LogWarning("NPCInterest not found!");
        }
    }

    void Update()
    {
        if (!IsSpawned || !IsServer)
            return;

        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        if (destination == null)
            return;

        agent.SetDestination(destination.position);
    }
}