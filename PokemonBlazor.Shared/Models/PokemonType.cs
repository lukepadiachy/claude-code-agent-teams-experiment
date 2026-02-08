namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents a Pokémon type with its slot position.
/// </summary>
public record PokemonType
{
    public int Slot { get; init; }  // 1 = primary type, 2 = secondary type
    public string Name { get; init; } = string.Empty;
}
