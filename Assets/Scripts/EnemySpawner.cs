using UnityEngine;
using Unity.Netcode;

public class EnemySpawner : NetworkBehaviour
{
    public NetworkObject enemyPrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 5f;
    public int maxEnemies = 5;

    private float nextSpawnTime;

    void Update()
    {
        if (!IsSpawned || !IsServer)
            return;

        if (Time.time < nextSpawnTime)
            return;

        nextSpawnTime = Time.time + spawnInterval;

        int enemyCount =
            FindObjectsByType<EnemyMovement>().Length;

        if (enemyCount >= maxEnemies)
            return;

        if (enemyPrefab == null ||
            spawnPoints.Length == 0)
            return;

        Transform spawn = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        NetworkObject enemy = Instantiate(
            enemyPrefab,
            spawn.position,
            spawn.rotation);

        enemy.Spawn();
    }
}