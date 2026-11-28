using UnityEngine;

public class Stamina : MonoBehaviour
{
    public float maxStamina = 100f;
    public float currentStamina;

    [Header("Costs")]
    public float sprintDrainPerSecond = 20f;
    public float jumpCost = 15f;

    [Header("Regeneration")]
    public float regenPerSecond = 15f;
    public float regenDelay = 1f;                 // pause after using stamina
    public float exhaustedRegenDelay = 2f;        // longer pause after hitting zero
    [Range(0f, 1f)] public float recoverThreshold = 0.25f;   // fraction needed to end exhaustion

    public bool IsExhausted { get; private set; }
    public bool CanSprint { get { return !IsExhausted && currentStamina > 0f; } }

    float lastUseTime = -999f;

    void Awake()
    {
        currentStamina = maxStamina;
    }

    void Update()
    {
        float delay = IsExhausted ? exhaustedRegenDelay : regenDelay;

        if (currentStamina < maxStamina && Time.time >= lastUseTime + delay)
        {
            currentStamina = Mathf.Min(maxStamina, currentStamina + regenPerSecond * Time.deltaTime);
        }

        if (IsExhausted && currentStamina >= maxStamina * recoverThreshold)
        {
            IsExhausted = false;
        }
    }

    public void SetStats(float max, float regen)
    {
        maxStamina = max;
        regenPerSecond = regen;
        currentStamina = maxStamina;
        IsExhausted = false;
    }

    // Continuous drain, used every frame while sprinting
    public void Drain(float amount)
    {
        currentStamina -= amount;
        lastUseTime = Time.time;

        if (currentStamina <= 0f)
        {
            currentStamina = 0f;
            IsExhausted = true;
        }
    }

    // One-off cost, used for jumping. Returns false if you can't afford it.
    public bool TryUse(float cost)
    {
        if (IsExhausted || currentStamina < cost) return false;

        currentStamina -= cost;
        lastUseTime = Time.time;

        if (currentStamina <= 0f)
        {
            currentStamina = 0f;
            IsExhausted = true;
        }
        return true;
    }
}