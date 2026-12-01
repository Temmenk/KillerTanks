using UnityEngine;
using UnityEngine.AI;
using Photon.Pun;

public class EnemyMovement : MonoBehaviourPun
{
    public float roamRadius = 50f;

    private NavMeshAgent agent;
    private Vector3 spawnPosition;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.enabled = PhotonNetwork.IsMasterClient;

        if (!agent.enabled)
            return;

        spawnPosition = transform.position;

        if (NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit hit,
            10f,
            NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }

        PickDestination();
    }

    void Update()
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (!agent.isOnNavMesh)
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
        if (!agent.isOnNavMesh)
            return;

        Vector3 randomPosition = spawnPosition +
            Random.insideUnitSphere * roamRadius;

        if (NavMesh.SamplePosition(
            randomPosition,
            out NavMeshHit hit,
            20f,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}