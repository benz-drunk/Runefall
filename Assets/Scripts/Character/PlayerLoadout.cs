using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLoadout : MonoBehaviour
{
    [Header("Weapon sets (swap between them)")]
    public WeaponSet[] sets = new WeaponSet[2];
    public int activeSetIndex = 0;

    [Header("Keys")]
    public Key swapSetKey = Key.R;       // switches between sets
    public Key swapOrderKey = Key.T;     // switches which weapon of a light pair strikes first

    [Header("Timing")]
    public float swapDelay = 0.4f;
    [Range(0.2f, 1f)] public float pairCooldownMultiplier = 0.75f;   // light pairs attack faster

    PlayerStats stats;
    PlayerMovement movement;
    int nextPairIndex;     // 0 = primary strikes next, 1 = secondary
    float nextSwapTime;

    public bool IsSwapping
    {
        get { return Time.time < nextSwapTime; }
    }

    public int NextPairIndex
    {
        get { return nextPairIndex; }
    }

    public WeaponSet ActiveSet
    {
        get
        {
            if (sets == null || sets.Length == 0) return null;
            return sets[Mathf.Clamp(activeSetIndex, 0, sets.Length - 1)];
        }
    }

    public WeaponInstance ActivePrimary
    {
        get
        {
            WeaponSet set = ActiveSet;
            return set != null ? set.primary : null;
        }
    }

    public bool ActiveIsPair
    {
        get
        {
            WeaponSet set = ActiveSet;
            return set != null && set.IsPair;
        }
    }

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        movement = GetComponent<PlayerMovement>();
        EnsureSets();
    }

    void Start()
    {
        for (int i = 0; i < sets.Length; i++)
        {
            WeaponSet set = sets[i];
            if (!set.secondary.IsEmpty && !set.IsPair)
            {
                Debug.LogWarning("Set " + (i + 1) + ": the second weapon is ignored unless both weapons have Is Light ticked.");
            }
        }
    }

    void EnsureSets()
    {
        if (sets == null || sets.Length == 0) sets = new WeaponSet[2];

        for (int i = 0; i < sets.Length; i++)
        {
            if (sets[i] == null) sets[i] = new WeaponSet();
            if (sets[i].primary == null) sets[i].primary = new WeaponInstance();
            if (sets[i].secondary == null) sets[i].secondary = new WeaponInstance();
        }
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb[swapSetKey].wasPressedThisFrame) TrySwapSet();
        if (kb[swapOrderKey].wasPressedThisFrame) SwapPairOrder();
    }

    // Choosing a class puts its starting weapon in the first slot of set 1.
    // Any runes already socketed there stay.
    public void OnClassChanged(CharacterClassData newClass)
    {
        EnsureSets();
        sets[0].primary.weapon = newClass != null ? newClass.startingWeapon : null;
        activeSetIndex = 0;
        nextPairIndex = 0;
        ApplyModifiers();
    }

    void TrySwapSet()
    {
        if (IsSwapping || (movement != null && movement.IsRolling)) return;

        for (int i = 1; i < sets.Length; i++)
        {
            int candidate = (activeSetIndex + i) % sets.Length;
            if (!sets[candidate].IsEmpty)
            {
                activeSetIndex = candidate;
                nextPairIndex = 0;
                nextSwapTime = Time.time + swapDelay;
                ApplyModifiers();
                Debug.Log("Switched to set " + (activeSetIndex + 1));
                return;
            }
        }

        Debug.Log("No other weapon set to switch to");
    }

    void SwapPairOrder()
    {
        WeaponSet set = ActiveSet;
        if (set == null || !set.IsPair) return;

        WeaponInstance temp = set.primary;
        set.primary = set.secondary;
        set.secondary = temp;
        nextPairIndex = 0;

        Debug.Log(set.primary.weapon.weaponName + " now strikes first");
    }

    // Which weapon attacks on the next click
    public WeaponInstance GetNextAttacker()
    {
        WeaponSet set = ActiveSet;
        if (set == null || set.IsEmpty) return null;

        if (set.IsPair && nextPairIndex == 1) return set.secondary;
        return set.primary;
    }

    public float GetCooldown(WeaponInstance attacker)
    {
        float cooldown = attacker.weapon.attackCooldown;
        return ActiveIsPair ? cooldown * pairCooldownMultiplier : cooldown;
    }

    // Call after every attack so a light pair alternates
    public void AdvanceAttack()
    {
        nextPairIndex = ActiveIsPair ? 1 - nextPairIndex : 0;
    }

    // Rebuilds the stat bonuses from the runes on whatever you are holding
    public void ApplyModifiers()
    {
        if (stats == null) return;

        List<StatModifier> mods = new List<StatModifier>();
        WeaponSet set = ActiveSet;

        if (set != null)
        {
            if (set.primary != null) set.primary.AddModifiersTo(mods);
            if (set.IsPair) set.secondary.AddModifiersTo(mods);
        }

        stats.SetModifiers(mods);
    }

    // For loot and level-up rewards later
    public void SetWeapon(int setIndex, bool secondarySlot, WeaponData weapon)
    {
        if (setIndex < 0 || setIndex >= sets.Length) return;

        WeaponInstance slot = secondarySlot ? sets[setIndex].secondary : sets[setIndex].primary;
        slot.weapon = weapon;
        ApplyModifiers();
    }

    public void SocketRune(int setIndex, bool secondarySlot, int runeSlot, RuneData rune)
    {
        if (setIndex < 0 || setIndex >= sets.Length) return;

        WeaponInstance slot = secondarySlot ? sets[setIndex].secondary : sets[setIndex].primary;
        slot.SocketRune(runeSlot, rune);
        ApplyModifiers();
    }
}