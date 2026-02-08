namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents the damage multiplier when one type attacks another.
/// </summary>
public record TypeEffectiveness
{
    public string AttackingType { get; init; } = string.Empty;
    public string DefendingType { get; init; } = string.Empty;

    /// <summary>
    /// Damage multiplier: 0 (immune), 0.5 (not very effective), 1 (normal), 2 (super effective)
    /// Can be 0.25 or 4 for dual-type combinations.
    /// </summary>
    public double Multiplier { get; init; }
}
