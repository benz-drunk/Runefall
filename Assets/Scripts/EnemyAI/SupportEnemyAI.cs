using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SupportEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float minPlayerDistance = 10f;   // backs away if you get closer
    public float retreatStep = 4f;
    public float followAllyDistance = 6f;   // walks toward allies if farther than this

    [Header("Buff")]
    public float buffRadius = 8f;
    public float buffInterval = 6f;
    public float buffDuration = 4f;
    public float speedMultiplier = 1.4f;
    public Color buffColor = Color.green;

    NavMeshAgent agent;
    Transform player;
    Transform nearestAlly;
    float nextBuffTime;
    float nextAllyScanTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        agent.speed = moveSpeed;
        agent.stoppingDistance = 0f;
    }

    void Update()
    {
        if (player == null) return;

        // Look for the closest ally twice a second
        if (Time.time >= nextAllyScanTime)
        {
            FindNearestAlly();
            nextAllyScanTime = Time.time + 0.5f;
        }

        float playerDistance = Vector3.Distance(transform.position, player.position);

        if (playerDistance < minPlayerDistance)
        {
            Retreat();
        }
        else if (nearestAlly != null &&
                 Vector3.Distance(transform.position, nearestAlly.position) > followAllyDistance)
        {
            agent.SetDestination(nearestAlly.position);
        }
        else
        {
            agent.ResetPath();
        }

        if (Time.time >= nextBuffTime)
        {
            BuffNearbyAllies();
            nextBuffTime = Time.time + buffInterval;
        }
    }

    void FindNearestAlly()
    {
        BuffReceiver[] allies = FindObjectsByType<BuffReceiver>();
        float best = Mathf.Infinity;
        nearestAlly = null;

        foreach (BuffReceiver ally in allies)
        {
            float d = Vector3.Distance(transform.position, ally.transform.position);
            if (d < best)
            {
                best = d;
                nearestAlly = ally.transform;
            }
        }
    }

    void BuffNearbyAllies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, buffRadius);
        foreach (Collider hit in hits)
        {
            BuffReceiver ally = hit.GetComponentInParent<BuffReceiver>();
            if (ally != null)
            {
                ally.ApplyBuff(speedMultiplier, buffDuration, buffColor);
            }
        }
    }

    void Retreat()
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        away.Normalize();

        Vector3 target = transform.position + away * retreatStep;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(target, out hit, 2f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    // Shows the buff radius in the Scene view when selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, buffRadius);
    }
}