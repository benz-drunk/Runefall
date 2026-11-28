using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BossAI : MonoBehaviour
{
    enum State { Chase, Telegraph, Charge, Recover }

    [Header("Chasing")]
    public float moveSpeed = 2.5f;
    public float stopDistance = 3f;

    [Header("Charge attack")]
    public float chargeCooldown = 8f;
    public float chargeTriggerRange = 15f;
    public float telegraphTime = 1f;
    public float chargeSpeed = 14f;
    public float maxChargeTime = 1.5f;
    public float recoverTime = 1.5f;
    public Color telegraphColor = Color.red;

    [Header("Damage")]
    public float chargeDamage = 30f;
    [Range(0f, 0.5f)] public float damageVariance = 0.1f;
    public float hitRadius = 2f;

    NavMeshAgent agent;
    Transform player;
    Health playerHealth;
    Renderer rend;
    Color originalColor;

    State state = State.Chase;
    float stateEndTime;
    float nextChargeTime;
    float baseAcceleration;
    bool hitThisCharge;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalColor = rend.material.color;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }

        agent.speed = moveSpeed;
        agent.stoppingDistance = stopDistance;
        baseAcceleration = agent.acceleration;
        nextChargeTime = Time.time + chargeCooldown;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        switch (state)
        {
            case State.Chase:
                if (distance > stopDistance)
                    agent.SetDestination(player.position);
                else
                {
                    agent.ResetPath();
                    FacePlayer();
                }

                if (Time.time >= nextChargeTime &&
                    distance <= chargeTriggerRange &&
                    distance > stopDistance + 2f)
                {
                    StartTelegraph();
                }
                break;

            case State.Telegraph:
                FacePlayer();
                if (Time.time >= stateEndTime) StartCharge();
                break;

            case State.Charge:
                // Hit the player once per charge if close enough
                if (!hitThisCharge && playerHealth != null && distance <= hitRadius)
                {
                    float dealt = DamageUtil.Roll(chargeDamage, damageVariance, 0f, 1f, out bool crit);
                    playerHealth.TakeDamage(dealt);
                    hitThisCharge = true;
                }

                bool arrived = !agent.pathPending && agent.remainingDistance <= 0.5f;
                if (Time.time >= stateEndTime || arrived) StartRecover();
                break;

            case State.Recover:
                if (Time.time >= stateEndTime) state = State.Chase;
                break;
        }
    }

    void StartTelegraph()
    {
        agent.ResetPath();
        SetColor(telegraphColor);
        state = State.Telegraph;
        stateEndTime = Time.time + telegraphTime;
    }

    void StartCharge()
    {
        // Aim a little past the player so the boss overshoots
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        direction.Normalize();
        Vector3 target = player.position + direction * 3f;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(target, out hit, 4f, NavMesh.AllAreas))
        {
            target = hit.position;
        }

        SetColor(originalColor);
        agent.stoppingDistance = 0f;
        agent.speed = chargeSpeed;
        agent.acceleration = 60f;
        agent.SetDestination(target);

        hitThisCharge = false;
        state = State.Charge;
        stateEndTime = Time.time + maxChargeTime;
    }

    void StartRecover()
    {
        agent.ResetPath();
        agent.speed = moveSpeed;
        agent.acceleration = baseAcceleration;
        agent.stoppingDistance = stopDistance;

        state = State.Recover;
        stateEndTime = Time.time + recoverTime;
        nextChargeTime = Time.time + chargeCooldown;
    }

    void SetColor(Color c)
    {
        if (rend != null) rend.material.color = c;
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