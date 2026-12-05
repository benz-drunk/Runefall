using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerProjectile : MonoBehaviour
{
    float damage;
    float speed = 20f;
    bool isCrit;
    Element element = Element.Physical;
    WeaponInstance source;
    PlayerStats ownerStats;

    void Awake()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Collider>().isTrigger = true;
    }

    public void Setup(float newDamage, float newSpeed, float lifetime, bool crit, WeaponInstance sourceWeapon)
    {
        damage = newDamage;
        speed = newSpeed;
        isCrit = crit;
        source = sourceWeapon;
        element = source != null ? source.GetElement() : Element.Physical;

        // Find the player's stats so a landed hit can heal them (lifesteal)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) ownerStats = player.GetComponent<PlayerStats>();

        // Tint the projectile to match its element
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
        if (other.CompareTag("Player")) return;
        if (other.GetComponentInParent<PlayerProjectile>() != null) return;
        if (other.GetComponentInParent<EnemyProjectile>() != null) return;

        Health target = other.GetComponentInParent<Health>();
        if (target != null)
        {
            bool landed = target.TakeDamage(damage, isCrit, element);

            // Dodged: the shot flies straight through the target
            if (!landed) return;

            if (source != null) source.ApplyStatuses(target);
            if (ownerStats != null) ownerStats.OnDamageDealt(target.LastDamageTaken);
        }

        Destroy(gameObject);
    }
}