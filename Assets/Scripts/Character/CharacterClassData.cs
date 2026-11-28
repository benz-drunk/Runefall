using UnityEngine;

[System.Serializable]
public class WeaponProficiency
{
    public WeaponType weapon;
    public float damageMultiplier = 1f;
}

[CreateAssetMenu(fileName = "NewClass", menuName = "Game/Character Class")]
public class CharacterClassData : ScriptableObject
{
    public string className = "Class";
    public Color bodyColor = Color.white;

    [Header("Stats")]
    public float maxHealth = 100f;
    public float armor = 0f;
    [Range(0f, 0.75f)] public float dodgeChance = 0f;
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    [Range(0f, 1f)] public float bonusCritChance = 0f;

    [Header("Elemental")]
    public float elementalPower = 1f;   // multiplies damage from non-Physical weapons

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaRegen = 15f;

    [Header("Mana and regeneration")]
    public float maxMana = 50f;
    public float manaRegen = 3f;
    public float healthRegen = 0.5f;
    public float healthRegenDelay = 5f;

    [Header("Weapons")]
    public WeaponData startingWeapon;
    public float defaultMultiplier = 0.5f;   // used for weapons not listed below
    public WeaponProficiency[] proficiencies;

    public float GetMultiplier(WeaponType type)
    {
        foreach (WeaponProficiency p in proficiencies)
        {
            if (p.weapon == type) return p.damageMultiplier;
        }
        return defaultMultiplier;
    }
}