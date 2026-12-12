using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

public class EnemyMovement : NetworkBehaviour
{
    private NavMeshAgent agent;
    private EnemyHealth enemyHealth;
    private Transform destination;

    public override void OnNetworkSpawn()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyHealth = GetComponent<EnemyHealth>();

        agent.enabled = IsServer;

        if (!IsServer)
            return;

        GameObject target =
            GameObject.FindGameObjectWithTag("NPCInterest");

        if (target != null)
            destination = target.transform;
    }

    void Update()
    {
        if (!IsSpawned || !IsServer)
            return;

        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        if (enemyHealth != null && !enemyHealth.canMove)
        {
            agent.isStopped = true;
            return;
        }

        if (destination == null)
            return;

        agent.isStopped = false;
        agent.SetDestination(destination.position);
    }
}