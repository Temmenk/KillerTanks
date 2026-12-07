using UnityEngine;
using UnityEngine.AI;
using Photon.Pun;
using System.Collections;

public class EnemyHealth : MonoBehaviourPun
{
    public enum DamageEvent
    {
        MovementDisabled,
        FirepowerDisabled,
        Destroyed
    }

    [Header("Tank Status")]
    public bool canMove = true;
    public bool canFire = true;
    public bool destroyed = false;

    [Header("Damage Visuals")]
    public Transform mobilityVisuals;
    public Transform firepowerVisuals;

    public Color damagedColor = Color.red;
    public Color destroyedColor = Color.black;

    [Header("Wreck Settings")]
    public float despawnDelay = 5f;

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    [PunRPC]
    public void ReceiveDamageEvent(
        int eventID, int tankID, PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient ||
            destroyed ||
            TankScoreboard.MatchFinished)
            return;

        PhotonView source = PhotonView.Find(tankID);

        if (source == null ||
            source.GetComponent<TankCrew>() == null)
            return;

        switch ((DamageEvent)eventID)
        {
            case DamageEvent.MovementDisabled:
                canMove = false;
                break;

            case DamageEvent.FirepowerDisabled:
                canFire = false;
                break;

            case DamageEvent.Destroyed:
                canMove = false;
                canFire = false;
                break;

            default:
                return;
        }

        destroyed = !canMove && !canFire;

        ApplyDamageState();

        photonView.RPC(
            nameof(SyncDamage),
            RpcTarget.OthersBuffered,
            canMove,
            canFire,
            destroyed);

        if (destroyed)
        {
            if (TankScoreboard.Instance != null)
                TankScoreboard.Instance.AwardKill(tankID);

            StartCoroutine(RemoveWreck());
        }
    }

    [PunRPC]
    void SyncDamage(bool move, bool fire, bool dead,
                    PhotonMessageInfo info)
    {
        if (!info.Sender.IsMasterClient)
            return;

        canMove = move;
        canFire = fire;
        destroyed = dead;

        ApplyDamageState();
    }

    void ApplyDamageState()
    {
        if (agent != null &&
            agent.enabled &&
            agent.isOnNavMesh)
        {
            agent.isStopped = !canMove;
        }

        if (destroyed)
        {
            ColorRenderers(transform, destroyedColor);
            return;
        }

        if (!canMove)
            ColorRenderers(mobilityVisuals, damagedColor);

        if (!canFire)
            ColorRenderers(firepowerVisuals, damagedColor);
    }

    IEnumerator RemoveWreck()
    {
        yield return new WaitForSeconds(despawnDelay);

        if (PhotonNetwork.IsMasterClient)
            PhotonNetwork.Destroy(gameObject);
    }

    void ColorRenderers(Transform root, Color color)
    {
        if (root == null)
            return;

        foreach (Renderer renderer in
                 root.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in renderer.materials)
            {
                if (material.HasProperty("_BaseColor"))
                    material.SetColor("_BaseColor", color);

                else if (material.HasProperty("_Color"))
                    material.SetColor("_Color", color);
            }
        }
    }
}