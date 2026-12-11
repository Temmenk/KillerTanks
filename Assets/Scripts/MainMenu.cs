using UnityEngine;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public GameObject mainScreen;
    public GameObject joinServerPanel;

    public NetworkConnection networkConnection;
    public TMP_InputField serverAddressInput;

    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainScreen.SetActive(true);
        joinServerPanel.SetActive(false);
    }

    public void ShowJoinServer()
    {
        mainScreen.SetActive(false);
        joinServerPanel.SetActive(true);
    }

    public void HostWorld()
    {
        networkConnection.StartHost();
    }

    public void ConnectToServer()
    {
        networkConnection.SetServerAddress(
            serverAddressInput.text);

        networkConnection.StartClient();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
