using UnityEngine;

public class GoldDrop : MonoBehaviour
{
    public GameObject coinPrefab;

    [Header("Amount")]
    public int minGold = 5;
    public int maxGold = 15;
    [Range(1, 10)] public int coinCount = 1;   // the total is split across this many coins

    [Header("Chance and placement")]
    [Range(0f, 1f)] public float dropChance = 1f;   // 1 means always drops
    public float scatterRadius = 0.8f;
    public float heightOffset = 0f;                 // raise or lower where coins appear

    // Called by Health when this enemy dies
    public void Drop()
    {
        if (coinPrefab == null) return;
        if (Random.value > dropChance) return;

        int total = Random.Range(minGold, maxGold + 1);
        if (total <= 0) return;

        int coins = Mathf.Min(coinCount, total);
        int perCoin = total / coins;
        int remainder = total - perCoin * coins;

        for (int i = 0; i < coins; i++)
        {
            Vector2 offset = Random.insideUnitCircle * scatterRadius;
            Vector3 position = transform.position + new Vector3(offset.x, heightOffset, offset.y);

            GameObject coin = Instantiate(coinPrefab, position, Quaternion.identity);

            GoldPickup pickup = coin.GetComponent<GoldPickup>();
            if (pickup != null)
            {
                // The first coin carries any leftover so the total stays exact
                pickup.SetValue(perCoin + (i == 0 ? remainder : 0));
            }
        }
    }
}