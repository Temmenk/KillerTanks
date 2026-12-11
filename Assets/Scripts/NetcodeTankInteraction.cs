using UnityEngine;
using UnityEngine.InputSystem;

public class NetcodeTankInteraction : MonoBehaviour
{
    public GameObject crewSelectionPanel;

    private NetcodePlayer nearbyPlayer;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (nearbyPlayer == null || nearbyPlayer.IsMounted)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (crewSelectionPanel.activeSelf)
                CloseMenu();
            else
                OpenMenu();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (crewSelectionPanel.activeSelf)
                CloseMenu();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        NetcodePlayer player =
            other.GetComponentInParent<NetcodePlayer>();

        if (player != null && player.IsOwner)
            nearbyPlayer = player;
    }

    void OnTriggerExit(Collider other)
    {
        NetcodePlayer player =
            other.GetComponentInParent<NetcodePlayer>();

        if (player != null && player == nearbyPlayer)
        {
            nearbyPlayer = null;

            if (crewSelectionPanel.activeSelf)
                CloseMenu();
        }
    }

    public void OpenMenu()
    {
        if (nearbyPlayer == null || nearbyPlayer.IsMounted)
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