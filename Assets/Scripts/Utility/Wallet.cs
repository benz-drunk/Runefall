using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public int gold = 0;

    // Other scripts (a shop, the HUD) can listen to this later
    public event Action<int> OnGoldChanged;

    public void AddGold(int amount)
    {
        if (amount <= 0) return;

        gold += amount;
        Debug.Log("+" + amount + " gold (total " + gold + ")");

        if (OnGoldChanged != null) OnGoldChanged(gold);
    }

    public bool CanAfford(int cost)
    {
        return gold >= cost;
    }

    // Returns true and spends the gold if you can afford it
    public bool TrySpend(int cost)
    {
        if (gold < cost) return false;

        gold -= cost;
        if (OnGoldChanged != null) OnGoldChanged(gold);
        return true;
    }
}