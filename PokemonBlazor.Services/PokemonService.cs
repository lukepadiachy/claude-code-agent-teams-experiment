using PokemonBlazor.Api;
using PokemonBlazor.Services.Caching;
using PokemonBlazor.Services.Mappers;
using PokemonBlazor.Shared.Models;

namespace PokemonBlazor.Services;

/// <summary>
/// Service for Pokémon operations with multi-layer caching.
/// </summary>
public class PokemonService(IPokeApiClient apiClient, ICacheService cacheService) : IPokemonService
{
    private const string PokemonCacheKeyPrefix = "pokemon:";
    private static readonly TimeSpan PokemonCacheExpiration = TimeSpan.FromDays(7);

    public async Task<ApiResult<Pokemon>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await GetPokemonWithCacheAsync(id.ToString(), cancellationToken);
    }

    public async Task<ApiResult<Pokemon>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await GetPokemonWithCacheAsync(name.ToLowerInvariant(), cancellationToken);
    }

    public async Task<ApiResult<List<Pokemon>>> GetRangeAsync(int offset, int limit, CancellationToken cancellationToken = default)
    {
        try
        {
            var listResponse = await apiClient.GetPokemonListAsync(offset, limit, cancellationToken);
            if (listResponse == null)
            {
                return ApiResult<List<Pokemon>>.Failure("Failed to fetch Pokémon list from API");
            }

            var pokemonList = new List<Pokemon>();
            foreach (var resource in listResponse.Results)
            {
                // Extract ID from URL (e.g., "https://pokeapi.co/api/v2/pokemon/1/" -> "1")
                var id = ExtractIdFromUrl(resource.Url);
                if (id > 0)
                {
                    var result = await GetByIdAsync(id, cancellationToken);
                    if (result.IsSuccess && result.Data != null)
                    {
                        pokemonList.Add(result.Data);
                    }
                }
            }

            return ApiResult<List<Pokemon>>.Success(pokemonList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<Pokemon>>.Failure($"Error fetching Pokémon range: {ex.Message}");
        }
    }

    public async Task<ApiResult<List<Pokemon>>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        // For now, simple name-based search
        // Fuzzy matching with Fuse.js will be added in the client UI layer
        try
        {
            var result = await GetByNameAsync(query, cancellationToken);
            if (result.IsSuccess && result.Data != null)
            {
                return ApiResult<List<Pokemon>>.Success([result.Data], result.IsFromCache);
            }

            return ApiResult<List<Pokemon>>.Failure("No Pokémon found matching the search query");
        }
        catch (Exception ex)
        {
            return ApiResult<List<Pokemon>>.Failure($"Error searching for Pokémon: {ex.Message}");
        }
    }

    public async Task<ApiResult<List<Pokemon>>> GetByTypeAsync(string typeName, CancellationToken cancellationToken = default)
    {
        // This will be implemented in Phase 3 when we add type system
        // For now, return a placeholder
        await Task.CompletedTask;
        return ApiResult<List<Pokemon>>.Failure("Type filtering not yet implemented");
    }

    private async Task<ApiResult<Pokemon>> GetPokemonWithCacheAsync(string idOrName, CancellationToken cancellationToken)
    {
        var cacheKey = $"{PokemonCacheKeyPrefix}{idOrName}";

        try
        {
            // Check cache first
            var cachedPokemon = await cacheService.GetAsync<Pokemon>(cacheKey, cancellationToken);
            if (cachedPokemon != null)
            {
                return ApiResult<Pokemon>.CachedSuccess(cachedPokemon);
            }

            // Fetch from API
            var apiResponse = await apiClient.GetPokemonAsync(idOrName, cancellationToken);
            if (apiResponse == null)
            {
                return ApiResult<Pokemon>.Failure($"Pokémon '{idOrName}' not found");
            }

            // Map to domain model
            var pokemon = PokemonMapper.ToDomain(apiResponse);

            // Cache the result
            await cacheService.SetAsync(cacheKey, pokemon, PokemonCacheExpiration, cancellationToken);

            // Also cache by ID if we fetched by name (for future lookups)
            if (!int.TryParse(idOrName, out _))
            {
                var idCacheKey = $"{PokemonCacheKeyPrefix}{pokemon.Id}";
                await cacheService.SetAsync(idCacheKey, pokemon, PokemonCacheExpiration, cancellationToken);
            }

            return ApiResult<Pokemon>.Success(pokemon);
        }
        catch (HttpRequestException ex)
        {
            // Network error - try to return cached data if available
            var cachedPokemon = await cacheService.GetAsync<Pokemon>(cacheKey, cancellationToken);
            if (cachedPokemon != null)
            {
                return ApiResult<Pokemon>.CachedSuccess(cachedPokemon);
            }

            return ApiResult<Pokemon>.Failure($"Network error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResult<Pokemon>.Failure($"Error fetching Pokémon: {ex.Message}");
        }
    }

    private static int ExtractIdFromUrl(string url)
    {
        // URL format: "https://pokeapi.co/api/v2/pokemon/1/"
        var parts = url.TrimEnd('/').Split('/');
        if (parts.Length > 0 && int.TryParse(parts[^1], out var id))
        {
            return id;
        }
        return 0;
    }
}
