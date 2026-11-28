using UnityEngine;

public class GoldPickup : MonoBehaviour
{
    public int value = 5;

    [Header("Collecting")]
    public float magnetRange = 4f;     // coins start flying to you inside this distance
    public float magnetSpeed = 12f;
    public float collectRange = 0.9f;  // close enough to pick up
    public float lifetime = 30f;       // seconds before an uncollected coin disappears

    [Header("Looks")]
    public float bobHeight = 0.1f;
    public float bobSpeed = 3f;
    public float spinSpeed = 120f;

    Transform player;
    Wallet wallet;
    float baseY;
    float spawnTime;
    bool magnetized;

    public void SetValue(int newValue)
    {
        value = newValue;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            wallet = p.GetComponent<Wallet>();
        }

        baseY = transform.position.y;
        spawnTime = Time.time;
    }

    void Update()
    {
        if (Time.time >= spawnTime + lifetime)
        {
            Destroy(gameObject);
            return;
        }

        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
        float distance = flat.magnitude;

        if (distance <= collectRange)
        {
            Collect();
            return;
        }

        if (distance <= magnetRange) magnetized = true;

        if (magnetized)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, magnetSpeed * Time.deltaTime);
        }
        else
        {
            Vector3 pos = transform.position;
            pos.y = baseY + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = pos;
        }
    }

    void Collect()
    {
        if (wallet != null) wallet.AddGold(value);
        Destroy(gameObject);
    }
}