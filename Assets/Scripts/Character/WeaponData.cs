using UnityEngine;

public enum WeaponType { Sword, Dagger, Shield, Bow, Crossbow, Sling, Staff }
public enum AttackStyle { Melee, Projectile }

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName = "Weapon";
    public WeaponType type = WeaponType.Sword;
    public AttackStyle style = AttackStyle.Melee;
    public bool isLight = false;   // tick for weapons that can be wielded as a pair

    [Header("Stats")]
    public float damage = 10f;
    public float attackCooldown = 0.6f;

    [Header("Randomness")]
    [Range(0f, 0.5f)] public float damageVariance = 0.15f;
    [Range(0f, 1f)] public float critChance = 0.1f;
    public float critMultiplier = 2f;

    [Header("Element")]
    public Element element = Element.Physical;
    [Range(0f, 1f)] public float statusChance = 0.25f;   // chance a hit starts a burn or poison
    public float statusDamagePerSecond = 6f;
    public float statusDuration = 3f;

    [Header("Melee only")]
    public float meleeRange = 2.5f;
    [Range(10f, 360f)] public float meleeArc = 100f;

    [Header("Projectile only")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 20f;
    public float projectileLifetime = 2f;

    // Called after a hit lands. Rolls the status chance and applies burn or poison.
    public void TryApplyStatus(Health target)
    {
        if (target == null || element == Element.Physical) return;
        if (Random.value > statusChance) return;

        target.ApplyStatus(element, statusDamagePerSecond, statusDuration);
    }
}