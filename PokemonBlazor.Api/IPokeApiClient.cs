using PokemonBlazor.Api.Models;

namespace PokemonBlazor.Api;

/// <summary>
/// Interface for PokéAPI client operations.
/// </summary>
public interface IPokeApiClient
{
    /// <summary>
    /// Gets a Pokémon by ID or name.
    /// </summary>
    Task<PokeApiPokemonResponse?> GetPokemonAsync(string idOrName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a type by ID or name.
    /// </summary>
    Task<PokeApiTypeResponse?> GetTypeAsync(string idOrName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of Pokémon.
    /// </summary>
    Task<PokeApiPaginatedResponse<PokeApiNamedResource>?> GetPokemonListAsync(int offset = 0, int limit = 20, CancellationToken cancellationToken = default);
}
