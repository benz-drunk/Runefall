using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    // Turned off by the menu script when the player dies
    [HideInInspector] public bool visible = true;

    Health health;
    Mana mana;
    Stamina stamina;
    Experience experience;
    Wallet wallet;
    PlayerLoadout loadout;

    void Start()
    {
        health = GetComponent<Health>();
        mana = GetComponent<Mana>();
        stamina = GetComponent<Stamina>();
        experience = GetComponent<Experience>();
        wallet = GetComponent<Wallet>();
        loadout = GetComponent<PlayerLoadout>();
    }

    void OnGUI()
    {
        if (!visible) return;
        if (health == null || mana == null || stamina == null) return;

        DrawBar(20, 20, health.currentHealth, health.maxHealth, Color.red, "HP");
        DrawBar(20, 50, mana.currentMana, mana.maxMana, Color.cyan, "MP");

        Color staminaColor = stamina.IsExhausted ? new Color(1f, 0.5f, 0f) : Color.yellow;
        string staminaLabel = stamina.IsExhausted ? "SP (tired)" : "SP";
        DrawBar(20, 80, stamina.currentStamina, stamina.maxStamina, staminaColor, staminaLabel);

        if (experience != null)
        {
            if (experience.IsMaxLevel)
            {
                DrawBar(20, 110, 1f, 1f, Color.green, "LV " + experience.level + " MAX");
            }
            else
            {
                DrawBar(20, 110, experience.currentXP, experience.XPToNextLevel, Color.green, "LV " + experience.level + " XP");
            }
        }

        if (wallet != null)
        {
            GUI.color = new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect(22, 140, 200, 20), "Gold: " + wallet.gold);
        }

        if (loadout != null && loadout.ActiveSet != null)
        {
            GUI.color = Color.white;
            WeaponSet set = loadout.ActiveSet;
            float y = 165;

            GUI.Label(new Rect(22, y, 500, 20), "Set " + (loadout.activeSetIndex + 1) + " of " + loadout.sets.Length);
            y += 20;

            if (set.IsPair)
            {
                string first = loadout.NextPairIndex == 0 ? "> " : "   ";
                string second = loadout.NextPairIndex == 1 ? "> " : "   ";
                GUI.Label(new Rect(22, y, 500, 20), first + Describe(set.primary));
                GUI.Label(new Rect(22, y + 20, 500, 20), second + Describe(set.secondary));
            }
            else
            {
                GUI.Label(new Rect(22, y, 500, 20), Describe(set.primary));
            }
        }
    }

    string Describe(WeaponInstance w)
    {
        if (w == null || w.IsEmpty) return "-";

        string text = w.weapon.weaponName;

        Element element = w.GetElement();
        if (element != Element.Physical) text += " [" + element + "]";

        string runeNames = "";
        for (int i = 0; i < WeaponInstance.RuneSlots; i++)
        {
            RuneData rune = w.GetRune(i);
            if (rune != null) runeNames += (runeNames == "" ? "" : ", ") + rune.runeName;
        }
        if (runeNames != "") text += " (" + runeNames + ")";

        return text;
    }

    void DrawBar(float x, float y, float value, float max, Color color, string label)
    {
        float width = 200f;
        float height = 20f;

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x - 2, y - 2, width + 4, height + 4), Texture2D.whiteTexture);

        GUI.color = color;
        GUI.DrawTexture(new Rect(x, y, width * Mathf.Clamp01(value / max), height), Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(new Rect(x + 4, y, width, height), label + " " + Mathf.CeilToInt(value) + " / " + Mathf.CeilToInt(max));
    }
}