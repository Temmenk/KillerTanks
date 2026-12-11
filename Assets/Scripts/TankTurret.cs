using UnityEngine;
using Unity.Netcode;

public class TankTurret : NetworkBehaviour
{
    public NetcodeTankCrew tankCrew;
    public Transform gunnerSight, turret, gunPivot;
    public float minElevation = -10f, maxElevation = 20f;
    public float syncRate = 0.05f;
    private Quaternion turretStart, gunStart;
    void Start()
    {
        if (turret != null) turretStart = turret.localRotation;
        if (gunPivot != null) gunStart = gunPivot.localRotation;
    }
    // Cosmetic animation only, independent of camera and gameplay.
    public void SetAnimationPose(float traverse, float elevation)
    {
        if (turret != null) turret.localRotation = turretStart * Quaternion.Euler(0, traverse, 0);
        if (gunPivot != null) gunPivot.localRotation = gunStart * Quaternion.Euler(Mathf.Clamp(elevation, -maxElevation, -minElevation), 0, 0);
    }
}
