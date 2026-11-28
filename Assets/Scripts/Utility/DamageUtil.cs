using UnityEngine;

public static class DamageUtil
{
    public static float Roll(float baseDamage, float variance, float critChance, float critMultiplier, out bool isCrit)
    {
        // Random spread, for example 0.15 gives 85% to 115% of the base damage
        float damage = baseDamage * Random.Range(1f - variance, 1f + variance);

        // Crit roll
        isCrit = Random.value < critChance;
        if (isCrit) damage *= critMultiplier;

        // Whole numbers, and never less than 1
        return Mathf.Max(1f, Mathf.Round(damage));
    }
}