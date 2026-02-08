using System.Text.Json.Serialization;

namespace PokemonBlazor.Api.Models;

/// <summary>
/// DTO for PokéAPI Type response.
/// </summary>
public class PokeApiTypeResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("damage_relations")]
    public PokeApiDamageRelations DamageRelations { get; set; } = new();
}

public class PokeApiDamageRelations
{
    [JsonPropertyName("no_damage_to")]
    public List<PokeApiNamedResource> NoDamageTo { get; set; } = [];

    [JsonPropertyName("half_damage_to")]
    public List<PokeApiNamedResource> HalfDamageTo { get; set; } = [];

    [JsonPropertyName("double_damage_to")]
    public List<PokeApiNamedResource> DoubleDamageTo { get; set; } = [];

    [JsonPropertyName("no_damage_from")]
    public List<PokeApiNamedResource> NoDamageFrom { get; set; } = [];

    [JsonPropertyName("half_damage_from")]
    public List<PokeApiNamedResource> HalfDamageFrom { get; set; } = [];

    [JsonPropertyName("double_damage_from")]
    public List<PokeApiNamedResource> DoubleDamageFrom { get; set; } = [];
}
