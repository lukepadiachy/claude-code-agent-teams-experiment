namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents the base stats of a Pokémon.
/// </summary>
public record PokemonStats
{
    public int HP { get; init; }
    public int Attack { get; init; }
    public int Defense { get; init; }
    public int SpecialAttack { get; init; }
    public int SpecialDefense { get; init; }
    public int Speed { get; init; }

    /// <summary>
    /// Total of all base stats.
    /// </summary>
    public int Total => HP + Attack + Defense + SpecialAttack + SpecialDefense + Speed;
}
