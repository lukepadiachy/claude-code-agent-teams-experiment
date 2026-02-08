using PokemonBlazor.Shared.Models;

namespace PokemonBlazor.Services;

/// <summary>
/// Service for calculating type effectiveness and matchups.
/// </summary>
public interface ITypeEffectivenessService
{
    /// <summary>
    /// Initializes the type effectiveness matrix from PokéAPI.
    /// Should be called once on application startup.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates the effectiveness multiplier when an attacking type hits defending types.
    /// </summary>
    /// <param name="attackingType">The attacking type (e.g., "Fire")</param>
    /// <param name="defendingTypes">The defending types (e.g., ["Grass", "Poison"])</param>
    /// <returns>Damage multiplier (0, 0.25, 0.5, 1, 2, or 4)</returns>
    double CalculateEffectiveness(string attackingType, List<string> defendingTypes);

    /// <summary>
    /// Gets detailed matchup information between two Pokémon based on their types.
    /// </summary>
    TypeMatchup GetMatchup(List<string> attackerTypes, List<string> defenderTypes);

    /// <summary>
    /// Gets all available Pokémon types.
    /// </summary>
    List<string> GetAllTypes();
}
