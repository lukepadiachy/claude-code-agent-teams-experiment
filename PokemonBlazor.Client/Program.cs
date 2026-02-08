using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PokemonBlazor.Client;
using PokemonBlazor.Client.Services;
using PokemonBlazor.Api;
using PokemonBlazor.Services;
using PokemonBlazor.Services.Caching;
using Blazored.LocalStorage;
using Polly;
using Polly.Extensions.Http;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure PokéAPI HttpClient with Polly resilience policies
builder.Services.AddHttpClient("PokeAPI", client =>
{
    client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.Add("User-Agent", "PokemonBlazorApp/1.0");
})
.AddPolicyHandler(GetRetryPolicy())
.AddPolicyHandler(GetCircuitBreakerPolicy());

// Default HttpClient for Blazor components
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register caching services
builder.Services.AddMemoryCache();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<ICacheService, BrowserCacheService>();

// Register API client
builder.Services.AddScoped<IPokeApiClient, PokeApiClient>();

// Register business services
builder.Services.AddScoped<IPokemonService, PokemonService>();
builder.Services.AddScoped<ITypeEffectivenessService, TypeEffectivenessService>();

var host = builder.Build();

// Initialize type effectiveness matrix on startup
var typeService = host.Services.GetRequiredService<ITypeEffectivenessService>();
await typeService.InitializeAsync();

await host.RunAsync();

// Polly policies
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(3, retryAttempt =>
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}

static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
}
