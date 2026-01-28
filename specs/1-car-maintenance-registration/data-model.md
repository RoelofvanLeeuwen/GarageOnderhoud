# Data Model: Car Maintenance Registration

**Feature**: Car Maintenance Registration  
**Branch**: `1-car-maintenance-registration`  
**Date**: 2026-01-25

## Overview

This document defines the complete data model for the car maintenance registration feature, including entities, relationships, validation rules, and state transitions. All entities follow the constitution's Entity Base Standard.

---

## Entity Diagram

```
┌─────────────────────┐
│    BaseEntity       │
│  (Abstract)         │
├─────────────────────┤
│ + Guid Id           │
│ + DateTime Created  │
│ + DateTime? Modify  │
│ + DateTime? Deleted │
└─────────────────────┘
          ▲
          │ inherits
          │
    ┌─────┴────────┬─────────────────┬──────────────────────┐
    │              │                 │                      │
┌───┴──────┐  ┌───┴──────┐  ┌───────┴──────────┐          │
│ Vehicle  │  │  Owner   │  │ MaintenanceRecord│          │
├──────────┤  ├──────────┤  ├──────────────────┤          │
│ License  │  │ Name     │  │ VehicleId        │          │
│ Make     │  │ City     │  │ Headline         │          │
│ Model    │  │ Phone    │  │ WorkDescription  │          │
│ Year     │  │          │  │ MaterialsUsed    │          │
│ OwnerId  │─►│          │  │                  │          │\r\n└──────────┘  └──────────┘  └──────────────────┘          │\r\n     │                              ▲                      │\r\n     │         N                    │                      │
     └──────────────────────────────┘                      │
                                N

Relationships:
- Owner 1:N Vehicle (OwnerId FK in Vehicle)
- Vehicle 1:N MaintenanceRecord (VehicleId FK in MaintenanceRecord)
```

---

## Entity Definitions

### BaseEntity (Abstract)

**Purpose**: Provides common audit and identity fields for all domain entities.

**Location**: `GarageOnderhoud.Domain/Entities/BaseEntity.cs`

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| Id | Guid | ✅ | Primary key, auto-generated |
| CreatedDate | DateTime | ✅ | UTC timestamp when entity created |
| ModifyDate | DateTime? | ❌ | UTC timestamp of last modification (null if never modified) |
| DeletedDate | DateTime? | ❌ | UTC timestamp of soft delete (null if active) |

**Validation Rules**:
- `Id` must be non-empty Guid
- `CreatedDate` set automatically on creation
- `ModifyDate` updated automatically on any property change
- `DeletedDate` set for soft deletes (entity not physically removed)

**Database Mapping**:
```csharp
// All derived entities inherit these columns
// Global query filter: WHERE DeletedDate IS NULL (excludes soft-deleted)
```

---

### Vehicle

**Purpose**: Represents a car registered in the garage system.

**Location**: `GarageOnderhoud.Domain/Entities/Vehicle.cs`

| Property | Type | Required | Max Length | Unique | Description |
|----------|------|----------|------------|--------|-------------|
| LicensePlate | string | ✅ | 20 | ✅ | Dutch license plate **stored WITHOUT dashes** (e.g., "AB123CD"). Display adds dashes per FR-004c. |
| Make | string | ✅ | 100 | ❌ | Vehicle manufacturer (e.g., "Toyota") |
| Model | string | ✅ | 100 | ❌ | Vehicle model (e.g., "Corolla") |
| Year | int | ✅ | - | ❌ | Manufacturing year (e.g., 2020) |
| OwnerId | Guid | ✅ | - | ❌ | Foreign key to Owner (many-to-one) |

**Navigation Properties**:
- `Owner` (Owner, required) - Many-to-one relationship to owner details
- `MaintenanceRecords` (ICollection\<MaintenanceRecord\>) - Collection of all maintenance performed on this vehicle

**Validation Rules**:
- `LicensePlate`:
  - MUST be unique across all vehicles (database unique index)
  - MUST be normalized to uppercase **WITHOUT dashes** before save (FR-004a: "AB-123-C" → "AB123C")
  - Cannot be empty or whitespace
  - Display formatting (adding dashes) handled by UI layer (FR-004c)
- `Make`: Cannot be empty, max 100 characters
- `Model`: Cannot be empty, max 100 characters
- `Year`: Must be between 1900 and current year + 1
- `OwnerId`: Must reference an existing Owner

**Indexes**:
- Unique index on `LicensePlate` for fast lookup and duplicate prevention
- Standard primary key index on `Id`

**Database Schema** (SQLite):
```sql
CREATE TABLE Vehicles (
    Id TEXT PRIMARY KEY,
    LicensePlate TEXT NOT NULL,
    Make TEXT NOT NULL,
    Model TEXT NOT NULL,
    Year INTEGER NOT NULL,
    OwnerId TEXT NOT NULL,
    CreatedDate TEXT NOT NULL,
    ModifyDate TEXT,
    DeletedDate TEXT,
    CONSTRAINT UK_Vehicles_LicensePlate UNIQUE (LicensePlate),
    CONSTRAINT FK_Vehicles_Owners FOREIGN KEY (OwnerId) REFERENCES Owners(Id) ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IX_Vehicles_LicensePlate ON Vehicles(LicensePlate);
CREATE INDEX IX_Vehicles_OwnerId ON Vehicles(OwnerId);
```

**Example**:
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "licensePlate": "AB123CD",
  "make": "Toyota",
  "model": "Corolla",
  "year": 2020,
  "ownerId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "createdDate": "2026-01-25T10:30:00Z",
  "modifyDate": null,
  "deletedDate": null
}
```

---

### Owner

**Purpose**: Represents the registered owner of a vehicle.

**Location**: `GarageOnderhoud.Domain/Entities/Owner.cs`

| Property | Type | Required | Max Length | Description |
|----------|------|----------|------------|-------------|
| Name | string | ✅ | 200 | Owner full name (e.g., "Jan Jansen") |
| City | string | ✅ | 100 | Owner city/town (e.g., "Amsterdam") |
| PhoneNumber | string | ✅ | 20 | Contact phone in E.164 format (e.g., "+31612345678") |

**Navigation Properties**:
- `Vehicles` (ICollection<Vehicle>) - Collection of all vehicles owned by this owner

**Validation Rules**:
- `Name`: Cannot be empty, max 200 characters
- `City`: Cannot be empty, max 100 characters
- `PhoneNumber`: 
  - Cannot be empty, max 20 characters
  - **MUST match E.164 format**: `^\+[1-9]\d{1,14}$` (e.g., "+31612345678")
  - Error message (Dutch): "Telefoonnummer moet E.164 formaat hebben (bijv. +31612345678)"

**Relationships**:
- Restrict delete: If Owner has vehicles, deletion is blocked (must delete vehicles first)
- One-to-many: One Owner can have multiple Vehicles

**Database Schema** (SQLite):
```sql
CREATE TABLE Owners (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    City TEXT NOT NULL,
    PhoneNumber TEXT NOT NULL,
    CreatedDate TEXT NOT NULL,
    ModifyDate TEXT,
    DeletedDate TEXT
);
```

**Example**:
```json
{
  "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "name": "Jan Jansen",
  "city": "Amsterdam",
  "phoneNumber": "+31612345678",
  "createdDate": "2026-01-25T10:30:00Z",
  "modifyDate": null,
  "deletedDate": null
}
```

---

### MaintenanceRecord

**Purpose**: Represents a single maintenance entry for a vehicle.

**Location**: `GarageOnderhoud.Domain/Entities/MaintenanceRecord.cs`

| Property | Type | Required | Max Length | Description |
|----------|------|----------|------------|-------------|
| VehicleId | Guid | ✅ | - | Foreign key to Vehicle (many-to-one) |
| Headline | string | ✅ | 200 | Short summary of maintenance (e.g., "Olie verversen") |
| WorkDescription | string | ❌ | 4000 | Detailed work performed (e.g., "5L motorolie vervangen...") |
| MaterialsUsed | string | ❌ | 2000 | Materials/parts used (e.g., "Shell Helix 5W-30, oliefilter") |

**Navigation Properties**:
- `Vehicle` (Vehicle, nullable) - Reference to the vehicle serviced

**Validation Rules**:
- `VehicleId`: Must reference an existing Vehicle
- `Headline`: 
  - REQUIRED (cannot be empty)
  - Max 200 characters
  - Displayed in maintenance history list
- `WorkDescription`: Optional, max 4000 characters (allows detailed notes)
- `MaterialsUsed`: Optional, max 2000 characters

**Ordering**:
- Default sort by `CreatedDate` descending (newest first)
- For display: show latest maintenance at top

**Relationships**:
- Cascade delete: If Vehicle deleted, all MaintenanceRecords deleted automatically
- Many-to-one: Multiple records can belong to same Vehicle

**Database Schema** (SQLite):
```sql
CREATE TABLE MaintenanceRecords (
    Id TEXT PRIMARY KEY,
    VehicleId TEXT NOT NULL,
    Headline TEXT NOT NULL,
    WorkDescription TEXT,
    MaterialsUsed TEXT,
    CreatedDate TEXT NOT NULL,
    ModifyDate TEXT,
    DeletedDate TEXT,
    CONSTRAINT FK_MaintenanceRecords_Vehicles FOREIGN KEY (VehicleId) REFERENCES Vehicles(Id) ON DELETE CASCADE
);

CREATE INDEX IX_MaintenanceRecords_VehicleId ON MaintenanceRecords(VehicleId);
CREATE INDEX IX_MaintenanceRecords_CreatedDate ON MaintenanceRecords(CreatedDate DESC);
```

**Example**:
```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
  "vehicleId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "headline": "Olie verversen",
  "workDescription": "5L motorolie vervangen, oliefilter vervangen",
  "materialsUsed": "Shell Helix 5W-30, Mann oliefilter",
  "createdDate": "2026-01-25T14:20:00Z",
  "modifyDate": null,
  "deletedDate": null
}
```

---

## State Transitions

### Vehicle Lifecycle

```
[New] ──create──> [Active] ──soft delete──> [Deleted]
                      │
                      └──update──> [Active] (ModifyDate updated)
```

**States**:
1. **New**: Vehicle not yet in database
2. **Active**: `DeletedDate` is null, visible in searches
3. **Deleted**: `DeletedDate` set, hidden from searches (soft delete)

**Transitions**:
- **Create**: Set `Id`, `CreatedDate`, insert record
- **Update**: Set `ModifyDate` to current UTC time
- **Soft Delete**: Set `DeletedDate` to current UTC time (entity remains in DB for audit)

**Business Rules**:
- Cannot create duplicate LicensePlate (unique constraint)
- Can reactivate soft-deleted vehicle (set DeletedDate = null)
- Deleting vehicle cascades to Owner and MaintenanceRecords

---

### MaintenanceRecord Lifecycle

```
[New] ──create──> [Active] ──soft delete──> [Deleted]
                      │
                      └──update──> [Active] (ModifyDate updated)
```

**States**:
1. **New**: Record not yet in database
2. **Active**: `DeletedDate` is null, visible in history
3. **Deleted**: `DeletedDate` set, hidden from history

**Transitions**:
- **Create**: Requires existing Vehicle, sets `CreatedDate` automatically
- **Update**: Rare (maintenance typically not edited after creation)
- **Soft Delete**: Remove from history display (audit trail preserved)

**Business Rules**:
- Must have valid VehicleId (foreign key constraint)
- Headline is mandatory (validation in Application layer)
- Automatically ordered by CreatedDate desc for display

---

## Validation Summary

| Entity | Field | Validation |
|--------|-------|------------|
| **Vehicle** | LicensePlate | Required, Unique, Max 20 chars, Uppercase WITHOUT dashes |
| **Vehicle** | Make | Required, Max 100 chars |
| **Vehicle** | Model | Required, Max 100 chars |
| **Vehicle** | Year | Required, Range 1900-{CurrentYear+1} |
| **Vehicle** | OwnerId | Required, FK to Owner |
| **Owner** | Name | Required, Max 200 chars |
| **Owner** | City | Required, Max 100 chars |
| **Owner** | PhoneNumber | Required, Max 20 chars, E.164 format |
| **MaintenanceRecord** | VehicleId | Required, FK to Vehicle |
| **MaintenanceRecord** | Headline | Required, Max 200 chars |
| **MaintenanceRecord** | WorkDescription | Optional, Max 4000 chars |
| **MaintenanceRecord** | MaterialsUsed | Optional, Max 2000 chars |

---

## Query Patterns

### Common Queries

1. **Search vehicles by license plate (autocomplete)**:
   ```sql
   SELECT Id, LicensePlate, Make, Model 
   FROM Vehicles 
   WHERE DeletedDate IS NULL 
     AND LicensePlate LIKE 'AB%' 
   ORDER BY LicensePlate 
   LIMIT 10;
   ```

2. **Get vehicle details with owner**:
   ```sql
   SELECT v.*, o.* 
   FROM Vehicles v 
   LEFT JOIN Owners o ON v.OwnerId = o.Id 
   WHERE v.Id = '...' AND v.DeletedDate IS NULL;
   ```

3. **Get maintenance history for vehicle**:
   ```sql
   SELECT Id, Headline, CreatedDate 
   FROM MaintenanceRecords 
   WHERE VehicleId = '...' AND DeletedDate IS NULL 
   ORDER BY CreatedDate DESC;
   ```

### Performance Considerations

- **License Plate Search**: Unique index on LicensePlate enables <10ms queries
- **Maintenance History**: Index on (VehicleId, CreatedDate DESC) optimizes sorted retrieval
- **Soft Delete Filter**: Applied globally via EF Core query filter (no manual WHERE clauses needed)

---

## Migration Strategy

### Initial Migration

1. Create all three tables (Vehicles, Owners, MaintenanceRecords)
2. Add unique constraint on Vehicles.LicensePlate
3. Add foreign key constraints with cascade delete
4. Add indexes for performance

### Seed Data (Optional for Development)

```csharp
// Infrastructure/Data/AppDbContextSeed.cs
public static void SeedData(AppDbContext context)
{
    if (!context.Vehicles.Any())
    {
        var owner1 = new Owner
        {
            Id = Guid.NewGuid(),
            Name = "Jan Jansen",
            City = "Amsterdam",
            PhoneNumber = "+31612345678",
            CreatedDate = DateTime.UtcNow
        };
        
        context.Owners.Add(owner1);
        
        context.Vehicles.Add(new Vehicle
        {
            Id = Guid.NewGuid(),
            LicensePlate = "AB123CD",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerId = owner1.Id,
            CreatedDate = DateTime.UtcNow
        });
        
        context.SaveChanges();
    }
}
```

---

## Conclusion

This data model provides:
- ✅ Full audit trail via BaseEntity (CreatedDate, ModifyDate, DeletedDate)
- ✅ Referential integrity with foreign keys and cascade deletes
- ✅ Performance-optimized indexes for license plate search and maintenance history
- ✅ Flexible validation (strict where needed, lenient for future changes)
- ✅ Soft delete support for data recovery and audit compliance
- ✅ Constitution compliance (Guid Id, async-ready, repository-friendly)

**Next**: Generate service contracts in `/contracts/` directory.

