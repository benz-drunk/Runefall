using System;
using UnityEngine;

public class Experience : MonoBehaviour
{
    public int level = 1;
    public int currentXP = 0;
    public int maxLevel = 30;   // set to 0 for no maximum

    [Header("XP curve")]
    public int baseXPToLevel = 50;                        // XP needed to go from level 1 to 2
    [Range(1f, 2f)] public float growthPerLevel = 1.3f;   // each level needs this much more

    // Other scripts can listen to this later (stat boosts, effects, sounds)
    public event Action<int> OnLevelUp;

    public bool IsMaxLevel
    {
        get { return maxLevel > 0 && level >= maxLevel; }
    }

    // XP needed to finish the current level
    public int XPToNextLevel
    {
        get { return Mathf.RoundToInt(baseXPToLevel * Mathf.Pow(growthPerLevel, level - 1)); }
    }

    public void AddXP(int amount)
    {
        if (IsMaxLevel || amount <= 0) return;

        currentXP += amount;
        Debug.Log("Gained " + amount + " XP");

        // A while loop, so one big reward can give several levels at once
        while (!IsMaxLevel && currentXP >= XPToNextLevel)
        {
            currentXP -= XPToNextLevel;
            level++;
            Debug.Log("LEVEL UP! Now level " + level);

            if (OnLevelUp != null) OnLevelUp(level);
        }

        if (IsMaxLevel) currentXP = 0;
    }
}