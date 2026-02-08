using PokemonBlazor.Shared.Models;

namespace PokemonBlazor.Services;

/// <summary>
/// Service for Pokémon-related operations with caching support.
/// </summary>
public interface IPokemonService
{
    /// <summary>
    /// Gets a Pokémon by ID.
    /// </summary>
    Task<ApiResult<Pokemon>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a Pokémon by name.
    /// </summary>
    Task<ApiResult<Pokemon>> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated range of Pokémon.
    /// </summary>
    Task<ApiResult<List<Pokemon>>> GetRangeAsync(int offset, int limit, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for Pokémon by name (fuzzy matching).
    /// </summary>
    Task<ApiResult<List<Pokemon>>> SearchAsync(string query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all Pokémon of a specific type.
    /// </summary>
    Task<ApiResult<List<Pokemon>>> GetByTypeAsync(string typeName, CancellationToken cancellationToken = default);
}
