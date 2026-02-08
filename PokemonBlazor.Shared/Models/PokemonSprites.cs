namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents the sprite images for a Pokémon.
/// </summary>
public record PokemonSprites
{
    public string FrontDefault { get; init; } = string.Empty;
    public string FrontShiny { get; init; } = string.Empty;
    public string OfficialArtwork { get; init; } = string.Empty;
}
