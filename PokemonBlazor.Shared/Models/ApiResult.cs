namespace PokemonBlazor.Shared.Models;

/// <summary>
/// Represents the result of an API operation with success/error handling.
/// </summary>
/// <typeparam name="T">The type of data returned on success.</typeparam>
public record ApiResult<T>
{
    public T? Data { get; init; }
    public bool IsSuccess { get; init; }
    public string ErrorMessage { get; init; } = string.Empty;
    public bool IsFromCache { get; init; }

    public static ApiResult<T> Success(T data, bool fromCache = false) =>
        new() { Data = data, IsSuccess = true, IsFromCache = fromCache };

    public static ApiResult<T> Failure(string errorMessage) =>
        new() { IsSuccess = false, ErrorMessage = errorMessage };

    public static ApiResult<T> CachedSuccess(T data) =>
        Success(data, fromCache: true);
}
