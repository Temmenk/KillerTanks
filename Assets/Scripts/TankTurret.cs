using UnityEngine;
using Photon.Pun;

[DefaultExecutionOrder(100)]
public class TankTurret : MonoBehaviourPun
{
    public TankCrew tankCrew;

    [Header("Gunner Sight")]
    public Transform gunnerSight;


    [Header("Turret Components")]
    public Transform turret;
    public Transform gunPivot;

    [Header("Animation Limits")]
    public float minElevation = -10f;
    public float maxElevation = 20f;

    [Header("Network Settings")]
    public float syncRate = 0.05f;

    private float turretAngle;
    private float gunAngle;

    private Quaternion turretStart;
    private Quaternion gunStart;

    private float nextSyncTime;

    void Start()
    {
        turretStart = turret.localRotation;
        gunStart = gunPivot.localRotation;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }


    void LateUpdate()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (gunnerSight != null &&
            tankCrew.gunnerID ==
            PhotonNetwork.LocalPlayer.ActorNumber)
        {
            Vector3 direction =
                transform.InverseTransformDirection(
                    gunnerSight.forward);

            float traverse = Mathf.Atan2(
                direction.x, direction.z) *
                Mathf.Rad2Deg;

            float elevation = Mathf.Atan2(
                direction.y,
                new Vector2(direction.x, direction.z)
                    .magnitude) * Mathf.Rad2Deg;

            SetAnimationPose(traverse, -elevation);
        }

        ApplyRotation();
        SynchronizeAnimation();
    }


    public void SetAnimationPose(float traverse, float elevation)
    {
        turretAngle = Mathf.Repeat(traverse, 360f);

        gunAngle = Mathf.Clamp(
            elevation, -maxElevation, -minElevation);
    }

    void ApplyRotation()
    {
        turret.localRotation = turretStart *
            Quaternion.Euler(0, turretAngle, 0);

        gunPivot.localRotation = gunStart *
            Quaternion.Euler(gunAngle, 0, 0);
    }

    void SynchronizeAnimation()
    {
        if (tankCrew.gunnerID !=
            PhotonNetwork.LocalPlayer.ActorNumber)
            return;

        if (Time.time >= nextSyncTime)
        {
            photonView.RPC(
                nameof(SyncTurret),
                RpcTarget.Others,
                turretAngle,
                gunAngle);

            nextSyncTime = Time.time + syncRate;
        }
    }

    [PunRPC]
    void SyncTurret(float traverse, float elevation,
                    PhotonMessageInfo info)
    {
        if (info.Sender.ActorNumber != tankCrew.gunnerID)
            return;

        SetAnimationPose(traverse, elevation);
    }
}