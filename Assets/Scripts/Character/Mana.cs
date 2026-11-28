using UnityEngine;

public class Mana : MonoBehaviour
{
    public float maxMana = 50f;
    public float currentMana;
    public float regenPerSecond = 3f;

    void Awake()
    {
        currentMana = maxMana;
    }

    void Update()
    {
        if (currentMana < maxMana)
        {
            currentMana = Mathf.Min(maxMana, currentMana + regenPerSecond * Time.deltaTime);
        }
    }

    public void SetStats(float max, float regen)
    {
        maxMana = max;
        regenPerSecond = regen;
        currentMana = maxMana;
    }

    public bool HasEnough(float cost)
    {
        return currentMana >= cost;
    }

    // Returns true and spends the mana if you can afford it
    public bool TrySpend(float cost)
    {
        if (currentMana < cost) return false;
        currentMana -= cost;
        return true;
    }

    public void Restore(float amount)
    {
        currentMana = Mathf.Min(maxMana, currentMana + amount);
    }
}