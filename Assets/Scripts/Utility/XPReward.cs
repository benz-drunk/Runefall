using UnityEngine;

public class XPReward : MonoBehaviour
{
    public int xpValue = 10;
    [Range(0f, 0.5f)] public float variance = 0.1f;   // 0.1 means 90% to 110% of the value

    // Called by Health when this enemy dies
    public void Award()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        Experience experience = player.GetComponent<Experience>();
        if (experience == null)
        {
            Debug.LogWarning("The Player has no Experience component, so no XP was given");
            return;
        }

        float rolled = xpValue * Random.Range(1f - variance, 1f + variance);
        experience.AddXP(Mathf.Max(1, Mathf.RoundToInt(rolled)));
    }
}