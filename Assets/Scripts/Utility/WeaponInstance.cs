using System.Collections.Generic;
using UnityEngine;

// A weapon plus the runes socketed into it
[System.Serializable]
public class WeaponInstance
{
    public const int RuneSlots = 3;

    public WeaponData weapon;
    public RuneData[] runes = new RuneData[RuneSlots];

    public bool IsEmpty
    {
        get { return weapon == null; }
    }

    public RuneData GetRune(int slot)
    {
        if (runes == null || slot < 0 || slot >= RuneSlots || slot >= runes.Length) return null;
        return runes[slot];
    }

    public bool SocketRune(int slot, RuneData rune)
    {
        if (slot < 0 || slot >= RuneSlots) return false;

        if (runes == null) runes = new RuneData[RuneSlots];
        else if (runes.Length < RuneSlots) System.Array.Resize(ref runes, RuneSlots);

        runes[slot] = rune;
        return true;
    }

    // The element of this weapon's hits: its own, or else the first rune that has one
    public Element GetElement()
    {
        if (weapon == null) return Element.Physical;
        if (weapon.element != Element.Physical) return weapon.element;

        for (int i = 0; i < RuneSlots; i++)
        {
            RuneData rune = GetRune(i);
            if (rune != null && rune.element != Element.Physical) return rune.element;
        }

        return Element.Physical;
    }

    // Called after a hit lands: the weapon and every rune roll their own status
    public void ApplyStatuses(Health target)
    {
        if (weapon != null) weapon.TryApplyStatus(target);

        for (int i = 0; i < RuneSlots; i++)
        {
            RuneData rune = GetRune(i);
            if (rune != null) rune.TryApplyStatus(target);
        }
    }

    public void AddModifiersTo(List<StatModifier> list)
    {
        for (int i = 0; i < RuneSlots; i++)
        {
            RuneData rune = GetRune(i);
            if (rune != null && rune.statModifiers != null) list.AddRange(rune.statModifiers);
        }
    }
}

// One weapon, or two light weapons wielded together
[System.Serializable]
public class WeaponSet
{
    public WeaponInstance primary = new WeaponInstance();
    public WeaponInstance secondary = new WeaponInstance();

    public bool IsEmpty
    {
        get { return primary == null || primary.IsEmpty; }
    }

    // A pair only works when both weapons are marked Light
    public bool IsPair
    {
        get
        {
            return primary != null && secondary != null
                && !primary.IsEmpty && !secondary.IsEmpty
                && primary.weapon.isLight && secondary.weapon.isLight;
        }
    }
}