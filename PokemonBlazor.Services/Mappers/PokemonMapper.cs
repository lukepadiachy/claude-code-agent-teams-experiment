using PokemonBlazor.Api.Models;
using PokemonBlazor.Shared.Models;

namespace PokemonBlazor.Services.Mappers;

/// <summary>
/// Maps PokéAPI DTOs to domain models.
/// </summary>
public static class PokemonMapper
{
    public static Pokemon ToDomain(PokeApiPokemonResponse apiResponse)
    {
        return new Pokemon
        {
            Id = apiResponse.Id,
            Name = CapitalizeName(apiResponse.Name),
            Height = apiResponse.Height,
            Weight = apiResponse.Weight,
            Stats = MapStats(apiResponse.Stats),
            Types = apiResponse.Types
                .Select(t => new PokemonType
                {
                    Slot = t.Slot,
                    Name = CapitalizeName(t.Type.Name)
                })
                .OrderBy(t => t.Slot)
                .ToList(),
            Sprites = MapSprites(apiResponse.Sprites),
            Abilities = apiResponse.Abilities
                .Where(a => !a.IsHidden)  // Only show non-hidden abilities by default
                .Select(a => CapitalizeName(a.Ability.Name))
                .ToList()
        };
    }

    private static PokemonStats MapStats(List<PokeApiStat> apiStats)
    {
        var stats = new Dictionary<string, int>();
        foreach (var stat in apiStats)
        {
            stats[stat.Stat.Name] = stat.BaseStat;
        }

        return new PokemonStats
        {
            HP = stats.GetValueOrDefault("hp", 0),
            Attack = stats.GetValueOrDefault("attack", 0),
            Defense = stats.GetValueOrDefault("defense", 0),
            SpecialAttack = stats.GetValueOrDefault("special-attack", 0),
            SpecialDefense = stats.GetValueOrDefault("special-defense", 0),
            Speed = stats.GetValueOrDefault("speed", 0)
        };
    }

    private static PokemonSprites MapSprites(PokeApiSprites apiSprites)
    {
        return new PokemonSprites
        {
            FrontDefault = apiSprites.FrontDefault ?? string.Empty,
            FrontShiny = apiSprites.FrontShiny ?? string.Empty,
            OfficialArtwork = apiSprites.Other?.OfficialArtwork?.FrontDefault ?? string.Empty
        };
    }

    private static string CapitalizeName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        // Handle hyphenated names (e.g., "mega-charizard-x" -> "Mega Charizard X")
        var parts = name.Split('-');
        var capitalizedParts = parts.Select(part =>
            char.ToUpperInvariant(part[0]) + part[1..]);

        return string.Join(" ", capitalizedParts);
    }
}
