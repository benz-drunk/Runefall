using UnityEngine;

[System.Serializable]
public class ScalingSettings
{
    [Header("What drives difficulty")]
    [Range(0f, 1f)] public float levelInfluence = 0.25f;   // 0 = wave number only, 1 = player level only

    [Header("Growth per difficulty step")]
    public float healthPerStep = 0.08f;       // +8% per step, compounding
    public float damagePerStep = 0.05f;       // +5% per step, compounding
    public float speedPerStep = 0.015f;       // +1.5% per step, not compounding
    public float maxSpeedMultiplier = 1.4f;   // speed never goes above this
    public float armorPerStep = 1.5f;         // flat armor added per step
    public float maxArmorBonus = 40f;
    public float rewardPerStep = 0.07f;       // +7% XP and gold per step, compounding

    [Header("Enemy mix shift (per wave)")]
    public float rangedChanceGrowth = 0.01f;
    public float maxRangedChance = 0.5f;
    public float supportChanceGrowth = 0.005f;
    public float maxSupportChance = 0.25f;

    [Header("Elites")]
    public int eliteStartWave = 3;
    [Range(0f, 1f)] public float eliteChanceBase = 0.05f;
    [Range(0f, 0.1f)] public float eliteChancePerWave = 0.005f;
    [Range(0f, 1f)] public float eliteChanceMax = 0.25f;
    public float eliteHealthMultiplier = 2f;
    public float eliteDamageMultiplier = 1.4f;
    public float eliteArmorBonus = 10f;
    public float eliteRewardMultiplier = 2.5f;
    public float eliteScale = 1.2f;
    public Color eliteColor = new Color(1f, 0.8f, 0.1f);
}

public static class EnemyScaler
{
    // Scales a freshly spawned enemy. Returns true if it became an elite.
    public static bool Apply(GameObject enemy, float steps, ScalingSettings s, int wave, bool allowElite)
    {
        float healthMult = Mathf.Pow(1f + s.healthPerStep, steps);
        float damageMult = Mathf.Pow(1f + s.damagePerStep, steps);
        float speedMult = Mathf.Min(s.maxSpeedMultiplier, 1f + s.speedPerStep * steps);
        float rewardMult = Mathf.Pow(1f + s.rewardPerStep, steps);
        float armorBonus = Mathf.Min(s.maxArmorBonus, s.armorPerStep * steps);

        // Elite roll
        bool elite = false;
        if (allowElite && wave >= s.eliteStartWave)
        {
            float chance = Mathf.Min(s.eliteChanceMax, s.eliteChanceBase + s.eliteChancePerWave * wave);
            elite = Random.value < chance;
        }

        if (elite)
        {
            healthMult *= s.eliteHealthMultiplier;
            damageMult *= s.eliteDamageMultiplier;
            rewardMult *= s.eliteRewardMultiplier;
            armorBonus += s.eliteArmorBonus;
        }

        // Health and armor. SetMaxHealth also fills current health.
        Health health = enemy.GetComponent<Health>();
        if (health != null)
        {
            health.SetArmor(health.armor + armorBonus);
            health.SetMaxHealth(health.maxHealth * healthMult);
        }

        // Damage and speed, set on whichever AI the enemy has.
        // This runs before each AI's Start(), which is where it reads its speed.
        EnemyAI melee = enemy.GetComponent<EnemyAI>();
        if (melee != null)
        {
            melee.damage *= damageMult;
            melee.moveSpeed *= speedMult;
        }

        RangedEnemyAI ranged = enemy.GetComponent<RangedEnemyAI>();
        if (ranged != null)
        {
            ranged.damageMultiplier = damageMult;
            ranged.moveSpeed *= speedMult;
        }

        SupportEnemyAI support = enemy.GetComponent<SupportEnemyAI>();
        if (support != null)
        {
            support.moveSpeed *= speedMult;
        }

        BossAI boss = enemy.GetComponent<BossAI>();
        if (boss != null)
        {
            boss.chargeDamage *= damageMult;
            boss.moveSpeed *= speedMult;
        }

        // Rewards
        XPReward xp = enemy.GetComponent<XPReward>();
        if (xp != null) xp.xpValue = Mathf.Max(1, Mathf.RoundToInt(xp.xpValue * rewardMult));

        GoldDrop gold = enemy.GetComponent<GoldDrop>();
        if (gold != null)
        {
            gold.minGold = Mathf.RoundToInt(gold.minGold * rewardMult);
            gold.maxGold = Mathf.Max(gold.minGold, Mathf.RoundToInt(gold.maxGold * rewardMult));
        }

        // Elite looks: bigger, golden, and renamed so the Console shows it
        if (elite)
        {
            enemy.name = "Elite " + enemy.name.Replace("(Clone)", "").Trim();
            enemy.transform.localScale *= s.eliteScale;

            Renderer r = enemy.GetComponentInChildren<Renderer>();
            if (r != null) r.material.color = s.eliteColor;
        }

        return elite;
    }
}