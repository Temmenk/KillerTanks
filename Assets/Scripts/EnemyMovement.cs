using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

public class EnemyMovement : NetworkBehaviour
{
    public float roamRadius = 50f;

    private NavMeshAgent agent;
    private Vector3 spawnPosition;

    public override void OnNetworkSpawn()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = IsServer;

        if (!IsServer)
            return;

        spawnPosition = transform.position;
    }

    void Update()
    {
        if (!IsSpawned || !IsServer)
            return;

        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        if (!agent.pathPending &&
            (!agent.hasPath ||
             agent.remainingDistance <= agent.stoppingDistance))
        {
            PickDestination();
        }
    }

    void PickDestination()
    {
        Vector3 position = spawnPosition +
            Random.insideUnitSphere * roamRadius;

        if (NavMesh.SamplePosition(
            position,
            out NavMeshHit hit,
            20f,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}