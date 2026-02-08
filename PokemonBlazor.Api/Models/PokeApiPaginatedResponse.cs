using System.Text.Json.Serialization;

namespace PokemonBlazor.Api.Models;

/// <summary>
/// DTO for paginated PokéAPI responses.
/// </summary>
public class PokeApiPaginatedResponse<T>
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("results")]
    public List<T> Results { get; set; } = [];
}
