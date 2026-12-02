using UnityEngine;
using Photon.Pun;
using Unity.Cinemachine;
using UnityEngine.InputSystem;
using StarterAssets;

public class NetworkPlayer : MonoBehaviourPun
{
    public Transform cameraTarget;

    private Transform currentSeat;
    private bool mounted = false;
    public bool IsMounted => mounted;

    void Start()
    {
        Debug.Log("Player ownership: " + photonView.IsMine);

        if (photonView.IsMine)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            CinemachineCamera followCamera =
                FindAnyObjectByType<CinemachineCamera>();

            if (followCamera != null)
            {
                followCamera.Follow = cameraTarget;
            }
        }
        else
        {
            SetInfantryControls(false);
        }
    }

    void LateUpdate()
    {
        if (!photonView.IsMine)
            return;

        if (mounted && currentSeat != null)
        {
            transform.position = currentSeat.position;
            transform.rotation = currentSeat.rotation;
        }
    }

    public void MountTank(Transform seat)
    {
        if (!photonView.IsMine || seat == null)
            return;

        SetInfantryControls(false);

        currentSeat = seat;
        mounted = true;
        photonView.RPC(
    nameof(SetMeshVisibility),
    RpcTarget.All,
    false);

        transform.position = seat.position;
        transform.rotation = seat.rotation;
    }

    public void DismountTank(Transform exitPoint)
    {
        if (!photonView.IsMine || exitPoint == null)
            return;

        mounted = false;
        photonView.RPC(
    nameof(SetMeshVisibility),
    RpcTarget.All,
    true);
        currentSeat = null;

        transform.position = exitPoint.position;
        transform.rotation = exitPoint.rotation;

        SetInfantryControls(true);
    }

    void SetInfantryControls(bool state)
    {
        GetComponent<PlayerInput>().enabled = state;
        GetComponent<ThirdPersonController>().enabled = state;
        GetComponent<StarterAssetsInputs>().enabled = state;
        GetComponent<CharacterController>().enabled = state;
    }
    [PunRPC]
    void SetMeshVisibility(bool visible)
    {
        SkinnedMeshRenderer[] meshes =
            GetComponentsInChildren<SkinnedMeshRenderer>(true);

        foreach (SkinnedMeshRenderer mesh in meshes)
        {
            mesh.enabled = visible;
        }
    }
}