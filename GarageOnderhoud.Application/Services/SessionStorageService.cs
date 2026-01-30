using GarageOnderhoud.Application.Interfaces;
using Microsoft.JSInterop;
using System.Text.Json;

namespace GarageOnderhoud.Application.Services;

/// <summary>
/// Service implementation for managing browser session storage operations using JSInterop.
/// </summary>
public class SessionStorageService : ISessionStorageService
{
    private readonly IJSRuntime _jsRuntime;

    public SessionStorageService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime ?? throw new ArgumentNullException(nameof(jsRuntime));
    }

    /// <summary>
    /// Gets an item from session storage and deserializes it.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="key">The storage key.</param>
    /// <returns>The deserialized item, or default if not found.</returns>
    public async Task<T?> GetItemAsync<T>(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        try
        {
            var json = await _jsRuntime.InvokeAsync<string>("sessionStorage.getItem", key);
            
            if (string.IsNullOrEmpty(json))
                return default;

            return JsonSerializer.Deserialize<T>(json);
        }
        catch (JSException)
        {
            // Return default if JSInterop fails (e.g., during prerendering)
            return default;
        }
    }

    /// <summary>
    /// Sets an item in session storage by serializing it.
    /// </summary>
    /// <typeparam name="T">The type to serialize.</typeparam>
    /// <param name="key">The storage key.</param>
    /// <param name="value">The value to store.</param>
    public async Task SetItemAsync<T>(string key, T value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        try
        {
            var json = JsonSerializer.Serialize(value);
            await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", key, json);
        }
        catch (JSException)
        {
            // Silently fail if JSInterop is not available (e.g., during prerendering)
        }
    }

    /// <summary>
    /// Removes an item from session storage.
    /// </summary>
    /// <param name="key">The storage key.</param>
    public async Task RemoveItemAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        try
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", key);
        }
        catch (JSException)
        {
            // Silently fail if JSInterop is not available
        }
    }
}
