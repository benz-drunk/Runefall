using UnityEngine;

[System.Serializable]
public class ElementModifier
{
    public Element element;
    [Range(0f, 3f)] public float multiplier = 1f;   // 1.5 = weak, 0.5 = resists, 0 = immune
}

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Defense")]
    public float armor = 0f;   // reduces Physical damage only
    [Range(0f, 0.75f)] public float dodgeChance = 0f;   // 0.1 means 10% of hits miss

    [Header("Elements (weaknesses and resistances)")]
    public ElementModifier[] elementModifiers;

    [Header("Regeneration")]
    public float regenPerSecond = 0f;   // 0 means no regen (good for enemies)
    public float regenDelay = 5f;       // seconds after taking damage before regen starts

    public bool IsDead { get; private set; }

    // How much health the most recent hit actually removed (used by lifesteal)
    public float LastDamageTaken { get; private set; }

    float lastDamageTime = -999f;
    float invulnerableUntil = -999f;

    public bool IsInvulnerable
    {
        get { return Time.time < invulnerableUntil; }
    }

    // Fraction of Physical damage removed by armor, for example 0.33 means 33% less
    public float DamageReduction
    {
        get { return armor / (armor + 100f); }
    }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (IsDead || regenPerSecond <= 0f) return;
        if (currentHealth >= maxHealth) return;
        if (Time.time < lastDamageTime + regenDelay) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + regenPerSecond * Time.deltaTime);
    }

    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        currentHealth = maxHealth;
    }

    public void SetRegen(float perSecond, float delay)
    {
        regenPerSecond = perSecond;
        regenDelay = delay;
    }

    public void SetArmor(float value)
    {
        armor = Mathf.Max(0f, value);
    }

    public void SetDodge(float value)
    {
        dodgeChance = Mathf.Clamp(value, 0f, 0.75f);
    }

    // Makes this object untouchable for a number of seconds (used by the dodge roll)
    public void GrantInvulnerability(float seconds)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
    }

    public float GetElementMultiplier(Element element)
    {
        if (elementModifiers == null) return 1f;

        foreach (ElementModifier m in elementModifiers)
        {
            if (m.element == element) return m.multiplier;
        }
        return 1f;
    }

    // Starts a burn or poison on this object. Called when an elemental hit lands.
    public void ApplyStatus(Element element, float damagePerSecond, float duration)
    {
        if (IsDead) return;

        // Only Fire and Poison have an effect for now. Ice and Lightning come later.
        if (element != Element.Fire && element != Element.Poison) return;

        // Immune targets can't be afflicted
        if (GetElementMultiplier(element) <= 0f) return;

        StatusEffects effects = GetComponent<StatusEffects>();
        if (effects == null) effects = gameObject.AddComponent<StatusEffects>();

        effects.ApplyDot(element, damagePerSecond, duration);
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    // Returns true if the hit landed, false if it was avoided (or the target is already dead).
    // canBeAvoided = false skips dodge and roll invulnerability (used by burn and poison ticks).
    public bool TakeDamage(float amount, bool isCrit = false, Element element = Element.Physical, bool canBeAvoided = true)
    {
        LastDamageTaken = 0f;

        if (IsDead) return false;

        if (canBeAvoided)
        {
            // Mid-roll: nothing can land
            if (IsInvulnerable) return false;

            // Passive dodge chance
            if (dodgeChance > 0f && Random.value < dodgeChance)
            {
                Debug.Log(name + " DODGED");
                return false;
            }
        }

        // Elemental weakness or resistance
        float elementMultiplier = GetElementMultiplier(element);
        if (elementMultiplier <= 0f)
        {
            Debug.Log(name + " is immune to " + element);
            return true;
        }

        // Armor only reduces Physical damage.
        // To make armor reduce everything, change this line to: float armorReduction = DamageReduction;
        float armorReduction = element == Element.Physical ? DamageReduction : 0f;

        float reduced = Mathf.Max(1f, Mathf.Round(amount * elementMultiplier * (1f - armorReduction)));

        // Only count health that was really there, so overkill doesn't over-heal a lifesteal attacker
        LastDamageTaken = Mathf.Min(reduced, Mathf.Max(0f, currentHealth));

        currentHealth -= reduced;
        lastDamageTime = Time.time;

        string prefix = isCrit ? "CRIT! " : "";
        string note = "";
        if (element != Element.Physical)
        {
            string result = elementMultiplier > 1f ? ", WEAK" : (elementMultiplier < 1f ? ", resisted" : "");
            note = " [" + element + result + "]";
        }
        else if (armor > 0f)
        {
            note = " (" + amount + " before armor)";
        }
        Debug.Log(prefix + name + " took " + reduced + " damage" + note + ", health: " + Mathf.Max(currentHealth, 0f));

        if (currentHealth <= 0f)
        {
            Die();
        }

        return true;
    }

    void Die()
    {
        IsDead = true;

        if (CompareTag("Player"))
        {
            Debug.Log("Game over");
            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = false;

            PlayerCombat combat = GetComponent<PlayerCombat>();
            if (combat != null) combat.enabled = false;
        }
        else
        {
            // Give the player XP
            XPReward reward = GetComponent<XPReward>();
            if (reward != null) reward.Award();

            // Drop gold
            GoldDrop gold = GetComponent<GoldDrop>();
            if (gold != null) gold.Drop();

            Destroy(gameObject);
        }
    }
}