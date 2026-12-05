using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public const float MaxLifeSteal = 0.5f;

    CharacterClassData classData;

    // Bonuses from what you are holding. Replaced whenever you swap weapons.
    readonly List<StatModifier> equipmentModifiers = new List<StatModifier>();

    // Bonuses that stay (shop upgrades, level-up picks). Never wiped by swapping weapons.
    readonly List<StatModifier> permanentModifiers = new List<StatModifier>();

    Health health;
    PlayerMovement movement;
    Mana mana;
    Stamina stamina;

    // Read by PlayerCombat
    public float CritBonus { get; private set; }
    public float DamageMultiplier { get; private set; } = 1f;
    public float ElementalPower { get; private set; } = 1f;
    public float LifeSteal { get; private set; }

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
        equipmentModifiers.Clear();
        if (newModifiers != null) equipmentModifiers.AddRange(newModifiers);
        Recalculate(false);
    }

    // For shop upgrades and level-up picks
    public void AddPermanentModifier(StatModifier modifier)
    {
        if (modifier == null) return;
        permanentModifiers.Add(modifier);
        Recalculate(false);
    }

    public void ClearPermanentModifiers()
    {
        permanentModifiers.Clear();
        Recalculate(false);
    }

    // Called whenever one of your hits lands. Heals you by your lifesteal share.
    public void OnDamageDealt(float damageDealt)
    {
        if (LifeSteal <= 0f || damageDealt <= 0f) return;
        if (health == null || health.IsDead) return;

        float healed = damageDealt * LifeSteal;
        health.Heal(healed);
        Debug.Log("Lifesteal healed " + healed.ToString("0.0"));
    }

    float Sum(StatType stat)
    {
        float total = 0f;

        foreach (StatModifier m in equipmentModifiers)
        {
            if (m.stat == stat) total += m.value;
        }

        foreach (StatModifier m in permanentModifiers)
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
        LifeSteal = Mathf.Clamp(Sum(StatType.LifeSteal), 0f, MaxLifeSteal);
    }
}