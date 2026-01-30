# Service Contracts: Responsive Design System

**Feature**: 001-responsive-design-system  
**Date**: 2025-01-21  
**Phase**: Phase 1 - Design & Contracts

## Overview

This feature does NOT expose external REST/GraphQL APIs. All contracts are internal C# service interfaces used within the application layers. This document defines the interfaces and their contracts.

---

## IUserPreferenceService

**Purpose**: Application service for managing user UI preferences.

**Location**: `GarageOnderhoud.Application/Interfaces/IUserPreferenceService.cs`

**Implementation**: `GarageOnderhoud.Application/Services/UserPreferenceService.cs`

### Interface Definition

```csharp
namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service for managing user interface preferences.
/// </summary>
public interface IUserPreferenceService
{
    /// <summary>
    /// Retrieves a user preference value by key.
    /// </summary>
    /// <param name="key">The preference key (e.g., "ViewMode").</param>
    /// <returns>The preference value, or null if not found.</returns>
    /// <exception cref="ArgumentNullException">If key is null or empty.</exception>
    Task<string?> GetPreferenceAsync(string key);
    
    /// <summary>
    /// Sets a user preference value.
    /// </summary>
    /// <param name="key">The preference key (e.g., "ViewMode").</param>
    /// <param name="value">The preference value (e.g., "Grid").</param>
    /// <exception cref="ArgumentNullException">If key or value is null or empty.</exception>
    /// <exception cref="ArgumentException">If key or value is invalid.</exception>
    Task SetPreferenceAsync(string key, string value);
    
    /// <summary>
    /// Retrieves the current view mode preference.
    /// </summary>
    /// <returns>The view mode enum value, defaults to Grid if not set.</returns>
    Task<ViewMode> GetViewModeAsync();
    
    /// <summary>
    /// Sets the view mode preference.
    /// </summary>
    /// <param name="mode">The view mode to set.</param>
    Task SetViewModeAsync(ViewMode mode);
}
```

### Method Contracts

#### GetPreferenceAsync

**Input**:
- `key` (string): Preference identifier, must not be null/empty

**Output**:
- `Task<string?>`: Preference value or null if not found

**Behavior**:
- Returns null if preference key does not exist
- Returns preference value if found
- Throws `ArgumentNullException` if key is null or empty

**Example**:
```csharp
var viewMode = await _userPreferenceService.GetPreferenceAsync("ViewMode");
// Returns: "Grid" or "List" or null
```

---

#### SetPreferenceAsync

**Input**:
- `key` (string): Preference identifier, must not be null/empty
- `value` (string): Preference value, must not be null/empty

**Output**:
- `Task`: Completes when preference is saved

**Behavior**:
- Creates new preference if key doesn't exist
- Updates existing preference if key exists (sets ModifyDate)
- Validates key is in known list: "ViewMode", "SidebarState"
- Validates value based on key:
  - "ViewMode": Must be "Grid" or "List"
  - "SidebarState": Must be "Expanded" or "Collapsed"
- Throws `ArgumentNullException` if key or value is null/empty
- Throws `ArgumentException` if key or value is invalid

**Example**:
```csharp
await _userPreferenceService.SetPreferenceAsync("ViewMode", "Grid");
// Saves preference to database
```

---

#### GetViewModeAsync

**Input**: None

**Output**:
- `Task<ViewMode>`: ViewMode enum (Grid or List)

**Behavior**:
- Returns `ViewMode.Grid` (default) if preference not set
- Parses preference value to enum
- Never returns null (always has default)

**Example**:
```csharp
var mode = await _userPreferenceService.GetViewModeAsync();
// Returns: ViewMode.Grid or ViewMode.List
```

---

#### SetViewModeAsync

**Input**:
- `mode` (ViewMode): Enum value to set

**Output**:
- `Task`: Completes when preference is saved

**Behavior**:
- Converts enum to string ("Grid" or "List")
- Calls `SetPreferenceAsync("ViewMode", value)`
- Creates or updates preference

**Example**:
```csharp
await _userPreferenceService.SetViewModeAsync(ViewMode.List);
// Saves "ViewMode" = "List" to database
```

---

## IUserPreferenceRepository

**Purpose**: Repository interface for UserPreference entity persistence.

**Location**: `GarageOnderhoud.Domain/Interfaces/IUserPreferenceRepository.cs`

**Implementation**: `GarageOnderhoud.Infrastructure/Repositories/UserPreferenceRepository.cs`

### Interface Definition

```csharp
namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository for user preference data access.
/// </summary>
public interface IUserPreferenceRepository
{
    /// <summary>
    /// Retrieves a user preference by key.
    /// </summary>
    /// <param name="key">The preference key.</param>
    /// <returns>The user preference entity, or null if not found.</returns>
    Task<UserPreference?> GetByKeyAsync(string key);
    
    /// <summary>
    /// Creates or updates a user preference.
    /// </summary>
    /// <param name="preference">The preference entity to save.</param>
    /// <remarks>
    /// If a preference with the same key exists, it will be updated.
    /// If not, a new preference will be created.
    /// </remarks>
    Task UpsertAsync(UserPreference preference);
    
    /// <summary>
    /// Soft deletes a user preference by key.
    /// </summary>
    /// <param name="key">The preference key to delete.</param>
    /// <remarks>
    /// Sets DeletedDate to current UTC time. Does not physically delete the record.
    /// </remarks>
    Task DeleteAsync(string key);
}
```

### Method Contracts

#### GetByKeyAsync

**Input**:
- `key` (string): Preference key to retrieve

**Output**:
- `Task<UserPreference?>`: Entity or null if not found

**Behavior**:
- Queries database for preference with matching key
- Applies soft delete filter (only returns if DeletedDate is null)
- Returns null if not found or soft-deleted

**SQL Equivalent**:
```sql
SELECT * FROM UserPreferences 
WHERE Key = @key AND DeletedDate IS NULL
LIMIT 1;
```

---

#### UpsertAsync

**Input**:
- `preference` (UserPreference): Entity to create or update

**Output**:
- `Task`: Completes when operation is saved

**Behavior**:
- If preference with same key exists:
  - Updates Value and ModifyDate
  - Does NOT change Id or CreatedDate
- If preference doesn't exist:
  - Creates new entity with auto-generated Id
  - Sets CreatedDate to current UTC time
- Saves changes to database

**SQL Equivalent**:
```sql
-- If exists
UPDATE UserPreferences 
SET Value = @value, ModifyDate = @now
WHERE Key = @key;

-- If not exists
INSERT INTO UserPreferences (Id, Key, Value, CreatedDate)
VALUES (@id, @key, @value, @now);
```

---

#### DeleteAsync

**Input**:
- `key` (string): Preference key to soft delete

**Output**:
- `Task`: Completes when operation is saved

**Behavior**:
- Sets DeletedDate to current UTC time
- Does NOT physically remove record
- If preference doesn't exist, operation is no-op (no error)

**SQL Equivalent**:
```sql
UPDATE UserPreferences 
SET DeletedDate = @now
WHERE Key = @key;
```

---

## ISessionStorageService

**Purpose**: Service for interacting with browser session storage via JSInterop.

**Location**: `GarageOnderhoud.Application/Interfaces/ISessionStorageService.cs`

**Implementation**: `GarageOnderhoud.Application/Services/SessionStorageService.cs`

### Interface Definition

```csharp
namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service for interacting with browser session storage.
/// </summary>
public interface ISessionStorageService
{
    /// <summary>
    /// Retrieves an item from session storage.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the value to.</typeparam>
    /// <param name="key">The storage key.</param>
    /// <returns>The deserialized value, or default(T) if not found.</returns>
    Task<T?> GetItemAsync<T>(string key);
    
    /// <summary>
    /// Sets an item in session storage.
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
```

### Method Contracts

#### GetItemAsync<T>

**Input**:
- `key` (string): Session storage key

**Output**:
- `Task<T?>`: Deserialized value or default(T)

**Behavior**:
- Calls JavaScript `sessionStorage.getItem(key)`
- Deserializes JSON string to type T using System.Text.Json
- Returns default(T) if key not found or deserialization fails
- Never throws exception (returns default on error)

**JavaScript Equivalent**:
```javascript
const value = sessionStorage.getItem(key);
return value ? JSON.parse(value) : null;
```

---

#### SetItemAsync<T>

**Input**:
- `key` (string): Session storage key
- `value` (T): Value to serialize and store

**Output**:
- `Task`: Completes when JS call finishes

**Behavior**:
- Serializes value to JSON using System.Text.Json
- Calls JavaScript `sessionStorage.setItem(key, json)`
- Overwrites existing value if key exists

**JavaScript Equivalent**:
```javascript
sessionStorage.setItem(key, JSON.stringify(value));
```

---

#### RemoveItemAsync

**Input**:
- `key` (string): Session storage key

**Output**:
- `Task`: Completes when JS call finishes

**Behavior**:
- Calls JavaScript `sessionStorage.removeItem(key)`
- No-op if key doesn't exist (no error)

**JavaScript Equivalent**:
```javascript
sessionStorage.removeItem(key);
```

---

## Dependency Injection Registration

### Application Layer

**Location**: `GarageOnderhoud.Application/Extensions/RegisterApplication.cs`

```csharp
public static class RegisterApplication
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register services
        services.AddScoped<IUserPreferenceService, UserPreferenceService>();
        services.AddScoped<ISessionStorageService, SessionStorageService>();
        
        return services;
    }
}
```

### Infrastructure Layer

**Location**: `GarageOnderhoud.Infrastructure/Extensions/RegisterInfrastructure.cs`

```csharp
public static class RegisterInfrastructure
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Register DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));
        
        // Register repositories
        services.AddScoped<IUserPreferenceRepository, UserPreferenceRepository>();
        
        return services;
    }
}
```

---

## Error Handling Contracts

### Exception Types

All service methods may throw the following exceptions:

| Exception | When Thrown | Handling Guidance |
|-----------|-------------|-------------------|
| `ArgumentNullException` | Required parameter is null/empty | Caller must validate input |
| `ArgumentException` | Invalid parameter value | Caller must validate against known values |
| `InvalidOperationException` | Business rule violation | Display user-friendly error message |
| `DbUpdateException` | Database constraint violation | Log and display generic error |

### Error Messages

**User-Facing Messages** (Dutch, displayed in UI):
- Invalid preference: "Ongeldige voorkeur waarde"
- Save failed: "Voorkeur kon niet worden opgeslagen"
- Load failed: "Voorkeur kon niet worden geladen"

**Technical Messages** (English, for logging):
- Invalid key: "Preference key '{key}' is not recognized. Must be one of: ViewMode, SidebarState."
- Invalid value: "Preference value '{value}' is invalid for key '{key}'."
- Constraint violation: "Duplicate preference key '{key}'."

---

## Usage Examples

### Setting View Mode from Component

```csharp
@inject IUserPreferenceService UserPreferenceService

@code {
    private async Task OnViewModeToggle(ViewMode mode)
    {
        try
        {
            await UserPreferenceService.SetViewModeAsync(mode);
            StateHasChanged(); // Re-render with new view mode
        }
        catch (Exception ex)
        {
            // Log error and show user-friendly message
            Logger.LogError(ex, "Failed to save view mode preference");
            // Display error notification (MudBlazor Snackbar)
        }
    }
}
```

### Loading Sidebar State from Session Storage

```csharp
@inject ISessionStorageService SessionStorage

@code {
    private SidebarState sidebarState = SidebarState.Expanded;
    
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            var state = await SessionStorage.GetItemAsync<string>("SidebarState");
            sidebarState = state == "Collapsed" 
                ? SidebarState.Collapsed 
                : SidebarState.Expanded;
            StateHasChanged();
        }
    }
    
    private async Task ToggleSidebar()
    {
        sidebarState = sidebarState == SidebarState.Expanded 
            ? SidebarState.Collapsed 
            : SidebarState.Expanded;
        
        await SessionStorage.SetItemAsync("SidebarState", sidebarState.ToString());
    }
}
```

---

## Summary

This feature defines **three internal service interfaces**:

1. **IUserPreferenceService**: High-level preference management (Application layer)
2. **IUserPreferenceRepository**: Low-level data access (Domain interface, Infrastructure implementation)
3. **ISessionStorageService**: Browser session storage wrapper (Application layer)

**No external API contracts** (REST/GraphQL) are defined. All interactions are internal C# service calls.
