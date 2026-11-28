using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float stopDistance = 1.8f;
    public float detectionRange = 12f;

    [Header("Attack")]
    public float damage = 10f;
    [Range(0f, 0.5f)] public float damageVariance = 0.15f;
    public float attackCooldown = 1.2f;

    [Header("Roguelike randomness")]
    [Range(0f, 0.5f)] public float speedVariation = 0.2f;

    NavMeshAgent agent;
    Transform player;
    Health playerHealth;
    float nextAttackTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }

        moveSpeed *= Random.Range(1f - speedVariation, 1f + speedVariation);
        agent.speed = moveSpeed;
        agent.stoppingDistance = stopDistance;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > detectionRange)
        {
            agent.ResetPath();
        }
        else if (distance > stopDistance)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
            FacePlayer();
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (playerHealth == null || playerHealth.IsDead) return;
        if (Time.time < nextAttackTime) return;

        float dealt = DamageUtil.Roll(damage, damageVariance, 0f, 1f, out bool crit);
        playerHealth.TakeDamage(dealt);
        nextAttackTime = Time.time + attackCooldown;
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
}