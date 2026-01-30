namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service interface for managing browser session storage operations.
/// </summary>
public interface ISessionStorageService
{
    /// <summary>
    /// Gets an item from session storage and deserializes it.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="key">The storage key.</param>
    /// <returns>The deserialized item, or default if not found.</returns>
    Task<T?> GetItemAsync<T>(string key);

    /// <summary>
    /// Sets an item in session storage by serializing it.
    /// </summary>
    /// <typeparam name="T">The type to serialize.</typeparam>
    /// <param name="key">The storage key.</param>
    /// <param name="value">The value to store.</param>
    Task SetItemAsync<T>(string key, T value);

    /// <summary>
    /// Removes an item from session storage.
    /// </summary>
    /// <param name="key">The storage key.</param>
    Task RemoveItemAsync(string key);
}
