using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankInteraction : MonoBehaviour
{
    public GameObject crewSelectionPanel;

    private NetworkPlayer nearbyPlayer;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (nearbyPlayer == null ||
            nearbyPlayer.IsMounted)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenMenu();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        NetworkPlayer player =
            other.GetComponentInParent<NetworkPlayer>();

        if (player != null && player.photonView.IsMine)
        {
            nearbyPlayer = player;
        }
    }

    void OnTriggerExit(Collider other)
    {
        NetworkPlayer player =
            other.GetComponentInParent<NetworkPlayer>();

        if (player != null && player == nearbyPlayer)
        {
            nearbyPlayer = null;

            if (crewSelectionPanel.activeSelf)
                CloseMenu();
        }
    }

    public void OpenMenu()
    {
        if (nearbyPlayer == null ||
            nearbyPlayer.IsMounted)
            return;

        crewSelectionPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseMenu()
    {
        crewSelectionPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}