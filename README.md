# Garage Onderhoud - Car Maintenance Registration System

A comprehensive car maintenance registration system built with .NET 8 Blazor Server that enables garage owners to efficiently track vehicle maintenance records.

## Features

### ✅ Implemented Features

#### Responsive Design System
- **Modern UI**: MudBlazor component library with clean, professional design
- **Responsive Layouts**: Optimized for desktop (≥1024px), tablet (768-1023px), and mobile (<768px)
- **Design Tokens**: Consistent colors, spacing, shadows, and typography via CSS variables
- **Dark Sidebar**: Professional navigation with light content area
- **Touch-Friendly**: 44px minimum touch targets for mobile/tablet
- **View Toggle**: Grid/List view switcher with database persistence
- **Breadcrumb Navigation**: Hierarchical navigation trail with mobile truncation
- **Session Persistence**: Sidebar state persists across page navigation
- **Accessibility**: WCAG AA compliant with keyboard navigation support

#### User Story 1: Register Maintenance for Existing Cars
- Search existing vehicles by license plate with real-time autocomplete (300ms debounce)
- View complete vehicle information and owner details
- Display maintenance history ordered by date (most recent first)
- Add new maintenance records with headline, work description, and materials used
- Success confirmation after registration

#### User Story 2: Register Maintenance for New Cars
- Create new vehicles when license plate not found
- Comprehensive vehicle registration (license plate, make, model, year)
- Owner registration (name, city, phone number)
- Duplicate license plate detection with friendly error messages
- Year validation (1900 to current year + 1)
- License plate normalization (uppercase, dash removal)
- Integrated workflow: create vehicle → add first maintenance

#### User Story 3: License Plate Autocomplete
- Real-time search with 300ms debounce
- Autocomplete dropdown with matching suggestions
- Case-insensitive search
- "No results found" message when no matches
- Fast performance (<300ms response time)

## Technology Stack

- **.NET 8**: Latest .NET framework
- **Blazor Server**: Interactive Server-side rendering
- **MudBlazor 7+**: Modern Material Design component library
- **Entity Framework Core 8**: ORM for data access
- **SQLite**: Lightweight database for development
- **xUnit**: Unit testing framework
- **Moq**: Mocking framework for tests
- **Clean Architecture**: Domain, Application, Infrastructure, Presentation layers

## Project Structure

```
GarageOnderhoud/
├── GarageOnderhoud.Domain/           # Domain entities and interfaces
│   ├── Entities/
│   │   ├── BaseEntity.cs            # Base entity with Id, timestamps
│   │   ├── Vehicle.cs               # Vehicle entity
│   │   ├── Owner.cs                 # Owner entity
│   │   └── MaintenanceRecord.cs     # Maintenance record entity
│   └── Interfaces/
│       ├── IVehicleRepository.cs
│       ├── IOwnerRepository.cs
│       └── IMaintenanceRecordRepository.cs
│
├── GarageOnderhoud.Application/      # Application services and DTOs
│   ├── DTOs/                        # Data transfer objects
│   ├── Services/                    # Business logic services
│   ├── Interfaces/                  # Service interfaces
│   └── Exceptions/                  # Custom exceptions
│
├── GarageOnderhoud.Infrastructure/   # Data access and infrastructure
│   ├── Data/
│   │   └── AppDbContext.cs          # EF Core database context
│   ├── Repositories/                # Repository implementations
│   └── Extensions/
│       └── RegisterInfrastructure.cs
│
├── GarageOnderhoud.Presentation/     # Blazor UI layer
│   ├── Components/
│   │   ├── Pages/
│   │   │   ├── Home.razor
│   │   │   ├── RegisterMaintenance.razor  # Main feature page
│   │   │   ├── Counter.razor
│   │   │   └── Weather.razor         # Demonstrates view toggle
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor      # MudBlazor layout
│   │   │   └── NavMenu.razor         # Navigation menu
│   │   └── Shared/
│   │       ├── DesignTokens.razor    # CSS variables
│   │       ├── PrimaryButton.razor   # Reusable button
│   │       ├── SecondaryButton.razor
│   │       ├── Card.razor            # Content card
│   │       ├── SearchInput.razor     # Search component
│   │       ├── ViewToggle.razor      # Grid/List toggle
│   │       └── Breadcrumb.razor      # Navigation trail
│   └── wwwroot/
│       └── app.css                   # Global styles + utilities
│
└── GarageOnderhoud.Tests/            # Unit tests
    ├── Infrastructure.Tests/
    │   └── Repositories/            # Repository tests
    └── Application.Tests/
        └── Services/                # Service tests
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor (Visual Studio 2022, VS Code, or Rider recommended)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd GarageOnderhoud
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   cd GarageOnderhoud.Presentation
   dotnet run
   ```

5. **Access the application**
   - Open your browser and navigate to: `https://localhost:5001` or `http://localhost:5000`
   - Click on "Onderhoud Registreren" in the navigation menu

### Database

The application uses SQLite and automatically creates the database on first run with seed data including:
- 3 sample vehicles (Toyota Corolla, VW Golf, BMW 3 Series)
- 3 owners (Jan Jansen, Piet Pietersen, Klaas Klaassen)
- 4 maintenance records

The database file `garageonderhoud.db` will be created in the Presentation project directory.

## Testing

### Run All Tests
```bash
dotnet test
```

### Run Tests with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Test Summary
- **Total Tests**: 50+
- **Repository Tests**: 29 (VehicleRepository, MaintenanceRecordRepository, OwnerRepository, UserPreferenceRepository)
- **Service Tests**: 21+ (VehicleService, MaintenanceRecordService, UserPreferenceService)
- **Code Coverage**: All repositories and services have comprehensive unit tests

## Usage Examples

### Register Maintenance for Existing Car

1. Navigate to "Onderhoud Registreren"
2. Start typing a license plate (e.g., "AB")
3. Select a vehicle from the autocomplete dropdown
4. View the vehicle details and maintenance history
5. Fill in the maintenance form:
   - **Kop** (Headline): Required, e.g., "Olie verversen"
   - **Werkzaamheden** (Work Description): Optional, e.g., "Motorolie en filter vervangen"
   - **Gebruikte Materialen** (Materials Used): Optional, e.g., "5L Shell Helix 5W-30"
6. Click "Registreren"
7. See success message and updated maintenance history

### Register New Car and First Maintenance

1. Navigate to "Onderhoud Registreren"
2. Type a non-existent license plate
3. Click "Nieuwe auto registreren" when "Geen resultaten gevonden" appears
4. Fill in the vehicle form:
   - **Kenteken**: e.g., "XY-999-ZZ"
   - **Merk**: e.g., "Toyota"
   - **Model**: e.g., "Yaris"
   - **Bouwjaar**: e.g., 2022 (must be between 1900 and current year + 1)
5. Fill in the owner details:
   - **Naam**: e.g., "Marie de Vries"
   - **Woonplaats**: e.g., "Den Haag"
   - **Telefoonnummer**: e.g., "+31645678901"
6. Click "Auto Registreren"
7. The vehicle is created and you can immediately add the first maintenance record

## Configuration

### Connection String

The database connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=garageonderhoud.db"
  }
}
```

### Seed Data

To disable seed data (e.g., in tests), set `SeedDataEnabled = false` in `AppDbContext`:

```csharp
var context = new AppDbContext(options) { SeedDataEnabled = false };
```

## Architecture Principles

### Clean Architecture
- **Domain Layer**: Contains entities and repository interfaces (no dependencies)
- **Application Layer**: Contains business logic, services, DTOs (depends on Domain)
- **Infrastructure Layer**: Contains data access implementation (depends on Domain + Application)
- **Presentation Layer**: Contains Blazor UI (depends on Application + Infrastructure)

### Repository Pattern
- All data access goes through repository interfaces
- No direct DbContext usage in services or UI
- Enables easy mocking and testing

### Dependency Injection
- Services registered via extension methods:
  - `AddInfrastructure()` - Registers DbContext and repositories
  - `AddApplication()` - Registers application services

### Error Handling
- Custom exceptions (VehicleNotFoundException, DuplicateLicensePlateException, etc.)
- Centralized error boundary in Presentation layer
- User-friendly Dutch error messages in UI

## Development Guidelines

### Code Standards
- ✅ All code in English (classes, methods, variables, XML docs)
- ✅ UI text in Dutch (labels, messages, placeholders)
- ✅ Async/await for all I/O operations
- ✅ Async suffix on all async methods
- ✅ Interfaces prefixed with `I`
- ✅ DTOs suffixed with `Dto`
- ✅ Nullable reference types enabled
- ✅ XML documentation on all public APIs

### Testing Standards
- ✅ Unit tests for all repositories and services
- ✅ Test naming: `MethodName_Scenario_ExpectedResult`
- ✅ In-memory SQLite for repository tests
- ✅ Moq for service tests
- ✅ Independent tests (no shared state)

## Performance

- **Autocomplete Search**: < 300ms response time
- **Maintenance Save**: < 200ms response time
- **Page Load (Desktop)**: FCP < 1s, LCP < 2s
- **Page Load (Mobile 3G)**: FCP < 1.5s, LCP < 3s
- **Cumulative Layout Shift**: 0 (no layout shift)
- **Database Size**: Suitable for small to medium garages (< 10,000 vehicles)
- **Lighthouse Score**: 90+ (Performance, Accessibility, Best Practices)

## Design System Usage Guide

### Using Design Tokens

All UI components should use CSS variables defined in `DesignTokens.razor.css`:

```css
/* Colors */
--color-primary: #6366F1;
--color-sidebar-bg: #3F4B5B;
--color-content-bg: #F8F9FA;
--color-text-primary: #1F2937;
--color-text-secondary: #6B7280;

/* Spacing */
--spacing-xs: 4px;
--spacing-sm: 8px;
--spacing-md: 12px;
--spacing-lg: 16px;
--spacing-xl: 24px;

/* Touch Targets */
--touch-target-min: 44px;
```

### Responsive Breakpoints

```css
/* Mobile: < 768px */
@media (max-width: 767px) {
    /* Single-column layouts, hamburger menu */
}

/* Tablet: 768px - 1023px */
@media (min-width: 768px) and (max-width: 1023px) {
    /* 2-column grids, collapsible sidebar */
}

/* Desktop: ≥ 1024px */
@media (min-width: 1024px) {
    /* 3-4 column grids, fixed sidebar */
}
```

### Using Reusable Components

**PrimaryButton**:
```razor
<PrimaryButton OnClick="@HandleSubmit">Save</PrimaryButton>
<PrimaryButton Disabled="@isLoading">Loading...</PrimaryButton>
```

**SecondaryButton**:
```razor
<SecondaryButton OnClick="@HandleCancel">Cancel</SecondaryButton>
```

**Card**:
```razor
<Card Title="Vehicle Details">
    <p>Make: @vehicle.Make</p>
    <p>Model: @vehicle.Model</p>
</Card>
```

**SearchInput**:
```razor
<SearchInput @bind-Value="searchText" 
             Placeholder="Search by license plate..." />
```

**ViewToggle**:
```razor
<ViewToggle CurrentViewMode="@currentViewMode" 
            OnViewModeChanged="@HandleViewModeChanged" />
```

**Breadcrumb**:
```razor
<Breadcrumb BreadcrumbItems="@breadcrumbItems" />

@code {
    private List<BreadcrumbItem> breadcrumbItems = new()
    {
        new BreadcrumbItem("Home", href: "/"),
        new BreadcrumbItem("Page Name", href: null, disabled: true)
    };
}
```

### Responsive Grid with MudBlazor

```razor
<!-- Grid view - responsive columns -->
<MudGrid>
    @foreach (var item in items)
    {
        <MudItem xs="12" sm="6" md="4" lg="3">
            <Card Title="@item.Title">
                @item.Content
            </Card>
        </MudItem>
    }
</MudGrid>

<!-- List view - single column -->
<div class="list-view">
    @foreach (var item in items)
    {
        <Card Title="@item.Title">
            @item.Content
        </Card>
    }
</div>
```

### Manual Testing Guide

See `MANUAL_TESTING_GUIDE.md` for detailed procedures:
- Performance testing (Chrome DevTools)
- Accessibility audits (Lighthouse, WCAG AA)
- Touch target validation (44px minimum)
- Keyboard navigation testing
- Responsive breakpoint testing (320px to 1920px)
- Cross-browser testing (Chrome, Firefox, Edge)

---

## Known Limitations

1. **Single User**: No user authentication or multi-user support
2. **No Reports**: No built-in reporting or analytics
3. **No File Uploads**: Cannot attach photos or documents
4. **No Soft Delete UI**: Deleted records are soft-deleted but no UI to restore
5. **No Export**: No export to PDF/Excel functionality
6. **No Print**: No print-friendly views
7. **Dutch Only**: UI is in Dutch only (no internationalization)
8. **SQLite**: Not suitable for high-concurrency scenarios (consider PostgreSQL/SQL Server for production)

## Future Enhancements

- [ ] User authentication and authorization
- [ ] Multi-garage support
- [ ] File attachment support (photos, invoices)
- [ ] Reporting and analytics dashboard
- [ ] Export functionality (PDF, Excel)
- [ ] Email notifications
- [ ] Appointment scheduling
- [ ] Parts inventory management
- [ ] Customer portal
- [ ] Mobile app

## License

This project is for educational/demonstration purposes.

## Support

For issues, questions, or contributions, please contact the development team or create an issue in the repository.

---

**Built with ❤️ using .NET 8 and Blazor**
