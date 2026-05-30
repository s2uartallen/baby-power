using UnityEngine;

public enum ElementType
{
    Water,
    Fire,
    Earth,
    Invisible,
    Electric,
    Hypnotize,
    Rock,
    Metal,
    Mirror
}

public class ElementSystem : MonoBehaviour
{
    /// <summary>
    /// Element effectiveness matrix
    /// Water > Fire > Earth > Water (cycle)
    /// Electric > Water, Rock > Electric, Metal > Rock, Invisible > Metal, Mirror > Invisible, Hypnotize > Mirror
    /// </summary>
    public static float GetElementEffectiveness(ElementType attacker, ElementType defender)
    {
        // Standard effectiveness multipliers
        const float SuperEffective = 1.5f;
        const float NotVeryEffective = 0.66f;
        const float Normal = 1.0f;

        // Water > Fire > Earth > Water
        if (attacker == ElementType.Water && defender == ElementType.Fire) return SuperEffective;
        if (attacker == ElementType.Fire && defender == ElementType.Earth) return SuperEffective;
        if (attacker == ElementType.Earth && defender == ElementType.Water) return SuperEffective;

        // Electric > Water, Rock > Electric, Metal > Rock
        if (attacker == ElementType.Electric && defender == ElementType.Water) return SuperEffective;
        if (attacker == ElementType.Rock && defender == ElementType.Electric) return SuperEffective;
        if (attacker == ElementType.Metal && defender == ElementType.Rock) return SuperEffective;

        // Invisible > Metal, Mirror > Invisible, Hypnotize > Mirror
        if (attacker == ElementType.Invisible && defender == ElementType.Metal) return SuperEffective;
        if (attacker == ElementType.Mirror && defender == ElementType.Invisible) return SuperEffective;
        if (attacker == ElementType.Hypnotize && defender == ElementType.Mirror) return SuperEffective;

        // Reverse effectiveness (not very effective)
        if (attacker == ElementType.Fire && defender == ElementType.Water) return NotVeryEffective;
        if (attacker == ElementType.Earth && defender == ElementType.Fire) return NotVeryEffective;
        if (attacker == ElementType.Water && defender == ElementType.Earth) return NotVeryEffective;

        return Normal;
    }

    public static string GetElementDescription(ElementType element)
    {
        return element switch
        {
            ElementType.Water => "Splash damage, slows enemies",
            ElementType.Fire => "Burn damage over time, area damage",
            ElementType.Earth => "Heavy knockback, ground tremors",
            ElementType.Invisible => "Stealth attacks, dodge damage",
            ElementType.Electric => "Chain damage, stun effect",
            ElementType.Hypnotize => "Control enemies, confuse effects",
            ElementType.Rock => "Heavy damage, knockback, armor",
            ElementType.Metal => "Defense boost, reflect damage",
            ElementType.Mirror => "Reflect damage, copy attacks",
            _ => "Unknown element"
        };
    }

    public static Color GetElementColor(ElementType element)
    {
        return element switch
        {
            ElementType.Water => new Color(0.2f, 0.6f, 1f),
            ElementType.Fire => new Color(1f, 0.4f, 0f),
            ElementType.Earth => new Color(0.6f, 0.4f, 0.2f),
            ElementType.Invisible => new Color(0.7f, 0.7f, 0.7f),
            ElementType.Electric => new Color(1f, 1f, 0f),
            ElementType.Hypnotize => new Color(0.8f, 0.2f, 0.8f),
            ElementType.Rock => new Color(0.5f, 0.5f, 0.5f),
            ElementType.Metal => new Color(0.8f, 0.8f, 0.9f),
            ElementType.Mirror => new Color(0.9f, 0.9f, 1f),
            _ => Color.white
        };
    }
}
