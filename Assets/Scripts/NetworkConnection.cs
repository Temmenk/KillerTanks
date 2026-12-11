using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine.SceneManagement;

using NGOManager = Unity.Netcode.NetworkManager;

public class NetworkConnection : MonoBehaviour
{
    public string serverAddress = "127.0.0.1";
    public ushort serverPort = 7777;
    public string gameScene = "Game";

    public void StartHost()
    {
        if (!AuthenticationManager.Instance.IsAuthenticated)
            return;

        ConfigureTransport("127.0.0.1");

        if (NGOManager.Singleton.StartHost())
        {
            LoadGame();
        }
    }

    public void StartClient()
    {
        if (!AuthenticationManager.Instance.IsAuthenticated)
            return;

        ConfigureTransport(serverAddress);

        NGOManager.Singleton.StartClient();
    }

    public void StartServer()
    {
        ConfigureTransport("127.0.0.1");

        if (NGOManager.Singleton.StartServer())
        {
            LoadGame();
        }
    }

    void ConfigureTransport(string address)
    {
        UnityTransport transport =
            NGOManager.Singleton.GetComponent<UnityTransport>();

        transport.SetConnectionData(
            address, serverPort, "0.0.0.0");
    }

    void LoadGame()
    {
        NGOManager.Singleton.SceneManager.LoadScene(
            gameScene, LoadSceneMode.Single);
    }

    public void Disconnect()
    {
        NGOManager.Singleton.Shutdown();
    }

    public void SetServerAddress(string address)
    {
        serverAddress = string.IsNullOrWhiteSpace(address)
            ? "127.0.0.1" : address.Trim();
    }
}