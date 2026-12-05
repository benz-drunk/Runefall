using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Mana))]
[RequireComponent(typeof(Stamina))]
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerLoadout))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Classes (press 1, 2, 3 to switch while testing)")]
    public CharacterClassData[] classes;
    public int startingClassIndex = 0;

    [Header("Optional")]
    public Transform firePoint;

    CharacterClassData currentClass;
    PlayerMovement movement;
    Health health;
    Mana mana;
    PlayerStats stats;
    PlayerLoadout loadout;
    Renderer rend;
    Camera cam;
    float nextAttackTime;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<Health>();
        mana = GetComponent<Mana>();
        stats = GetComponent<PlayerStats>();
        loadout = GetComponent<PlayerLoadout>();
        rend = GetComponentInChildren<Renderer>();
        cam = Camera.main;

        if (stats == null || loadout == null)
        {
            Debug.LogError("Add the Player Stats and Player Loadout components to the Player.");
            enabled = false;
            return;
        }

        SetClass(startingClassIndex);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        if (kb.digit1Key.wasPressedThisFrame) SetClass(0);
        if (kb.digit2Key.wasPressedThisFrame) SetClass(1);
        if (kb.digit3Key.wasPressedThisFrame) SetClass(2);

        // Testing only: press F to spend 20 mana
        if (kb.fKey.wasPressedThisFrame) mana.TrySpend(20f);

        if (currentClass == null) return;

        // No attacking while rolling or swapping weapons
        if (movement.IsRolling || loadout.IsSwapping) return;

        if (mouse.leftButton.isPressed && Time.time >= nextAttackTime)
        {
            WeaponInstance attacker = loadout.GetNextAttacker();
            if (attacker == null) return;

            Attack(mouse, attacker);
            nextAttackTime = Time.time + loadout.GetCooldown(attacker);
            loadout.AdvanceAttack();
        }
    }

    void SetClass(int index)
    {
        if (classes == null || index < 0 || index >= classes.Length) return;
        if (classes[index] == null) return;

        currentClass = classes[index];

        stats.SetClass(currentClass);
        loadout.OnClassChanged(currentClass);

        if (rend != null) rend.material.color = currentClass.bodyColor;

        WeaponInstance first = loadout.ActivePrimary;
        string weaponName = (first != null && first.weapon != null) ? first.weapon.weaponName : "none";
        Debug.Log("Class: " + currentClass.className + " | Weapon: " + weaponName);
    }

    void Attack(Mouse mouse, WeaponInstance attacker)
    {
        WeaponData weapon = attacker.weapon;

        Vector3 direction = GetAimDirection(mouse);
        transform.rotation = Quaternion.LookRotation(direction);

        float baseDamage = weapon.damage * currentClass.GetMultiplier(weapon.type) * stats.DamageMultiplier;

        // Classes with elemental power boost any elemental hit, including rune enchants
        if (attacker.GetElement() != Element.Physical)
        {
            baseDamage *= stats.ElementalPower;
        }

        if (weapon.style == AttackStyle.Melee)
        {
            MeleeAttack(attacker, direction, baseDamage);
        }
        else
        {
            FireProjectile(attacker, direction, baseDamage);
        }
    }

    float RollDamage(WeaponData weapon, float baseDamage, out bool isCrit)
    {
        float critChance = Mathf.Clamp01(weapon.critChance + stats.CritBonus);
        return DamageUtil.Roll(baseDamage, weapon.damageVariance, critChance, weapon.critMultiplier, out isCrit);
    }

    Vector3 GetAimDirection(Mouse mouse)
    {
        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);
            Vector3 direction = point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f) return direction.normalized;
        }

        return transform.forward;
    }

    void MeleeAttack(WeaponInstance attacker, Vector3 direction, float baseDamage)
    {
        WeaponData weapon = attacker.weapon;
        Element element = attacker.GetElement();

        HashSet<Health> alreadyHit = new HashSet<Health>();
        Collider[] hits = Physics.OverlapSphere(transform.position, weapon.meleeRange);

        foreach (Collider c in hits)
        {
            Health target = c.GetComponentInParent<Health>();
            if (target == null || target == health) continue;
            if (alreadyHit.Contains(target)) continue;

            Vector3 toTarget = target.transform.position - transform.position;
            toTarget.y = 0f;

            if (Vector3.Angle(direction, toTarget) <= weapon.meleeArc * 0.5f)
            {
                float damage = RollDamage(weapon, baseDamage, out bool isCrit);
                bool landed = target.TakeDamage(damage, isCrit, element);

                if (landed)
                {
                    attacker.ApplyStatuses(target);
                    stats.OnDamageDealt(target.LastDamageTaken);
                }

                alreadyHit.Add(target);
            }
        }
    }

    void FireProjectile(WeaponInstance attacker, Vector3 direction, float baseDamage)
    {
        WeaponData weapon = attacker.weapon;

        if (weapon.projectilePrefab == null)
        {
            Debug.LogWarning(weapon.weaponName + " has no Projectile Prefab assigned");
            return;
        }

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position + direction * 0.8f;

        GameObject shot = Instantiate(weapon.projectilePrefab, spawnPosition, Quaternion.LookRotation(direction));

        PlayerProjectile projectile = shot.GetComponent<PlayerProjectile>();
        if (projectile != null)
        {
            float damage = RollDamage(weapon, baseDamage, out bool isCrit);
            projectile.Setup(damage, weapon.projectileSpeed, weapon.projectileLifetime, isCrit, attacker);
        }
    }

    void OnDrawGizmosSelected()
    {
        PlayerLoadout l = GetComponent<PlayerLoadout>();
        if (l == null) return;

        WeaponInstance w = l.ActivePrimary;
        if (w != null && w.weapon != null && w.weapon.style == AttackStyle.Melee)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, w.weapon.meleeRange);
        }
    }
}