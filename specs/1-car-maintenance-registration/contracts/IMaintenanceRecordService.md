# Service Contracts: Maintenance Record Service

**Interface**: `IMaintenanceRecordService`  
**Location**: `GarageOnderhoud.Application/Interfaces/IMaintenanceRecordService.cs`

## Purpose

Defines the contract for maintenance record operations including creation and retrieval of vehicle maintenance history.

---

## Methods

### CreateMaintenanceRecordAsync

**Purpose**: Add a new maintenance record to an existing vehicle.

**Signature**:
```csharp
/// <summary>
/// Creates a new maintenance record for a vehicle.
/// </summary>
/// <param name="dto">Maintenance record creation data.</param>
/// <returns>Created maintenance record with assigned ID and timestamp.</returns>
/// <exception cref="VehicleNotFoundException">Thrown when vehicle ID not found.</exception>
/// <exception cref="ValidationException">Thrown when input validation fails.</exception>
Task<MaintenanceRecordDto> CreateMaintenanceRecordAsync(MaintenanceRecordCreateDto dto);
```

**Input**:
- `dto` (MaintenanceRecordCreateDto): Maintenance record data

**DTO Structure** (`MaintenanceRecordCreateDto`):
```csharp
public class MaintenanceRecordCreateDto
{
    public Guid VehicleId { get; set; }
    public string Headline { get; set; } = string.Empty;
    public string? WorkDescription { get; set; }
    public string? MaterialsUsed { get; set; }
}
```

**Validation Rules**:
- `VehicleId`: Required, must reference existing vehicle
- `Headline`: Required, max 200 chars
- `WorkDescription`: Optional, max 4000 chars
- `MaterialsUsed`: Optional, max 2000 chars

**Output**:
- `MaintenanceRecordDto`: Created record with assigned ID and timestamp

**DTO Structure** (`MaintenanceRecordDto`):
```csharp
public class MaintenanceRecordDto
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public string Headline { get; set; } = string.Empty;
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
    public DateTime PerformedDate { get; set; } // From CreatedDate
}
```

**Behavior**:
- Validates that VehicleId exists (throws exception if not)
- Sets CreatedDate automatically to current UTC time
- Returns complete record including server-generated ID and timestamp
- Transaction: atomic operation (commit or rollback)

**Example Request**:
```json
{
  "vehicleId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "headline": "Olie verversen",
  "workDescription": "5L motorolie vervangen, oliefilter vervangen",
  "materialsUsed": "Shell Helix 5W-30, Mann oliefilter"
}
```

**Example Response**:
```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
  "vehicleId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "headline": "Olie verversen",
  "workDescription": "5L motorolie vervangen, oliefilter vervangen",
  "materialsUsed": "Shell Helix 5W-30, Mann oliefilter",
  "performedDate": "2026-01-25T14:30:00Z"
}
```

**Exceptions**:
- `VehicleNotFoundException`: VehicleId does not exist or is soft-deleted
- `ValidationException`: Validation failed (e.g., empty headline, field too long)

**Performance SLA**: < 150ms

---

### GetMaintenanceRecordsByVehicleIdAsync

**Purpose**: Retrieve all maintenance records for a specific vehicle.

**Signature**:
```csharp
/// <summary>
/// Retrieves all maintenance records for the specified vehicle.
/// </summary>
/// <param name="vehicleId">The unique identifier of the vehicle.</param>
/// <returns>Collection of maintenance records ordered by date descending (newest first).</returns>
/// <exception cref="VehicleNotFoundException">Thrown when vehicle ID not found.</exception>
Task<IEnumerable<MaintenanceRecordDto>> GetMaintenanceRecordsByVehicleIdAsync(Guid vehicleId);
```

**Input**:
- `vehicleId` (Guid): Unique identifier of vehicle

**Output**:
- `IEnumerable<MaintenanceRecordDto>`: All maintenance records for vehicle
  - Empty collection if no maintenance records exist
  - Ordered by PerformedDate descending (newest first)
  - Excludes soft-deleted records

**Behavior**:
- Validates that VehicleId exists (throws exception if not)
- Returns empty collection if vehicle has no maintenance history
- Includes full details (not just summaries)

**Example Response**:
```json
[
  {
    "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
    "vehicleId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "headline": "Olie verversen",
    "workDescription": "5L motorolie vervangen, oliefilter vervangen",
    "materialsUsed": "Shell Helix 5W-30, Mann oliefilter",
    "performedDate": "2026-01-25T14:30:00Z"
  },
  {
    "id": "d4e5f6a7-b8c9-0123-def0-123456789013",
    "vehicleId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "headline": "APK keuring 2026",
    "workDescription": "Jaarlijkse APK keuring uitgevoerd, alle controles geslaagd",
    "materialsUsed": "",
    "performedDate": "2026-01-10T09:30:00Z"
  }
]
```

**Exceptions**:
- `VehicleNotFoundException`: Vehicle ID does not exist

**Performance SLA**: < 200ms

---

### GetMaintenanceRecordByIdAsync

**Purpose**: Retrieve a single maintenance record by its ID.

**Signature**:
```csharp
/// <summary>
/// Retrieves a specific maintenance record by ID.
/// </summary>
/// <param name="id">The unique identifier of the maintenance record.</param>
/// <returns>The maintenance record details.</returns>
/// <exception cref="MaintenanceRecordNotFoundException">Thrown when maintenance record ID not found.</exception>
Task<MaintenanceRecordDto> GetMaintenanceRecordByIdAsync(Guid id);
```

**Input**:
- `id` (Guid): Unique identifier of maintenance record

**Output**:
- `MaintenanceRecordDto`: Complete maintenance record

**Behavior**:
- Throws exception if ID not found or soft-deleted
- Returns full details

**Example Response**:
```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
  "vehicleId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "headline": "Olie verversen",
  "workDescription": "5L motorolie vervangen, oliefilter vervangen",
  "materialsUsed": "Shell Helix 5W-30, Mann oliefilter",
  "performedDate": "2026-01-25T14:30:00Z"
}
```

**Exceptions**:
- `MaintenanceRecordNotFoundException`: Record ID does not exist

**Performance SLA**: < 100ms

---

## Exception Handling

### MaintenanceRecordNotFoundException

**When Thrown**: Maintenance record ID not found in database or is soft-deleted

**Properties**:
```csharp
public class MaintenanceRecordNotFoundException : Exception
{
    public Guid MaintenanceRecordId { get; }
    
    public MaintenanceRecordNotFoundException(Guid maintenanceRecordId) 
        : base($"Maintenance record with ID '{maintenanceRecordId}' was not found.")
    {
        MaintenanceRecordId = maintenanceRecordId;
    }
}
```

**UI Mapping** (Dutch):
- "Onderhoudsrecord niet gevonden"

---

## DTO Definitions Summary

### MaintenanceRecordCreateDto
- Input for creating new records
- VehicleId (required), Headline (required), WorkDescription (optional), MaterialsUsed (optional)

### MaintenanceRecordDto
- Output for created/retrieved records
- Includes all fields plus Id and PerformedDate (from CreatedDate)

### MaintenanceRecordSummaryDto (used in VehicleDetailsDto)
- Lightweight version for lists
- Only Id, Headline, PerformedDate

---

## Business Rules

1. **Headline is mandatory**: Cannot create maintenance without headline
2. **Work description recommended**: Optional but encouraged for detailed tracking
3. **Materials tracking**: Optional field for parts/materials used
4. **Timestamp auto-generated**: PerformedDate always set to current UTC on creation
5. **Vehicle must exist**: Cannot create maintenance for non-existent or deleted vehicle
6. **No retroactive dating**: MVP does not support backdating maintenance (always current time)

---

## Implementation Notes

1. **All methods are async**: Follow constitution's async-first principle
2. **Transaction Management**: Create operations use implicit transactions via DbContext.SaveChangesAsync()
3. **Ordering**: Always return maintenance records newest-first for UI display
4. **Logging**: All service methods log entry/exit at Information level, errors at Error level
5. **XML Documentation**: Required on all public methods per constitution
6. **Validation**: Service layer validates business rules, throws exceptions with English messages
