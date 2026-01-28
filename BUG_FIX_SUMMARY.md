# Bug Fix: Foreign Key Constraint Error bij Auto Aanmaken

## Probleem
Wanneer een nieuwe auto werd aangemaakt (bijvoorbeeld met kenteken AB-456-C), werd de auto wel in de database opgeslagen, maar de eigenaar (Owner) niet. Dit resulteerde in een foutmelding:
```
SQLite Error 19: 'FOREIGN KEY constraint failed'
```

De gebruiker werd niet teruggestuurd naar de vorige pagina, en hoewel de auto in de database stond, had deze geen eigenaar.

## Oorzaak
Het probleem zat in de `VehicleService.CreateVehicleAsync` methode in combinatie met de `AppDbContext.SaveChangesAsync` override:

1. **AppDbContext.SaveChangesAsync** (regel 199): Genereert automatisch een nieuwe GUID voor elke entiteit die wordt toegevoegd:
   ```csharp
   if (entry.State == EntityState.Added)
   {
       entry.Entity.CreatedDate = DateTime.UtcNow;
       entry.Entity.Id = Guid.NewGuid();  // <-- Nieuwe GUID wordt hier gegenereerd!
   }
   ```

2. **VehicleService.CreateVehicleAsync** (originele code):
   - Maakte een `Vehicle` object aan met een initiële GUID (bijv. `Guid-A`)
   - Maakte een `Owner` object aan met `VehicleId = vehicle.Id` (dus `Guid-A`)
   - Sloeg het vehicle op → `SaveChangesAsync` vervangt de ID met een nieuwe GUID (`Guid-B`)
   - Probeerde de owner op te slaan met `VehicleId = Guid-A` → **FOREIGN KEY ERROR** omdat het vehicle nu `Id = Guid-B` heeft

## Oplossing
Het vehicle moet eerst worden opgeslagen voordat de owner wordt aangemaakt, zodat de owner de juiste (database-gegenereerde) VehicleId krijgt:

### Voor (buggy):
```csharp
// Create vehicle entity
var vehicle = new Vehicle { ... };

// Create owner entity
var owner = new Owner
{
    VehicleId = vehicle.Id,  // <-- Gebruikt verkeerde ID!
    ...
};

// Save vehicle and owner
var createdVehicle = await _vehicleRepository.CreateAsync(vehicle);
var createdOwner = await _ownerRepository.CreateAsync(owner);
```

### Na (opgelost):
```csharp
// Create vehicle entity
var vehicle = new Vehicle { ... };

// Save vehicle first to get the database-generated ID
var createdVehicle = await _vehicleRepository.CreateAsync(vehicle);

// Create owner entity with the actual vehicle ID from database
var owner = new Owner
{
    VehicleId = createdVehicle.Id,  // <-- Gebruikt correcte ID!
    ...
};

// Save owner
var createdOwner = await _ownerRepository.CreateAsync(owner);
```

## Gewijzigde Bestanden
1. **GarageOnderhoud.Application/Services/VehicleService.cs**
   - Methode: `CreateVehicleAsync`
   - Wijziging: Owner wordt nu aangemaakt MET de database-gegenereerde Vehicle.Id

2. **GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs**
   - Test: `CreateVehicleAsync_ValidData_CreatesVehicleAndOwner`
   - Test: `CreateVehicleAsync_LicensePlateNormalization_RemovesDashesAndUppercases`
   - Wijziging: Tests simuleren nu correct het database-gedrag (ID wordt gegenereerd bij opslaan)
   - Extra verificatie: Test controleert of de Owner.VehicleId correct is ingesteld

## Test Resultaten
Alle 14 unit tests slagen:
```
Test summary: total: 14; failed: 0; succeeded: 14; skipped: 0
```

## Aanbevelingen voor de Toekomst
Overweeg om de GUID-generatie op een consistentere manier te implementeren:

**Optie 1**: Laat de database de GUID genereren (meer voorspelbaar)
**Optie 2**: Genereer de GUID in de constructor van BaseEntity (voordat SaveChanges wordt aangeroepen)
**Optie 3**: Gebruik een Unit of Work pattern om transacties beter te beheren

Dit voorkomt vergelijkbare bugs in de toekomst waarbij entiteiten afhankelijk zijn van elkaar.
