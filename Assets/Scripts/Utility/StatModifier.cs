using UnityEngine;

public enum StatType
{
    MaxHealth,          // flat amount
    Armor,              // flat amount
    DodgeChance,        // adds to the fraction, 0.05 = +5%
    CritChance,         // adds to the fraction, 0.05 = +5%
    MoveSpeedPercent,   // 0.1 = +10% movement speed
    DamagePercent,      // 0.1 = +10% weapon damage
    MaxMana,            // flat amount
    MaxStamina,         // flat amount
    LifeSteal           // fraction of damage dealt returned as health, 0.05 = 5%
}

[System.Serializable]
public class StatModifier
{
    public StatType stat;
    public float value;
}