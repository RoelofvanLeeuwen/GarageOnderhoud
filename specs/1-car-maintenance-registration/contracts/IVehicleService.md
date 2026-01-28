# Service Contracts: Vehicle Service

**Interface**: `IVehicleService`  
**Location**: `GarageOnderhoud.Application/Interfaces/IVehicleService.cs`

## Purpose

Defines the contract for vehicle-related business operations including license plate search, vehicle creation, and detail retrieval.

---

## Methods

### SearchByLicensePlateAsync

**Purpose**: Search for vehicles by partial license plate match (autocomplete).

**Signature**:
```csharp
/// <summary>
/// Searches for vehicles matching the partial license plate.
/// </summary>
/// <param name="partialPlate">Partial license plate to search (case-insensitive).</param>
/// <returns>Collection of matching vehicles (max 10 results).</returns>
Task<IEnumerable<VehicleSearchResultDto>> SearchByLicensePlateAsync(string partialPlate);
```

**Input**:
- `partialPlate` (string): Partial or full license plate
  - Can be any case (e.g., "ab", "AB")
  - Can include or omit dashes (e.g., "AB123", "AB-123")
  - Minimum 1 character

**Output**:
- `IEnumerable<VehicleSearchResultDto>`: Collection of matching vehicles
  - Empty collection if no matches
  - Maximum 10 results (performance limit)
  - Ordered alphabetically by license plate

**DTO Structure** (`VehicleSearchResultDto`):
```csharp
public class VehicleSearchResultDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
}
```

**Behavior**:
- Normalizes input to uppercase before search
- Uses "starts with" matching (not contains)
- Excludes soft-deleted vehicles
- Returns empty collection if `partialPlate` is null/whitespace

**Example Request**:
```json
{
  "partialPlate": "AB"
}
```

**Example Response**:
```json
[
  {
    "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "licensePlate": "AB-123-CD",
    "make": "Toyota",
    "model": "Corolla"
  },
  {
    "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "licensePlate": "AB-456-EF",
    "make": "Honda",
    "model": "Civic"
  }
]
```

**Performance SLA**: < 100ms for searches (300ms including client debounce)

---

### GetVehicleDetailsAsync

**Purpose**: Retrieve complete vehicle information including owner and maintenance history.

**Signature**:
```csharp
/// <summary>
/// Retrieves detailed information about a vehicle, including owner and maintenance history.
/// </summary>
/// <param name="vehicleId">The unique identifier of the vehicle.</param>
/// <returns>Vehicle details with owner information and maintenance record summaries.</returns>
/// <exception cref="VehicleNotFoundException">Thrown when vehicle ID not found.</exception>
Task<VehicleDetailsDto> GetVehicleDetailsAsync(Guid vehicleId);
```

**Input**:
- `vehicleId` (Guid): Unique identifier of vehicle

**Output**:
- `VehicleDetailsDto`: Complete vehicle information

**DTO Structure** (`VehicleDetailsDto`):
```csharp
public class VehicleDetailsDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public OwnerDto? Owner { get; set; }
    public IEnumerable<MaintenanceRecordSummaryDto> MaintenanceHistory { get; set; } = new List<MaintenanceRecordSummaryDto>();
}

public class OwnerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}

public class MaintenanceRecordSummaryDto
{
    public Guid Id { get; set; }
    public string Headline { get; set; } = string.Empty;
    public DateTime PerformedDate { get; set; } // From CreatedDate
}
```

**Behavior**:
- Returns null Owner if vehicle has no owner registered
- MaintenanceHistory ordered by date descending (newest first)
- Throws `VehicleNotFoundException` if ID not found or soft-deleted

**Example Response**:
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "licensePlate": "AB-123-CD",
  "make": "Toyota",
  "model": "Corolla",
  "year": 2020,
  "owner": {
    "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "name": "Jan Jansen",
    "city": "Amsterdam",
    "phoneNumber": "0612345678"
  },
  "maintenanceHistory": [
    {
      "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
      "headline": "Olie verversen",
      "performedDate": "2026-01-20T14:00:00Z"
    },
    {
      "id": "d4e5f6a7-b8c9-0123-def0-123456789013",
      "headline": "APK keuring 2026",
      "performedDate": "2026-01-10T09:30:00Z"
    }
  ]
}
```

**Exceptions**:
- `VehicleNotFoundException`: Vehicle ID does not exist

**Performance SLA**: < 500ms

---

### CreateVehicleAsync

**Purpose**: Register a new vehicle with owner information.

**Signature**:
```csharp
/// <summary>
/// Creates a new vehicle with owner information.
/// </summary>
/// <param name="dto">Vehicle and owner creation data.</param>
/// <returns>Created vehicle details with assigned ID.</returns>
/// <exception cref="DuplicateLicensePlateException">Thrown when license plate already exists.</exception>
/// <exception cref="ValidationException">Thrown when input validation fails.</exception>
Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto dto);
```

**Input**:
- `dto` (VehicleCreateDto): Vehicle and owner data

**DTO Structure** (`VehicleCreateDto`):
```csharp
public class VehicleCreateDto
{
    public string LicensePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    
    // Owner information (optional - can be null if registering vehicle only)
    public string? OwnerName { get; set; }
    public string? OwnerCity { get; set; }
    public string? OwnerPhoneNumber { get; set; }
}
```

**Validation Rules**:
- `LicensePlate`: Required, max 20 chars, normalized before save
- `Make`: Required, max 100 chars
- `Model`: Required, max 100 chars
- `Year`: Required, range 1900 to {CurrentYear + 1}
- Owner fields: Either all provided or all null (atomic)

**Output**:
- `VehicleDetailsDto`: Created vehicle with assigned IDs

**Behavior**:
- Normalizes license plate to uppercase with dashes
- Checks for duplicate license plate (throws exception if exists)
- Creates Vehicle and Owner in single transaction
- Sets CreatedDate automatically
- Returns full details including generated IDs

**Example Request**:
```json
{
  "licensePlate": "xy999zz",
  "make": "Toyota",
  "model": "Corolla",
  "year": 2020,
  "ownerName": "Jan Jansen",
  "ownerCity": "Amsterdam",
  "ownerPhoneNumber": "0612345678"
}
```

**Example Response**:
```json
{
  "id": "e5f6a7b8-c9d0-1234-efab-0123456789ef",
  "licensePlate": "XY-999-ZZ",
  "make": "Toyota",
  "model": "Corolla",
  "year": 2020,
  "owner": {
    "id": "f6a7b8c9-d0e1-2345-fabc-123456789fab",
    "name": "Jan Jansen",
    "city": "Amsterdam",
    "phoneNumber": "0612345678"
  },
  "maintenanceHistory": []
}
```

**Exceptions**:
- `DuplicateLicensePlateException`: License plate already exists (contains normalized plate in message)
- `ValidationException`: Input validation failed (e.g., invalid year, missing required fields)

**Performance SLA**: < 200ms

---

### ExistsByLicensePlateAsync

**Purpose**: Check if a vehicle with the given license plate already exists (for duplicate detection).

**Signature**:
```csharp
/// <summary>
/// Checks if a vehicle with the specified license plate exists.
/// </summary>
/// <param name="licensePlate">License plate to check (case-insensitive).</param>
/// <returns>True if exists, false otherwise.</returns>
Task<bool> ExistsByLicensePlateAsync(string licensePlate);
```

**Input**:
- `licensePlate` (string): License plate to check

**Output**:
- `bool`: True if exists (active, not soft-deleted), false otherwise

**Behavior**:
- Normalizes input before checking
- Returns false for soft-deleted vehicles
- Returns false if input is null/whitespace

**Example Usage**:
```csharp
bool exists = await _vehicleService.ExistsByLicensePlateAsync("AB-123-CD");
if (exists)
{
    // Show error: "Kenteken bestaat al"
}
```

**Performance SLA**: < 50ms

---

## Exception Handling

### VehicleNotFoundException

**When Thrown**: Vehicle ID not found in database or is soft-deleted

**Properties**:
```csharp
public class VehicleNotFoundException : Exception
{
    public Guid VehicleId { get; }
    
    public VehicleNotFoundException(Guid vehicleId) 
        : base($"Vehicle with ID '{vehicleId}' was not found.")
    {
        VehicleId = vehicleId;
    }
}
```

**UI Mapping** (Dutch):
- "Voertuig niet gevonden"

---

### DuplicateLicensePlateException

**When Thrown**: Attempting to create vehicle with existing license plate

**Properties**:
```csharp
public class DuplicateLicensePlateException : Exception
{
    public string LicensePlate { get; }
    
    public DuplicateLicensePlateException(string licensePlate) 
        : base($"Vehicle with license plate '{licensePlate}' already exists.")
    {
        LicensePlate = licensePlate;
    }
}
```

**UI Mapping** (Dutch):
- "Kenteken {LicensePlate} bestaat al in het systeem"

---

## Implementation Notes

1. **All methods are async**: Follow constitution's async-first principle
2. **Normalization**: License plate normalization happens in service layer before repository calls
3. **Transaction Management**: Create operations use implicit transactions via DbContext.SaveChangesAsync()
4. **Logging**: All service methods log entry/exit at Information level, errors at Error level
5. **XML Documentation**: Required on all public methods per constitution
