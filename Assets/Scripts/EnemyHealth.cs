using UnityEngine;
using UnityEngine.AI;
using Photon.Pun;
using System.Collections;

public class EnemyHealth : MonoBehaviourPun
{
    public enum TankState
    {
        Operational,
        MobilityKill,
        FirepowerKill,
        Disabled,
        Destroyed
    }

    public enum DamageEvent
    {
        MovementDisabled,
        FirepowerDisabled,
        Destroyed
    }

    [Header("Tank Status")]
    public TankState currentState = TankState.Operational;

    public bool canMove = true;
    public bool canFire = true;

    [Header("Visual Components")]
    public Renderer tankRenderer;

    [Header("Wreck Settings")]
    public float despawnDelay = 5f;
    public Color destroyedColor = Color.black;

    private bool destroyed;
    private NavMeshAgent agent;
    private Color originalColor;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (tankRenderer != null)
            originalColor = tankRenderer.material.color;
    }

    public void ApplyDamageEvent(DamageEvent damage)
    {
        if (destroyed)
            return;

        switch (damage)
        {
            case DamageEvent.MovementDisabled:
                canMove = false;
                break;

            case DamageEvent.FirepowerDisabled:
                canFire = false;
                break;

            case DamageEvent.Destroyed:
                Eliminate();
                return;
        }

        UpdateState();
    }

    void UpdateState()
    {
        if (canMove && canFire)
            currentState = TankState.Operational;

        else if (!canMove && canFire)
            currentState = TankState.MobilityKill;

        else if (canMove && !canFire)
            currentState = TankState.FirepowerKill;

        else
            currentState = TankState.Disabled;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = !canMove;
        }

        UpdateColor();

        Debug.Log("Enemy state: " + currentState);
    }

    void UpdateColor()
    {
        if (tankRenderer == null)
            return;

        switch (currentState)
        {
            case TankState.Operational:
                tankRenderer.material.color = originalColor;
                break;

            case TankState.MobilityKill:
                tankRenderer.material.color = Color.yellow;
                break;

            case TankState.FirepowerKill:
                tankRenderer.material.color =
                    new Color(1f, 0.5f, 0f);
                break;

            case TankState.Disabled:
                tankRenderer.material.color = Color.red;
                break;
        }
    }

    
    [PunRPC]
    public void Eliminate()
    {
        if (destroyed)
            return;

        destroyed = true;

        canMove = false;
        canFire = false;

        currentState = TankState.Destroyed;

        if (agent != null &&
            agent.enabled &&
            agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        foreach (Renderer renderer in
            GetComponentsInChildren<Renderer>())
        {
            foreach (Material material in renderer.materials)
            {
                material.color = destroyedColor;
            }
        }

        Debug.Log("TARGET DESTROYED");

        if (PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(RemoveWreck());
        }
    }

    IEnumerator RemoveWreck()
    {
        yield return new WaitForSeconds(despawnDelay);

        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.Destroy(gameObject);
        }
    }

    [ContextMenu("Test Mobility Kill")]
    void TestMobility()
    {
        photonView.RPC(
            nameof(ReceiveDamageEvent),
            RpcTarget.AllViaServer,
            (int)DamageEvent.MovementDisabled);
    }

    [ContextMenu("Test Firepower Kill")]
    void TestFirepower()
    {
        photonView.RPC(
            nameof(ReceiveDamageEvent),
            RpcTarget.AllViaServer,
            (int)DamageEvent.FirepowerDisabled);
    }
    [PunRPC]
    public void ReceiveDamageEvent(int eventID)
    {
        if (!System.Enum.IsDefined(
            typeof(DamageEvent), eventID))
            return;

        ApplyDamageEvent((DamageEvent)eventID);
    }
}