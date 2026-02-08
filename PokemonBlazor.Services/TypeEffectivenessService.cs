using PokemonBlazor.Api;
using PokemonBlazor.Services.Caching;
using PokemonBlazor.Shared.Models;

namespace PokemonBlazor.Services;

/// <summary>
/// Service for type effectiveness calculations with cached type matrix.
/// </summary>
public class TypeEffectivenessService(IPokeApiClient apiClient, ICacheService cacheService) : ITypeEffectivenessService
{
    private static readonly List<string> AllPokemonTypes =
    [
        "Normal", "Fire", "Water", "Electric", "Grass", "Ice",
        "Fighting", "Poison", "Ground", "Flying", "Psychic", "Bug",
        "Rock", "Ghost", "Dragon", "Dark", "Steel", "Fairy"
    ];

    private const string TypeMatrixCacheKey = "type:effectiveness:matrix";
    private static readonly TimeSpan TypeCacheExpiration = TimeSpan.FromDays(30);

    private Dictionary<string, Dictionary<string, double>>? _effectivenessMatrix;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        // Try to load from cache first
        _effectivenessMatrix = await cacheService.GetAsync<Dictionary<string, Dictionary<string, double>>>(
            TypeMatrixCacheKey,
            cancellationToken);

        if (_effectivenessMatrix != null)
        {
            return; // Already initialized from cache
        }

        // Build the effectiveness matrix from API
        _effectivenessMatrix = new Dictionary<string, Dictionary<string, double>>(StringComparer.OrdinalIgnoreCase);

        foreach (var attackingType in AllPokemonTypes)
        {
            try
            {
                var typeResponse = await apiClient.GetTypeAsync(attackingType.ToLowerInvariant(), cancellationToken);
                if (typeResponse == null) continue;

                var effectivenessMap = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

                // Initialize all types to 1.0 (normal effectiveness)
                foreach (var defendingType in AllPokemonTypes)
                {
                    effectivenessMap[defendingType] = 1.0;
                }

                // Set immunities (0x)
                foreach (var type in typeResponse.DamageRelations.NoDamageTo)
                {
                    effectivenessMap[CapitalizeType(type.Name)] = 0;
                }

                // Set not very effective (0.5x)
                foreach (var type in typeResponse.DamageRelations.HalfDamageTo)
                {
                    effectivenessMap[CapitalizeType(type.Name)] = 0.5;
                }

                // Set super effective (2x)
                foreach (var type in typeResponse.DamageRelations.DoubleDamageTo)
                {
                    effectivenessMap[CapitalizeType(type.Name)] = 2.0;
                }

                _effectivenessMatrix[attackingType] = effectivenessMap;
            }
            catch
            {
                // Skip this type on error, continue with others
                continue;
            }
        }

        // Cache the matrix
        await cacheService.SetAsync(TypeMatrixCacheKey, _effectivenessMatrix, TypeCacheExpiration, cancellationToken);
    }

    public double CalculateEffectiveness(string attackingType, List<string> defendingTypes)
    {
        if (_effectivenessMatrix == null)
        {
            throw new InvalidOperationException("Type effectiveness service not initialized. Call InitializeAsync first.");
        }

        if (defendingTypes.Count == 0)
        {
            return 1.0;
        }

        double totalMultiplier = 1.0;

        foreach (var defendingType in defendingTypes)
        {
            if (_effectivenessMatrix.TryGetValue(attackingType, out var effectivenessMap))
            {
                if (effectivenessMap.TryGetValue(defendingType, out var multiplier))
                {
                    totalMultiplier *= multiplier;
                }
            }
        }

        return totalMultiplier;
    }

    public TypeMatchup GetMatchup(List<string> attackerTypes, List<string> defenderTypes)
    {
        if (_effectivenessMatrix == null)
        {
            throw new InvalidOperationException("Type effectiveness service not initialized. Call InitializeAsync first.");
        }

        var superEffective = new List<string>();
        var notVeryEffective = new List<string>();
        var immune = new List<string>();

        // Calculate attacker's advantage (using their own types for STAB moves)
        double attackerAdvantage = 1.0;
        if (attackerTypes.Count > 0)
        {
            // Use the best type advantage
            attackerAdvantage = attackerTypes
                .Select(attackType => CalculateEffectiveness(attackType, defenderTypes))
                .Max();
        }

        // Calculate defender's weaknesses/resistances to all types
        foreach (var type in AllPokemonTypes)
        {
            var effectiveness = CalculateEffectiveness(type, defenderTypes);

            if (effectiveness == 0)
            {
                immune.Add(type);
            }
            else if (effectiveness > 1.0)
            {
                superEffective.Add(type);
            }
            else if (effectiveness < 1.0)
            {
                notVeryEffective.Add(type);
            }
        }

        return new TypeMatchup
        {
            AttackerAdvantage = attackerAdvantage,
            DefenderWeakness = attackerAdvantage, // Same value, different perspective
            SuperEffectiveAgainst = superEffective,
            NotVeryEffectiveAgainst = notVeryEffective,
            ImmuneAgainst = immune
        };
    }

    public List<string> GetAllTypes()
    {
        return [.. AllPokemonTypes];
    }

    private static string CapitalizeType(string type)
    {
        if (string.IsNullOrEmpty(type))
            return type;

        return char.ToUpperInvariant(type[0]) + type[1..].ToLowerInvariant();
    }
}
