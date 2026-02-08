using System.Text.Json.Serialization;

namespace PokemonBlazor.Api.Models;

/// <summary>
/// DTO for PokéAPI Pokemon response.
/// </summary>
public class PokeApiPokemonResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("stats")]
    public List<PokeApiStat> Stats { get; set; } = [];

    [JsonPropertyName("types")]
    public List<PokeApiTypeSlot> Types { get; set; } = [];

    [JsonPropertyName("sprites")]
    public PokeApiSprites Sprites { get; set; } = new();

    [JsonPropertyName("abilities")]
    public List<PokeApiAbilitySlot> Abilities { get; set; } = [];
}

public class PokeApiStat
{
    [JsonPropertyName("base_stat")]
    public int BaseStat { get; set; }

    [JsonPropertyName("stat")]
    public PokeApiNamedResource Stat { get; set; } = new();
}

public class PokeApiTypeSlot
{
    [JsonPropertyName("slot")]
    public int Slot { get; set; }

    [JsonPropertyName("type")]
    public PokeApiNamedResource Type { get; set; } = new();
}

public class PokeApiAbilitySlot
{
    [JsonPropertyName("ability")]
    public PokeApiNamedResource Ability { get; set; } = new();

    [JsonPropertyName("is_hidden")]
    public bool IsHidden { get; set; }
}

public class PokeApiSprites
{
    [JsonPropertyName("front_default")]
    public string? FrontDefault { get; set; }

    [JsonPropertyName("front_shiny")]
    public string? FrontShiny { get; set; }

    [JsonPropertyName("other")]
    public PokeApiOtherSprites? Other { get; set; }
}

public class PokeApiOtherSprites
{
    [JsonPropertyName("official-artwork")]
    public PokeApiOfficialArtwork? OfficialArtwork { get; set; }
}

public class PokeApiOfficialArtwork
{
    [JsonPropertyName("front_default")]
    public string? FrontDefault { get; set; }
}

public class PokeApiNamedResource
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}
