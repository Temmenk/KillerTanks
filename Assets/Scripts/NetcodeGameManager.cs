using UnityEngine;
using Unity.Netcode;

using NGOManager = Unity.Netcode.NetworkManager;

public class NetcodeGameManager : MonoBehaviour
{
    public NetworkObject playerPrefab;
    public Transform[] spawnPoints;

    void Start()
    {
        if (!NGOManager.Singleton.IsServer)
            return;

        NGOManager.Singleton.SceneManager
            .OnSceneEvent += HandleSceneEvent;

        // Spawn players already connected
        foreach (ulong clientID in
                 NGOManager.Singleton.ConnectedClientsIds)
        {
            SpawnPlayer(clientID);
        }
    }

    void HandleSceneEvent(SceneEvent sceneEvent)
    {
        if (sceneEvent.SceneEventType ==
            SceneEventType.LoadComplete &&
            sceneEvent.SceneName == gameObject.scene.name)
        {
            SpawnPlayer(sceneEvent.ClientId);
        }

        if (sceneEvent.SceneEventType ==
            SceneEventType.SynchronizeComplete)
        {
            SpawnPlayer(sceneEvent.ClientId);
        }
    }

    void SpawnPlayer(ulong clientID)
    {
        if (!NGOManager.Singleton.ConnectedClients
            .TryGetValue(clientID, out var client))
            return;

        if (client.PlayerObject != null)
            return;

        if (playerPrefab == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Missing player prefab or spawn points!");
            return;
        }

        Transform spawn = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        NetworkObject player = Instantiate(
            playerPrefab,
            spawn.position,
            spawn.rotation);

        player.SpawnAsPlayerObject(clientID, true);

        Debug.Log("Spawned player: " + clientID);
    }

    void OnDestroy()
    {
        if (NGOManager.Singleton != null &&
            NGOManager.Singleton.SceneManager != null)
        {
            NGOManager.Singleton.SceneManager
                .OnSceneEvent -= HandleSceneEvent;
        }
    }
}