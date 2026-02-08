using System.Net.Http.Json;
using PokemonBlazor.Api.Models;

namespace PokemonBlazor.Api;

/// <summary>
/// Client for interacting with PokéAPI.
/// </summary>
public class PokeApiClient(IHttpClientFactory httpClientFactory) : IPokeApiClient
{
    private const string HttpClientName = "PokeAPI";

    public async Task<PokeApiPokemonResponse?> GetPokemonAsync(string idOrName, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);
        return await client.GetFromJsonAsync<PokeApiPokemonResponse>(
            $"pokemon/{idOrName.ToLowerInvariant()}",
            cancellationToken);
    }

    public async Task<PokeApiTypeResponse?> GetTypeAsync(string idOrName, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);
        return await client.GetFromJsonAsync<PokeApiTypeResponse>(
            $"type/{idOrName.ToLowerInvariant()}",
            cancellationToken);
    }

    public async Task<PokeApiPaginatedResponse<PokeApiNamedResource>?> GetPokemonListAsync(
        int offset = 0,
        int limit = 20,
        CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient(HttpClientName);
        return await client.GetFromJsonAsync<PokeApiPaginatedResponse<PokeApiNamedResource>>(
            $"pokemon?offset={offset}&limit={limit}",
            cancellationToken);
    }
}
