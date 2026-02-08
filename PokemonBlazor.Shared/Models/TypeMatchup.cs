namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents the type matchup between an attacker and defender.
/// </summary>
public record TypeMatchup
{
    /// <summary>
    /// Effectiveness when the attacker uses moves of their own type (STAB).
    /// </summary>
    public double AttackerAdvantage { get; init; }

    /// <summary>
    /// Effectiveness when the defender receives attacks.
    /// </summary>
    public double DefenderWeakness { get; init; }

    /// <summary>
    /// Types the attacker is super effective against.
    /// </summary>
    public List<string> SuperEffectiveAgainst { get; init; } = [];

    /// <summary>
    /// Types the attacker is not very effective against.
    /// </summary>
    public List<string> NotVeryEffectiveAgainst { get; init; } = [];

    /// <summary>
    /// Types the attacker has no effect against.
    /// </summary>
    public List<string> ImmuneAgainst { get; init; } = [];
}
