namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents a Pokémon with all essential information.
/// </summary>
public record Pokemon
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int Height { get; init; }  // in decimetres (1m = 10dm)
    public int Weight { get; init; }  // in hectograms (1kg = 10hg)
    public PokemonStats Stats { get; init; } = new();
    public List<PokemonType> Types { get; init; } = [];
    public PokemonSprites Sprites { get; init; } = new();
    public List<string> Abilities { get; init; } = [];

    /// <summary>
    /// Returns height in meters for display.
    /// </summary>
    public double HeightInMeters => Height / 10.0;

    /// <summary>
    /// Returns weight in kilograms for display.
    /// </summary>
    public double WeightInKilograms => Weight / 10.0;
}
