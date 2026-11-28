using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 5f;
    public float damage = 8f;
    [Range(0f, 0.5f)] public float variance = 0.15f;

    [Header("Element")]
    public Element element = Element.Physical;
    [Range(0f, 1f)] public float statusChance = 0.3f;
    public float statusDamagePerSecond = 4f;
    public float statusDuration = 3f;

    void Awake()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Collider>().isTrigger = true;
    }

    void Start()
    {
        if (element != Element.Physical)
        {
            Renderer r = GetComponentInChildren<Renderer>();
            if (r != null) r.material.color = ElementUtil.GetColor(element);
        }

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignore enemies and all projectiles
        if (other.GetComponentInParent<NavMeshAgent>() != null) return;
        if (other.GetComponentInParent<EnemyProjectile>() != null) return;
        if (other.GetComponentInParent<PlayerProjectile>() != null) return;

        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponentInParent<Health>();
            if (playerHealth != null)
            {
                float dealt = DamageUtil.Roll(damage, variance, 0f, 1f, out bool crit);
                bool landed = playerHealth.TakeDamage(dealt, false, element);

                // Dodged: the shot flies straight through the player
                if (!landed) return;

                if (element != Element.Physical && Random.value <= statusChance)
                {
                    playerHealth.ApplyStatus(element, statusDamagePerSecond, statusDuration);
                }
            }
        }

        Destroy(gameObject);
    }
}