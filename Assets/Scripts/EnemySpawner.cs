using UnityEngine;
using Photon.Pun;

public class EnemySpawner : MonoBehaviour
{
    public Transform[] spawnPoints;

    public float spawnInterval = 5f;
    public int maxEnemies = 5;

    private float nextSpawnTime;

    void Update()
    {
        if (!PhotonNetwork.InRoom ||
            !PhotonNetwork.IsMasterClient || TankScoreboard.MatchFinished)
            return;

        if (Time.time < nextSpawnTime)
            return;

        int enemyCount =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None).Length;

        if (enemyCount < maxEnemies &&
            spawnPoints.Length > 0)
        {
            SpawnEnemy();
        }

        nextSpawnTime = Time.time + spawnInterval;
    }

    void SpawnEnemy()
    {
        Transform spawn = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        PhotonNetwork.InstantiateRoomObject(
            "EnemyTank",
            spawn.position,
            spawn.rotation);
    }
}