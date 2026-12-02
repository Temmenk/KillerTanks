using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    public enum Zone
    {
        A,
        B,
        C
    }

    public Zone zone;
    public EnemyHealth.DamageEvent damageEvent;
}