using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RangedEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRange = 18f;
    public float minRange = 6f;     // closer than this, it backs away
    public float maxRange = 10f;    // farther than this, it chases
    public float retreatStep = 4f;

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;     // optional: overrides the height and forward settings
    public float fireCooldown = 1.5f;

    [Header("Aiming heights (measured from each pivot)")]
    [Range(-2f, 3f)] public float fireHeight = 0f;     // where the shot leaves THIS enemy
    [Range(-2f, 3f)] public float targetHeight = 0f;   // where it aims on the PLAYER
    [Range(0f, 2f)] public float fireForwardOffset = 0.8f;

    [Header("Roguelike randomness")]
    [Range(0f, 0.5f)] public float variation = 0.2f;

    // Set by the enemy scaler when the enemy spawns
    [HideInInspector] public float damageMultiplier = 1f;

    NavMeshAgent agent;
    Transform player;
    float nextFireTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        moveSpeed *= Random.Range(1f - variation, 1f + variation);
        fireCooldown *= Random.Range(1f - variation, 1f + variation);

        agent.speed = moveSpeed;
        agent.stoppingDistance = 0f;
        agent.updateRotation = false;   // this script handles turning
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > detectionRange)
        {
            agent.ResetPath();
            return;
        }

        FacePlayer();

        if (distance > maxRange)
        {
            agent.SetDestination(player.position);
        }
        else if (distance < minRange)
        {
            Retreat();
        }
        else
        {
            agent.ResetPath();
        }

        if (distance <= maxRange)
        {
            TryShoot();
        }
    }

    Vector3 GetSpawnPosition()
    {
        if (firePoint != null) return firePoint.position;
        return transform.position + Vector3.up * fireHeight + transform.forward * fireForwardOffset;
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

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
        }
    }

    void TryShoot()
    {
        if (projectilePrefab == null) return;
        if (Time.time < nextFireTime) return;

        Vector3 spawnPos = GetSpawnPosition();
        Vector3 target = player.position + Vector3.up * targetHeight;
        Quaternion aim = Quaternion.LookRotation(target - spawnPos);

        GameObject shot = Instantiate(projectilePrefab, spawnPos, aim);

        // Scale this shot's damage (the prefab itself is never changed)
        EnemyProjectile projectile = shot.GetComponent<EnemyProjectile>();
        if (projectile != null) projectile.damage *= damageMultiplier;

        nextFireTime = Time.time + fireCooldown;
    }

    // Select the enemy to see where it shoots from (red) and, in Play mode, where it aims (yellow)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetSpawnPosition(), 0.15f);

        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position + Vector3.up * targetHeight, 0.15f);
        }
    }
}