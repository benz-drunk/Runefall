using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    CharacterClassData classData;
    readonly List<StatModifier> modifiers = new List<StatModifier>();

    Health health;
    PlayerMovement movement;
    Mana mana;
    Stamina stamina;

    // Read by PlayerCombat
    public float CritBonus { get; private set; }
    public float DamageMultiplier { get; private set; } = 1f;
    public float ElementalPower { get; private set; } = 1f;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        if (health == null) health = GetComponent<Health>();
        if (movement == null) movement = GetComponent<PlayerMovement>();
        if (mana == null) mana = GetComponent<Mana>();
        if (stamina == null) stamina = GetComponent<Stamina>();
    }

    // Choosing a class refills health, mana and stamina
    public void SetClass(CharacterClassData newClass)
    {
        classData = newClass;
        Recalculate(true);
    }

    // Changing equipment keeps your current health, mana and stamina as the same fraction
    public void SetModifiers(List<StatModifier> newModifiers)
    {
        modifiers.Clear();
        if (newModifiers != null) modifiers.AddRange(newModifiers);
        Recalculate(false);
    }

    float Sum(StatType stat)
    {
        float total = 0f;
        foreach (StatModifier m in modifiers)
        {
            if (m.stat == stat) total += m.value;
        }
        return total;
    }

    void Recalculate(bool refill)
    {
        if (classData == null) return;
        Init();

        // Health
        float newMaxHealth = Mathf.Max(1f, classData.maxHealth + Sum(StatType.MaxHealth));
        float healthRatio = health.maxHealth > 0f ? health.currentHealth / health.maxHealth : 1f;
        health.maxHealth = newMaxHealth;
        health.currentHealth = refill ? newMaxHealth : newMaxHealth * healthRatio;

        health.SetArmor(classData.armor + Sum(StatType.Armor));
        health.SetDodge(classData.dodgeChance + Sum(StatType.DodgeChance));
        health.SetRegen(classData.healthRegen, classData.healthRegenDelay);

        // Movement
        float speedMultiplier = Mathf.Max(0.1f, 1f + Sum(StatType.MoveSpeedPercent));
        movement.walkSpeed = classData.walkSpeed * speedMultiplier;
        movement.sprintSpeed = classData.sprintSpeed * speedMultiplier;

        // Mana
        float newMaxMana = Mathf.Max(0f, classData.maxMana + Sum(StatType.MaxMana));
        if (refill)
        {
            mana.SetStats(newMaxMana, classData.manaRegen);
        }
        else
        {
            float manaRatio = mana.maxMana > 0f ? mana.currentMana / mana.maxMana : 1f;
            mana.maxMana = newMaxMana;
            mana.regenPerSecond = classData.manaRegen;
            mana.currentMana = newMaxMana * manaRatio;
        }

        // Stamina
        float newMaxStamina = Mathf.Max(1f, classData.maxStamina + Sum(StatType.MaxStamina));
        if (refill)
        {
            stamina.SetStats(newMaxStamina, classData.staminaRegen);
        }
        else
        {
            float staminaRatio = stamina.maxStamina > 0f ? stamina.currentStamina / stamina.maxStamina : 1f;
            stamina.maxStamina = newMaxStamina;
            stamina.regenPerSecond = classData.staminaRegen;
            stamina.currentStamina = newMaxStamina * staminaRatio;
        }

        // Combat numbers
        CritBonus = classData.bonusCritChance + Sum(StatType.CritChance);
        DamageMultiplier = 1f + Sum(StatType.DamagePercent);
        ElementalPower = classData.elementalPower;
    }
}