using UnityEngine;

[CreateAssetMenu(fileName = "NewRune", menuName = "Game/Rune")]
public class RuneData : ScriptableObject
{
    public string runeName = "Rune";
    [TextArea] public string description;

    [Header("Element (leave Physical for none)")]
    public Element element = Element.Physical;
    [Range(0f, 1f)] public float statusChance = 0.25f;
    public float statusDamagePerSecond = 5f;
    public float statusDuration = 3f;

    [Header("Stat bonuses (apply while the weapon is held)")]
    public StatModifier[] statModifiers;

    // Called after a hit lands. Rolls the status chance and applies burn or poison.
    public void TryApplyStatus(Health target)
    {
        if (target == null || element == Element.Physical) return;
        if (Random.value > statusChance) return;

        target.ApplyStatus(element, statusDamagePerSecond, statusDuration);
    }
}