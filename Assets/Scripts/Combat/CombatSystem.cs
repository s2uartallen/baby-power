using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    [SerializeField] private float damageFluctuation = 0.1f; // ±10% damage variance

    /// <summary>
    /// Calculate damage based on weapon, attacker element, defender element
    /// </summary>
    public float CalculateDamage(float baseDamage, ElementType attackerElement, ElementType defenderElement)
    {
        float effectiveness = ElementSystem.GetElementEffectiveness(attackerElement, defenderElement);
        float variance = Random.Range(1f - damageFluctuation, 1f + damageFluctuation);
        float finalDamage = baseDamage * effectiveness * variance;
        
        return Mathf.Max(0, finalDamage); // Ensure damage is never negative
    }

    /// <summary>
    /// Check if attacker can hit defender (hit chance based on accuracy)
    /// </summary>
    public bool RollHit(float accuracy = 0.85f)
    {
        return Random.value <= accuracy;
    }

    /// <summary>
    /// Apply damage to a health component
    /// </summary>
    public void DealDamage(Health targetHealth, float damage)
    {
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
            Debug.Log($"Damage dealt: {damage}");
        }
    }
}
