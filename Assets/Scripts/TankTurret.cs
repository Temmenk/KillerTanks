using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class TankTurret : MonoBehaviourPun, IPunObservable
{
    public TankCrew tankCrew;

    [Header("Turret Components")]
    public Transform turret;
    public Transform gunPivot;

    [Header("Turret Settings")]
    public float traverseSpeed = 40f;
    public float elevationSpeed = 20f;
    public float minElevation = -10f;
    public float maxElevation = 20f;

    private float turretAngle = 0f;
    private float gunAngle = 0f;

    private Quaternion turretStart;
    private Quaternion gunStart;

    void Start()
    {
        turretStart = turret.localRotation;
        gunStart = gunPivot.localRotation;
    }

    void Update()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (tankCrew.gunnerID ==
            PhotonNetwork.LocalPlayer.ActorNumber)
        {
            if (Mouse.current == null)
                return;

            Vector2 mouse = Mouse.current.delta.ReadValue();

            turretAngle += mouse.x * traverseSpeed * 0.01f;
            gunAngle -= mouse.y * elevationSpeed * 0.01f;

            gunAngle = Mathf.Clamp(
                gunAngle, -maxElevation, -minElevation);
        }

        turret.localRotation = turretStart *
            Quaternion.Euler(0, turretAngle, 0);

        gunPivot.localRotation = gunStart *
            Quaternion.Euler(gunAngle, 0, 0);
    }

    public void OnPhotonSerializeView(
        PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(turretAngle);
            stream.SendNext(gunAngle);
        }
        else
        {
            float receivedTurret = (float)stream.ReceiveNext();
            float receivedGun = (float)stream.ReceiveNext();

            if (tankCrew.gunnerID !=
                PhotonNetwork.LocalPlayer.ActorNumber)
            {
                turretAngle = receivedTurret;
                gunAngle = receivedGun;
            }
        }
    }
}