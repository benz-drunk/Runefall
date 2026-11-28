using System.Collections.Generic;
using UnityEngine;

public class StatusEffects : MonoBehaviour
{
    class DotEffect
    {
        public Element element;
        public float damagePerSecond;
        public float endTime;
        public float nextTick;
    }

    public float tickInterval = 0.5f;

    readonly Dictionary<Element, DotEffect> effects = new Dictionary<Element, DotEffect>();
    Health health;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    public void ApplyDot(Element element, float damagePerSecond, float duration)
    {
        if (health == null || health.IsDead) return;

        DotEffect existing;
        if (effects.TryGetValue(element, out existing))
        {
            // Already afflicted: keep the stronger damage and restart the timer
            existing.damagePerSecond = Mathf.Max(existing.damagePerSecond, damagePerSecond);
            existing.endTime = Time.time + duration;
        }
        else
        {
            DotEffect fresh = new DotEffect();
            fresh.element = element;
            fresh.damagePerSecond = damagePerSecond;
            fresh.endTime = Time.time + duration;
            fresh.nextTick = Time.time + tickInterval;
            effects[element] = fresh;

            Debug.Log(name + " is afflicted with " + element);
        }
    }

    void Update()
    {
        if (health == null || health.IsDead || effects.Count == 0) return;

        List<Element> finished = new List<Element>();

        foreach (KeyValuePair<Element, DotEffect> pair in effects)
        {
            DotEffect e = pair.Value;

            if (Time.time >= e.nextTick)
            {
                e.nextTick += tickInterval;
                // Last value (false) means this damage can't be dodged
                health.TakeDamage(e.damagePerSecond * tickInterval, false, e.element, false);
            }

            if (Time.time >= e.endTime) finished.Add(pair.Key);
        }

        foreach (Element element in finished)
        {
            effects.Remove(element);
            Debug.Log(name + " is no longer afflicted with " + element);
        }
    }
}