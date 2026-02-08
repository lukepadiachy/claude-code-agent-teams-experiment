# Pokémon Blazor WebAssembly App

A .NET 10 Blazor WebAssembly application integrating with [PokéAPI](https://pokeapi.co) to provide Pokémon information, type matchups, and battle simulations.

## Architecture

### Project Structure

```
PokemonBlazor/
├── PokemonBlazor.Client/        # Blazor WebAssembly UI
├── PokemonBlazor.Shared/        # Domain models & DTOs
├── PokemonBlazor.Services/      # Business logic layer
└── PokemonBlazor.Api/          # PokéAPI client layer
```

### Key Features Implemented

#### Phase 1: Foundation ✅

- ✅ **4-project clean architecture** with clear separation of concerns
- ✅ **HttpClient with Polly resilience policies**
  - Exponential backoff retry (3 attempts)
  - Circuit breaker (5 failures, 30s timeout)
- ✅ **Multi-layer caching system**
  - In-memory cache (MemoryCache) for performance
  - Persistent cache (IndexedDB via Blazored.LocalStorage)
  - 7-day TTL for Pokémon data
  - 30-day TTL for type effectiveness matrix
- ✅ **Core domain models**
  - Pokemon, PokemonStats, PokemonType, PokemonSprites
  - TypeEffectiveness, TypeMatchup
  - ApiResult pattern for error handling

#### Phase 2: API Integration ✅

- ✅ **PokéAPI client** with typed DTOs
  - GetPokemonAsync (by ID or name)
  - GetTypeAsync (by ID or name)
  - GetPokemonListAsync (paginated)
- ✅ **Mapping layer** (DTO → Domain models)
- ✅ **PokemonService** with intelligent caching
  - Cache by both ID and name
  - Fallback to cache on network errors
  - URL parsing for pagination

#### Phase 3: Type System ✅

- ✅ **Type effectiveness calculation engine**
  - Fetches all 18 Pokémon types from API
  - Builds complete effectiveness matrix
  - Supports dual-type calculations (0.25x to 4x multipliers)
- ✅ **TypeEffectivenessService**
  - InitializeAsync for startup preloading
  - CalculateEffectiveness for damage multipliers
  - GetMatchup for detailed battle analysis

### Technology Stack

- **.NET 10** with C# 14 features
- **Blazor WebAssembly** for client-side rendering
- **System.Text.Json** for JSON serialization
- **Microsoft.Extensions.Http.Polly** for resilience
- **Blazored.LocalStorage** for IndexedDB persistence
- **Microsoft.Extensions.Caching.Memory** for in-memory caching

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Running the App

```bash
# Navigate to project directory
cd dotnet-pokemon-webapp

# Run the app
dotnet run --project PokemonBlazor.Client

# Or use hot reload
dotnet watch --project PokemonBlazor.Client
```

The app will be available at `http://localhost:5000` (or the port shown in the console).

### Building for Production

```bash
dotnet publish PokemonBlazor.Client -c Release -o ./publish
```

## Usage Examples

### Fetching a Pokémon

```csharp
@inject IPokemonService PokemonService

var result = await PokemonService.GetByIdAsync(25); // Pikachu
if (result.IsSuccess)
{
    var pikachu = result.Data;
    Console.WriteLine($"{pikachu.Name} - Total Stats: {pikachu.Stats.Total}");
}
```

### Calculating Type Effectiveness

```csharp
@inject ITypeEffectivenessService TypeService

// Grass attacking Water/Ground (like Swampert)
var effectiveness = TypeService.CalculateEffectiveness("Grass", ["Water", "Ground"]);
// Returns: 4.0 (super effective against both types)
```

### Getting Type Matchups

```csharp
var matchup = TypeService.GetMatchup(
    attackerTypes: ["Fire"],
    defenderTypes: ["Grass", "Bug"]
);

Console.WriteLine($"Effectiveness: {matchup.AttackerAdvantage}x"); // 4.0x
Console.WriteLine($"Weaknesses: {string.Join(", ", matchup.SuperEffectiveAgainst)}");
```

## Performance

- **Cache hit rate target**: 99% after first session
- **Type matrix preloading**: ~2s on first load, instant thereafter
- **In-memory cache**: Sub-millisecond lookups
- **Persistent cache**: Survives page refreshes, reduces API calls dramatically

## API Rate Limiting

PokéAPI has no authentication or rate limits (as of 2026), but follows fair use guidelines:
- ✅ **Locally cache resources** - We cache for 7-30 days
- ✅ **Exponential backoff** - Implemented via Polly
- ✅ **Circuit breaker** - Prevents cascading failures

## Architecture Decisions

See [CLAUDE.md](./CLAUDE.md) for comprehensive architectural documentation including:
- Detailed design rationale
- Implementation phases
- Risk assessment
- Success metrics
- Future roadmap

## Next Steps (Not Yet Implemented)

### Phase 4: Search & Discovery
- Fuzzy search with Fuse.js
- Type filters
- Stat range filters
- Virtual scrolling pagination

### Phase 5: UI Components
- Pokémon card components
- Detail view modal
- Search and filter UI
- Loading states and animations

### Phase 6: Advanced Features
- Battle simulator with damage calculation
- Team builder (6 Pokémon limit)
- Favorites/bookmarks
- Dark mode support

## Project Status

**Current Phase**: ✅ Phase 1-3 Complete (Foundation, API Integration, Type System)

**Next Phase**: Phase 4 (Search & Discovery) - Awaiting frontend UI implementation

## License

This is an educational project demonstrating Blazor WebAssembly with PokéAPI integration.

## Acknowledgments

- [PokéAPI](https://pokeapi.co) - The RESTful Pokémon API
- [Blazored.LocalStorage](https://github.com/Blazored/LocalStorage) - Browser storage for Blazor
