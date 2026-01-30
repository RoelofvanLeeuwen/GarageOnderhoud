# Data Model: Responsive Design System

**Feature**: 001-responsive-design-system  
**Date**: 2025-01-21  
**Phase**: Phase 1 - Design & Contracts

## Overview

This data model defines the entities and enumerations required to persist user UI preferences (view mode, sidebar state) for the responsive design system. The design system itself (CSS, components) has no persistent data; this model focuses solely on user preference storage.

---

## Entities

### UserPreference

**Purpose**: Stores user interface preferences as key-value pairs for persistence across browser sessions.

**Location**: `GarageOnderhoud.Domain/Entities/UserPreference.cs`

**Schema**:

| Property | Type | Nullable | Description | Validation |
|----------|------|----------|-------------|------------|
| `Id` | `Guid` | No | Primary key | Auto-generated |
| `Key` | `string` | No | Preference identifier (e.g., "ViewMode", "SidebarState") | Required, max 100 chars, unique constraint |
| `Value` | `string` | No | Preference value (e.g., "Grid", "List", "Expanded", "Collapsed") | Required, max 500 chars |
| `CreatedDate` | `DateTime` | No | Timestamp when preference was first created | Auto-set on creation |
| `ModifyDate` | `DateTime?` | Yes | Timestamp when preference was last modified | Auto-set on update |
| `DeletedDate` | `DateTime?` | Yes | Soft delete timestamp | Null = active, non-null = deleted |

**Indexes**:
- Primary Key: `Id`
- Unique Index: `Key` (ensures only one preference per key)

**Relationships**: None (standalone entity)

**Invariants**:
- `Key` must be unique (enforced by database unique constraint)
- `Key` and `Value` cannot be null or empty
- If `DeletedDate` is not null, preference is considered deleted (soft delete pattern)

**Example Data**:

```csharp
new UserPreference
{
    Id = Guid.NewGuid(),
    Key = "ViewMode",
    Value = "Grid",
    CreatedDate = DateTime.UtcNow,
    ModifyDate = null,
    DeletedDate = null
}

new UserPreference
{
    Id = Guid.NewGuid(),
    Key = "SidebarState",
    Value = "Expanded",
    CreatedDate = DateTime.UtcNow,
    ModifyDate = null,
    DeletedDate = null
}
```

---

## Enumerations

### ViewMode

**Purpose**: Defines valid values for the grid/list view toggle preference.

**Location**: `GarageOnderhoud.Domain/Enums/ViewMode.cs` (or inline in Application layer)

**Values**:

```csharp
public enum ViewMode
{
    /// <summary>
    /// Display items in a multi-column responsive grid layout.
    /// </summary>
    Grid = 0,
    
    /// <summary>
    /// Display items in a single-column list layout with extended information.
    /// </summary>
    List = 1
}
```

**Usage**: 
- Stored as string "Grid" or "List" in `UserPreference.Value`
- Parsed to enum in Application layer for type-safe operations

---

### SidebarState

**Purpose**: Defines valid values for the sidebar expanded/collapsed preference.

**Location**: `GarageOnderhoud.Domain/Enums/SidebarState.cs` (or inline in Application layer)

**Values**:

```csharp
public enum SidebarState
{
    /// <summary>
    /// Sidebar is expanded showing full menu labels.
    /// </summary>
    Expanded = 0,
    
    /// <summary>
    /// Sidebar is collapsed showing only icons.
    /// </summary>
    Collapsed = 1
}
```

**Usage**:
- Stored as string "Expanded" or "Collapsed" in `UserPreference.Value`
- Parsed to enum in Application layer for type-safe operations
- Combined with session storage for immediate state during active session

---

## Entity Framework Configuration

### DbContext Configuration

**Location**: `GarageOnderhoud.Infrastructure/Data/AppDbContext.cs`

**Configuration**:

```csharp
public class AppDbContext : DbContext
{
    public DbSet<UserPreference> UserPreferences { get; set; }
    
    // ... other DbSets
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // UserPreference configuration
        modelBuilder.Entity<UserPreference>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Key)
                  .IsRequired()
                  .HasMaxLength(100);
            
            entity.HasIndex(e => e.Key)
                  .IsUnique();
            
            entity.Property(e => e.Value)
                  .IsRequired()
                  .HasMaxLength(500);
            
            entity.Property(e => e.CreatedDate)
                  .IsRequired();
            
            // Soft delete query filter
            entity.HasQueryFilter(e => e.DeletedDate == null);
        });
    }
}
```

**Migration**:
- Create migration: `dotnet ef migrations add AddUserPreferences --project GarageOnderhoud.Infrastructure`
- Apply migration: Automatically applied in development via `EnsureCreated()` in Program.cs

---

## Domain Models vs DTOs

### UserPreference (Domain Entity)

Used internally by repositories and database operations. Contains full entity properties including audit fields.

### UserPreferenceDto (Application DTO)

**Purpose**: Data transfer object for Application layer and Presentation layer communication.

**Location**: `GarageOnderhoud.Application/DTOs/UserPreferenceDto.cs`

**Schema**:

```csharp
/// <summary>
/// Data transfer object for user preference.
/// </summary>
public class UserPreferenceDto
{
    /// <summary>
    /// Preference key identifier.
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// Preference value.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
```

**Rationale**: Simplified DTO hides internal audit fields (Id, CreatedDate, ModifyDate, DeletedDate) from Presentation layer. Focuses on business-relevant data only.

---

## State Transitions

### ViewMode Preference

```
Initial State: Not Set (default to Grid)
    ↓
User clicks List toggle → Value = "List"
    ↓
User clicks Grid toggle → Value = "Grid"
    ↓
(Persists across browser sessions)
```

### SidebarState Preference

```
Initial State: Not Set (default to Expanded on desktop, Collapsed on mobile/tablet)
    ↓
User clicks collapse button → Value = "Collapsed"
    ↓
User clicks expand button → Value = "Expanded"
    ↓
(Persists in session storage during active session, resets on browser close per spec FR-006)
```

**Note**: SidebarState is stored ONLY in session storage (not database) per spec requirement that state "resets on browser close, preserved during active browser session".

---

## Validation Rules

### Application Layer Validation

Validation occurs in `UserPreferenceService` before calling repository:

1. **Key Validation**:
   - Must not be null or empty
   - Must not exceed 100 characters
   - Must be one of known keys: "ViewMode", "SidebarState"

2. **Value Validation**:
   - Must not be null or empty
   - Must not exceed 500 characters
   - For "ViewMode" key: Must be "Grid" or "List"
   - For "SidebarState" key: Must be "Expanded" or "Collapsed"

3. **Business Rules**:
   - Only one preference per key (enforced by unique constraint)
   - Deleted preferences cannot be modified (must create new)

**Error Handling**:
- Invalid key/value: Throw `ArgumentException` with descriptive message
- Database constraint violation: Throw `InvalidOperationException`
- Repository failure: Throw `DataAccessException` (custom exception type)

---

## Repository Interface

**Location**: `GarageOnderhoud.Domain/Interfaces/IUserPreferenceRepository.cs`

**Methods**:

```csharp
/// <summary>
/// Repository for user preference persistence.
/// </summary>
public interface IUserPreferenceRepository
{
    /// <summary>
    /// Retrieves a user preference by key.
    /// </summary>
    /// <param name="key">The preference key.</param>
    /// <returns>The user preference, or null if not found.</returns>
    Task<UserPreference?> GetByKeyAsync(string key);
    
    /// <summary>
    /// Creates or updates a user preference.
    /// </summary>
    /// <param name="preference">The preference to save.</param>
    Task UpsertAsync(UserPreference preference);
    
    /// <summary>
    /// Soft deletes a user preference by key.
    /// </summary>
    /// <param name="key">The preference key to delete.</param>
    Task DeleteAsync(string key);
}
```

---

## Design System Components (No Persistent Data)

The following design system elements have NO persistent data model:

- **Design Tokens**: Defined in CSS custom properties (`:root` variables)
- **Component Styles**: Defined in Blazor CSS isolation files (.razor.css)
- **MudBlazor Theme**: Configured in Program.cs (in-memory, not persisted)
- **Responsive Breakpoints**: Defined in CSS media queries (static)
- **Layout Structure**: Defined in MainLayout.razor (markup only)

These elements are code/configuration artifacts, not data entities.

---

## Database Schema Diagram

```
┌─────────────────────────────────────┐
│ UserPreference                      │
├─────────────────────────────────────┤
│ Id (PK)           : Guid            │
│ Key (UNIQUE)      : string(100)     │
│ Value             : string(500)     │
│ CreatedDate       : DateTime        │
│ ModifyDate        : DateTime?       │
│ DeletedDate       : DateTime?       │
└─────────────────────────────────────┘

Known Keys:
- "ViewMode" → Values: "Grid", "List"
- "SidebarState" → Values: "Expanded", "Collapsed" (session storage only)
```

---

## Migration Strategy

### Initial Migration

**File**: `GarageOnderhoud.Infrastructure/Data/Migrations/[Timestamp]_AddUserPreferences.cs`

**Up Migration**:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.CreateTable(
        name: "UserPreferences",
        columns: table => new
        {
            Id = table.Column<Guid>(nullable: false),
            Key = table.Column<string>(maxLength: 100, nullable: false),
            Value = table.Column<string>(maxLength: 500, nullable: false),
            CreatedDate = table.Column<DateTime>(nullable: false),
            ModifyDate = table.Column<DateTime>(nullable: true),
            DeletedDate = table.Column<DateTime>(nullable: true)
        },
        constraints: table =>
        {
            table.PrimaryKey("PK_UserPreferences", x => x.Id);
        });
    
    migrationBuilder.CreateIndex(
        name: "IX_UserPreferences_Key",
        table: "UserPreferences",
        column: "Key",
        unique: true);
}
```

**Down Migration**:

```csharp
protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropTable(name: "UserPreferences");
}
```

**Seed Data**: None (preferences are created on first user interaction)

---

## Summary

This data model is minimal and focused:
- **Single Entity**: `UserPreference` for key-value preference storage
- **Two Enums**: `ViewMode` and `SidebarState` for type-safe values
- **Simple Schema**: No relationships, no complex validations
- **Soft Deletes**: Follows constitution requirement for `DeletedDate`
- **Session Storage**: Sidebar state uses session storage (not database) per spec requirement

The design system itself (CSS, components, layouts) is code-based and has no database representation.
