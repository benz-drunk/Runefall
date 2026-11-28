using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BuffReceiver : MonoBehaviour
{
    // Not used yet. Your damage code can read this later.
    public float damageMultiplier = 1f;

    NavMeshAgent agent;
    Renderer rend;
    Color originalColor;
    float baseSpeed;
    float buffEndTime;
    bool buffed;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalColor = rend.material.color;
    }

    public void ApplyBuff(float speedMultiplier, float duration, Color tint)
    {
        // Only apply the speed boost once, then just extend the timer
        if (!buffed)
        {
            baseSpeed = agent.speed;
            agent.speed = baseSpeed * speedMultiplier;
            buffed = true;
            if (rend != null) rend.material.color = tint;
        }
        buffEndTime = Time.time + duration;
    }

    void Update()
    {
        if (buffed && Time.time >= buffEndTime)
        {
            agent.speed = baseSpeed;
            if (rend != null) rend.material.color = originalColor;
            buffed = false;
        }
    }
}